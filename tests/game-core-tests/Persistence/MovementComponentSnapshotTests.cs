using System;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots;
using GameCore.Persistence.Snapshots.Components.Generic;
using Xunit;

namespace GameCore.Tests.Persistence
{
    public class MovementComponentSnapshotTests
    {
        private sealed class UnsupportedComponent : Component
        {
        }

        private sealed class UnsupportedComponentSnapshot : ComponentSnapshot
        {
        }

        [Fact]
        public void CaptureMovementComponent_PreservesIdSpeedAndEnabled()
        {
            var world = new World();
            var entity = new Entity("creature");
            var movement = new MovementComponent(4.5f)
            {
                Enabled = false
            };
            entity.AddComponent(movement);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);

            var entitySnapshot = Assert.Single(snapshot.Entities);
            var componentSnapshot = Assert.IsType<MovementComponentSnapshot>(
                Assert.Single(entitySnapshot.Components));
            Assert.Equal(movement.Id, componentSnapshot.Id);
            Assert.Equal(4.5f, componentSnapshot.Speed);
            Assert.False(componentSnapshot.Enabled);
        }

        [Fact]
        public void RestoreMovementComponent_PreservesIdSpeedEnabledAndBelongsToRestoredEntity()
        {
            var world = new World();
            var entity = new Entity("creature");
            var movement = new MovementComponent(3.25f)
            {
                Enabled = false
            };
            entity.AddComponent(movement);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);

            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredMovement = Assert.Single(restoredEntity.GetComponents<MovementComponent>());
            Assert.NotSame(entity, restoredEntity);
            Assert.Equal(movement.Id, restoredMovement.Id);
            Assert.Equal(3.25f, restoredMovement.Speed);
            Assert.False(restoredMovement.Enabled);
            Assert.Same(restoredEntity, restoredMovement.Owner);
        }

        [Fact]
        public void RoundTrip_MultipleMovementComponentsOfSameType_ArePreserved()
        {
            var world = new World();
            var entity = new Entity("creature");
            var first = new MovementComponent(2f) { Enabled = true };
            var second = new MovementComponent(6f) { Enabled = false };
            entity.AddComponent(first);
            entity.AddComponent(second);
            world.AddEntity(entity);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var entitySnapshot = Assert.Single(snapshot.Entities);
            Assert.Equal(2, entitySnapshot.Components.Count);

            var restoredWorld = WorldSnapshotMapper.Restore(snapshot);
            var restoredEntity = Assert.Single(restoredWorld.GetAll());
            var restoredComponents = restoredEntity.GetComponents<MovementComponent>();
            Assert.Equal(2, restoredComponents.Count);

            var restoredFirst = Assert.Single(restoredComponents, c => c.Id == first.Id);
            Assert.Equal(2f, restoredFirst.Speed);
            Assert.True(restoredFirst.Enabled);
            Assert.Same(restoredEntity, restoredFirst.Owner);

            var restoredSecond = Assert.Single(restoredComponents, c => c.Id == second.Id);
            Assert.Equal(6f, restoredSecond.Speed);
            Assert.False(restoredSecond.Enabled);
            Assert.Same(restoredEntity, restoredSecond.Owner);
        }

        [Fact]
        public void Capture_UnsupportedComponentType_Throws()
        {
            var world = new World();
            var entity = new Entity("creature");
            entity.AddComponent(new UnsupportedComponent());
            world.AddEntity(entity);

            Assert.Throws<Exception>(() => WorldSnapshotMapper.Capture(world));
        }

        [Fact]
        public void Restore_UnsupportedComponentSnapshotType_Throws()
        {
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = Guid.NewGuid(),
                        Name = "creature",
                        Active = true,
                        Transform = new TransformSnapshot(),
                        Components =
                        {
                            new UnsupportedComponentSnapshot(),
                        },
                    },
                },
            };

            Assert.Throws<Exception>(() => WorldSnapshotMapper.Restore(snapshot));
        }
    }
}
