using System;
using GameCore.Mathematics;
using Xunit;
using Quaternion = System.Numerics.Quaternion;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameCore.Tests.Mathematics
{
    public class Vector3Tests
    {
        [Fact]
        public void Zero_HasZeroComponents()
        {
            var zero = Vector3.Zero;
            Assert.Equal(0, zero.X);
            Assert.Equal(0, zero.Y);
            Assert.Equal(0, zero.Z);
        }

        [Fact]
        public void Magnitude()
        {
            var v = new Vector3(3, 0, 4);
            Assert.Equal(5, v.Magnitude);
        }

        [Fact]
        public void MagnitudeZero()
        {
            Assert.Equal(0, Vector3.Zero.Magnitude);
        }

        [Fact]
        public void  MagnitudePow2()
        {
            var v = new Vector3(3, 0, 4);
            Assert.Equal(25, v.SqrMagnitude);
        }

        [Fact]
        public void Normalized()
        {
            var v = new Vector3(3, 0, 4);
            Assert.Equal(new Vector3(0.6f, 0, 0.8f), v.Normalized);
        }

        [Fact]
        public void DistanceBetweenVectors()
        {
            Vector3 a = new Vector3(1, 0, 1);
            Vector3 b = new Vector3(4, 0, 5);
            Assert.Equal(5, Vector3.Distance(a, b));
        }

        [Fact]
        public void DistanceSelfPoint()
        {
            var v = new Vector3(1, 2, 3);
            Assert.Equal(0, Vector3.Distance(v, v));
        }

        [Fact]
        public void Dot_Forward_Forward()
        {
            Assert.Equal(1, Vector3.Dot(Vector3.Forward, Vector3.Forward));
        }

        [Fact]
        public void Dot_Forward_Back()
        {
            Assert.Equal(-1, Vector3.Dot(Vector3.Forward, Vector3.Back));
        }

        [Fact]
        public void Dot_Forward_Right()
        {
            Assert.Equal(0, Vector3.Dot(Vector3.Forward, Vector3.Right));
        }

        [Fact]
        public void Cross_Forward_Right()
        {
            Assert.Equal(Vector3.Up, Vector3.Cross(Vector3.Forward, Vector3.Right));
        }

        [Fact]
        public void Cross_Right_Forward()
        {
            Assert.Equal(Vector3.Down, Vector3.Cross(Vector3.Right, Vector3.Forward));
        }

        [Fact]
        public void Cross_Up_Up()
        {
            Assert.Equal(Vector3.Zero, Vector3.Cross(Vector3.Up, Vector3.Up));
        }

        [Fact]  
        public void Cross_Zero_Right()
        {
            Assert.Equal(Vector3.Zero, Vector3.Cross(Vector3.Zero, Vector3.Right));
        }

        [Fact]
        public void Rotate_Identity_PreservesVector()
        {
            var original = new Vector3(1, 2, 3);

            var rotated = Vector3.Rotate(original, Quaternion.Identity);

            Assert.True(Vector3.Approximately(rotated, original));
        }

        [Fact]
        public void Rotate_90DegreesAroundY_ReturnsRight()
        {
            var rotation = Quaternion.CreateFromAxisAngle(NumericsVector3.UnitY, MathF.PI / 2f);

            var rotated = Vector3.Rotate(Vector3.Forward, rotation);

            Assert.True(Vector3.Approximately(rotated, Vector3.Right));
        }

        [Fact]
        public void Rotate_180DegreesAroundY_ReturnsNegativeForward()
        {
            var rotation = Quaternion.CreateFromAxisAngle(NumericsVector3.UnitY, MathF.PI);

            var rotated = Vector3.Rotate(Vector3.Forward, rotation);

            Assert.True(Vector3.Approximately(rotated, -Vector3.Forward));
        }
    }
}