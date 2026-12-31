using System.Collections.Generic;

namespace GameCore.Persistence.Snapshots.Components.Replicator
{
    public class ReplicatorMemorySnapshot : ComponentSnapshot
    {
        public List<ObservationSnapshot> Observations { get; set; } = new();
    }
}
