using System;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Events;
using GameCore.Mathematics;
using GameCore.Map;
using GameCore.Systems;
using GameCore.Systems.Replicator;
using Xunit;

namespace GameCore.Tests.Systems.Replicator
{
    public class ReplicatorBehaviourSystemTests
    {
        private const LearnedPattern Pattern = LearnedPattern.TamingThroughFeeding;

        private static Entity CreateReplicator(
            World world,
            out ReplicatorBehaviourComponent behaviour,
            out ReplicatorKnowledgeComponent knowledge,
            out PerceptionComponent perception,
            bool active = true,
            float detectionRadius = 10f)
        {
            var replicator = new Entity("replicator", active, Vector3.Zero);
            behaviour = new ReplicatorBehaviourComponent();
            knowledge = new ReplicatorKnowledgeComponent();
            perception = new PerceptionComponent(detectionRadius, 360f);
            replicator.AddComponent(behaviour);
            replicator.AddComponent(knowledge);
            replicator.AddComponent(perception);
            world.AddEntity(replicator);
            return replicator;
        }

        private static Entity CreateCandidate(
            World world,
            Vector3 position,
            bool active = true,
            bool tamed = false,
            bool addTaming = true,
            bool tamingEnabled = true)
        {
            var candidate = new Entity("candidate", active, position);
            if (addTaming)
            {
                var taming = new TamingComponent();
                if (tamed)
                {
                    var tamerId = Guid.NewGuid();
                    taming.IncreaseTrust(tamerId, 100f);
                    taming.TryTame(tamerId);
                }

                taming.Enabled = tamingEnabled;
                candidate.AddComponent(taming);
            }

            world.AddEntity(candidate);
            return candidate;
        }

        private static (
            ReplicatorBehaviourComponent Behaviour,
            PerceptionComponent Perception,
            Entity Candidate,
            Entity Food) CreateWaitingScenario(World world)
        {
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            var candidate = CreateCandidate(world, new Vector3(2f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { candidate.Id });
            behaviour.SetTarget(candidate.Id);
            behaviour.ChangeState(ReplicatorState.OfferingFood);
            new ReplicatorBehaviourSystem().Update(world, 1d);
            world.TryGetEntity(behaviour.OfferedFoodId!.Value, out var food);
            return (behaviour, perception, candidate, food);
        }

        [Fact]
        public void Update_WithoutKnowledge_RemainsObserving()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out _, out var perception);
            var candidate = CreateCandidate(world, new Vector3(2f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { candidate.Id });

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.Observing, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
            Assert.Equal(1d, behaviour.StateElapsedTime);
        }

