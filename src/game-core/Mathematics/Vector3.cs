using System;
using System.Numerics;

namespace GameCore.Mathematics
{
    /// <summary>
    /// Represents a 3D vector.
    /// </summary>
    public readonly struct Vector3: IEquatable<Vector3>
    {
        /// <summary>
        /// X component.
        /// </summary>
        private readonly float x;
        /// <summary>
        /// Y component.
        /// </summary>
        private readonly float y;
        /// <summary>
        /// Z component.
        /// </summary>
        private readonly float z;

        public float X => x;
        public float Y => y;
        public float Z => z;

        public Vector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Vector3(float v) : this(v, v, v) {}
        public Vector3(float x, float z) : this(x, 0, z) {}

        public static Vector3 Zero => new Vector3(0, 0, 0);
        public static Vector3 One => new Vector3(1, 1, 1);
        public static Vector3 Right => new Vector3(1, 0, 0);
        public static Vector3 Up => new Vector3(0, 1, 0);
        public static Vector3 Forward => new Vector3(0, 0, 1);
        public static Vector3 Left => new Vector3(-1, 0, 0);
        public static Vector3 Down => new Vector3(0, -1, 0);
        public static Vector3 Back => new Vector3(0, 0, -1);


        public static Vector3 operator +(Vector3 a, Vector3 b) => new(a.x + b.x, a.y + b.y, a.z + b.z);
        
        public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
        
        public static Vector3 operator -(Vector3 a) => new(-a.x, -a.y, -a.z);
        
        public static Vector3 operator *(Vector3 a, float b) => new(a.x * b, a.y * b, a.z * b);
        public static Vector3 operator *(float b, Vector3 a) => new(a.x * b, a.y * b, a.z * b);
        public static Vector3 operator *(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);
        
        public static Vector3 operator /(Vector3 a, float b) => new(a.x / b, a.y / b, a.z / b);
        public static Vector3 operator /(float b, Vector3 a) => new(b / a.x, b / a.y, b / a.z);
        public static Vector3 operator /(Vector3 a, Vector3 b) => new(a.x / b.x, a.y / b.y, a.z / b.z);



        public static bool operator ==(Vector3 a, Vector3 b) => a.Equals(b);
        public static bool operator !=(Vector3 a, Vector3 b) => !a.Equals(b);
    

        public float Magnitude => MathF.Sqrt(SqrMagnitude);
        public float SqrMagnitude => x * x + y * y + z * z;
        public static float Distance(Vector3 a, Vector3 b) => (a - b).Magnitude;
        public static float SqrDistance(Vector3 a, Vector3 b) => (a - b).SqrMagnitude;
        public Vector3 Normalized {
            get
            {
                float mag= Magnitude;
                return mag > 0f ? this / mag : Zero;
            }
        }

        public static bool Approximately(Vector3 a, Vector3 b, float tolerance = 0.0001f)
        {
            return MathF.Abs(a.x - b.x) < tolerance && MathF.Abs(a.y - b.y) < tolerance && MathF.Abs(a.z - b.z) < tolerance;
        }

        public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static Vector3 Cross(Vector3 a, Vector3 b) => new(
            a.y * b.z - a.z * b.y,
            a.z * b.x - a.x * b.z,
            a.x * b.y - a.y * b.x
        );

        public static Vector3 Rotate(Vector3 vector, Quaternion rotation)
        {
            var src = new System.Numerics.Vector3(vector.x, vector.y, vector.z);
            var result = System.Numerics.Vector3.Transform(src, rotation);
            return new Vector3(result.X, result.Y, result.Z);
        }

        public static bool IsFinite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);


        public bool Equals(Vector3 other)
        {
            return x.Equals(other.x) && y.Equals(other.y) && z.Equals(other.z);
        }

        public override bool Equals(object obj)
        {
            return obj is Vector3 v && Equals(v);
        }

        public override int GetHashCode() => (x, y, z).GetHashCode();

    }
}