using System;

namespace GameCore.Persistence.Snapshots
{
    public class ComponentSnapshot
    {
        public Guid Id { get; set; }
        public bool Enabled { get; set; }
    }
}