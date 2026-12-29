using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Events;
using GameCore.Map;
using GameCore.Mathematics;

namespace GameCore.Systems
{
    public class CreatureBehaviourSystem : ISimulationSystem
    {
        private const string FoodResourceType = "Food";
        private const float HungerThreshold = 0.4f;
        private const float DefaultFeedingDistance = 1f;

        private readonly float _feedingDistanceSquared;

        private const float SatietyThreshold = 0.8f;
        private const float SatietyPerFoodUnit = 10f;
        private const float EatingInterval = 1f;
        private const int FoodPerBite = 1;
        private const double TimeEpsilon = 1e-9;

        private const float FollowStartDistance = 4f;
        private const float FollowStopDistance = 2f;

        private const float FollowStartDistanceSquared = FollowStartDistance * FollowStartDistance;
        private const float FollowStopDistanceSquared = FollowStopDistance * FollowStopDistance;

        public CreatureBehaviourSystem(float feedingDistance = DefaultFeedingDistance)
        {
            if (!float.IsFinite(feedingDistance) || feedingDistance < 0f)
            {
                throw new ArgumentException(
                    "Feeding distance must be non-negative and finite",
                    nameof(feedingDistance));
            }

            _feedingDistanceSquared = feedingDistance * feedingDistance;
        }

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

            foreach (var creature in world.GetEntitiesWith<CreatureBehaviourComponent>())
            {
                if (!creature.Active)
                {
                    continue;
                }

                var behaviour = GetEnabledComponent<CreatureBehaviourComponent>(creature);
                if (behaviour == null)
                {
                    continue;
                }

                var hunger = GetEnabledComponent<HungerComponent>(creature);
                var perception = GetEnabledComponent<PerceptionComponent>(creature);

                behaviour.AdvanceStateTime(deltaTime);
                EvaluateState(world, creature, behaviour, hunger, perception, deltaTime);
            }
        }

        private void EvaluateState(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger,
            PerceptionComponent? perception,
            double deltaTime)
        {
            switch (behaviour.CurrentState)
            {
                case CreatureState.Idle:
                    EvaluateIdle(world, creature, behaviour, hunger, perception);
                    break;
                case CreatureState.SeekFood:
                    SeekFood(world, creature, behaviour, hunger);
                    break;
                case CreatureState.Follow:
                    UpdateFollow(world, creature, behaviour, hunger, perception);
                    break;
                case CreatureState.Eat:
                    UpdateEat(world, creature, behaviour, hunger, deltaTime);
                    break;
            }
        }

        private void EvaluateIdle(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger,
            PerceptionComponent? perception)
        {
            // 1. El alimento tiene prioridad sobre seguir al domador.
            if (TryStartSeekingFood(world, creature, behaviour, hunger, perception))
            {
                return;
            }

            // 2. Si no hay comida prioritaria, comprobar si tiene un domador disponible.
            if (TryGetTamer(world, creature, out var tamer) && tamer != null)
            {
                var offset = tamer.Transform.Position - creature.Transform.Position;
                if (!float.IsFinite(offset.SqrMagnitude))
                {
                    ReturnToIdle(behaviour);
                    return;
                }

                // 3. Entrar en Follow solo si supera la distancia de inicio.
                if (offset.SqrMagnitude > FollowStartDistanceSquared)
                {
                    behaviour.SetTarget(tamer.Id);
                    behaviour.ChangeState(CreatureState.Follow);
                    behaviour.SetDesiredDirection(offset.Normalized);
                    return;
                }
            }

            // 4. Criatura salvaje o domador dentro del umbral: permanecer en Idle.
            ReturnToIdle(behaviour);
        }

