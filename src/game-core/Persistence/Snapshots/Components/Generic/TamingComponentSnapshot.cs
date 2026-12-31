using System;
using System.Collections.Generic;

namespace GameCore.Persistence.Snapshots.Components.Generic
{
    public sealed class TamingComponentSnapshot :ComponentSnapshot
    {
        public Guid? TamerId { get; set; }
        public Dictionary<Guid, float> Trust { get; set; } = new();
    }
}
