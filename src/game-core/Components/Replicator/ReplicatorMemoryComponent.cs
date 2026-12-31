using System;
using System.Collections.Generic;
using GameCore.Observers;

namespace GameCore.Components.Replicator
{
    public class ReplicatorMemoryComponent : Component
    {
        public const int MaxObservations = 100;
        private Queue<Observation> _observations = new();
        public IReadOnlyCollection<Observation> Observations => _observations.ToArray();

        public ReplicatorMemoryComponent() : base()
        {
        }

        public ReplicatorMemoryComponent(Guid id, IEnumerable<Observation> observations) : base(id)
        {
            if (observations == null)
                throw new ArgumentNullException(nameof(observations));

            var restored = new List<Observation>(observations);
            if (restored.Count > MaxObservations)
                throw new ArgumentException("Too many observations", nameof(observations));

            for (int i = 0; i < restored.Count; i++)
            {
                if (restored[i] == null)
                    throw new ArgumentException("Invalid observation", nameof(observations));

                _observations.Enqueue(restored[i]);
            }
        }

        public void RecordObservation(Observation obs)
        {
            if(obs == null) return;
            _observations.Enqueue(obs);
            if(_observations.Count > MaxObservations) _observations.Dequeue();
        }
    }
}
