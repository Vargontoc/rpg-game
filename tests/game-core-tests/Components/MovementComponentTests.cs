using GameCore.Components;
using GameCore.Entities;
using GameCore.Mathematics;
using Xunit;

namespace GameCore.Tests.Components
{
    public class MovementComponentTests
    {
        private const float Speed = 5f;
        private const float Tolerance = 0.001f;

        [Theory]
        [InlineData(1f, 0f, 0f, 1d, 5f, 0f, 0f)]
        [InlineData(0f, 0f, 1f, 0.5d, 0f, 0f, 2.5f)]
        [InlineData(1f, 0f, 1f, 1d, 3.536f, 0f, 3.536f)]
        [InlineData(0f, 0f, 0f, 1d, 0f, 0f, 0f)]
        public void CalculateDisplacement_ReturnsExpectedDisplacement(
            float directionX,
            float directionY,
            float directionZ,
            double delta,
            float expectedX,
            float expectedY,
            float expectedZ)
        {
            var entity = new Entity("mover");
            var movement = new MovementComponent(Speed);
            entity.AddComponent(movement);
            var expected = new Vector3(expectedX, expectedY, expectedZ);

            var actual = movement.CalculateDisplacement(
                new Vector3(directionX, directionY, directionZ),
                delta);

            Assert.True(
                Vector3.Approximately(actual, expected, Tolerance),
                $"Esperado ({expected.X}, {expected.Y}, {expected.Z}) pero fue ({actual.X}, {actual.Y}, {actual.Z}).");
        }

        [Theory]
        [InlineData(1f, 0f, 0f, 1d, 5f, 0f, 0f)]
        [InlineData(0f, 0f, 1f, 0.5d, 0f, 0f, 2.5f)]
        [InlineData(1f, 0f, 1f, 1d, 3.536f, 0f, 3.536f)]
        [InlineData(0f, 0f, 0f, 1d, 0f, 0f, 0f)]
        public void Move_TranslatesOwnerByExpectedDisplacement(
            float directionX,
            float directionY,
            float directionZ,
            double delta,
            float expectedX,
            float expectedY,
            float expectedZ)
        {
            var entity = new Entity("mover");
            var movement = new MovementComponent(Speed);
            entity.AddComponent(movement);
            var expected = new Vector3(expectedX, expectedY, expectedZ);

            movement.Move(new Vector3(directionX, directionY, directionZ), delta);

            var actual = entity.Transform.Position;
            Assert.True(
                Vector3.Approximately(actual, expected, Tolerance),
                $"Esperado ({expected.X}, {expected.Y}, {expected.Z}) pero fue ({actual.X}, {actual.Y}, {actual.Z}).");
        }
    }
}
