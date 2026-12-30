using System;
using GameCore.Enums;

namespace GameCore.Observers
{
    public sealed class Observation
    {
        public ObservationType Type { get; }
        public Guid ActorId { get; }
        public Guid SubjectId { get; }
        public Guid? TargetId { get; }

        public Observation(ObservationType type, Guid actorId, Guid subjectId, Guid? targetId = null)
        {
            if(actorId == Guid.Empty) throw new ArgumentException("Invalid actor ID");
            if(subjectId == Guid.Empty) throw new ArgumentException("Invalid subject ID");
            if(targetId == Guid.Empty) throw new ArgumentException("Invalid target ID");

            Type = type;
            ActorId = actorId;
            SubjectId = subjectId;
            TargetId = targetId;
        }
    }
}