        [Fact]
        public void Update_WithKnowledge_TransitionsToSeekingCreature()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out _);
            knowledge.LearnPattern(Pattern);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
            Assert.Equal(0d, behaviour.StateElapsedTime);
        }

        [Fact]
        public void Update_SeekingCreatureWithoutCandidates_RemainsSeeking()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out _);
            knowledge.LearnPattern(Pattern);
            behaviour.ChangeState(ReplicatorState.SeekingCreature);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
            Assert.Equal(1d, behaviour.StateElapsedTime);
        }

        [Fact]
        public void Update_SeekingCreature_IgnoresCreaturesOutsidePerception()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            behaviour.ChangeState(ReplicatorState.SeekingCreature);

            CreateCandidate(world, new Vector3(2f, 0f, 0f));
            var outsideRadius = CreateCandidate(world, new Vector3(20f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { outsideRadius.Id });

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
        }

        [Fact]
        public void Update_SeekingCreature_IgnoresDomesticatedCreatures()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            behaviour.ChangeState(ReplicatorState.SeekingCreature);
            var domesticated = CreateCandidate(world, new Vector3(2f, 0f, 0f), tamed: true);
            perception.UpdateDetectedEntities(new[] { domesticated.Id });

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
        }

        [Fact]
        public void Update_SeekingCreature_IgnoresInvalidCandidates()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            behaviour.ChangeState(ReplicatorState.SeekingCreature);

            var withoutTaming = CreateCandidate(world, new Vector3(1f, 0f, 0f), addTaming: false);
            var disabledTaming = CreateCandidate(world, new Vector3(2f, 0f, 0f), tamingEnabled: false);
            var inactive = CreateCandidate(world, new Vector3(3f, 0f, 0f), active: false);
            var unknownId = Guid.NewGuid();
            perception.UpdateDetectedEntities(new[]
            {
                withoutTaming.Id,
                disabledTaming.Id,
                inactive.Id,
                unknownId,
            });

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
        }

        [Fact]
        public void Update_SeekingCreature_SelectsNearestValidCreatureAndStartsOfferingFood()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            behaviour.ChangeState(ReplicatorState.SeekingCreature);

            var withoutTaming = CreateCandidate(world, new Vector3(0.5f, 0f, 0f), addTaming: false);
            var disabledTaming = CreateCandidate(world, new Vector3(1f, 0f, 0f), tamingEnabled: false);
            var domesticated = CreateCandidate(world, new Vector3(2f, 0f, 0f), tamed: true);
            var nearestValid = CreateCandidate(world, new Vector3(3f, 0f, 0f));
            var farValid = CreateCandidate(world, new Vector3(6f, 0f, 0f));
            perception.UpdateDetectedEntities(new[]
            {
                farValid.Id,
                domesticated.Id,
                nearestValid.Id,
                withoutTaming.Id,
                disabledTaming.Id,
            });

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.OfferingFood, behaviour.CurrentState);
            Assert.Equal(nearestValid.Id, behaviour.Target);
            Assert.Equal(0d, behaviour.StateElapsedTime);
        }

        [Fact]
        public void Update_OfferingFood_PlacesFoodAndStartsWaitingForResult()
        {
            var world = new World();
            var replicator = CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            var candidate = CreateCandidate(world, new Vector3(2f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { candidate.Id });
            behaviour.SetTarget(candidate.Id);
            behaviour.ChangeState(ReplicatorState.OfferingFood);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.WaitingForResult, behaviour.CurrentState);
            Assert.Equal(candidate.Id, behaviour.Target);
            Assert.True(behaviour.OfferedFoodId.HasValue);
            Assert.Equal(0d, behaviour.StateElapsedTime);
            Assert.True(world.TryGetEntity(behaviour.OfferedFoodId.Value, out var food));

            var resource = Assert.Single(food.GetComponents<ResourceComponent>());
            Assert.Equal("Food", resource.ResourceType);
            Assert.Equal(20, resource.Quantity);
            var offering = Assert.Single(food.GetComponents<FoodOfferingComponent>());
            Assert.Equal(replicator.Id, offering.ProviderId);
            Assert.True(Vector3.Distance(food.Transform.Position, candidate.Transform.Position) > 1f);
            Assert.Equal(1, world.Events.Count);
        }

        [Fact]
        public void Update_WaitingForResult_DoesNotGenerateMoreFood()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            var candidate = CreateCandidate(world, new Vector3(2f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { candidate.Id });
            behaviour.SetTarget(candidate.Id);
            behaviour.ChangeState(ReplicatorState.OfferingFood);
            var system = new ReplicatorBehaviourSystem();

            system.Update(world, 1d);
            var foodId = behaviour.OfferedFoodId;
            int entityCount = world.EntityCount;

            system.Update(world, 1d);
            system.Update(world, 1d);

            Assert.Equal(ReplicatorState.WaitingForResult, behaviour.CurrentState);
            Assert.Equal(foodId, behaviour.OfferedFoodId);
            Assert.Equal(entityCount, world.EntityCount);
        }

        [Fact]
        public void Update_WaitingForResult_FoodDisappears_EndsAttemptAndAllowsNewAttempt()
        {
            var world = new World();
            var scenario = CreateWaitingScenario(world);
            var firstFoodId = scenario.Behaviour.OfferedFoodId!.Value;
            world.RemoveEntity(scenario.Food);
            scenario.Perception.UpdateDetectedEntities(new[] { scenario.Candidate.Id });
            var system = new ReplicatorBehaviourSystem();

            system.Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, scenario.Behaviour.CurrentState);
            Assert.Null(scenario.Behaviour.Target);
            Assert.Null(scenario.Behaviour.OfferedFoodId);

            system.Update(world, 1d);
            Assert.Equal(ReplicatorState.OfferingFood, scenario.Behaviour.CurrentState);
            Assert.Equal(scenario.Candidate.Id, scenario.Behaviour.Target);

            system.Update(world, 1d);
            Assert.Equal(ReplicatorState.WaitingForResult, scenario.Behaviour.CurrentState);
            Assert.True(scenario.Behaviour.OfferedFoodId.HasValue);
            Assert.NotEqual(firstFoodId, scenario.Behaviour.OfferedFoodId.Value);
            Assert.True(world.TryGetEntity(scenario.Behaviour.OfferedFoodId.Value, out _));
        }

        [Fact]
        public void Update_WaitingForResult_Timeout_EndsAttemptAndClearsIdentifiers()
        {
            var world = new World();
            var scenario = CreateWaitingScenario(world);
            var system = new ReplicatorBehaviourSystem();

            system.Update(world, 9d);
            Assert.Equal(ReplicatorState.WaitingForResult, scenario.Behaviour.CurrentState);
            Assert.Equal(scenario.Candidate.Id, scenario.Behaviour.Target);
            Assert.True(scenario.Behaviour.OfferedFoodId.HasValue);

            system.Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, scenario.Behaviour.CurrentState);
            Assert.Null(scenario.Behaviour.Target);
            Assert.Null(scenario.Behaviour.OfferedFoodId);
        }

        [Fact]
        public void Update_WaitingForResult_InvalidTarget_EndsAttempt()
        {
            var worldRemoved = new World();
            var removedScenario = CreateWaitingScenario(worldRemoved);
            worldRemoved.RemoveEntity(removedScenario.Candidate);
            new ReplicatorBehaviourSystem().Update(worldRemoved, 1d);

            var worldTamed = new World();
            var tamedScenario = CreateWaitingScenario(worldTamed);
            var taming = tamedScenario.Candidate.GetComponents<TamingComponent>()[0];
            var tamerId = Guid.NewGuid();
            taming.IncreaseTrust(tamerId, 100f);
            taming.TryTame(tamerId);
            new ReplicatorBehaviourSystem().Update(worldTamed, 1d);

            var worldUnseen = new World();
            var unseenScenario = CreateWaitingScenario(worldUnseen);
            unseenScenario.Perception.UpdateDetectedEntities(Array.Empty<Guid>());
            new ReplicatorBehaviourSystem().Update(worldUnseen, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, removedScenario.Behaviour.CurrentState);
            Assert.Null(removedScenario.Behaviour.Target);
            Assert.Null(removedScenario.Behaviour.OfferedFoodId);
            Assert.Equal(ReplicatorState.SeekingCreature, tamedScenario.Behaviour.CurrentState);
            Assert.Null(tamedScenario.Behaviour.Target);
            Assert.Null(tamedScenario.Behaviour.OfferedFoodId);
            Assert.Equal(ReplicatorState.SeekingCreature, unseenScenario.Behaviour.CurrentState);
            Assert.Null(unseenScenario.Behaviour.Target);
            Assert.Null(unseenScenario.Behaviour.OfferedFoodId);
        }

        [Fact]
        public void Update_WaitingForResult_TamedByTamingSystem_EndsAttempt()
        {
            var world = new World();
            var scenario = CreateWaitingScenario(world);
            var offering = Assert.Single(scenario.Food.GetComponents<FoodOfferingComponent>());
            var taming = Assert.Single(scenario.Candidate.GetComponents<TamingComponent>());

            new TamingSystem().Handle(
                world,
                new FoodConsumedEvent(scenario.Candidate.Id, scenario.Food.Id, 5, offering.ProviderId));
            Assert.True(taming.IsTamed);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, scenario.Behaviour.CurrentState);
            Assert.Null(scenario.Behaviour.Target);
            Assert.Null(scenario.Behaviour.OfferedFoodId);
        }

        [Fact]
        public void Update_OfferingFood_InvalidTarget_DoesNotPlaceFoodAndReturnsToSeeking()
        {
            var worldRemoved = new World();
            CreateReplicator(worldRemoved, out var removedBehaviour, out var removedKnowledge, out var removedPerception);
            removedKnowledge.LearnPattern(Pattern);
            var removedCandidate = CreateCandidate(worldRemoved, new Vector3(2f, 0f, 0f));
            removedPerception.UpdateDetectedEntities(new[] { removedCandidate.Id });
            removedBehaviour.SetTarget(removedCandidate.Id);
            removedBehaviour.ChangeState(ReplicatorState.OfferingFood);
            worldRemoved.RemoveEntity(removedCandidate);
            new ReplicatorBehaviourSystem().Update(worldRemoved, 1d);

            var worldTamed = new World();
            CreateReplicator(worldTamed, out var tamedBehaviour, out var tamedKnowledge, out var tamedPerception);
            tamedKnowledge.LearnPattern(Pattern);
            var domesticated = CreateCandidate(worldTamed, new Vector3(2f, 0f, 0f), tamed: true);
            tamedPerception.UpdateDetectedEntities(new[] { domesticated.Id });
            tamedBehaviour.SetTarget(domesticated.Id);
            tamedBehaviour.ChangeState(ReplicatorState.OfferingFood);
            new ReplicatorBehaviourSystem().Update(worldTamed, 1d);

            var worldOutOfPerception = new World();
            CreateReplicator(worldOutOfPerception, out var blindBehaviour, out var blindKnowledge, out _);
            blindKnowledge.LearnPattern(Pattern);
            var unseen = CreateCandidate(worldOutOfPerception, new Vector3(2f, 0f, 0f));
            blindBehaviour.SetTarget(unseen.Id);
            blindBehaviour.ChangeState(ReplicatorState.OfferingFood);
            new ReplicatorBehaviourSystem().Update(worldOutOfPerception, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, removedBehaviour.CurrentState);
            Assert.Null(removedBehaviour.Target);
            Assert.Null(removedBehaviour.OfferedFoodId);
            Assert.Equal(1, worldRemoved.EntityCount);

            Assert.Equal(ReplicatorState.SeekingCreature, tamedBehaviour.CurrentState);
            Assert.Null(tamedBehaviour.Target);
            Assert.Null(tamedBehaviour.OfferedFoodId);
            Assert.Equal(2, worldTamed.EntityCount);

            Assert.Equal(ReplicatorState.SeekingCreature, blindBehaviour.CurrentState);
            Assert.Null(blindBehaviour.Target);
            Assert.Null(blindBehaviour.OfferedFoodId);
            Assert.Equal(2, worldOutOfPerception.EntityCount);
        }

        [Fact]
        public void Update_OfferingFood_PlacementRejectedByRestrictions_ReturnsToSeeking()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out var perception);
            knowledge.LearnPattern(Pattern);
            var candidate = CreateCandidate(world, new Vector3(2f, 0f, 0f));
            perception.UpdateDetectedEntities(new[] { candidate.Id });
            var obstacle = new Entity("obstacle", true, new Vector3(3.5f, 0f, 0f));
            world.AddEntity(obstacle);
            behaviour.SetTarget(candidate.Id);
            behaviour.ChangeState(ReplicatorState.OfferingFood);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.SeekingCreature, behaviour.CurrentState);
            Assert.Null(behaviour.Target);
            Assert.Null(behaviour.OfferedFoodId);
            Assert.Equal(3, world.EntityCount);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Update_InactiveReplicator_DoesNotTransition()
        {
            var world = new World();
            CreateReplicator(world, out var behaviour, out var knowledge, out _, active: false);
            knowledge.LearnPattern(Pattern);

            new ReplicatorBehaviourSystem().Update(world, 1d);

            Assert.Equal(ReplicatorState.Observing, behaviour.CurrentState);
            Assert.Equal(0d, behaviour.StateElapsedTime);
        }

        [Fact]
        public void Update_DisabledKnowledgeOrPerception_IsIgnored()
        {
            var worldDisabledKnowledge = new World();
            CreateReplicator(
                worldDisabledKnowledge,
                out var knowledgeBehaviour,
                out var disabledKnowledge,
                out _);
            disabledKnowledge.LearnPattern(Pattern);
            disabledKnowledge.Enabled = false;
            new ReplicatorBehaviourSystem().Update(worldDisabledKnowledge, 1d);

            var worldDisabledPerception = new World();
            CreateReplicator(
                worldDisabledPerception,
                out var perceptionBehaviour,
                out var knowledge,
                out var disabledPerception);
            knowledge.LearnPattern(Pattern);
            perceptionBehaviour.ChangeState(ReplicatorState.SeekingCreature);
            var candidate = CreateCandidate(worldDisabledPerception, new Vector3(2f, 0f, 0f));
            disabledPerception.UpdateDetectedEntities(new[] { candidate.Id });
            disabledPerception.Enabled = false;
            new ReplicatorBehaviourSystem().Update(worldDisabledPerception, 1d);

            Assert.Equal(ReplicatorState.Observing, knowledgeBehaviour.CurrentState);
            Assert.Equal(ReplicatorState.SeekingCreature, perceptionBehaviour.CurrentState);
            Assert.Null(perceptionBehaviour.Target);
        }
    }
}
