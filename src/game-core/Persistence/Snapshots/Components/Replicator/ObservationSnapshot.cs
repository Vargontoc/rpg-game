using System;
using GameCore.Enums;

namespace GameCore.Persistence.Snapshots.Components.Replicator
{
    public sealed class ObservationSnapshot
    {
        public ObservationType Type { get; set; }
        public Guid ActorId { get; set; }
        public Guid SubjectId { get; set; }
        public Guid? TargetId { get; set; }
    }
}
