using System;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Map;
using GameCore.Observers;
using GameCore.Systems.Replicator;
using Xunit;

namespace GameCore.Tests.Systems.Replicator
{
    public class ReplicatorLearningSystemTests
    {
        private const LearnedPattern Pattern = LearnedPattern.TamingThroughFeeding;

        private static Observation Placed(Guid providerId, Guid foodId)
        {
            return new Observation(ObservationType.FoodPlaced, providerId, foodId);
        }

        private static Observation Consumed(Guid creatureId, Guid foodId, Guid? providerId = null)
        {
            return new Observation(ObservationType.FoodConsumed, creatureId, foodId, providerId);
        }

        private static Observation Tamed(Guid tamerId, Guid creatureId)
        {
            return new Observation(ObservationType.CreatureTamed, tamerId, creatureId);
        }

        private static (World World, ReplicatorMemoryComponent Memory, ReplicatorKnowledgeComponent Knowledge) CreateReplicator(
            bool active = true)
        {
            var world = new World();
            var replicator = new Entity("replicator", active);
            var memory = new ReplicatorMemoryComponent();
            var knowledge = new ReplicatorKnowledgeComponent();
            replicator.AddComponent(memory);
            replicator.AddComponent(knowledge);
            world.AddEntity(replicator);
            return (world, memory, knowledge);
        }

        private static ReplicatorKnowledgeComponent RunLearning(params Observation[] observations)
        {
            var (world, memory, knowledge) = CreateReplicator();
            for (int i = 0; i < observations.Length; i++)
            {
                memory.RecordObservation(observations[i]);
            }

            new ReplicatorLearningSystem().Update(world, 1d);
            return knowledge;
        }

        [Fact]
        public void Update_CompleteOrderedSequence_LearnsTamingThroughFeeding()
        {
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            var knowledge = RunLearning(
                Placed(providerId, foodId),
                Consumed(creatureId, foodId, providerId),
                Tamed(providerId, creatureId));

            Assert.True(knowledge.KnowsPattern(Pattern));
            Assert.Equal(1, knowledge.LearnedPatternsCount);
            Assert.Equal(new[] { Pattern }, knowledge.Patterns);
        }

