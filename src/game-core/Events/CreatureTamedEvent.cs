using System;

namespace GameCore.Events
{
    public sealed class CreatureTamedEvent : IWorldEvent
    {
        public Guid CreatureId { get; }
        public Guid TamerId { get; }

        public CreatureTamedEvent(Guid creatureId, Guid tamerId)
        {
            if(creatureId == Guid.Empty)
                throw new ArgumentException(nameof(creatureId));
            if(tamerId == Guid.Empty || tamerId == creatureId)
                throw new ArgumentException(nameof(tamerId));

            CreatureId = creatureId;
            TamerId = tamerId;
        }
    }
}