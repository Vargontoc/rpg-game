using System;
using System.Collections.Generic;

namespace GameCore.Components
{
    public sealed class TamingComponent : Component
    {
        const float MAX_TRUST = 100;

        private readonly Dictionary<Guid, float> _trust = new();
        public Guid? TamerId { get; private set; }

        public bool IsTamed => TamerId.HasValue;

        public float GetTrust(Guid tamer) => _trust.TryGetValue(tamer, out var val) ? val : 0;

        public void IncreaseTrust(Guid tamer, float amount)
        {   

            if (tamer == Guid.Empty || amount <= 0 || !float.IsFinite(amount))
                return;

            _trust[tamer] = Math.Min(MAX_TRUST, GetTrust(tamer) + amount);

        }

        public bool TryTame(Guid tamer) 
        {
            if(IsTamed || tamer == Guid.Empty)
                return false;

            if(GetTrust(tamer) < MAX_TRUST)
                return false;

            TamerId = tamer;
            return true;
        }
    }
}
