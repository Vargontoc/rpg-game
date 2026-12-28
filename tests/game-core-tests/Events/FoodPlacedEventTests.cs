using System;
using GameCore.Events;
using GameCore.Mathematics;
using Xunit;

namespace GameCore.Tests.Events
{
    public class FoodPlacedEventTests
    {
        [Fact]
        public void Constructor_WithValidData_StoresValues()
        {
            var source = Guid.NewGuid();
            var food = Guid.NewGuid();
            var position = new Vector3(1f, 2f, 3f);

            var worldEvent = new FoodPlacedEvent(source, food, position);

            Assert.Equal(source, worldEvent.Source);
            Assert.Equal(food, worldEvent.Food);
            Assert.Equal(position, worldEvent.Position);
        }

        [Fact]
        public void Constructor_WithEmptySource_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new FoodPlacedEvent(Guid.Empty, Guid.NewGuid(), Vector3.Zero));
        }

        [Fact]
        public void Constructor_WithEmptyFood_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(
                () => new FoodPlacedEvent(Guid.NewGuid(), Guid.Empty, Vector3.Zero));
        }
    }
}
