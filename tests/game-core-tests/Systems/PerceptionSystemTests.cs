using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Mathematics;
using GameCore.Map;
using GameCore.Systems;
using Xunit;
using NumericsQuaternion = System.Numerics.Quaternion;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameCore.Tests.Systems
{
    public class PerceptionSystemTests
    {
        [Fact]
        public void Update_DetectsOnlyEntitiesInsideRadiusAndFieldOfView()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observer.AddComponent(perception);

            var inFront = new Entity("in-front", true, new Vector3(0f, 0f, 3f));
            var behind = new Entity("behind", true, new Vector3(0f, 0f, -3f));
            var side = new Entity("side", true, new Vector3(3f, 0f, 0f));
            var outsideRadius = new Entity("outside-radius", true, new Vector3(0f, 0f, 6f));
            var inactive = new Entity("inactive", false, new Vector3(0f, 0f, 1f));

            world.AddEntity(observer);
            world.AddEntity(inFront);
            world.AddEntity(behind);
            world.AddEntity(side);
            world.AddEntity(outsideRadius);
            world.AddEntity(inactive);

            new PerceptionSystem().Update(world, 1d);

            Assert.Single(perception.DetectedEntities);
            Assert.Contains(inFront.Id, perception.DetectedEntities);
            Assert.DoesNotContain(observer.Id, perception.DetectedEntities);
            Assert.DoesNotContain(behind.Id, perception.DetectedEntities);
            Assert.DoesNotContain(side.Id, perception.DetectedEntities);
            Assert.DoesNotContain(outsideRadius.Id, perception.DetectedEntities);
            Assert.DoesNotContain(inactive.Id, perception.DetectedEntities);
        }

        [Fact]
        public void Update_WithFullFieldOfView_DetectsEntitiesInEveryDirection()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            observer.AddComponent(perception);

            var behind = new Entity("behind", true, new Vector3(0f, 0f, -3f));
            world.AddEntity(observer);
            world.AddEntity(behind);

            new PerceptionSystem().Update(world, 1d);

            Assert.Contains(behind.Id, perception.DetectedEntities);
        }

        [Fact]
        public void Update_DisabledComponent_ClearsPreviousDetections()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            var target = new Entity("target", true, new Vector3(0f, 0f, 1f));
            observer.AddComponent(perception);
            world.AddEntity(observer);
            world.AddEntity(target);

            perception.UpdateDetectedEntities(new[] { target.Id });
            perception.Enabled = false;

            new PerceptionSystem().Update(world, 1d);

            Assert.Empty(perception.DetectedEntities);
        }

        [Fact]
        public void Update_InactiveObserver_ClearsPreviousDetections()
        {
            var world = new World();
            var observer = new Entity("observer", false, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            var target = new Entity("target", true, new Vector3(0f, 0f, 1f));
            observer.AddComponent(perception);
            world.AddEntity(observer);
            world.AddEntity(target);

            perception.UpdateDetectedEntities(new[] { target.Id });

            new PerceptionSystem().Update(world, 1d);

            Assert.Empty(perception.DetectedEntities);
        }

        [Fact]
        public void Update_NullWorld_ThrowsArgumentNullException()
        {
            var system = new PerceptionSystem();

            Assert.Throws<ArgumentNullException>(() => system.Update(null!, 1d));
        }

        [Fact]
        public void Update_RotatedObserver_DetectsInNewForwardDirection()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observer.AddComponent(perception);

            var right = new Entity("right", true, Vector3.Right * 3f);
            var oldForward = new Entity("old-forward", true, Vector3.Forward * 3f);
            world.AddEntity(observer);
            world.AddEntity(right);
            world.AddEntity(oldForward);

            var system = new PerceptionSystem();
            system.Update(world, 1d);

            Assert.Single(perception.DetectedEntities);
            Assert.Contains(oldForward.Id, perception.DetectedEntities);
            Assert.DoesNotContain(right.Id, perception.DetectedEntities);

            observer.Transform.Rotation = NumericsQuaternion.CreateFromAxisAngle(
                NumericsVector3.UnitY,
                MathF.PI / 2f);
            system.Update(world, 1d);

            Assert.Single(perception.DetectedEntities);
            Assert.Contains(right.Id, perception.DetectedEntities);
            Assert.DoesNotContain(oldForward.Id, perception.DetectedEntities);
        }

        [Fact]
        public void Update_TargetMovesOutOfRangeOrFov_LosesDetection()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observer.AddComponent(perception);

            var target = new Entity("target", true, new Vector3(0f, 0f, 3f));
            world.AddEntity(observer);
            world.AddEntity(target);

            var system = new PerceptionSystem();
            system.Update(world, 1d);
            Assert.Contains(target.Id, perception.DetectedEntities);

            target.Transform.Position = new Vector3(0f, 0f, 6f);
            system.Update(world, 1d);
            Assert.Empty(perception.DetectedEntities);

            target.Transform.Position = new Vector3(0f, 0f, 3f);
            system.Update(world, 1d);
            Assert.Contains(target.Id, perception.DetectedEntities);

            target.Transform.Position = new Vector3(0f, 0f, -3f);
            system.Update(world, 1d);
            Assert.Empty(perception.DetectedEntities);
        }

        [Fact]
        public void Update_TwoObservers_ProduceIndependentResults()
        {
            var world = new World();
            var observerA = new Entity("observer-a", true, Vector3.Zero);
            var perceptionA = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observerA.AddComponent(perceptionA);

            var observerB = new Entity("observer-b", true, new Vector3(10f, 0f, 0f));
            var perceptionB = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observerB.AddComponent(perceptionB);

            var targetForA = new Entity("target-a", true, new Vector3(0f, 0f, 3f));
            var targetForB = new Entity("target-b", true, new Vector3(10f, 0f, 3f));
            world.AddEntity(observerA);
            world.AddEntity(observerB);
            world.AddEntity(targetForA);
            world.AddEntity(targetForB);

            new PerceptionSystem().Update(world, 1d);

            Assert.Contains(targetForA.Id, perceptionA.DetectedEntities);
            Assert.DoesNotContain(targetForB.Id, perceptionA.DetectedEntities);
            Assert.Contains(targetForB.Id, perceptionB.DetectedEntities);
            Assert.DoesNotContain(targetForA.Id, perceptionB.DetectedEntities);
        }

        [Fact]
        public void Update_Observer_DoesNotDetectItself()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            observer.AddComponent(perception);
            world.AddEntity(observer);

            new PerceptionSystem().Update(world, 1d);

            Assert.Empty(perception.DetectedEntities);
        }

        [Fact]
        public void Update_DetectsEntitiesAtDifferentHeightAndWhenFocusMoves()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 3f, fieldOfView: 120f);
            observer.AddComponent(perception);

            var elevated = new Entity("elevated", true, new Vector3(0f, 2f, 2f));
            world.AddEntity(observer);
            world.AddEntity(elevated);

            var system = new PerceptionSystem();
            system.Update(world, 1d);
            Assert.Contains(elevated.Id, perception.DetectedEntities);

            observer.Transform.Position = new Vector3(10f, 0f, 0f);
            system.Update(world, 1d);
            Assert.Empty(perception.DetectedEntities);

            observer.Transform.Position = new Vector3(0f, 2f, 2f);
            system.Update(world, 1d);
            Assert.Empty(perception.DetectedEntities); // misma posición, dirección cero en FOV < 360
        }

        [Fact]
        public void Update_CandidateAtFieldOfViewBoundary_IsDetected()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observer.AddComponent(perception);

            var boundary = new Entity("boundary", true, new Vector3(1f, 0f, 1f));
            world.AddEntity(observer);
            world.AddEntity(boundary);

            new PerceptionSystem().Update(world, 1d);

            Assert.Contains(boundary.Id, perception.DetectedEntities);
        }

        [Fact]
        public void Update_MultiplePerceptionComponents_UpdateIndependently()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var longRange = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            var shortRange = new PerceptionComponent(detectionRadius: 1f, fieldOfView: 360f);
            observer.AddComponent(longRange);
            observer.AddComponent(shortRange);

            var farTarget = new Entity("far", true, new Vector3(3f, 0f, 0f));
            world.AddEntity(observer);
            world.AddEntity(farTarget);

            new PerceptionSystem().Update(world, 1d);

            Assert.Contains(farTarget.Id, longRange.DetectedEntities);
            Assert.Empty(shortRange.DetectedEntities);
        }

        [Fact]
        public void Update_SamePositionCandidate_IsDetectedWithFullFieldOfViewOnly()
        {
            var world = new World();
            var observer = new Entity("observer", true, Vector3.Zero);
            var directional = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            var full = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 360f);
            observer.AddComponent(directional);
            observer.AddComponent(full);

            var overlapping = new Entity("overlapping", true, Vector3.Zero);
            world.AddEntity(observer);
            world.AddEntity(overlapping);

            new PerceptionSystem().Update(world, 1d);

            Assert.Empty(directional.DetectedEntities);
            Assert.Contains(overlapping.Id, full.DetectedEntities);
        }

        [Fact]
        public void UpdateDetectedEntities_Null_ThrowsArgumentNullException()
        {
            var perception = new PerceptionComponent(5f, 90f);

            Assert.Throws<ArgumentNullException>(() => perception.UpdateDetectedEntities(null!));
        }

        [Fact]
        public void DetectedEntities_CannotBeMutatedThroughExposedCollection()
        {
            var perception = new PerceptionComponent(5f, 90f);
            var id = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { id });

            var exposed = perception.DetectedEntities;

            Assert.Equal(new[] { id }, exposed);
            Assert.IsNotType<HashSet<Guid>>(exposed);
            Assert.IsNotType<List<Guid>>(exposed);
        }

        [Fact]
        public void IsDetecting_ReturnsTrueOnlyForTrackedEntity()
        {
            var perception = new PerceptionComponent(5f, 90f);
            var playerId = Guid.NewGuid();
            var otherId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { otherId });

            Assert.False(perception.IsDetecting(playerId));
            Assert.True(perception.IsDetecting(otherId));
        }

        [Fact]
        public void Simulation_PerceptionHungerAndMovementSystems_WorkTogether()
        {
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());
            simulation.AddSystem(new PerceptionSystem());

            var observer = new Entity("observer", true, Vector3.Zero);
            var perception = new PerceptionComponent(detectionRadius: 5f, fieldOfView: 90f);
            observer.AddComponent(perception);

            var target = new Entity("target", true, new Vector3(0f, 0f, 3f));
            var hunger = new HungerComponent(100f, 5f);
            var movement = new MovementComponent(5f);
            target.AddComponent(hunger);
            target.AddComponent(movement);

            world.AddEntity(observer);
            world.AddEntity(target);

            simulation.Update(1d);
            Assert.Contains(target.Id, perception.DetectedEntities);
            Assert.Equal(95f, hunger.Satiety);

            movement.Move(new Vector3(0f, 0f, -1f), 2d);
            simulation.Update(1d);

            Assert.Empty(perception.DetectedEntities);
            Assert.Equal(90f, hunger.Satiety);
        }
    }
}
