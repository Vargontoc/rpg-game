using System;
using System.Linq;
using GameCore.Actions;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Mathematics;
using GameCore.Map;
using Xunit;

namespace GameCore.Tests.Actions
{
    public class PlaceFoodActionTests
    {
        private static World WorldWithSource(out Entity source, Vector3? sourcePosition = null)
        {
            var world = new World();
            source = new Entity("source", true, sourcePosition ?? new Vector3(10f, 0f, 10f));
            world.AddEntity(source);
            return world;
        }

        [Fact]
        public void TryExecute_ValidPlacement_AddsFoodAndPublishesEvent()
        {
            var world = WorldWithSource(out var source);
            var position = new Vector3(3f, 0f, 4f);
            var action = new PlaceFoodAction();

            var executed = action.TryExecute(world, source.Id, position, 5, out var food);

            Assert.True(executed);
            Assert.NotNull(food);
            Assert.True(world.TryGetEntity(food!.Id, out var stored));
            Assert.Same(food, stored);
            Assert.Equal(position, food.Transform.Position);
            Assert.Equal(5, food.GetComponents<ResourceComponent>().Single().Quantity);
            Assert.Equal("meat", food.GetComponents<ResourceComponent>().Single().ResourceType);
            Assert.Equal(1, world.Events.Count);
        }

        [Fact]
        public void TryExecute_ExistingEntityInsideMinimumDistance_ReturnsFalse()
        {
            var world = WorldWithSource(out var source);
            var obstacle = new Entity("obstacle", true, new Vector3(1f, 0f, 0f));
            world.AddEntity(obstacle);
            var action = new PlaceFoodAction(1f);

            var executed = action.TryExecute(world, source.Id, new Vector3(0.5f, 0f, 0f), 5, out var food);

            Assert.False(executed);
            Assert.Null(food);
            Assert.Equal(2, world.EntityCount);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void TryExecute_EntityOutsideMinimumDistance_ReturnsTrue()
        {
            var world = WorldWithSource(out var source);
            var obstacle = new Entity("obstacle", true, new Vector3(1.01f, 0f, 0f));
            world.AddEntity(obstacle);
            var action = new PlaceFoodAction(1f);

            var executed = action.TryExecute(world, source.Id, Vector3.Zero, 2, out var food);

            Assert.True(executed);
            Assert.NotNull(food);
        }

        [Fact]
        public void TryExecute_InactiveEntityInsideMinimumDistance_IsIgnored()
        {
            var world = WorldWithSource(out var source);
            var inactive = new Entity("inactive", false, new Vector3(0.5f, 0f, 0f));
            world.AddEntity(inactive);
            var action = new PlaceFoodAction(1f);

            var executed = action.TryExecute(world, source.Id, Vector3.Zero, 2, out var food);

            Assert.True(executed);
            Assert.NotNull(food);
        }

        [Fact]
        public void TryExecute_NullWorld_ReturnsFalse()
        {
            var action = new PlaceFoodAction();

            var executed = action.TryExecute(null!, Guid.NewGuid(), Vector3.Zero, 1, out var food);

            Assert.False(executed);
            Assert.Null(food);
        }

        [Fact]
        public void TryExecute_UnknownOrInactiveSource_ReturnsFalse()
        {
            var world = WorldWithSource(out var source);
            var action = new PlaceFoodAction();

            Assert.False(action.TryExecute(world, Guid.NewGuid(), Vector3.Zero, 1, out var food));
            Assert.Null(food);

            source.Active = false;
            Assert.False(action.TryExecute(world, source.Id, Vector3.Zero, 1, out food));
            Assert.Null(food);
        }

        [Fact]
        public void TryExecute_NonPositiveQuantity_ReturnsFalse()
        {
            var world = WorldWithSource(out var source);
            var action = new PlaceFoodAction();

            Assert.False(action.TryExecute(world, source.Id, Vector3.Zero, 0, out var food));
            Assert.Null(food);
            Assert.False(action.TryExecute(world, source.Id, Vector3.Zero, -1, out food));
            Assert.Null(food);
        }

        [Theory]
        [InlineData(float.NaN, 0f, 0f)]
        [InlineData(float.PositiveInfinity, 0f, 0f)]
        [InlineData(0f, float.NegativeInfinity, 0f)]
        [InlineData(0f, 0f, float.NaN)]
        public void TryExecute_NonFinitePosition_ReturnsFalse(float x, float y, float z)
        {
            var world = WorldWithSource(out var source);
            var action = new PlaceFoodAction();

            var executed = action.TryExecute(world, source.Id, new Vector3(x, y, z), 1, out var food);

            Assert.False(executed);
            Assert.Null(food);
            Assert.Equal(1, world.EntityCount);
            Assert.Equal(0, world.Events.Count);
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Constructor_InvalidMinimumDistance_Throws(float minimumDistance)
        {
            Assert.Throws<ArgumentException>(() => new PlaceFoodAction(minimumDistance));
        }
    }
}
