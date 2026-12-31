using System;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Persistence;
using GameCore.Persistence.Snapshots;
using Xunit;
using Quaternion = System.Numerics.Quaternion;

namespace GameCore.Tests.Persistence
{
    public class WorldSnapshotMapperTests
    {
        private const float Precision = 0.0001f;

        [Fact]
        public void CaptureEmptyWorld()
        {
            var world = new World();

            var snapshot = WorldSnapshotMapper.Capture(world);

            Assert.NotNull(snapshot);
            Assert.Equal(WorldSnapshotMapper.CurrentVersion, snapshot.Version);
            Assert.NotNull(snapshot.Entities);
            Assert.Empty(snapshot.Entities);
        }

        [Fact]
        public void CaptureWorld()
        {
            var world = new World();
            var first = CreateEntity(
                "first",
                true,
                new Vector3(1f, 2f, 3f),
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 0.5f),
                new Vector3(1f, 1.5f, 2f));
            var second = CreateEntity(
                "second",
                false,
                new Vector3(-4f, 5f, 6f),
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitX, 1f),
                new Vector3(0.5f, 0.75f, 1.25f));
            world.AddEntity(first);
            world.AddEntity(second);

            var snapshot = WorldSnapshotMapper.Capture(world);

            Assert.Equal(WorldSnapshotMapper.CurrentVersion, snapshot.Version);
            Assert.Equal(2, snapshot.Entities.Count);

            var firstSnapshot = Assert.Single(snapshot.Entities, e => e.Id == first.Id);
            Assert.Equal(first.Name, firstSnapshot.Name);
            Assert.Equal(first.Active, firstSnapshot.Active);
            AssertTransform(first.Transform, firstSnapshot.Transform);

            var secondSnapshot = Assert.Single(snapshot.Entities, e => e.Id == second.Id);
            Assert.Equal(second.Name, secondSnapshot.Name);
            Assert.Equal(second.Active, secondSnapshot.Active);
            AssertTransform(second.Transform, secondSnapshot.Transform);
        }

        [Fact]
        public void RestoreWorld()
        {
            var firstId = Guid.NewGuid();
            var secondId = Guid.NewGuid();
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = firstId,
                        Name = "first",
                        Active = true,
                        Transform = new TransformSnapshot
                        {
                            Position = new Vector3(1f, 2f, 3f),
                            Rotation = Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 0.25f),
                            Scale = new Vector3(1f, 1f, 1f),
                        },
                    },
                    new EntitySnapshot
                    {
                        Id = secondId,
                        Name = "second",
                        Active = false,
                        Transform = new TransformSnapshot
                        {
                            Position = new Vector3(-1f, 0f, 4f),
                            Rotation = Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitZ, 0.75f),
                            Scale = new Vector3(2f, 3f, 4f),
                        },
                    },
                },
            };

            var world = WorldSnapshotMapper.Restore(snapshot);

            Assert.Equal(2, world.EntityCount);

            Assert.True(world.TryGetEntity(firstId, out var first));
            Assert.Equal("first", first.Name);
            Assert.True(first.Active);
            Assert.True(Vector3.Approximately(new Vector3(1f, 2f, 3f), first.Transform.Position, Precision));
            Assert.Equal(
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 0.25f),
                first.Transform.Rotation);
            Assert.True(Vector3.Approximately(Vector3.One, first.Transform.Scale, Precision));

            Assert.True(world.TryGetEntity(secondId, out var second));
            Assert.Equal("second", second.Name);
            Assert.False(second.Active);
            Assert.True(Vector3.Approximately(new Vector3(-1f, 0f, 4f), second.Transform.Position, Precision));
            Assert.Equal(
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitZ, 0.75f),
                second.Transform.Rotation);
            Assert.True(Vector3.Approximately(new Vector3(2f, 3f, 4f), second.Transform.Scale, Precision));
        }

        [Fact]
        public void RoundTrip()
        {
            var world = new World();
            var first = CreateEntity(
                "first",
                true,
                new Vector3(2.5f, -1f, 7f),
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitY, 1.25f),
                new Vector3(1f, 2f, 3f));
            var second = CreateEntity(
                "second",
                false,
                new Vector3(-6f, 0.5f, -3f),
                Quaternion.CreateFromAxisAngle(System.Numerics.Vector3.UnitX, 0.5f),
                new Vector3(0.25f, 0.5f, 0.75f));
            world.AddEntity(first);
            world.AddEntity(second);

            var snapshot = WorldSnapshotMapper.Capture(world);
            var restored = WorldSnapshotMapper.Restore(snapshot);

            Assert.Equal(world.EntityCount, restored.EntityCount);

            foreach (var original in world.GetAll())
            {
                Assert.True(restored.TryGetEntity(original.Id, out var copy));
                Assert.Equal(original.Name, copy.Name);
                Assert.Equal(original.Active, copy.Active);
                AssertTransform(original.Transform, copy.Transform);
            }
        }

        [Fact]
        public void RestoreDuplicateId()
        {
            var duplicateId = Guid.NewGuid();
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = duplicateId,
                        Name = "first",
                        Active = true,
                        Transform = new TransformSnapshot(),
                    },
                    new EntitySnapshot
                    {
                        Id = duplicateId,
                        Name = "second",
                        Active = true,
                        Transform = new TransformSnapshot(),
                    },
                },
            };

            Assert.Throws<Exception>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        [Fact]
        public void RestoreUnsupportedVersion()
        {
            var snapshot = new WorldSnapshot
            {
                Version = WorldSnapshotMapper.CurrentVersion + 1,
                Entities =
                {
                    new EntitySnapshot
                    {
                        Id = Guid.NewGuid(),
                        Name = "entity",
                        Active = true,
                        Transform = new TransformSnapshot(),
                    },
                },
            };

            Assert.Throws<NotSupportedException>(() => WorldSnapshotMapper.Restore(snapshot));
        }

        private static Entity CreateEntity(
            string name,
            bool active,
            Vector3 position,
            Quaternion rotation,
            Vector3 scale)
        {
            var entity = new Entity(name, active, position);
            entity.Transform.Rotation = rotation;
            entity.Transform.Scale = scale;
            return entity;
        }

        private static void AssertTransform(
            GameCore.Spatial.SpatialTransform transform,
            TransformSnapshot snapshot)
        {
            Assert.NotNull(snapshot);
            Assert.True(Vector3.Approximately(transform.Position, snapshot.Position, Precision));
            Assert.Equal(transform.Rotation, snapshot.Rotation);
            Assert.True(Vector3.Approximately(transform.Scale, snapshot.Scale, Precision));
        }

        private static void AssertTransform(
            GameCore.Spatial.SpatialTransform expected,
            GameCore.Spatial.SpatialTransform actual)
        {
            Assert.True(Vector3.Approximately(expected.Position, actual.Position, Precision));
            Assert.Equal(expected.Rotation, actual.Rotation);
            Assert.True(Vector3.Approximately(expected.Scale, actual.Scale, Precision));
        }
    }
}
