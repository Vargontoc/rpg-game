using System;
using System.Collections.Generic;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Mathematics;

namespace GameCore.Systems
{
    public class PerceptionSystem : ISimulationSystem
    {
        private readonly List<Entity> _observers = new();
        private readonly List<Entity> _candidates = new();
        private readonly List<Guid> _detectedIds = new();

        public void Update(World world, double deltaTime)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            world.CollectEntitiesWith<PerceptionComponent>(_observers);

            for (int observerIndex = 0; observerIndex < _observers.Count; observerIndex++)
            {
                var entity = _observers[observerIndex];
                var perceptionComponents = entity.GetComponents(typeof(PerceptionComponent));

                if (!entity.Active)
                {
                    ClearDetections(perceptionComponents);
                    continue;
                }

                for (int componentIndex = 0; componentIndex < perceptionComponents.Count; componentIndex++)
                {
                    var perception = (PerceptionComponent)perceptionComponents[componentIndex];

                    if (!perception.Enabled)
                    {
                        perception.UpdateDetectedEntities(Array.Empty<Guid>());
                        continue;
                    }

                    var origin = entity.Transform.Position;
                    var forward = entity.Transform.Forward;
                    float angularThreshold = MathF.Cos(perception.FieldOfView * MathF.PI / 360f);

                    world.CollectEntitiesInRadius(
                        origin,
                        perception.DetectionRadius,
                        entity.Id,
                        _candidates);

                    _detectedIds.Clear();

                    for (int candidateIndex = 0; candidateIndex < _candidates.Count; candidateIndex++)
                    {
                        var candidate = _candidates[candidateIndex];

                        if (perception.FieldOfView < 360f)
                        {
                            var offset = candidate.Transform.Position - origin;

                            // Sin dirección no se puede determinar que esté dentro del cono.
                            if (offset.SqrMagnitude == 0f)
                            {
                                continue;
                            }

                            var direction = offset.Normalized;
                            if (Vector3.Dot(forward, direction) < angularThreshold)
                            {
                                continue;
                            }
                        }

                        _detectedIds.Add(candidate.Id);
                    }

                    perception.UpdateDetectedEntities(_detectedIds);
                }
            }
        }

        private static void ClearDetections(IReadOnlyList<Component> components)
        {
            for (int i = 0; i < components.Count; i++)
            {
                ((PerceptionComponent)components[i]).UpdateDetectedEntities(Array.Empty<Guid>());
            }
        }
    }
}
