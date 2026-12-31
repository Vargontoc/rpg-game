

using GameCore.Mathematics;

namespace GameCore.Persistence.Snapshots
{
    public sealed class TransformSnapshot
    {
        public Vector3 Position { get; set; }
        public System.Numerics.Quaternion Rotation { get; set; }
        public Vector3 Scale { get; set; }
    }
}