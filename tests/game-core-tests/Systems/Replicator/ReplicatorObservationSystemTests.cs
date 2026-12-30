using System;
using System.Linq;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Events;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Observers;
using GameCore.Systems.Replicator;
using Xunit;

namespace GameCore.Tests.Systems.Replicator
{
    public class ReplicatorObservationSystemTests
    {
        private sealed class OtherEvent : IWorldEvent
        {
        }

        private static Entity CreateReplicator(
            World world,
            out ReplicatorMemoryComponent memory,
            out PerceptionComponent perception,
            bool active = true)
        {
            var replicator = new Entity("replicator", active, Vector3.Zero);
            memory = new ReplicatorMemoryComponent();
            perception = new PerceptionComponent(10f, 360f);
            replicator.AddComponent(memory);
            replicator.AddComponent(perception);
            world.AddEntity(replicator);
            return replicator;
        }

        [Fact]
        public void Handle_FoodPlacedWithinPerception_RecordsObservation()
        {
            var world = new World();
            var replicator = CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            var observation = Assert.Single(memory.Observations);
            Assert.Equal(ObservationType.FoodPlaced, observation.Type);
            Assert.Equal(providerId, observation.ActorId);
            Assert.Equal(foodId, observation.SubjectId);
            Assert.Null(observation.TargetId);
            Assert.NotNull(replicator);
        }

        [Theory]
        [InlineData(true, true, 1)]
        [InlineData(true, false, 0)]
        [InlineData(false, true, 0)]
        [InlineData(false, false, 0)]
        public void Handle_FoodPlaced_PerceptionScenario_RecordsExpectedObservationCount(
            bool detectsProvider,
            bool detectsFood,
            int expectedObservations)
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            var detectedIds = new System.Collections.Generic.List<Guid>();
            if (detectsProvider)
            {
                detectedIds.Add(providerId);
            }

            if (detectsFood)
            {
                detectedIds.Add(foodId);
            }

            perception.UpdateDetectedEntities(detectedIds);
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            Assert.Equal(expectedObservations, memory.Observations.Count);
        }

        [Fact]
        public void Handle_OwnFoodPlacement_IsIgnored()
        {
            var world = new World();
            var replicator = CreateReplicator(world, out var memory, out var perception);
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { replicator.Id, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(replicator.Id, foodId, Vector3.Zero));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_InactiveReplicator_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception, active: false);
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_DisabledMemoryComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            memory.Enabled = false;
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_DisabledPerceptionComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            perception.Enabled = false;
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_101ValidObservations_KeepsHundred()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var foodIds = Enumerable.Range(0, 101).Select(_ => Guid.NewGuid()).ToArray();
            perception.UpdateDetectedEntities(foodIds.Prepend(providerId));
            var system = new ReplicatorObservationSystem();

            for (int i = 0; i < foodIds.Length; i++)
            {
                system.Handle(world, new FoodPlacedEvent(providerId, foodIds[i], Vector3.Zero));
            }

