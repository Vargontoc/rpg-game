using System;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Mathematics;
using GameCore.Map;
using Xunit;
using NumericsQuaternion = System.Numerics.Quaternion;
using NumericsVector3 = System.Numerics.Vector3;

namespace GameCore.Tests.Handlers
{
    public class FoodPlacedEventHandlerTests
    {
        private sealed class OtherEvent : IWorldEvent
        {
        }

        private static Entity CreateHungryEntity(string name, Vector3 position, bool active = true)
        {
            var entity = new Entity(name, active, position);
            entity.AddComponent(new HungerComponent(100f, 1f));
            return entity;
        }

        private static FoodPlacedEvent CreateFoodEvent(Guid source, Vector3 position)
        {
            return new FoodPlacedEvent(source, Guid.NewGuid(), position);
        }

        [Fact]
        public void Handle_CreatureInsideRadius_RotatesTowardFood()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f));
            world.AddEntity(source);
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.True(Vector3.Approximately(creature.Transform.Forward, -Vector3.Forward));
        }

        [Fact]
        public void Handle_CreatureOutsideRadius_KeepsRotation()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f));
            var originalRotation = NumericsQuaternion.CreateFromAxisAngle(
                NumericsVector3.UnitY,
                MathF.PI / 4f);
            creature.Transform.Rotation = originalRotation;
            world.AddEntity(source);
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(2f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.Equal(originalRotation, creature.Transform.Rotation);
        }

        [Fact]
        public void Handle_CreatureAtRadiusBoundary_RotatesTowardFood()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f));
            world.AddEntity(source);
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(3f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.True(Vector3.Approximately(creature.Transform.Forward, -Vector3.Forward));
        }

        [Fact]
        public void Handle_InactiveCreature_DoesNotReact()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f), active: false);
            var originalRotation = creature.Transform.Rotation;
            world.AddEntity(source);
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.Equal(originalRotation, creature.Transform.Rotation);
        }

        [Fact]
        public void Handle_DisabledHungerComponent_DoesNotReact()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f));
            creature.GetComponents<HungerComponent>()[0].Enabled = false;
            var originalRotation = creature.Transform.Rotation;
            world.AddEntity(source);
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.Equal(originalRotation, creature.Transform.Rotation);
        }

        [Fact]
        public void Handle_EntityWithoutHungerComponent_DoesNotReact()
        {
            var world = new World();
            var source = new Entity("source", true, new Vector3(10f, 0f, 10f));
            var entity = new Entity("entity", true, new Vector3(0f, 0f, 3f));
            var originalRotation = entity.Transform.Rotation;
            world.AddEntity(source);
            world.AddEntity(entity);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.Equal(originalRotation, entity.Transform.Rotation);
        }

        [Fact]
        public void Handle_PublisherEntity_DoesNotReact()
        {
            var world = new World();
            var source = CreateHungryEntity("source", new Vector3(0f, 0f, 1f));
            var originalRotation = source.Transform.Rotation;
            world.AddEntity(source);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, CreateFoodEvent(source.Id, Vector3.Zero));

            Assert.Equal(originalRotation, source.Transform.Rotation);
        }

        [Fact]
        public void Handle_OtherEventType_IsIgnored()
        {
            var world = new World();
            var creature = CreateHungryEntity("creature", new Vector3(0f, 0f, 3f));
            var originalRotation = creature.Transform.Rotation;
            world.AddEntity(creature);
            var handler = new FoodPlacedEventHandler(5f);

            handler.Handle(world, new OtherEvent());

            Assert.Equal(originalRotation, creature.Transform.Rotation);
        }

        [Theory]
        [InlineData(-1f)]
        [InlineData(float.NaN)]
        [InlineData(float.PositiveInfinity)]
        public void Constructor_InvalidReactionRadius_Throws(float reactionRadius)
        {
            Assert.Throws<ArgumentException>(() => new FoodPlacedEventHandler(reactionRadius));
        }
    }
}
