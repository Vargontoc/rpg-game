using GameCore.Mathematics;
using Quaternion = System.Numerics.Quaternion;

namespace GameCore.Spatial
{
    public class SpatialTransform
    {
        public Vector3 Position { get; set; }
        public Quaternion Rotation { get; set; }
        public Vector3 Scale { get; set; }

        public Vector3 Forward => Vector3.Rotate(Vector3.Forward, Rotation);

        public SpatialTransform() : this(Vector3.Zero, Quaternion.Identity, Vector3.One) {    }

        public SpatialTransform(Vector3 position, Quaternion rotation, Vector3 scale)
        {
            Position = position;
            Rotation = rotation;
            Scale = scale;
        }

        public void Translate(Vector3 displacement)
        {
            Position += displacement;
        }
    }
}