        private bool TryStartSeekingFood(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger,
            PerceptionComponent? perception)
        {
            if (!IsHungry(hunger) || perception == null)
            {
                return false;
            }

            var nearestFood = FindNearestFood(world, creature, perception);
            if (nearestFood == null)
            {
                return false;
            }

            behaviour.SetTarget(nearestFood.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            SetDirectionIfOutsideFeedingRange(creature, nearestFood, behaviour);
            return true;
        }

        private void SeekFood(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger)
        {
            if (hunger == null ||
                hunger.SatietyRatio >= SatietyThreshold ||
                !TryGetAvailableFood(world, behaviour.TargetId, out var targetFood) ||
                targetFood == null)
            {
                ReturnToIdle(behaviour);
                return;
            }

            var offset = targetFood.Transform.Position - creature.Transform.Position;
            if (!float.IsFinite(offset.SqrMagnitude))
            {
                ReturnToIdle(behaviour);
                return;
            }

            if (offset.SqrMagnitude <= _feedingDistanceSquared)
            {
                behaviour.ClearDesiredDirection();
                behaviour.ChangeState(CreatureState.Eat);
                return;
            }

            behaviour.SetDesiredDirection(offset.Normalized);
        }

        private void UpdateEat(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger,
            double deltaTime)
        {
            if (hunger == null || hunger.SatietyRatio >= SatietyThreshold)
            {
                ReturnToIdle(behaviour);
                return;
            }

            if (!TryGetAvailableFood(world, behaviour.TargetId, out var targetFood) ||
                targetFood == null)
            {
                ReturnToIdle(behaviour);
                return;
            }

            var offset = targetFood.Transform.Position - creature.Transform.Position;
            double distanceSquared = offset.SqrMagnitude;
            if (!double.IsFinite(distanceSquared) ||
                distanceSquared > _feedingDistanceSquared)
            {
                if (!float.IsFinite(offset.SqrMagnitude))
                {
                    ReturnToIdle(behaviour);
                    return;
                }

                behaviour.ChangeState(CreatureState.SeekFood);
                behaviour.SetDesiredDirection(offset.Normalized);
                return;
            }

            behaviour.ClearDesiredDirection();
            behaviour.AdvanceEatingTime(deltaTime);

            while (behaviour.EatingElapsedTime + TimeEpsilon >= EatingInterval)
            {
                if (!TryGetAvailableFood(world, behaviour.TargetId, out targetFood) ||
                    targetFood == null ||
                    !TryGetAvailableFoodResource(targetFood, out var foodResource) ||
                    foodResource == null)
                {
                    ReturnToIdle(behaviour);
                    return;
                }

                int collected = foodResource.Collect(FoodPerBite);
                behaviour.ConsumeEatingTime(EatingInterval);

                if (collected <= 0)
                {
                    ReturnToIdle(behaviour);
                    return;
                }

                hunger.Feed(collected * SatietyPerFoodUnit);
                var offering = GetEnabledComponent<FoodOfferingComponent>(targetFood);

                    world.Events.Publish(new FoodConsumedEvent(creature.Id, targetFood.Id, collected, offering?.ProviderId));
                
                if (hunger.SatietyRatio >= SatietyThreshold)
                {
                    ReturnToIdle(behaviour);
                    return;
                }

                if (foodResource.IsDepleted &&
                    !TryGetAvailableFood(world, behaviour.TargetId, out _))
                {
                    ReturnToIdle(behaviour);
                    return;
                }
            }
        }

        private void UpdateFollow(
            World world,
            Entity creature,
            CreatureBehaviourComponent behaviour,
            HungerComponent? hunger,
            PerceptionComponent? perception)
        {
            if (TryStartSeekingFood(world, creature, behaviour, hunger, perception))
            {
                return;
            }

            if (!TryGetTamer(world, creature, out var tamer) || tamer == null)
            {
                ReturnToIdle(behaviour);
                return;
            }

            var offset = tamer.Transform.Position - creature.Transform.Position;
            if (!float.IsFinite(offset.SqrMagnitude))
            {
                ReturnToIdle(behaviour);
                return;
            }

            if (offset.SqrMagnitude <= FollowStopDistanceSquared)
            {
                ReturnToIdle(behaviour);
                return;
            }

            behaviour.SetTarget(tamer.Id);
            behaviour.SetDesiredDirection(offset.Normalized);
        }

        private void SetDirectionIfOutsideFeedingRange(
            Entity creature,
            Entity targetFood,
            CreatureBehaviourComponent behaviour)
        {
            var offset = targetFood.Transform.Position - creature.Transform.Position;
            if (float.IsFinite(offset.SqrMagnitude) &&
                offset.SqrMagnitude > _feedingDistanceSquared)
            {
                behaviour.SetDesiredDirection(offset.Normalized);
            }
            else
            {
                behaviour.ClearDesiredDirection();
            }
        }

        private static bool IsHungry(HungerComponent? hunger)
        {
            return hunger != null && hunger.SatietyRatio <= HungerThreshold;
        }

        private static void ReturnToIdle(CreatureBehaviourComponent behaviour)
        {
            behaviour.ChangeState(CreatureState.Idle);
            behaviour.ClearTarget();
            behaviour.ClearDesiredDirection();
        }

        private static T? GetEnabledComponent<T>(Entity entity) where T : Component
        {
            var components = entity.GetComponents(typeof(T));
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i] is T component && component.Enabled)
                {
                    return component;
                }
            }

            return null;
        }

        private static bool TryGetAvailableFood(World world, Guid? targetId, out Entity? food)
        {
            food = null;
            if (!targetId.HasValue || !world.TryGetEntity(targetId.Value, out var target))
            {
                return false;
            }

            if (!target.Active || !HasValidFood(target))
            {
                return false;
            }

            food = target;
            return true;
        }

        private Entity? FindNearestFood(World world, Entity creature, PerceptionComponent perception)
        {
            var origin = creature.Transform.Position;
            float actionRadius = perception.DetectionRadius;
            float actionRadiusSquared = actionRadius * actionRadius;

            Entity? nearest = null;
            float nearestDistanceSquared = float.PositiveInfinity;

            foreach (var entityId in perception.DetectedEntities)
            {
                if (entityId == creature.Id)
                {
                    continue;
                }

                if (!world.TryGetEntity(entityId, out var candidate) || !candidate.Active)
                {
                    continue;
                }

                float distanceSquared = Vector3.SqrDistance(origin, candidate.Transform.Position);
                if (!float.IsFinite(distanceSquared) ||
                    distanceSquared > actionRadiusSquared ||
                    distanceSquared >= nearestDistanceSquared)
                {
                    continue;
                }

                if (!HasValidFood(candidate))
                {
                    continue;
                }

                nearest = candidate;
                nearestDistanceSquared = distanceSquared;
            }

            return nearest;
        }

        private static bool HasValidFood(Entity entity)
        {
            return TryGetAvailableFoodResource(entity, out _);
        }

        private static bool TryGetAvailableFoodResource(Entity entity, out ResourceComponent? foodResource)
        {
            var resources = entity.GetComponents(typeof(ResourceComponent));
            for (int i = 0; i < resources.Count; i++)
            {
                var resource = (ResourceComponent)resources[i];
                if (resource.Enabled &&
                    !resource.IsDepleted &&
                    resource.ResourceType == FoodResourceType)
                {
                    foodResource = resource;
                    return true;
                }
            }

            foodResource = null;
            return false;
        }

        private static bool TryGetTamer(World world, Entity creature, out Entity? tamer)
        {
            tamer = null;
            var taming = GetEnabledComponent<TamingComponent>(creature);
            if(taming?.TamerId == null)
                return false;
            if(!world.TryGetEntity(taming.TamerId.Value, out var entity) || entity == null || !entity.Active || entity.Id == creature.Id)
                return false;

            tamer = entity;

            return true;
        }
    }
}
