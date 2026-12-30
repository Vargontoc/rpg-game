using System;
using System.Collections.Generic;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Map;
using GameCore.Observers;

namespace GameCore.Systems.Replicator
{
    public class ReplicatorLearningSystem : ISimulationSystem
    {
        private readonly List<Entity> _replicators = new();

        public void Update(World world, double deltaTime)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            world.CollectEntitiesWith<ReplicatorKnowledgeComponent>(_replicators);

            for (int i = 0; i < _replicators.Count; i++)
            {
                var entity = _replicators[i];
                if (!entity.Active)
                {
                    continue;
                }

                var knowledge = GetEnabledComponent<ReplicatorKnowledgeComponent>(entity);
                if (knowledge == null ||
                    knowledge.KnowsPattern(LearnedPattern.TamingThroughFeeding))
                {
                    continue;
                }

                var memory = GetEnabledComponent<ReplicatorMemoryComponent>(entity);
                if (memory == null)
                {
                    continue;
                }

                var observations = memory.Observations as IReadOnlyList<Observation>;
                if (observations == null)
                {
                    observations = new List<Observation>(memory.Observations);
                }

                if (RecognizesTamingThroughFeeding(observations))
                {
                    knowledge.LearnPattern(LearnedPattern.TamingThroughFeeding);
                }
            }
        }

        private static bool RecognizesTamingThroughFeeding(IReadOnlyList<Observation> observations)
        {
            if (observations == null)
            {
                return false;
            }

            for (int tamedIndex = 0; tamedIndex < observations.Count; tamedIndex++)
            {
                var tamed = observations[tamedIndex];
                if (tamed == null || tamed.Type != ObservationType.CreatureTamed)
                {
                    continue;
                }

                for (int consumedIndex = 0; consumedIndex < tamedIndex; consumedIndex++)
                {
                    var consumed = observations[consumedIndex];
                    if (consumed == null || consumed.Type != ObservationType.FoodConsumed)
                    {
                        continue;
                    }

                    if (consumed.ActorId != tamed.SubjectId ||
                        !consumed.TargetId.HasValue)
                    {
                        continue;
                    }

                    var providerId = consumed.TargetId.Value;
                    if (providerId != tamed.ActorId)
                    {
                        continue;
                    }

                    for (int placedIndex = 0; placedIndex < consumedIndex; placedIndex++)
                    {
                        var placed = observations[placedIndex];
                        if (placed == null || placed.Type != ObservationType.FoodPlaced)
                        {
                            continue;
                        }

                        if (placed.ActorId == providerId &&
                            placed.SubjectId == consumed.SubjectId)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static T? GetEnabledComponent<T>(Entity entity) where T : Component
        {
            var components = entity.GetComponents<T>();
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Enabled)
                {
                    return components[i];
                }
            }

            return null;
        }
    }
}
