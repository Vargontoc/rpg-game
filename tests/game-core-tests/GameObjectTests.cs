using System;
using GameCore;
using GameCore.Mathematics;
using Xunit;

namespace GameCoreTests
{
    public class GameObjectTests
    {
        [Fact]
        public void Check_GameObjects()
        {
            GameObject g1 = new("g1");
            GameObject g2 = new("g2");

            Assert.NotEqual(g1.Id, g2.Id);
            Assert.True(g1.Active);
            Assert.Equal("g1", g1.Name);

            Assert.NotEqual(Guid.Empty, g1.Id);
            Assert.NotNull(g1.Transform);
            Assert.NotNull(g2.Transform);
            Assert.NotEqual(g1.Transform, g2.Transform);

            Vector3 p1 = g1.Transform.Position;
            Vector3 p2 = g2.Transform.Position;
            Assert.Equal(p1, p2);

            g1.Transform.Translate(Vector3.Up);
            Assert.NotEqual(g1.Transform.Position, g2.Transform.Position);
            Assert.NotEqual(p1, g1.Transform.Position);
            Assert.Equal(p2, g2.Transform.Position);
        }

        [Fact]
        public void GameObject_Identity_ShouldRemainStable()
        {
            GameObject g = new("g");
            Guid id = g.Id;

            Assert.Equal(id, g.Id);
        }

        [Fact]
        public void GameObject_ShouldBeEqualToItself()
        {
            GameObject g = new("g");
            Assert.Equal(g, g);
        }

    }
}