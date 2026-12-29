using System;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Mathematics;
using GameCore.Map;
using GameCore.Systems;
using Xunit;

namespace GameCore.Tests.Systems
{
    public class CreatureBehaviourSystemTests
    {
        private const float DefaultDetectionRadius = 10f;

        private static Entity CreateCreature(
            World world,
            Vector3 position,
            float satiety = 100f,
            float detectionRadius = DefaultDetectionRadius)
        {
            var creature = new Entity("creature", true, position);
            creature.AddComponent(new CreatureBehaviourComponent());

            var hunger = new HungerComponent(100f, 1f);
            if (satiety < 100f)
            {
                hunger.ConsumeSatiety(100f - satiety);
            }
            creature.AddComponent(hunger);

            var perception = new PerceptionComponent(detectionRadius, 360f);
            creature.AddComponent(perception);

            world.AddEntity(creature);
            return creature;
        }

        private static Entity CreateResource(
            World world,
            Vector3 position,
            string type = "Food",
            int quantity = 10,
            bool enabled = true,
            bool active = true)
        {
            var resource = new Entity("resource", active, position);
            var component = new ResourceComponent(type, quantity);
            component.Enabled = enabled;
            resource.AddComponent(component);
            world.AddEntity(resource);
            return resource;
        }

        private static PerceptionComponent GetPerception(Entity entity)
        {
            return entity.GetComponents<PerceptionComponent>()[0];
        }

        private static CreatureBehaviourComponent GetBehaviour(Entity entity)
        {
            return entity.GetComponents<CreatureBehaviourComponent>()[0];
        }

        private static (Entity Creature, TamingComponent Taming) CreateTamedCreature(
            World world,
            Vector3 position,
            Entity tamer,
            float satiety = 100f)
        {
            var creature = CreateCreature(world, position, satiety);
            var taming = new TamingComponent();
            creature.AddComponent(taming);
            taming.IncreaseTrust(tamer.Id, 100f);
            taming.TryTame(tamer.Id);
            return (creature, taming);
        }

