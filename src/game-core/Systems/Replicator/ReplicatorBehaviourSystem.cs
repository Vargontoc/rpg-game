using System;
using System.Collections.Generic;
using GameCore.Actions;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Mathematics;
using GameCore.Map;

namespace GameCore.Systems.Replicator
{
    public class ReplicatorBehaviourSystem : ISimulationSystem
    {
        private const int FoodQuantity = 20;
        private const float FoodPlacementOffset = 1.5f;
        private const double MaxWaitingTime = 10d;
        private const double TimeEpsilon = 1e-9;

        private static readonly PlaceFoodAction FoodPlacementAction = new();
        private readonly List<Entity> _replicators = new();

        public void Update(World world, double deltaTime)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (!(deltaTime > 0 && double.IsFinite(deltaTime)))
            {
                return;
            }

            world.CollectEntitiesWith<ReplicatorBehaviourComponent>(_replicators);

            for (int i = 0; i < _replicators.Count; i++)
            {
                var replicator = _replicators[i];
                if (!replicator.Active)
                {
                    continue;
                }

                var behaviour = GetEnabledComponent<ReplicatorBehaviourComponent>(replicator);
                var knowledge = GetEnabledComponent<ReplicatorKnowledgeComponent>(replicator);
                var perception = GetEnabledComponent<PerceptionComponent>(replicator);

                if (behaviour == null || knowledge == null || perception == null)
                {
                    continue;
                }

                behaviour.AdvanceStateTime(deltaTime);
                EvaluateState(world, replicator, behaviour, knowledge, perception);
            }
        }

        private static void EvaluateState(
            World world,
            Entity replicator,
            ReplicatorBehaviourComponent behaviour,
            ReplicatorKnowledgeComponent knowledge,
            PerceptionComponent perception)
        {
            switch (behaviour.CurrentState)
            {
                case ReplicatorState.Observing:
                    UpdateObserving(behaviour, knowledge);
                    break;
                case ReplicatorState.SeekingCreature:
                    UpdateSeekingCreature(world, replicator, behaviour, perception);
                    break;
                case ReplicatorState.OfferingFood:
                    UpdateOfferingFood(world, replicator, behaviour, perception);
                    break;
                case ReplicatorState.WaitingForResult:
                    UpdateWaitingForResult(world, replicator, behaviour, perception);
                    break;
            }
        }

        private static void UpdateWaitingForResult(
            World world,
            Entity replicator,
            ReplicatorBehaviourComponent behaviour,
            PerceptionComponent perception)
        {
            if (!TryGetValidTarget(world, replicator, behaviour, perception, out _))
            {
                ReturnToSeeking(behaviour);
                return;
            }

            if (!behaviour.OfferedFoodId.HasValue ||
                !world.TryGetEntity(behaviour.OfferedFoodId.Value, out var food) ||
                food == null ||
                !food.Active)
            {
                ReturnToSeeking(behaviour);
                return;
            }

            if (behaviour.StateElapsedTime + TimeEpsilon >= MaxWaitingTime)
            {
                ReturnToSeeking(behaviour);
            }
        }

        private static void UpdateOfferingFood(
            World world,
            Entity replicator,
            ReplicatorBehaviourComponent behaviour,
            PerceptionComponent perception)
        {
            if (!TryGetValidTarget(world, replicator, behaviour, perception, out var target) ||
                target == null)
            {
                ReturnToSeeking(behaviour);
                return;
            }

            var position = CalculateFoodPosition(replicator, target);
            if (!FoodPlacementAction.TryExecute(
                    world,
                    replicator.Id,
                    position,
                    FoodQuantity,
                    out var food) ||
                food == null)
            {
                ReturnToSeeking(behaviour);
                return;
            }

            behaviour.SetOfferedFood(food.Id);
            behaviour.ChangeState(ReplicatorState.WaitingForResult);
        }

        private static bool TryGetValidTarget(
            World world,
            Entity replicator,
            ReplicatorBehaviourComponent behaviour,
            PerceptionComponent perception,
            out Entity? target)
        {
            target = null;

            if (!behaviour.Target.HasValue ||
                !world.TryGetEntity(behaviour.Target.Value, out target) ||
                target == null ||
                !target.Active ||
                target.Id == replicator.Id)
            {
                return false;
            }

            var taming = GetEnabledComponent<TamingComponent>(target);
            if (taming == null || taming.IsTamed)
            {
                return false;
            }

            if (!perception.IsDetecting(target.Id))
            {
                return false;
            }

            float distanceSquared = Vector3.SqrDistance(
                replicator.Transform.Position,
                target.Transform.Position);
            float detectionRadiusSquared = perception.DetectionRadius * perception.DetectionRadius;

            return float.IsFinite(distanceSquared) &&
                   distanceSquared <= detectionRadiusSquared;
        }

        private static Vector3 CalculateFoodPosition(Entity replicator, Entity target)
        {
            var offset = target.Transform.Position - replicator.Transform.Position;
            offset = new Vector3(offset.X, 0f, offset.Z);

            Vector3 direction;
            if (float.IsFinite(offset.SqrMagnitude) && offset.SqrMagnitude > 0.0001f)
            {
                direction = offset.Normalized;
            }
            else
            {
                var forward = target.Transform.Forward;
                forward = new Vector3(forward.X, 0f, forward.Z);
                direction = float.IsFinite(forward.SqrMagnitude) && forward.SqrMagnitude > 0.0001f
                    ? forward.Normalized
                    : Vector3.Right;
            }

            return target.Transform.Position + direction * FoodPlacementOffset;
        }

        private static void ReturnToSeeking(ReplicatorBehaviourComponent behaviour)
        {
            behaviour.ClearTarget();
            behaviour.ClearOfferedFood();
            behaviour.ChangeState(ReplicatorState.SeekingCreature);
        }

        private static void UpdateObserving(
            ReplicatorBehaviourComponent behaviour,
            ReplicatorKnowledgeComponent knowledge)
        {
            behaviour.ClearTarget();

            if (knowledge.KnowsPattern(LearnedPattern.TamingThroughFeeding))
            {
                behaviour.ChangeState(ReplicatorState.SeekingCreature);
            }
        }

        private static void UpdateSeekingCreature(
            World world,
            Entity replicator,
            ReplicatorBehaviourComponent behaviour,
            PerceptionComponent perception)
        {
            var origin = replicator.Transform.Position;
            float detectionRadiusSquared = perception.DetectionRadius * perception.DetectionRadius;
            Entity? nearest = null;
            float nearestDistanceSquared = float.PositiveInfinity;

            foreach (var entityId in perception.DetectedEntities)
            {
                if (entityId == replicator.Id)
                {
                    continue;
                }

                if (!world.TryGetEntity(entityId, out var candidate) ||
                    candidate == null ||
                    !candidate.Active)
                {
                    continue;
                }

                var taming = GetEnabledComponent<TamingComponent>(candidate);
                if (taming == null || taming.IsTamed)
                {
                    continue;
                }

                float distanceSquared = Vector3.SqrDistance(origin, candidate.Transform.Position);
                if (!float.IsFinite(distanceSquared) ||
                    distanceSquared > detectionRadiusSquared ||
                    distanceSquared >= nearestDistanceSquared)
                {
                    continue;
                }

                nearest = candidate;
                nearestDistanceSquared = distanceSquared;
            }

            if (nearest == null)
            {
                return;
            }

            behaviour.SetTarget(nearest.Id);
            behaviour.ClearOfferedFood();
            behaviour.ChangeState(ReplicatorState.OfferingFood);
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
