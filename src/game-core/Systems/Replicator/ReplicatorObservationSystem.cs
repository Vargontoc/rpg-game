using System;
using System.Collections.Generic;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;
using GameCore.Observers;

namespace GameCore.Systems.Replicator
{
    public class ReplicatorObservationSystem : IWorldEventHandler
    {
        private readonly List<Entity> _observers = new();

        public void Handle(World world, IWorldEvent e)
        {
            if (world == null || e == null)
            {
                return;
            }

            switch (e)
            {
                case FoodPlacedEvent foodPlaced:
                    manageFoodEvent(world, foodPlaced);
                    break;
                case FoodConsumedEvent consumed:
                    manageConsumedEvent(world, consumed);
                    break;
                case CreatureTamedEvent tamed:
                    manageTamedEvent(world, tamed);
                    break;
                default:
                    break;
            }
        }

        private void manageConsumedEvent(World world, FoodConsumedEvent consumed)
        {
            world.CollectEntitiesWith<ReplicatorMemoryComponent>(_observers);

            for (int i = 0; i < _observers.Count; i++)
            {
                var observer = _observers[i];
                if (!observer.Active || observer.Id == consumed.ConsumerId)
                {
                    continue;
                }

                var memory = GetEnabledComponent<ReplicatorMemoryComponent>(observer);
                if (memory == null)
                {
                    continue;
                }

                var perception = GetEnabledComponent<PerceptionComponent>(observer);
                if (perception == null)
                {
                    continue;
                }

                // El alimento puede haber desaparecido: solo se exige detectar al consumidor.
                if (!perception.IsDetecting(consumed.ConsumerId))
                {
                    continue;
                }

                var knownProviderId = FindKnownProvider(memory, consumed.FoodEntityId);
                memory.RecordObservation(new Observation(
                    ObservationType.FoodConsumed,
                    consumed.ConsumerId,
                    consumed.FoodEntityId,
                    knownProviderId));
            }
        }

        private void manageTamedEvent(World world, CreatureTamedEvent tamed)
        {
            world.CollectEntitiesWith<ReplicatorMemoryComponent>(_observers);

            for (int i = 0; i < _observers.Count; i++)
            {
                var observer = _observers[i];
                if (!observer.Active ||
                    observer.Id == tamed.TamerId ||
                    observer.Id == tamed.CreatureId)
                {
                    continue;
                }

                var memory = GetEnabledComponent<ReplicatorMemoryComponent>(observer);
                if (memory == null)
                {
                    continue;
                }

                var perception = GetEnabledComponent<PerceptionComponent>(observer);
                if (perception == null)
                {
                    continue;
                }

                if (!perception.IsDetecting(tamed.CreatureId) ||
                    !perception.IsDetecting(tamed.TamerId))
                {
                    continue;
                }

                // No se exige conocer causas previas: basta con percibir el acontecimiento.
                memory.RecordObservation(new Observation(
                    ObservationType.CreatureTamed,
                    tamed.TamerId,
                    tamed.CreatureId));
            }
        }

        private static Guid? FindKnownProvider(ReplicatorMemoryComponent memory, Guid foodEntityId)
        {
            Guid? knownProviderId = null;

            foreach (var observation in memory.Observations)
            {
                if (observation.Type == ObservationType.FoodPlaced &&
                    observation.SubjectId == foodEntityId)
                {
                    knownProviderId = observation.ActorId;
                }
            }

            return knownProviderId;
        }

        public void manageFoodEvent(World world, FoodPlacedEvent foodPlaced)
        {
            world.CollectEntitiesWith<ReplicatorMemoryComponent>(_observers);

            for (int i = 0; i < _observers.Count; i++)
            {
                var observer = _observers[i];
                if (!observer.Active || observer.Id == foodPlaced.Source)
                {
                    continue;
                }

                var memory = GetEnabledComponent<ReplicatorMemoryComponent>(observer);
                if (memory == null)
                {
                    continue;
                }

                var perception = GetEnabledComponent<PerceptionComponent>(observer);
                if (perception == null)
                {
                    continue;
                }

                if (!perception.IsDetecting(foodPlaced.Source) ||
                    !perception.IsDetecting(foodPlaced.Food))
                {
                    continue;
                }

                memory.RecordObservation(new Observation(
                    ObservationType.FoodPlaced,
                    foodPlaced.Source,
                    foodPlaced.Food));
            }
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
