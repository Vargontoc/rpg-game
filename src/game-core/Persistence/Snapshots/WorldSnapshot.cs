using System.Collections.Generic;

namespace GameCore.Persistence.Snapshots
{
    public sealed class WorldSnapshot
    {
        public int Version { get; set; } = 1;
        public List<EntitySnapshot> Entities { get; set; } = new List<EntitySnapshot>();
    }
}