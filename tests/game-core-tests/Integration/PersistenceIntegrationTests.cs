using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Events;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Observers;
using GameCore.Persistence;
using GameCore.Systems;
using GameCore.Systems.Replicator;
using Xunit;
using Quaternion = System.Numerics.Quaternion;

namespace GameCore.Tests.Integration
{
    public class PersistenceIntegrationTests
    {
        private const float Precision = 0.0001f;

        [Fact]
        public void CaptureAndRestoreWorld_PreservesPersistentStateAndRemainsFunctional()
        {
            var world = new World();

            var player = new Entity("player", true, new Vector3(10f, 2f, -3f));
            player.Transform.Rotation = Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 0.5f);
            player.Transform.Scale = new Vector3(1f, 1.2f, 1f);
            player.AddComponent(new HealthComponent(100, 35));
            player.AddComponent(new MovementComponent(5f));
            world.AddEntity(player);

            var creatureA = new Entity("creature_A", true, new Vector3(1f, 0f, 0f));
            creatureA.Transform.Rotation = Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 1f);
            creatureA.Transform.Scale = new Vector3(1f, 1.5f, 1f);
            creatureA.AddComponent(new HealthComponent(100, 80));
            creatureA.AddComponent(new HungerComponent(100f, 2f, 30f));
            creatureA.AddComponent(new MovementComponent(2f));
            creatureA.AddComponent(new PerceptionComponent(2f, 360f));
            creatureA.AddComponent(new CreatureBehaviourComponent());
            var tamingA = new TamingComponent();
            tamingA.IncreaseTrust(player.Id, 100f);
            Assert.True(tamingA.TryTame(player.Id));
            creatureA.AddComponent(tamingA);
            world.AddEntity(creatureA);

            var creatureB = new Entity("creature_B", true, new Vector3(2f, 0f, 0f));
            creatureB.AddComponent(new HealthComponent(100, 100));
            creatureB.AddComponent(new HungerComponent(100f, 1f, 60f));
            creatureB.AddComponent(new MovementComponent(2f));
            creatureB.AddComponent(new PerceptionComponent(2f, 360f));
            creatureB.AddComponent(new CreatureBehaviourComponent());
            var tamingB = new TamingComponent();
            tamingB.IncreaseTrust(player.Id, 40f);
            creatureB.AddComponent(tamingB);
            world.AddEntity(creatureB);

            var resource = new Entity("food_resource", true, new Vector3(50f, 0f, 0f));
            resource.AddComponent(new ResourceComponent("Food", 5));
            world.AddEntity(resource);

            var replicator = new Entity("replicator", true, new Vector3(0f, 0f, 0f));
            replicator.AddComponent(new HealthComponent(500, 450));
            replicator.AddComponent(new PerceptionComponent(20f, 360f));
            replicator.AddComponent(new ReplicatorBehaviourComponent());
            var memory = new ReplicatorMemoryComponent();
            var historicalProvider = Guid.NewGuid();
            var historicalFood = Guid.NewGuid();
            var historicalConsumer = Guid.NewGuid();
            memory.RecordObservation(new Observation(
                ObservationType.FoodPlaced,
                historicalProvider,
                historicalFood));
            memory.RecordObservation(new Observation(
                ObservationType.FoodConsumed,
                historicalConsumer,
                historicalFood,
                historicalProvider));
            memory.RecordObservation(new Observation(
                ObservationType.CreatureTamed,
                historicalProvider,
                Guid.NewGuid()));
            replicator.AddComponent(memory);
            var knowledge = new ReplicatorKnowledgeComponent();
            Assert.True(knowledge.LearnPattern(LearnedPattern.TamingThroughFeeding));
            replicator.AddComponent(knowledge);
            world.AddEntity(replicator);

            Assert.Equal(0, world.Events.Count);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            Assert.Equal(0, restoredWorld.Events.Count);
            Assert.Equal(world.EntityCount, restoredWorld.EntityCount);

