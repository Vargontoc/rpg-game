using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace GameCore.Components
{
    public sealed class TamingComponent : Component
    {
        const float MAX_TRUST = 100;

        private readonly Dictionary<Guid, float> _trust = new();
        public Guid? TamerId { get; private set; }

        public bool IsTamed => TamerId.HasValue;

        public IReadOnlyDictionary<Guid, float> Trust => new ReadOnlyDictionary<Guid, float>(_trust);

        public TamingComponent():base() { }
        internal TamingComponent(Guid id, Guid? tamerId, IReadOnlyDictionary<Guid, float> trust) : base(id)
        {
            if(trust == null)
                throw new ArgumentNullException(nameof(trust));
            if(trust.Keys.Any(x => x == Guid.Empty))
                throw new ArgumentException("Invalid trust key");
            if(trust.Values.Any(x => x < 0 || x > MAX_TRUST || !float.IsFinite(x)))
                throw new ArgumentException("Invalid trust value");
            if(tamerId.HasValue && tamerId.Value == Guid.Empty)
                throw new ArgumentException("Invalid tamer");
            if(tamerId.HasValue && !trust.ContainsKey(tamerId.Value))
                throw new ArgumentException("Tamer not in trust");
            if(tamerId.HasValue && trust[tamerId.Value] < MAX_TRUST)
                throw new ArgumentException("Tamer trust too low");

            TamerId = tamerId;
            _trust = new Dictionary<Guid, float>(trust);
        }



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
