using System;
using System.Collections.Generic;
using GameCore.Components.Replicator;
using GameCore.Observers;
using GameCore.Persistence.Snapshots.Components.Replicator;

namespace GameCore.Persistence.Mapper.Impl.Replicator
{
    public class ReplicatorMemoryMapper : AbstractComponentMapper<ReplicatorMemoryComponent, ReplicatorMemorySnapshot>
    {
        public override ReplicatorMemoryComponent FromSnapshot(ReplicatorMemorySnapshot snapshot)
        {
            var observations = new List<Observation>();
            if (snapshot.Observations != null)
            {
                for (int i = 0; i < snapshot.Observations.Count; i++)
                {
                    var observationSnapshot = snapshot.Observations[i];
                    if (observationSnapshot == null)
                        throw new ArgumentException("Invalid observation snapshot");

                    observations.Add(new Observation(
                        observationSnapshot.Type,
                        observationSnapshot.ActorId,
                        observationSnapshot.SubjectId,
                        observationSnapshot.TargetId));
                }
            }

            return new ReplicatorMemoryComponent(snapshot.Id, observations)
            {
                Enabled = snapshot.Enabled
            };
        }

        public override ReplicatorMemorySnapshot ToSnapshot(ReplicatorMemoryComponent component)
        {
            var snapshot = new ReplicatorMemorySnapshot
            {
                Id = component.Id,
                Enabled = component.Enabled
            };

            foreach (var observation in component.Observations)
            {
                snapshot.Observations.Add(new ObservationSnapshot
                {
                    Type = observation.Type,
                    ActorId = observation.ActorId,
                    SubjectId = observation.SubjectId,
                    TargetId = observation.TargetId
                });
            }

            return snapshot;
        }
    }
}