            foreach (var original in world.GetAll())
            {
                Assert.True(restoredWorld.TryGetEntity(original.Id, out var restored));
                Assert.Equal(original.Name, restored.Name);
                Assert.Equal(original.Active, restored.Active);
                AssertTransform(original, restored);
                AssertComponentsAndOwners(original, restored);
            }

            Assert.True(restoredWorld.TryGetEntity(player.Id, out var restoredPlayer));
            var restoredPlayerHealth = Assert.Single(restoredPlayer.GetComponents<HealthComponent>());
            Assert.Equal(100, restoredPlayerHealth.MaxHealth);
            Assert.Equal(35, restoredPlayerHealth.Health);

            Assert.True(restoredWorld.TryGetEntity(creatureA.Id, out var restoredCreatureA));
            var restoredTamingA = Assert.Single(restoredCreatureA.GetComponents<TamingComponent>());
            Assert.True(restoredTamingA.IsTamed);
            Assert.Equal(restoredPlayer.Id, restoredTamingA.TamerId);
            Assert.Equal(100f, restoredTamingA.GetTrust(restoredPlayer.Id));

            Assert.True(restoredWorld.TryGetEntity(creatureB.Id, out var restoredCreatureB));
            var restoredTamingB = Assert.Single(restoredCreatureB.GetComponents<TamingComponent>());
            Assert.False(restoredTamingB.IsTamed);
            Assert.Null(restoredTamingB.TamerId);
            Assert.Equal(40f, restoredTamingB.GetTrust(restoredPlayer.Id));

            Assert.True(restoredWorld.TryGetEntity(resource.Id, out var restoredResource));
            var restoredResourceComponent = Assert.Single(restoredResource.GetComponents<ResourceComponent>());
            Assert.Equal("Food", restoredResourceComponent.ResourceType);
            Assert.Equal(5, restoredResourceComponent.Quantity);

            Assert.True(restoredWorld.TryGetEntity(replicator.Id, out var restoredReplicator));
            var restoredMemory = Assert.Single(restoredReplicator.GetComponents<ReplicatorMemoryComponent>());
            var restoredKnowledge = Assert.Single(restoredReplicator.GetComponents<ReplicatorKnowledgeComponent>());
            Assert.Equal(3, restoredMemory.Observations.Count);
            Assert.Equal(
                new[] { ObservationType.FoodPlaced, ObservationType.FoodConsumed, ObservationType.CreatureTamed },
                restoredMemory.Observations.Select(o => o.Type).ToArray());
            Assert.True(restoredKnowledge.KnowsPattern(LearnedPattern.TamingThroughFeeding));
            Assert.Equal(1, restoredKnowledge.LearnedPatternsCount);
            Assert.Equal(ReplicatorState.Observing,
                Assert.Single(restoredReplicator.GetComponents<ReplicatorBehaviourComponent>()).CurrentState);

            // Independencia: modificar el mundo original no altera el restaurado.
            var restoredHungerA = Assert.Single(restoredCreatureA.GetComponents<HungerComponent>());
            var restoredWealthBefore = restoredPlayerHealth.Health;
            player.Transform.Translate(new Vector3(100f, 0f, 0f));
            Assert.Single(player.GetComponents<HealthComponent>()).TakeDamage(10);
            Assert.Single(creatureA.GetComponents<HungerComponent>()).ConsumeSatiety(5d);
            tamingB.IncreaseTrust(player.Id, 10f);
            Assert.Single(resource.GetComponents<ResourceComponent>()).Collect(2);
            memory.RecordObservation(new Observation(
                ObservationType.FoodPlaced,
                Guid.NewGuid(),
                Guid.NewGuid()));

            Assert.True(Vector3.Approximately(
                new Vector3(10f, 2f, -3f),
                restoredPlayer.Transform.Position,
                Precision));
            Assert.Equal(restoredWealthBefore, restoredPlayerHealth.Health);
            Assert.Equal(30f, restoredHungerA.Satiety);
            Assert.Equal(40f, restoredTamingB.GetTrust(restoredPlayer.Id));
            Assert.Equal(5, restoredResourceComponent.Quantity);
            Assert.Equal(3, restoredMemory.Observations.Count);