            var observations = memory.Observations.ToArray();
            Assert.Equal(100, observations.Length);
            Assert.Equal(foodIds[1], observations[0].SubjectId);
            Assert.Equal(foodIds[100], observations[^1].SubjectId);
        }

        [Fact]
        public void Handle_FoodConsumed_ConsumerDetected_RecordsObservation()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var consumerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { consumerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, foodId, 1));

            var observation = Assert.Single(memory.Observations);
            Assert.Equal(ObservationType.FoodConsumed, observation.Type);
            Assert.Equal(consumerId, observation.ActorId);
            Assert.Equal(foodId, observation.SubjectId);
            Assert.Null(observation.TargetId);
        }

        [Fact]
        public void Handle_FoodConsumed_ConsumerOutsidePerception_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, foodId, 1, providerId));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_FoodConsumed_WithoutPriorPlacement_LeavesProviderUnknown()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { consumerId });
            var system = new ReplicatorObservationSystem();

            // El evento trae ProviderId global, pero el replicador no observó la colocación.
            system.Handle(world, new FoodConsumedEvent(consumerId, foodId, 1, providerId));

            var observation = Assert.Single(memory.Observations);
            Assert.Equal(ObservationType.FoodConsumed, observation.Type);
            Assert.Null(observation.TargetId);
        }

        [Fact]
        public void Handle_FoodConsumed_WithPriorPlacement_IdentifiesProviderEvenIfFoodRemoved()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var food = new Entity("food");
            world.AddEntity(food);
            var foodId = food.Id;
            perception.UpdateDetectedEntities(new[] { providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));
            world.RemoveEntity(food);
            perception.UpdateDetectedEntities(new[] { consumerId });
            system.Handle(world, new FoodConsumedEvent(consumerId, foodId, 1));

            Assert.Equal(2, memory.Observations.Count);
            var consumedObservation = Assert.Single(
                memory.Observations,
                o => o.Type == ObservationType.FoodConsumed);
            Assert.Equal(consumerId, consumedObservation.ActorId);
            Assert.Equal(foodId, consumedObservation.SubjectId);
            Assert.Equal(providerId, consumedObservation.TargetId);
            Assert.False(world.TryGetEntity(foodId, out _));
        }

        [Fact]
        public void Handle_FoodConsumed_AfterObservingAnotherFoodPlacement_LeavesProviderUnknown()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var otherFoodId = Guid.NewGuid();
            var consumedFoodId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { providerId, otherFoodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodPlacedEvent(providerId, otherFoodId, Vector3.Zero));
            perception.UpdateDetectedEntities(new[] { consumerId });
            system.Handle(world, new FoodConsumedEvent(consumerId, consumedFoodId, 1, providerId));

            var consumedObservation = Assert.Single(
                memory.Observations,
                o => o.Type == ObservationType.FoodConsumed);
            Assert.Equal(consumedFoodId, consumedObservation.SubjectId);
            Assert.Null(consumedObservation.TargetId);
        }

        [Fact]
        public void Handle_FoodConsumed_FoodRemovedFromWorld_RecordsObservation()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var consumerId = Guid.NewGuid();
            var food = new Entity("food");
            world.AddEntity(food);
            var foodId = food.Id;
            world.RemoveEntity(food);
            perception.UpdateDetectedEntities(new[] { consumerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, foodId, 1));

            var observation = Assert.Single(memory.Observations);
            Assert.Equal(ObservationType.FoodConsumed, observation.Type);
            Assert.Equal(consumerId, observation.ActorId);
            Assert.Equal(foodId, observation.SubjectId);
            Assert.Null(observation.TargetId);
            Assert.False(world.TryGetEntity(foodId, out _));
        }

        [Fact]
        public void Handle_FoodConsumed_AfterOriginalPlacementObservationForgotten_LeavesProviderUnknown()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var targetFoodId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var system = new ReplicatorObservationSystem();
            perception.UpdateDetectedEntities(new[] { providerId, targetFoodId });
            system.Handle(world, new FoodPlacedEvent(providerId, targetFoodId, Vector3.Zero));

            for (int i = 0; i < 100; i++)
            {
                var otherFoodId = Guid.NewGuid();
                perception.UpdateDetectedEntities(new[] { providerId, otherFoodId });
                system.Handle(world, new FoodPlacedEvent(providerId, otherFoodId, Vector3.Zero));
            }

            perception.UpdateDetectedEntities(new[] { consumerId });
            system.Handle(world, new FoodConsumedEvent(consumerId, targetFoodId, 1, providerId));

            Assert.DoesNotContain(
                memory.Observations,
                o => o.Type == ObservationType.FoodPlaced && o.SubjectId == targetFoodId);
            var consumedObservation = Assert.Single(
                memory.Observations,
                o => o.Type == ObservationType.FoodConsumed);
            Assert.Null(consumedObservation.TargetId);
        }

        [Fact]
        public void Handle_FoodConsumed_InactiveReplicator_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception, active: false);
            var consumerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { consumerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, Guid.NewGuid(), 1));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_FoodConsumed_DisabledMemoryComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            memory.Enabled = false;
            var consumerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { consumerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, Guid.NewGuid(), 1));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_FoodConsumed_DisabledPerceptionComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var consumerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { consumerId });
            perception.Enabled = false;
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new FoodConsumedEvent(consumerId, Guid.NewGuid(), 1));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_CreatureTamed_BothParticipantsDetected_RecordsObservationWithoutPriorCauses()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { creatureId, tamerId });
            var system = new ReplicatorObservationSystem();

            Assert.Empty(memory.Observations);
            system.Handle(world, new CreatureTamedEvent(creatureId, tamerId));

            var observation = Assert.Single(memory.Observations);
            Assert.Equal(ObservationType.CreatureTamed, observation.Type);
            Assert.Equal(tamerId, observation.ActorId);
            Assert.Equal(creatureId, observation.SubjectId);
            Assert.Null(observation.TargetId);
        }

        [Theory]
        [InlineData(true, true, 1)]
        [InlineData(true, false, 0)]
        [InlineData(false, true, 0)]
        [InlineData(false, false, 0)]
        public void Handle_CreatureTamed_PerceptionScenario_RecordsExpectedObservationCount(
            bool detectsCreature,
            bool detectsTamer,
            int expectedObservations)
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            var detectedIds = new System.Collections.Generic.List<Guid>();
            if (detectsCreature)
            {
                detectedIds.Add(creatureId);
            }

            if (detectsTamer)
            {
                detectedIds.Add(tamerId);
            }

            perception.UpdateDetectedEntities(detectedIds);
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new CreatureTamedEvent(creatureId, tamerId));

            Assert.Equal(expectedObservations, memory.Observations.Count);
        }

        [Fact]
        public void Handle_CreatureTamed_OwnTaming_IsIgnored()
        {
            var world = new World();
            var replicatorAsTamer = CreateReplicator(world, out var tamerMemory, out var tamerPerception);
            var creatureId = Guid.NewGuid();
            tamerPerception.UpdateDetectedEntities(new[] { replicatorAsTamer.Id, creatureId });
            var replicatorAsCreature = CreateReplicator(world, out var creatureMemory, out var creaturePerception);
            var tamerId = Guid.NewGuid();
            creaturePerception.UpdateDetectedEntities(new[] { replicatorAsCreature.Id, tamerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new CreatureTamedEvent(creatureId, replicatorAsTamer.Id));
            system.Handle(world, new CreatureTamedEvent(replicatorAsCreature.Id, tamerId));

            Assert.Empty(tamerMemory.Observations);
            Assert.Empty(creatureMemory.Observations);
        }

        [Fact]
        public void Handle_CreatureTamed_InactiveReplicator_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception, active: false);
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { creatureId, tamerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new CreatureTamedEvent(creatureId, tamerId));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_CreatureTamed_DisabledMemoryComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            memory.Enabled = false;
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { creatureId, tamerId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new CreatureTamedEvent(creatureId, tamerId));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_CreatureTamed_DisabledPerceptionComponent_IsIgnored()
        {
            var world = new World();
            CreateReplicator(world, out var memory, out var perception);
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { creatureId, tamerId });
            perception.Enabled = false;
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new CreatureTamedEvent(creatureId, tamerId));

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_OtherEventType_IsIgnored()
        {
            var world = new World();
            var replicator = CreateReplicator(world, out var memory, out var perception);
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[] { replicator.Id, providerId, foodId });
            var system = new ReplicatorObservationSystem();

            system.Handle(world, new OtherEvent());

            Assert.Empty(memory.Observations);
        }

        [Fact]
        public void Handle_EventOfFoodPlaced_OnlyRecordsForObserversThatDetectBothEntities()
        {
            var world = new World();
            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            CreateReplicator(world, out var seeingMemory, out var seeingPerception);
            seeingPerception.UpdateDetectedEntities(new[] { providerId, foodId });

            CreateReplicator(world, out var blindMemory, out var blindPerception);
            blindPerception.UpdateDetectedEntities(new[] { providerId });

            var system = new ReplicatorObservationSystem();
            system.Handle(world, new FoodPlacedEvent(providerId, foodId, Vector3.Zero));

            Assert.Single(seeingMemory.Observations);
            Assert.Empty(blindMemory.Observations);
        }
    }
}
