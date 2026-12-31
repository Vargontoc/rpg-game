using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Map;
using GameCore.Observers;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots;
using GameCore.Persistence.Snapshots.Components.Replicator;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class ReplicatorMemoryKnowledgeSnapshotTests
    {
        [Fact]
        public void RoundTripKnowledge_PreservesLearnedPatternsIdAndEnabled()
        {
            var world = new World();
            var entity = new Entity("replicator");
            var knowledge = new ReplicatorKnowledgeComponent { Enabled = false };
            Assert.True(knowledge.LearnPattern(LearnedPattern.TamingThroughFeeding));
            entity.AddComponent(knowledge);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<ReplicatorKnowledgeSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(knowledge.Id, componentSnapshot.Id);
            Assert.False(componentSnapshot.Enabled);
            Assert.Equal(new[] { LearnedPattern.TamingThroughFeeding }, componentSnapshot.Patterns);

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);
            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredKnowledge = Assert.Single(restoredEntity.GetComponents<ReplicatorKnowledgeComponent>());
            Assert.Equal(knowledge.Id, restoredKnowledge.Id);
            Assert.False(restoredKnowledge.Enabled);
            Assert.Equal(1, restoredKnowledge.LearnedPatternsCount);
            Assert.True(restoredKnowledge.KnowsPattern(LearnedPattern.TamingThroughFeeding));
            Assert.Same(restoredEntity, restoredKnowledge.Owner);
        }

        [Fact]
        public void RestoreKnowledge_DoesNotIntroduceDuplicatePatterns()
        {
            var componentId = Guid.NewGuid();
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = Guid.NewGuid(),
                        Name = "replicator",
                        Active = true,
                        Transform = new TransformSnapshot(),
                        Components =
                        {
                            new ReplicatorKnowledgeSnapshot
                            {
                                Id = componentId,
                                Enabled = false,
                                Patterns = new List<LearnedPattern>
                                {
                                    LearnedPattern.TamingThroughFeeding,
                                    LearnedPattern.TamingThroughFeeding,
                                },
                            },
                        },
                    },
                },
            };

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredKnowledge = Assert.Single(restoredEntity.GetComponents<ReplicatorKnowledgeComponent>());
            Assert.Equal(componentId, restoredKnowledge.Id);
            Assert.False(restoredKnowledge.Enabled);
            Assert.Single(restoredKnowledge.Patterns);
            Assert.Equal(LearnedPattern.TamingThroughFeeding, restoredKnowledge.Patterns[0]);
        }

        [Fact]
        public void RoundTripMemory_PreservesObservationOrderAndContent()
        {
            var world = new World();
            var entity = new Entity("replicator");
            var memory = new ReplicatorMemoryComponent { Enabled = false };

            var providerId = Guid.NewGuid();
            var foodId = Guid.NewGuid();
            var consumerId = Guid.NewGuid();
            var creatureId = Guid.NewGuid();

            var first = new Observation(ObservationType.FoodPlaced, providerId, foodId);
            var second = new Observation(ObservationType.FoodConsumed, consumerId, foodId, providerId);
            var third = new Observation(ObservationType.CreatureTamed, providerId, creatureId);
            memory.RecordObservation(first);
            memory.RecordObservation(second);
            memory.RecordObservation(third);
            entity.AddComponent(memory);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<ReplicatorMemorySnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(memory.Id, componentSnapshot.Id);
            Assert.False(componentSnapshot.Enabled);
            Assert.Equal(3, componentSnapshot.Observations.Count);
            Assert.Equal(ObservationType.FoodPlaced, componentSnapshot.Observations[0].Type);
            Assert.Equal(ObservationType.FoodConsumed, componentSnapshot.Observations[1].Type);
            Assert.Equal(ObservationType.CreatureTamed, componentSnapshot.Observations[2].Type);

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);
            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredMemory = Assert.Single(restoredEntity.GetComponents<ReplicatorMemoryComponent>());
            var restored = restoredMemory.Observations.ToArray();

            Assert.Equal(memory.Id, restoredMemory.Id);
            Assert.False(restoredMemory.Enabled);
            Assert.Same(restoredEntity, restoredMemory.Owner);
            Assert.Equal(3, restored.Length);

            Assert.Equal(first.Type, restored[0].Type);
            Assert.Equal(first.ActorId, restored[0].ActorId);
            Assert.Equal(first.SubjectId, restored[0].SubjectId);
            Assert.Null(restored[0].TargetId);

            Assert.Equal(second.Type, restored[1].Type);
            Assert.Equal(second.ActorId, restored[1].ActorId);
            Assert.Equal(second.SubjectId, restored[1].SubjectId);
            Assert.Equal(second.TargetId, restored[1].TargetId);

            Assert.Equal(third.Type, restored[2].Type);
            Assert.Equal(third.ActorId, restored[2].ActorId);
            Assert.Equal(third.SubjectId, restored[2].SubjectId);
            Assert.Null(restored[2].TargetId);
        }

        [Fact]
        public void RestoreMemory_HistoricalReferencesToMissingEntities_RemainValid()
        {
            var missingActor = Guid.NewGuid();
            var missingSubject = Guid.NewGuid();
            var missingTarget = Guid.NewGuid();
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = Guid.NewGuid(),
                        Name = "replicator",
                        Active = true,
                        Transform = new TransformSnapshot(),
                        Components =
                        {
                            new ReplicatorMemorySnapshot
                            {
                                Id = Guid.NewGuid(),
                                Enabled = true,
                                Observations =
                                {
                                    new ObservationSnapshot
                                    {
                                        Type = ObservationType.FoodConsumed,
                                        ActorId = missingSubject,
                                        SubjectId = Guid.NewGuid(),
                                        TargetId = missingActor,
                                    },
                                    new ObservationSnapshot
                                    {
                                        Type = ObservationType.FoodPlaced,
                                        ActorId = missingActor,
                                        SubjectId = missingSubject,
                                        TargetId = missingTarget,
                                    },
                                },
                            },
                        },
                    },
                },
            };

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            Assert.False(restoredWorld.TryGetEntity(missingActor, out _));
            Assert.False(restoredWorld.TryGetEntity(missingSubject, out _));
            Assert.False(restoredWorld.TryGetEntity(missingTarget, out _));

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredMemory = Assert.Single(restoredEntity.GetComponents<ReplicatorMemoryComponent>());
            var observations = restoredMemory.Observations.ToArray();
            Assert.Equal(2, observations.Length);
            Assert.Equal(missingActor, observations[1].ActorId);
            Assert.Equal(missingSubject, observations[1].SubjectId);
            Assert.Equal(missingTarget, observations[1].TargetId);
        }

        [Fact]
        public void RestoreMemory_WithMaximumObservations_EvictsOldestOnNextRecord()
        {
            var world = new World();
            var entity = new Entity("replicator");
            var memory = new ReplicatorMemoryComponent();
            var observations = new List<Observation>();
            for (int i = 0; i < ReplicatorMemoryComponent.MaxObservations; i++)
            {
                var observation = new Observation(
                    ObservationType.FoodConsumed,
                    Guid.NewGuid(),
                    Guid.NewGuid(),
                    Guid.NewGuid());
                observations.Add(observation);
                memory.RecordObservation(observation);
            }
            entity.AddComponent(memory);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredMemory = Assert.Single(restoredEntity.GetComponents<ReplicatorMemoryComponent>());
            Assert.Equal(ReplicatorMemoryComponent.MaxObservations, restoredMemory.Observations.Count);

            var newest = new Observation(
                ObservationType.CreatureTamed,
                Guid.NewGuid(),
                Guid.NewGuid());
            restoredMemory.RecordObservation(newest);

            var restored = restoredMemory.Observations.ToArray();
            Assert.Equal(ReplicatorMemoryComponent.MaxObservations, restored.Length);
            Assert.DoesNotContain(restored, o => o.ActorId == observations[0].ActorId);
            Assert.Equal(observations[1].ActorId, restored[0].ActorId);
            Assert.Equal(newest.ActorId, restored[restored.Length - 1].ActorId);
        }

        [Fact]
        public void RestoreMemory_MoreThanMaximumObservations_Throws()
        {
            var memorySnapshot = new ReplicatorMemorySnapshot
            {
                Id = Guid.NewGuid(),
                Enabled = true,
            };
            for (int i = 0; i <= ReplicatorMemoryComponent.MaxObservations; i++)
            {
                memorySnapshot.Observations.Add(new ObservationSnapshot
                {
                    Type = ObservationType.FoodPlaced,
                    ActorId = Guid.NewGuid(),
                    SubjectId = Guid.NewGuid(),
                });
            }

            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = Guid.NewGuid(),
                        Name = "replicator",
                        Active = true,
                        Transform = new TransformSnapshot(),
                        Components = { memorySnapshot },
                    },
                },
            };

            Assert.Throws<ArgumentException>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        [Fact]
        public void OriginalConstructors_ArePreserved()
        {
            var knowledge = new ReplicatorKnowledgeComponent();
            var memory = new ReplicatorMemoryComponent();

            Assert.Empty(knowledge.Patterns);
            Assert.Empty(memory.Observations);
            Assert.True(knowledge.Enabled);
            Assert.True(memory.Enabled);
        }
    }
}
