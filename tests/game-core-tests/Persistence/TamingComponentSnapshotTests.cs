using System;
using System.Collections.Generic;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots;
using GameCore.Persistence.Snapshots.Components.Generic;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class TamingComponentSnapshotTests
    {
        [Fact]
        public void Restore_UntamedCreature_TamerIdIsNull()
        {
            var world = new World();
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            creature.AddComponent(taming);
            world.AddEntity(creature);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredTaming = Assert.Single(restoredEntity.GetComponents<TamingComponent>());
            Assert.Equal(taming.Id, restoredTaming.Id);
            Assert.Null(restoredTaming.TamerId);
            Assert.False(restoredTaming.IsTamed);
            Assert.Empty(restoredTaming.Trust);
            Assert.Same(restoredEntity, restoredTaming.Owner);
        }

        [Fact]
        public void RoundTrip_TrustWithMultipleTamers_PreservesAllValues()
        {
            var world = new World();
            var tamerA = new Entity("tamerA");
            var tamerB = new Entity("tamerB");
            var creature = new Entity("creature");
            var taming = new TamingComponent { Enabled = false };
            taming.IncreaseTrust(tamerA.Id, 20f);
            taming.IncreaseTrust(tamerB.Id, 40f);
            creature.AddComponent(taming);
            world.AddEntity(tamerA);
            world.AddEntity(tamerB);
            world.AddEntity(creature);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            Assert.True(restoredWorld.TryGetEntity(creature.Id, out var restoredCreature));
            var restoredTaming = Assert.Single(restoredCreature.GetComponents<TamingComponent>());
            Assert.Equal(taming.Id, restoredTaming.Id);
            Assert.False(restoredTaming.Enabled);
            Assert.Null(restoredTaming.TamerId);
            Assert.Equal(20f, restoredTaming.GetTrust(tamerA.Id));
            Assert.Equal(40f, restoredTaming.GetTrust(tamerB.Id));
        }

        [Fact]
        public void RoundTrip_TamedCreature_PreservesTamerIdAndIsTamed()
        {
            var world = new World();
            var tamer = new Entity("tamer");
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            taming.IncreaseTrust(tamer.Id, 100f);
            Assert.True(taming.TryTame(tamer.Id));
            creature.AddComponent(taming);
            world.AddEntity(tamer);
            world.AddEntity(creature);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            Assert.True(restoredWorld.TryGetEntity(creature.Id, out var restoredCreature));
            var restoredTaming = Assert.Single(restoredCreature.GetComponents<TamingComponent>());
            Assert.Equal(taming.Id, restoredTaming.Id);
            Assert.Equal(tamer.Id, restoredTaming.TamerId);
            Assert.True(restoredTaming.IsTamed);
            Assert.Equal(100f, restoredTaming.GetTrust(tamer.Id));
            Assert.Same(restoredCreature, restoredTaming.Owner);
        }

        [Fact]
        public void Restore_TrustAboveMaximum_Throws()
        {
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            var snapshot = CreateWorldSnapshot(creatureId, null, new Dictionary<Guid, float>
            {
                [tamerId] = 101f,
            });

            Assert.Throws<ArgumentException>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        [Fact]
        public void Restore_TamerTrustBelowMaximum_Throws()
        {
            var creatureId = Guid.NewGuid();
            var tamerId = Guid.NewGuid();
            var snapshot = CreateWorldSnapshot(creatureId, tamerId, new Dictionary<Guid, float>
            {
                [tamerId] = 50f,
            });
            snapshot.Entities.Add(CreateEntitySnapshot(tamerId, "tamer"));

            Assert.Throws<ArgumentException>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        [Fact]
        public void Restore_ModifyingSnapshotAfterRestore_DoesNotAffectComponent()
        {
            var world = new World();
            var tamer = new Entity("tamer");
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            taming.IncreaseTrust(tamer.Id, 100f);
            Assert.True(taming.TryTame(tamer.Id));
            creature.AddComponent(taming);
            world.AddEntity(tamer);
            world.AddEntity(creature);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var creatureSnapshot = Assert.Single(snapshot.Entities, e => e.Id == creature.Id);
            var componentSnapshot = Assert.IsType<TamingComponentSnapshot>(
                Assert.Single(creatureSnapshot.Components));
            componentSnapshot.TamerId = Guid.NewGuid();
            componentSnapshot.Trust[tamer.Id] = 10f;
            componentSnapshot.Trust[Guid.NewGuid()] = 50f;

            Assert.True(restoredWorld.TryGetEntity(creature.Id, out var restoredCreature));
            var restoredTaming = Assert.Single(restoredCreature.GetComponents<TamingComponent>());
            Assert.Equal(tamer.Id, restoredTaming.TamerId);
            Assert.True(restoredTaming.IsTamed);
            Assert.Equal(100f, restoredTaming.GetTrust(tamer.Id));
            Assert.Single(restoredTaming.Trust);
        }

        [Fact]
        public void Restore_TamerDoesNotExistInWorld_Throws()
        {
            var world = new World();
            var missingTamerId = Guid.NewGuid();
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            taming.IncreaseTrust(missingTamerId, 100f);
            Assert.True(taming.TryTame(missingTamerId));
            creature.AddComponent(taming);
            world.AddEntity(creature);

            var snapshot = WorldSnapshotMapper.Capture(world);

            Assert.Throws<Exception>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        private static WorldSnapshot CreateWorldSnapshot(
            Guid creatureId,
            Guid? tamerId,
            Dictionary<Guid, float> trust)
        {
            return new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = creatureId,
                        Name = "creature",
                        Active = true,
                        Transform = new TransformSnapshot(),
                        Components =
                        {
                            new TamingComponentSnapshot
                            {
                                Id = Guid.NewGuid(),
                                Enabled = true,
                                TamerId = tamerId,
                                Trust = trust,
                            },
                        },
                    },
                },
            };
        }

        private static EntitySnapshot CreateEntitySnapshot(Guid id, string name)
        {
            return new EntitySnapshot
            {
                Id = id,
                Name = name,
                Active = true,
                Transform = new TransformSnapshot(),
            };
        }
    }
}
