using System;
using System.Collections.Generic;

namespace GameCore.Persistence.Snapshots
{
    public sealed class EntitySnapshot
    {
        public Guid Id { get; set; }
        public String Name { get; set; } =  String.Empty;
        public bool Active { get; set; }
        public TransformSnapshot Transform { get; set; } = null!;
        public List<ComponentSnapshot> Components { get; set; } = new();

    }
}