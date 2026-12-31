using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots.Components.Generic;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class GenericComponentSnapshotTests
    {
        [Fact]
        public void CaptureHealthComponent_PreservesIdValuesAndEnabled()
        {
            var world = new World();
            var entity = new Entity("creature");
            var health = new HealthComponent(100, 40)
            {
                Enabled = false
            };
            entity.AddComponent(health);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);

            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<HealthComponentSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(health.Id, componentSnapshot.Id);
            Assert.Equal(100, componentSnapshot.MaxHealth);
            Assert.Equal(40, componentSnapshot.Health);
            Assert.False(componentSnapshot.Enabled);
        }

        [Fact]
        public void RoundTripHealthComponent_ReconstructsIdValuesEnabledAndOwner()
        {
            var world = new World();
            var entity = new Entity("creature");
            var health = new HealthComponent(120, 75)
            {
                Enabled = false
            };
            entity.AddComponent(health);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredHealth = Assert.Single(restoredEntity.GetComponents<HealthComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(health.Id, restoredHealth.Id);
            Assert.Equal(120, restoredHealth.MaxHealth);
            Assert.Equal(75, restoredHealth.Health);
            Assert.False(restoredHealth.Enabled);
            Assert.Same(restoredEntity, restoredHealth.Owner);
        }

        [Fact]
        public void CaptureHungerComponent_PreservesIdValuesAndEnabled()
        {
            var world = new World();
            var entity = new Entity("creature");
            var hunger = new HungerComponent(100f, 2.5f, 35f)
            {
                Enabled = false
            };
            entity.AddComponent(hunger);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);

            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<HungerComponentSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(hunger.Id, componentSnapshot.Id);
            Assert.Equal(100f, componentSnapshot.MaxSatiety);
            Assert.Equal(35f, componentSnapshot.Satiety);
            Assert.Equal(2.5f, componentSnapshot.DecayRate);
            Assert.False(componentSnapshot.Enabled);
        }

        [Fact]
        public void RoundTripHungerComponent_ReconstructsIdValuesEnabledAndOwner()
        {
            var world = new World();
            var entity = new Entity("creature");
            var hunger = new HungerComponent(100f, 2.5f, 35f)
            {
                Enabled = false
            };
            entity.AddComponent(hunger);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredHunger = Assert.Single(restoredEntity.GetComponents<HungerComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(hunger.Id, restoredHunger.Id);
            Assert.Equal(100f, restoredHunger.MaxSatiety);
            Assert.Equal(35f, restoredHunger.Satiety);
            Assert.Equal(2.5f, restoredHunger.DecayRate);
            Assert.False(restoredHunger.Enabled);
            Assert.Same(restoredEntity, restoredHunger.Owner);
        }

        [Fact]
        public void CaptureResourceComponent_PreservesIdValuesAndEnabled()
        {
            var world = new World();
            var entity = new Entity("tree");
            var resource = new ResourceComponent("wood", 25)
            {
                Enabled = false
            };
            entity.AddComponent(resource);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);

            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<ResourceComponentSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(resource.Id, componentSnapshot.Id);
            Assert.Equal("wood", componentSnapshot.ResourceType);
            Assert.Equal(25, componentSnapshot.Quantity);
            Assert.False(componentSnapshot.Enabled);
        }

        [Fact]
        public void RoundTripResourceComponent_ReconstructsIdValuesEnabledAndOwner()
        {
            var world = new World();
            var entity = new Entity("tree");
            var resource = new ResourceComponent("fruit", 7)
            {
                Enabled = false
            };
            entity.AddComponent(resource);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredResource = Assert.Single(restoredEntity.GetComponents<ResourceComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(resource.Id, restoredResource.Id);
            Assert.Equal("fruit", restoredResource.ResourceType);
            Assert.Equal(7, restoredResource.Quantity);
            Assert.False(restoredResource.Enabled);
            Assert.Same(restoredEntity, restoredResource.Owner);
        }

        [Fact]
        public void RoundTrip_MultipleGenericComponentsOfSameType_ArePreserved()
        {
            var world = new World();
            var entity = new Entity("tree");
            var first = new ResourceComponent("wood", 10);
            var second = new ResourceComponent("fruit", 5) { Enabled = false };
            entity.AddComponent(first);
            entity.AddComponent(second);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredResources = restoredEntity.GetComponents<ResourceComponent>();
            Assert.Equal(2, restoredResources.Count);

            var restoredFirst = Assert.Single(restoredResources, r => r.Id == first.Id);
            Assert.Equal("wood", restoredFirst.ResourceType);
            Assert.Equal(10, restoredFirst.Quantity);
            Assert.True(restoredFirst.Enabled);

            var restoredSecond = Assert.Single(restoredResources, r => r.Id == second.Id);
            Assert.Equal("fruit", restoredSecond.ResourceType);
            Assert.Equal(5, restoredSecond.Quantity);
            Assert.False(restoredSecond.Enabled);
        }

        [Fact]
        public void RoundTrip_AllGenericComponentsOnSameEntity_ArePreserved()
        {
            var world = new World();
            var entity = new Entity("mixed");
            entity.AddComponent(new HealthComponent(100, 60));
            entity.AddComponent(new HungerComponent(100f, 1f, 50f));
            entity.AddComponent(new ResourceComponent("wood", 12));
            entity.AddComponent(new MovementComponent(4f));
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            Assert.Single(restoredEntity.GetComponents<HealthComponent>());
            Assert.Single(restoredEntity.GetComponents<HungerComponent>());
            Assert.Single(restoredEntity.GetComponents<ResourceComponent>());
            Assert.Single(restoredEntity.GetComponents<MovementComponent>());
        }
    }
}