        [Fact]
        public void Update_IncompleteSequence_DoesNotLearn()
        {
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            var placed = Placed(providerId, foodId);
            var consumed = Consumed(creatureId, foodId, providerId);
            var tamed = Tamed(providerId, creatureId);

            Assert.False(RunLearning(placed, consumed).KnowsPattern(Pattern));
            Assert.False(RunLearning(placed, tamed).KnowsPattern(Pattern));
            Assert.False(RunLearning(consumed, tamed).KnowsPattern(Pattern));
            Assert.False(RunLearning().KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_DifferentCreatures_DoesNotLearn()
        {
            var providerId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var tamedCreatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            var knowledge = RunLearning(
                Placed(providerId, foodId),
                Consumed(consumerId, foodId, providerId),
                Tamed(providerId, tamedCreatureId));

            Assert.False(knowledge.KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_DifferentProviders_DoesNotLearn()
        {
            var providerA = Guid.NewGuid();
            var providerB = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            var tamedByOtherProvider = RunLearning(
                Placed(providerA, foodId),
                Consumed(creatureId, foodId, providerA),
                Tamed(providerB, creatureId));
            var consumedFromOtherProvider = RunLearning(
                Placed(providerA, foodId),
                Consumed(creatureId, foodId, providerB),
                Tamed(providerB, creatureId));
            var unknownProvider = RunLearning(
                Placed(providerA, foodId),
                Consumed(creatureId, foodId),
                Tamed(providerA, creatureId));

            Assert.False(tamedByOtherProvider.KnowsPattern(Pattern));
            Assert.False(consumedFromOtherProvider.KnowsPattern(Pattern));
            Assert.False(unknownProvider.KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_WrongOrder_DoesNotLearn()
        {
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            var placed = Placed(providerId, foodId);
            var consumed = Consumed(creatureId, foodId, providerId);
            var tamed = Tamed(providerId, creatureId);

            Assert.False(RunLearning(consumed, placed, tamed).KnowsPattern(Pattern));
            Assert.False(RunLearning(placed, tamed, consumed).KnowsPattern(Pattern));
            Assert.False(RunLearning(tamed, consumed, placed).KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_RepeatedValidSequence_DoesNotDuplicateKnowledge()
        {
            var (world, memory, knowledge) = CreateReplicator();
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            memory.RecordObservation(Placed(providerId, foodId));
            memory.RecordObservation(Consumed(creatureId, foodId, providerId));
            memory.RecordObservation(Tamed(providerId, creatureId));
            var system = new ReplicatorLearningSystem();

            system.Update(world, 1d);
            system.Update(world, 1d);

            var secondProviderId = Guid.NewGuid();
            var secondCreatureId = Guid.NewGuid();
            var secondFoodId = Guid.NewGuid();
            memory.RecordObservation(Placed(secondProviderId, secondFoodId));
            memory.RecordObservation(Consumed(secondCreatureId, secondFoodId, secondProviderId));
            memory.RecordObservation(Tamed(secondProviderId, secondCreatureId));
            system.Update(world, 1d);

            Assert.True(knowledge.KnowsPattern(Pattern));
            Assert.Equal(1, knowledge.LearnedPatternsCount);
        }

        [Fact]
        public void Update_KeepsKnowledgeAfterOriginalObservationsAreForgotten()
        {
            var (world, memory, knowledge) = CreateReplicator();
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            memory.RecordObservation(Placed(providerId, foodId));
            memory.RecordObservation(Consumed(creatureId, foodId, providerId));
            memory.RecordObservation(Tamed(providerId, creatureId));
            var system = new ReplicatorLearningSystem();

            system.Update(world, 1d);
            Assert.True(knowledge.KnowsPattern(Pattern));

            for (int i = 0; i < 100; i++)
            {
                memory.RecordObservation(Placed(Guid.NewGuid(), Guid.NewGuid()));
            }

            Assert.Equal(100, memory.Observations.Count);
            Assert.DoesNotContain(memory.Observations, o => o.Type == ObservationType.CreatureTamed);
            system.Update(world, 1d);

            Assert.True(knowledge.KnowsPattern(Pattern));
            Assert.Equal(1, knowledge.LearnedPatternsCount);
        }

        [Fact]
        public void Update_CompleteOrderedSequenceWithNoise_Learns()
        {
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            var knowledge = RunLearning(
                Placed(Guid.NewGuid(), Guid.NewGuid()),
                Placed(providerId, foodId),
                Consumed(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid()),
                Consumed(creatureId, foodId, providerId),
                Tamed(providerId, creatureId));

            Assert.True(knowledge.KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_InactiveReplicator_DoesNotLearn()
        {
            var (world, memory, knowledge) = CreateReplicator(active: false);
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            memory.RecordObservation(Placed(providerId, foodId));
            memory.RecordObservation(Consumed(creatureId, foodId, providerId));
            memory.RecordObservation(Tamed(providerId, creatureId));

            new ReplicatorLearningSystem().Update(world, 1d);

            Assert.False(knowledge.KnowsPattern(Pattern));
        }

        [Fact]
        public void Update_DisabledMemoryOrKnowledge_DoesNotLearn()
        {
            var providerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();
            var foodId = Guid.NewGuid();

            var (worldWithDisabledMemory, memory, knowledge) = CreateReplicator();
            memory.RecordObservation(Placed(providerId, foodId));
            memory.RecordObservation(Consumed(creatureId, foodId, providerId));
            memory.RecordObservation(Tamed(providerId, creatureId));
            memory.Enabled = false;
            new ReplicatorLearningSystem().Update(worldWithDisabledMemory, 1d);

            var (worldWithDisabledKnowledge, otherMemory, otherKnowledge) = CreateReplicator();
            otherMemory.RecordObservation(Placed(providerId, foodId));
            otherMemory.RecordObservation(Consumed(creatureId, foodId, providerId));
            otherMemory.RecordObservation(Tamed(providerId, creatureId));
            otherKnowledge.Enabled = false;
            new ReplicatorLearningSystem().Update(worldWithDisabledKnowledge, 1d);

            Assert.False(knowledge.KnowsPattern(Pattern));
            Assert.False(otherKnowledge.KnowsPattern(Pattern));
        }
    }
}