        [Fact]
        public void Update_SatiatedCreature_RemainsIdle()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 100f);
            var food = CreateResource(world, new Vector3(1f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreatureWithoutDetectedFood_RemainsIdle()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            CreateResource(world, new Vector3(1f, 0f, 0f));

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreatureWithDetectedFood_ChangesToSeekFood()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreatureWithSeveralFoods_SelectsNearestValidFood()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var farFood = CreateResource(world, new Vector3(5f, 0f, 0f));
            var nearFood = CreateResource(world, new Vector3(1f, 0f, 0f));
            var middleFood = CreateResource(world, new Vector3(3f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[]
            {
                farFood.Id,
                middleFood.Id,
                nearFood.Id,
            });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(nearFood.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreature_IgnoresDepletedDisabledUnknownAndOtherTypeResources()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var depleted = CreateResource(world, new Vector3(1f, 0f, 0f), quantity: 0);
            var disabled = CreateResource(world, new Vector3(1f, 0f, 0f), enabled: false);
            var otherType = CreateResource(world, new Vector3(1f, 0f, 0f), type: "Wood");
            var unknownId = Guid.NewGuid();
            var valid = CreateResource(world, new Vector3(5f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[]
            {
                depleted.Id,
                disabled.Id,
                otherType.Id,
                unknownId,
                valid.Id,
            });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(valid.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreature_IgnoresFoodOutsideActionRadius()
        {
            var world = new World();
            var creature = CreateCreature(
                world,
                Vector3.Zero,
                satiety: 0f,
                detectionRadius: 5f);
            var outsideFood = CreateResource(world, new Vector3(6f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { outsideFood.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void Update_HungryCreature_AcceptsFoodOnActionRadiusBoundary()
        {
            var world = new World();
            var creature = CreateCreature(
                world,
                Vector3.Zero,
                satiety: 0f,
                detectionRadius: 5f);
            var boundaryFood = CreateResource(world, new Vector3(5f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { boundaryFood.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(boundaryFood.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_CreatureBecomesSatiated_ReturnsToIdleAndClearsTarget()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(1f, 0f, 0f));
            var perception = GetPerception(creature);
            perception.UpdateDetectedEntities(new[] { food.Id });

            var system = new CreatureBehaviourSystem();
            system.Update(world, 1d);
            Assert.Equal(CreatureState.SeekFood, GetBehaviour(creature).CurrentState);

            var hunger = creature.GetComponents<HungerComponent>().Single();
            hunger.Feed(100f);
            system.Update(world, 1d);

            Assert.Equal(CreatureState.Idle, GetBehaviour(creature).CurrentState);
            Assert.Null(GetBehaviour(creature).TargetId);
        }

        [Fact]
        public void Update_CreatureAt35PercentSatiety_SeeksFood()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 35f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_CreatureAt60PercentSatiety_RemainsIdle()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 60f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
        }

        [Fact]
        public void Update_DetectedEntityThatLeftPerceptionRadius_IsNotSelected()
        {
            var world = new World();
            var creature = CreateCreature(
                world,
                Vector3.Zero,
                satiety: 0f,
                detectionRadius: 5f);
            var food = CreateResource(world, new Vector3(6f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_EntityWithMultipleResources_IsValidIfAnyResourceIsAvailableFood()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);

            var resourceEntity = new Entity("multi-resource", true, new Vector3(2f, 0f, 0f));
            resourceEntity.AddComponent(new ResourceComponent("Wood", 10));
            resourceEntity.AddComponent(new ResourceComponent("Food", 0));
            var disabledFood = new ResourceComponent("Food", 10);
            disabledFood.Enabled = false;
            resourceEntity.AddComponent(disabledFood);
            resourceEntity.AddComponent(new ResourceComponent("Food", 5));
            world.AddEntity(resourceEntity);

            GetPerception(creature).UpdateDetectedEntities(new[] { resourceEntity.Id });

            new CreatureBehaviourSystem().Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(resourceEntity.Id, behaviour.TargetId);
        }

        [Fact]
        public void Update_SeekFood_KeepsTargetEvenIfCloserFoodAppears()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var originalTarget = CreateResource(world, new Vector3(3f, 0f, 4f));
            var closerFood = CreateResource(world, new Vector3(1f, 0f, 0f));
            var perception = GetPerception(creature);
            perception.UpdateDetectedEntities(new[] { originalTarget.Id });
            var system = new CreatureBehaviourSystem();

            system.Update(world, 1d);
            Assert.Equal(originalTarget.Id, GetBehaviour(creature).TargetId);

            perception.UpdateDetectedEntities(new[] { originalTarget.Id, closerFood.Id });
            system.Update(world, 1d);

            var behaviour = GetBehaviour(creature);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(originalTarget.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(
                behaviour.DesiredDirection,
                new Vector3(3f, 0f, 4f).Normalized));
        }

        [Fact]
        public void Update_SeekFood_SetsDirectionTowardTargetWithoutMovingCreature()
        {
            var world = new World();
            var initialPosition = new Vector3(1f, 0f, 2f);
            var creature = CreateCreature(world, initialPosition, satiety: 0f);
            var food = CreateResource(world, new Vector3(4f, 3f, 6f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);

            new CreatureBehaviourSystem().Update(world, 1d);

            var expectedDirection = new Vector3(3f, 3f, 4f).Normalized;
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, expectedDirection));
            Assert.Equal(initialPosition, creature.Transform.Position);
        }

        [Fact]
        public void Update_SeekFood_AtFeedingDistance_ChangesToEatAndClearsDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(1f, 0f, 0f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            behaviour.SetDesiredDirection(Vector3.Forward);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_SeekFood_AtFoodPosition_ChangesToEatWithZeroDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, Vector3.Zero);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_SeekFood_TargetDisappears_ReturnsToIdleAndClearsTargetAndDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(3f, 0f, 0f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            behaviour.SetDesiredDirection(Vector3.Right);
            world.RemoveEntity(food);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_SeekFood_TargetInactive_ReturnsToIdleAndClearsTargetAndDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(3f, 0f, 0f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            behaviour.SetDesiredDirection(Vector3.Right);
            food.Active = false;

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_SeekFood_TargetDepleted_ReturnsToIdleAndClearsTargetAndDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(3f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            behaviour.SetDesiredDirection(Vector3.Right);
            food.GetComponents<ResourceComponent>().Single().Collect(5);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_SeekFood_TargetWithoutAvailableFood_ReturnsToIdleAndClearsTargetAndDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(3f, 0f, 0f), type: "Wood");
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);
            behaviour.SetDesiredDirection(Vector3.Right);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void UpdateEat_ConsumesFoodAndIncreasesSatiety()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, 1d);

            var hunger = creature.GetComponents<HungerComponent>()[0];
            var resource = food.GetComponents<ResourceComponent>()[0];
            Assert.Equal(4, resource.Quantity);
            Assert.Equal(10f, hunger.Satiety);
            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
        }

        [Fact]
        public void UpdateEat_ConsumptionFrequencyIsIndependentOfFps()
        {
            Assert.Equal(RunEatForOneSecond(1), RunEatForOneSecond(10));
            Assert.Equal(RunEatForOneSecond(1), RunEatForOneSecond(60));
            Assert.Equal((9, 10f), RunEatForOneSecond(10));
        }

        [Fact]
        public void UpdateEat_StopsAtSatietyThresholdAndReturnsToIdle()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 75f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
            Assert.Equal(4, food.GetComponents<ResourceComponent>()[0].Quantity);
        }

        [Fact]
        public void UpdateEat_DepletedFood_ReturnsToIdleAndClearsTargetAndDirection()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 1);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);
            behaviour.SetDesiredDirection(Vector3.Forward);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
            Assert.Equal(0, food.GetComponents<ResourceComponent>()[0].Quantity);
            Assert.False(world.TryGetEntity(food.Id, out _));
        }

        [Fact]
        public void UpdateEat_FoodDepletedAndSatietyThresholdReached_RemovesFoodFromWorld()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 75f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 1);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
            Assert.False(world.TryGetEntity(food.Id, out _));
        }

        [Fact]
        public void UpdateEat_TwoCreaturesConsumeSameResource_QuantityNeverGoesNegative()
        {
            var world = new World();
            var creatureA = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var creatureB = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 3);
            var behaviourA = GetBehaviour(creatureA);
            var behaviourB = GetBehaviour(creatureB);
            behaviourA.SetTarget(food.Id);
            behaviourA.ChangeState(CreatureState.Eat);
            behaviourB.SetTarget(food.Id);
            behaviourB.ChangeState(CreatureState.Eat);
            var system = new CreatureBehaviourSystem();

            system.Update(world, 1d);
            Assert.Equal(1, food.GetComponents<ResourceComponent>()[0].Quantity);

            system.Update(world, 1d);

            var resource = food.GetComponents<ResourceComponent>()[0];
            Assert.Equal(0, resource.Quantity);
            Assert.True(resource.Quantity >= 0);
            Assert.False(world.TryGetEntity(food.Id, out _));
            Assert.Equal(CreatureState.Idle, behaviourA.CurrentState);
            Assert.Equal(CreatureState.Idle, behaviourB.CurrentState);
        }

        [Fact]
        public void UpdateEat_FoodMovesAway_ReturnsToSeekFood()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);
            food.Transform.Position = new Vector3(0f, 0f, 3f);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Forward));
            Assert.Equal(5, food.GetComponents<ResourceComponent>()[0].Quantity);
        }

        [Fact]
        public void Update_SeekFoodBetween40And80Percent_DoesNotReturnToIdle()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 45f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.SeekFood);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_SeekFoodBetween40And80Percent_WhenTargetAvailable_DoesNotAbortAfterEating()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 45f);
            var food = CreateResource(world, new Vector3(3f, 0f, 0f));
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);
            var system = new CreatureBehaviourSystem();

            system.Update(world, 1d);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);

            system.Update(world, 1d);
            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
        }

        [Fact]
        public void UpdateEat_DepletedFirstFoodResource_ContinuesWithAnotherAvailableFoodResource()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = new Entity("multi-food", true, new Vector3(0.5f, 0f, 0f));
            food.AddComponent(new ResourceComponent("Food", 1));
            food.AddComponent(new ResourceComponent("Food", 2));
            world.AddEntity(food);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);
            var system = new CreatureBehaviourSystem();

            system.Update(world, 1d);

            var resources = food.GetComponents<ResourceComponent>();
            Assert.Equal(0, resources[0].Quantity);
            Assert.Equal(2, resources[1].Quantity);
            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.True(world.TryGetEntity(food.Id, out _));

            system.Update(world, 1d);

            resources = food.GetComponents<ResourceComponent>();
            Assert.Equal(0, resources[0].Quantity);
            Assert.Equal(1, resources[1].Quantity);
            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
            Assert.True(world.TryGetEntity(food.Id, out _));
        }

        [Fact]
        public void Update_DuplicateBehaviourComponents_OnlyOneIsEvaluated()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var secondBehaviour = new CreatureBehaviourComponent();
            secondBehaviour.SetTarget(Guid.NewGuid());
            secondBehaviour.ChangeState(CreatureState.Eat);
            creature.AddComponent(secondBehaviour);

            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var firstBehaviour = GetBehaviour(creature);
            firstBehaviour.SetTarget(food.Id);
            firstBehaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(4, food.GetComponents<ResourceComponent>()[0].Quantity);
            Assert.Equal(CreatureState.Eat, firstBehaviour.CurrentState);
            Assert.Equal(CreatureState.Eat, secondBehaviour.CurrentState);
        }

        [Theory]
        [InlineData(0d)]
        [InlineData(-1d)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        public void Update_InvalidDeltaTime_DoesNotEvaluateOrConsume(double deltaTime)
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, deltaTime);

            Assert.Equal(CreatureState.Eat, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.Equal(5, food.GetComponents<ResourceComponent>()[0].Quantity);
            Assert.Equal(0f, creature.GetComponents<HungerComponent>()[0].Satiety);
        }

        [Fact]
        public void UpdateEat_SatietyNeverExceedsMaximum()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 75f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 5);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            new CreatureBehaviourSystem().Update(world, 10d);

            var hunger = creature.GetComponents<HungerComponent>()[0];
            Assert.True(hunger.Satiety <= hunger.MaxSatiety);
            Assert.Equal(100f, hunger.MaxSatiety);
        }

        [Fact]
        public void Update_WildCreatureNearEntity_RemainsIdle()
        {
            var world = new World();
            var other = new Entity("other", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(other);
            var creature = CreateCreature(world, Vector3.Zero, satiety: 100f);
            var behaviour = GetBehaviour(creature);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_DomesticatedCreatureAtSixMeters_TransitionsToFollow()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Follow, behaviour.CurrentState);
            Assert.Equal(tamer.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_DomesticatedCreatureWithinFollowStartDistance_RemainsIdle()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(3f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_FollowAtThreeMeters_RemainsInFollow()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(3f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);
            behaviour.ChangeState(CreatureState.Follow);
            behaviour.SetTarget(Guid.NewGuid());

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Follow, behaviour.CurrentState);
            Assert.Equal(tamer.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_FollowAtOneMeter_ReturnsToIdleAndClearsMovement()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(1f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);
            behaviour.ChangeState(CreatureState.Follow);
            behaviour.SetTarget(tamer.Id);
            behaviour.SetDesiredDirection(Vector3.Forward);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_DomesticatedHungryCreatureWithNearbyFood_TransitionsToSeekFood()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer, satiety: 0f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });
            var behaviour = GetBehaviour(creature);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_Follow_HungryWithNearbyFood_TransitionsToSeekFood()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer, satiety: 0f);
            var food = CreateResource(world, new Vector3(2f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });
            var behaviour = GetBehaviour(creature);
            behaviour.ChangeState(CreatureState.Follow);
            behaviour.SetTarget(tamer.Id);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_DomesticatedHungryWithoutFood_FollowsTamer()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer, satiety: 0f);
            var behaviour = GetBehaviour(creature);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Follow, behaviour.CurrentState);
            Assert.Equal(tamer.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_Follow_TamerRemoved_ReturnsToIdleAndClearsMovement()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);
            behaviour.ChangeState(CreatureState.Follow);
            behaviour.SetTarget(tamer.Id);
            behaviour.SetDesiredDirection(Vector3.Right);
            world.RemoveEntity(tamer);

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Fact]
        public void Update_Follow_TamerInactive_ReturnsToIdleAndClearsMovement()
        {
            var world = new World();
            var tamer = new Entity("player", true, new Vector3(6f, 0f, 0f));
            world.AddEntity(tamer);
            var (creature, _) = CreateTamedCreature(world, Vector3.Zero, tamer);
            var behaviour = GetBehaviour(creature);
            behaviour.ChangeState(CreatureState.Follow);
            behaviour.SetTarget(tamer.Id);
            behaviour.SetDesiredDirection(Vector3.Right);
            tamer.Active = false;

            new CreatureBehaviourSystem().Update(world, 1d);

            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Constructor_InvalidFeedingDistance_Throws(float feedingDistance)
        {
            Assert.Throws<ArgumentException>(() => new CreatureBehaviourSystem(feedingDistance));
        }

        private static (CreatureState State, Vector3 Direction) RunWanderCycle(
            int steps,
            double totalTime,
            int seed)
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 100f);
            var behaviour = GetBehaviour(creature);
            var system = new CreatureBehaviourSystem(1f, new Random(seed));
            double deltaTime = totalTime / steps;

            for (int i = 0; i < steps; i++)
            {
                system.Update(world, deltaTime);
            }

            return (behaviour.CurrentState, behaviour.DesiredDirection);
        }

        private static (int Quantity, float Satiety) RunEatForOneSecond(int steps)
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 10);
            var behaviour = GetBehaviour(creature);
            behaviour.SetTarget(food.Id);
            behaviour.ChangeState(CreatureState.Eat);

            var system = new CreatureBehaviourSystem();
            double deltaTime = 1d / steps;
            for (int i = 0; i < steps; i++)
            {
                system.Update(world, deltaTime);
            }

            return (
                food.GetComponents<ResourceComponent>()[0].Quantity,
                creature.GetComponents<HungerComponent>()[0].Satiety);
        }

        [Fact]
        public void Update_RemovingConsumedFoodDuringIteration_DoesNotThrow()
        {
            var world = new World();
            var food = CreateResource(world, new Vector3(0.5f, 0f, 0f), quantity: 1);
            var creatureA = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var creatureB = CreateCreature(world, new Vector3(0.5f, 0f, 0f), satiety: 0f);
            var behaviourA = GetBehaviour(creatureA);
            var behaviourB = GetBehaviour(creatureB);
            behaviourA.SetTarget(food.Id);
            behaviourA.ChangeState(CreatureState.Eat);
            behaviourB.SetTarget(food.Id);
            behaviourB.ChangeState(CreatureState.Eat);

            var exception = Record.Exception(
                () => new CreatureBehaviourSystem().Update(world, 1d));

            Assert.Null(exception);
            Assert.False(world.TryGetEntity(food.Id, out _));
            Assert.Equal(CreatureState.Idle, behaviourA.CurrentState);
            Assert.Equal(CreatureState.Idle, behaviourB.CurrentState);
        }

        [Fact]
        public void Update_IdleWithoutObjective_TransitionsToWanderAfterTwoSeconds()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 100f);
            var behaviour = GetBehaviour(creature);
            var system = new CreatureBehaviourSystem(1f, new Random(123));

            system.Update(world, 1d);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);

            system.Update(world, 1d);
            Assert.Equal(CreatureState.Wander, behaviour.CurrentState);
            Assert.Null(behaviour.TargetId);
            Assert.Equal(0f, behaviour.DesiredDirection.Y);
            Assert.InRange(behaviour.DesiredDirection.Magnitude, 0.999f, 1.001f);
        }

        [Fact]
        public void Update_Wander_MaintainsDirectionAndReturnsToIdleAfterFourSeconds()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 100f);
            var behaviour = GetBehaviour(creature);
            var system = new CreatureBehaviourSystem(1f, new Random(321));

            system.Update(world, 2d);
            Assert.Equal(CreatureState.Wander, behaviour.CurrentState);
            var explorationDirection = behaviour.DesiredDirection;

            for (int i = 0; i < 3; i++)
            {
                system.Update(world, 1d);
                Assert.Equal(CreatureState.Wander, behaviour.CurrentState);
                Assert.Equal(explorationDirection, behaviour.DesiredDirection);
            }

            system.Update(world, 1d);
            Assert.Equal(CreatureState.Idle, behaviour.CurrentState);
            Assert.Equal(Vector3.Zero, behaviour.DesiredDirection);

            system.Update(world, 2d);
            Assert.Equal(CreatureState.Wander, behaviour.CurrentState);
        }

        [Fact]
        public void Update_IdleWanderTransitions_AreIndependentOfFps()
        {
            var at30Fps = RunWanderCycle(30, 3.0, 42);
            var at60Fps = RunWanderCycle(180, 3.0, 42);
            var at120Fps = RunWanderCycle(360, 3.0, 42);

            Assert.Equal(CreatureState.Wander, at30Fps.State);
            Assert.Equal(at30Fps.State, at60Fps.State);
            Assert.Equal(at30Fps.State, at120Fps.State);
            Assert.True(Vector3.Approximately(at30Fps.Direction, at60Fps.Direction));
            Assert.True(Vector3.Approximately(at30Fps.Direction, at120Fps.Direction));

            var fullCycle30Fps = RunWanderCycle(30, 6.5, 42);
            var fullCycle60Fps = RunWanderCycle(180, 6.5, 42);
            var fullCycle120Fps = RunWanderCycle(360, 6.5, 42);

            Assert.Equal(CreatureState.Idle, fullCycle30Fps.State);
            Assert.Equal(fullCycle30Fps.State, fullCycle60Fps.State);
            Assert.Equal(fullCycle30Fps.State, fullCycle120Fps.State);
            Assert.Equal(Vector3.Zero, fullCycle30Fps.Direction);
        }

        [Fact]
        public void Update_Wander_HungryCreatureDetectsFood_InterruptsExploration()
        {
            var world = new World();
            var creature = CreateCreature(world, Vector3.Zero, satiety: 0f);
            var behaviour = GetBehaviour(creature);
            var system = new CreatureBehaviourSystem(1f, new Random(7));

            system.Update(world, 2d);
            Assert.Equal(CreatureState.Wander, behaviour.CurrentState);

            var food = CreateResource(world, new Vector3(3f, 0f, 0f));
            GetPerception(creature).UpdateDetectedEntities(new[] { food.Id });
            system.Update(world, 0.1d);

            Assert.Equal(CreatureState.SeekFood, behaviour.CurrentState);
            Assert.Equal(food.Id, behaviour.TargetId);
            Assert.True(Vector3.Approximately(behaviour.DesiredDirection, Vector3.Right));
        }

        [Fact]
        public void Update_NullWorld_ThrowsArgumentNullException()
        {
            var system = new CreatureBehaviourSystem();

            Assert.Throws<ArgumentNullException>(() => system.Update(null!, 1d));
        }
    }
}
