using System;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots.Components.Generic;
using GameCore.Persistence.Snapshots.Components.Replicator;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class BehaviourPerceptionSnapshotTests
    {
        [Fact]
        public void CapturePerceptionComponent_PreservesIdConfigurationAndEnabled()
        {
            var world = new World();
            var entity = new Entity("observer");
            var perception = new PerceptionComponent(12f, 120f) { Enabled = false };
            entity.AddComponent(perception);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);

            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<PerceptionComponentSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(perception.Id, componentSnapshot.Id);
            Assert.Equal(12f, componentSnapshot.DetectionRadius);
            Assert.Equal(120f, componentSnapshot.FieldOfView);
            Assert.False(componentSnapshot.Enabled);
        }

        [Fact]
        public void RoundTripPerceptionComponent_PreservesConfigurationAndClearsDetections()
        {
            var world = new World();
            var entity = new Entity("observer");
            var perception = new PerceptionComponent(12f, 120f) { Enabled = false };
            var detectedId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { detectedId });
            Assert.True(perception.IsDetecting(detectedId));
            entity.AddComponent(perception);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredPerception = Assert.Single(restoredEntity.GetComponents<PerceptionComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(perception.Id, restoredPerception.Id);
            Assert.Equal(12f, restoredPerception.DetectionRadius);
            Assert.Equal(120f, restoredPerception.FieldOfView);
            Assert.False(restoredPerception.Enabled);
            Assert.Empty(restoredPerception.DetectedEntities);
            Assert.False(restoredPerception.IsDetecting(detectedId));
            Assert.Same(restoredEntity, restoredPerception.Owner);
        }

        [Fact]
        public void RoundTripCreatureBehaviour_StartsIdleWithoutTargetDirectionOrTimers()
        {
            var world = new World();
            var entity = new Entity("creature");
            var behaviour = new CreatureBehaviourComponent { Enabled = false };
            behaviour.ChangeState(CreatureState.Eat);
            behaviour.SetTarget(Guid.NewGuid());
            behaviour.SetDesiredDirection(Vector3.Forward);
            behaviour.AdvanceStateTime(3d);
            behaviour.AdvanceEatingTime(2d);
            entity.AddComponent(behaviour);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<CreatureBehaviourSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(behaviour.Id, componentSnapshot.Id);
            Assert.False(componentSnapshot.Enabled);

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);
            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredBehaviour = Assert.Single(restoredEntity.GetComponents<CreatureBehaviourComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(behaviour.Id, restoredBehaviour.Id);
            Assert.False(restoredBehaviour.Enabled);
            Assert.Equal(CreatureState.Idle, restoredBehaviour.CurrentState);
            Assert.Null(restoredBehaviour.TargetId);
            Assert.Equal(Vector3.Zero, restoredBehaviour.DesiredDirection);
            Assert.Equal(0d, restoredBehaviour.StateElapsedTime);
            Assert.Equal(0d, restoredBehaviour.EatingElapsedTime);
            Assert.Same(restoredEntity, restoredBehaviour.Owner);
        }

        [Fact]
        public void RoundTripReplicatorBehaviour_StartsObservingWithoutTargetOrTimers()
        {
            var world = new World();
            var entity = new Entity("replicator");
            var behaviour = new ReplicatorBehaviourComponent { Enabled = false };
            behaviour.ChangeState(ReplicatorState.OfferingFood);
            behaviour.SetTarget(Guid.NewGuid());
            behaviour.SetOfferedFood(Guid.NewGuid());
            behaviour.AdvanceStateTime(4d);
            entity.AddComponent(behaviour);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<ReplicatorBehaviourSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(behaviour.Id, componentSnapshot.Id);
            Assert.False(componentSnapshot.Enabled);

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);
            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredBehaviour = Assert.Single(restoredEntity.GetComponents<ReplicatorBehaviourComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(behaviour.Id, restoredBehaviour.Id);
            Assert.False(restoredBehaviour.Enabled);
            Assert.Equal(ReplicatorState.Observing, restoredBehaviour.CurrentState);
            Assert.Null(restoredBehaviour.Target);
            Assert.Null(restoredBehaviour.OfferedFoodId);
            Assert.Equal(0d, restoredBehaviour.StateElapsedTime);
            Assert.Same(restoredEntity, restoredBehaviour.Owner);
        }

        [Fact]
        public void RoundTrip_AllBehaviourAndPerceptionComponents_PreserveIdsAndEnabled()
        {
            var world = new World();
            var entity = new Entity("mixed");
            var perception = new PerceptionComponent(15f, 360f) { Enabled = false };
            var creatureBehaviour = new CreatureBehaviourComponent { Enabled = false };
            var replicatorBehaviour = new ReplicatorBehaviourComponent();
            entity.AddComponent(perception);
            entity.AddComponent(creatureBehaviour);
            entity.AddComponent(replicatorBehaviour);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredPerception = Assert.Single(restoredEntity.GetComponents<PerceptionComponent>());
            var restoredCreature = Assert.Single(restoredEntity.GetComponents<CreatureBehaviourComponent>());
            var restoredReplicator = Assert.Single(restoredEntity.GetComponents<ReplicatorBehaviourComponent>());

            Assert.Equal(perception.Id, restoredPerception.Id);
            Assert.False(restoredPerception.Enabled);
            Assert.Equal(creatureBehaviour.Id, restoredCreature.Id);
            Assert.False(restoredCreature.Enabled);
            Assert.Equal(replicatorBehaviour.Id, restoredReplicator.Id);
            Assert.True(restoredReplicator.Enabled);
        }
    }
}
