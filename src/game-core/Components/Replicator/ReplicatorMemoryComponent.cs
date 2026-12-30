using System.Collections.Generic;
using GameCore.Observers;

namespace GameCore.Components.Replicator
{
    public class ReplicatorMemoryComponent : Component
    {
        const int MaxObservations = 100;
        private Queue<Observation> _observations = new();
        public IReadOnlyCollection<Observation> Observations => _observations.ToArray();

        public void RecordObservation(Observation obs)
        {
            if(obs == null) return;
            _observations.Enqueue(obs);
            if(_observations.Count > MaxObservations) _observations.Dequeue();

        }
    }
}