            // Mundo restaurado funcional: sistemas sobre el mundo restaurado.
            var restoredPerception = Assert.Single(restoredReplicator.GetComponents<PerceptionComponent>());
            var restoredBehaviourA = Assert.Single(restoredCreatureA.GetComponents<CreatureBehaviourComponent>());
            var restoredBehaviourB = Assert.Single(restoredCreatureB.GetComponents<CreatureBehaviourComponent>());
            var simulation = new Simulation(restoredWorld);
            simulation.AddSystem(new HungerSystem());
            simulation.AddSystem(new PerceptionSystem());
            simulation.AddSystem(new CreatureBehaviourSystem());
            simulation.AddHandler(new ReplicatorObservationSystem());

            var newFood = new Entity("new_food", true, new Vector3(6f, 0f, 0f));
            newFood.AddComponent(new ResourceComponent("Food", 10));
            Assert.True(restoredWorld.AddEntity(newFood));
            restoredWorld.Events.Publish(new FoodPlacedEvent(
                restoredPlayer.Id,
                newFood.Id,
                newFood.Transform.Position));

            var satietyBefore = restoredHungerA.Satiety;
            simulation.Update(1d);
            simulation.Update(1d);
            simulation.Update(1d);

            Assert.True(restoredHungerA.Satiety < satietyBefore);
            Assert.True(restoredPerception.IsDetecting(restoredPlayer.Id));
            Assert.True(restoredPerception.IsDetecting(newFood.Id));
            Assert.True(restoredPerception.HasDetectedEntities);

            Assert.Equal(CreatureState.Follow, restoredBehaviourA.CurrentState);
            Assert.Equal(restoredPlayer.Id, restoredBehaviourA.TargetId);
            Assert.True(restoredBehaviourA.DesiredDirection.SqrMagnitude > 0f);
            Assert.False(restoredTamingB.IsTamed);
            Assert.NotEqual(CreatureState.Follow, restoredBehaviourB.CurrentState);

            var observationsAfterUpdate = restoredMemory.Observations.ToArray();
            Assert.Equal(4, observationsAfterUpdate.Length);
            var latestObservation = observationsAfterUpdate[observationsAfterUpdate.Length - 1];
            Assert.Equal(ObservationType.FoodPlaced, latestObservation.Type);
            Assert.Equal(restoredPlayer.Id, latestObservation.ActorId);
            Assert.Equal(newFood.Id, latestObservation.SubjectId);
            Assert.True(restoredKnowledge.KnowsPattern(LearnedPattern.TamingThroughFeeding));
            Assert.Equal(0, restoredWorld.Events.Count);
        }

        private static void AssertTransform(Entity expected, Entity actual)
        {
            Assert.True(Vector3.Approximately(
                expected.Transform.Position,
                actual.Transform.Position,
                Precision));
            Assert.Equal(expected.Transform.Rotation, actual.Transform.Rotation);
            Assert.True(Vector3.Approximately(
                expected.Transform.Scale,
                actual.Transform.Scale,
                Precision));
        }

        private static void AssertComponentsAndOwners(Entity expected, Entity actual)
        {
            Assert.NotSame(expected, actual);
            var expectedComponents = expected.GetAllComponents().ToDictionary(c => c.Id);
            var actualComponents = actual.GetAllComponents().ToDictionary(c => c.Id);
            Assert.Equal(
                expectedComponents.Keys.OrderBy(id => id),
                actualComponents.Keys.OrderBy(id => id));

            foreach (var pair in expectedComponents)
            {
                var restoredComponent = actualComponents[pair.Key];
                Assert.Equal(pair.Value.GetType(), restoredComponent.GetType());
                Assert.Equal(pair.Value.Enabled, restoredComponent.Enabled);
                Assert.Same(actual, restoredComponent.Owner);
            }
        }
    }
}
