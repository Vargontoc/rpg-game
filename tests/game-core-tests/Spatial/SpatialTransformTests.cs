using System;
using GameCore.Mathematics;
using GameCore.Spatial;
using Xunit;
using Quaternion = System.Numerics.Quaternion;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameCore.Tests.Spatial
{
    public class SpatialTransformTests
    {
        [Fact]
        public void Forward_Identity_IsForward()
        {
            var transform = new SpatialTransform();

            Assert.True(Vector3.Approximately(transform.Forward, Vector3.Forward));
        }

        [Fact]
        public void Forward_UpdatesWhenRotationChanges()
        {
            var transform = new SpatialTransform();

            transform.Rotation = Quaternion.CreateFromAxisAngle(NumericsVector3.UnitY, MathF.PI / 2f);
            Assert.True(Vector3.Approximately(transform.Forward, Vector3.Right));

            transform.Rotation = Quaternion.CreateFromAxisAngle(NumericsVector3.UnitY, MathF.PI);
            Assert.True(Vector3.Approximately(transform.Forward, -Vector3.Forward));
        }
    }
}
