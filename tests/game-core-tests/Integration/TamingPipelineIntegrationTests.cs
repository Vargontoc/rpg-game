using System.Collections.Generic;
using System.Linq;
using GameCore.Actions;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;
using GameCore.Mathematics;
using GameCore.Systems;
using Xunit;

namespace GameCore.Tests.Integration
{
    public class TamingPipelineIntegrationTests
    {
        private sealed class RecordingHandler : IWorldEventHandler
        {
            public List<IWorldEvent> Received { get; } = new();

            public void Handle(World world, IWorldEvent e)
            {
                Received.Add(e);
            }
        }

        [Fact]
        public void PlaceFood_FeedConsumeAndTame_FlowsThroughSimulationInfrastructure()
        {
            const int placedQuantity = 2000;
            const int maxUpdates = 5000;
            var world = new World();
            var simulation = new Simulation(world);
            simulation.AddSystem(new HungerSystem());
            simulation.AddSystem(new PerceptionSystem());
            simulation.AddSystem(new CreatureBehaviourSystem(feedingDistance: 2f));
            simulation.AddHandler(new TamingSystem());
            var recorder = new RecordingHandler();
            simulation.AddHandler(recorder);

            var player = new Entity("player", true, new Vector3(10f, 0f, 0f));
            world.AddEntity(player);

            var creature = new Entity("creature", true, Vector3.Zero);
            var hunger = new HungerComponent(100f, 50f);
            hunger.ConsumeSatiety(75f);
            creature.AddComponent(hunger);
            creature.AddComponent(new PerceptionComponent(10f, 360f));
            var taming = new TamingComponent();
            creature.AddComponent(taming);
            var behaviour = new CreatureBehaviourComponent();
            creature.AddComponent(behaviour);
            world.AddEntity(creature);

            var action = new PlaceFoodAction();
            var placed = action.TryExecute(
                world,
                player.Id,
                new Vector3(1.5f, 0f, 0f),
                placedQuantity,
                out var food);

            Assert.True(placed);
            Assert.NotNull(food);
            var offering = Assert.Single(food!.GetComponents<FoodOfferingComponent>());
            Assert.Equal(player.Id, offering.ProviderId);
            var resource = Assert.Single(food.GetComponents<ResourceComponent>());
            Assert.Equal("Food", resource.ResourceType);
            Assert.Equal(placedQuantity, resource.Quantity);

            int updates = 0;
            while (!taming.IsTamed && updates < maxUpdates)
            {
                simulation.Update(1d);
                updates++;
            }

            Assert.True(taming.IsTamed, $"La criatura no se domesticó tras {updates} actualizaciones.");
            Assert.Equal(100f, taming.GetTrust(player.Id));
            Assert.Equal(player.Id, taming.TamerId);

            // Permite procesar el CreatureTamedEvent pendiente y comprobar que no se duplica.
            simulation.Update(1d);
            simulation.Update(1d);

            var foodPlacedEvents = recorder.Received.OfType<FoodPlacedEvent>().ToList();
            var foodConsumedEvents = recorder.Received.OfType<FoodConsumedEvent>().ToList();
            var tamedEvents = recorder.Received.OfType<CreatureTamedEvent>().ToList();

            Assert.Single(foodPlacedEvents);
            Assert.NotEmpty(foodConsumedEvents);
            Assert.All(foodConsumedEvents, consumed =>
            {
                Assert.Equal(creature.Id, consumed.ConsumerId);
                Assert.Equal(food.Id, consumed.FoodEntityId);
                Assert.Equal(1, consumed.Quantity);
                Assert.Equal(player.Id, consumed.ProviderId!.Value);
            });
            Assert.Equal(placedQuantity - foodConsumedEvents.Count, resource.Quantity);

            var tamed = Assert.Single(tamedEvents);
            Assert.Equal(creature.Id, tamed.CreatureId);
            Assert.Equal(player.Id, tamed.TamerId);
            Assert.Equal(0, world.Events.Count);
        }
    }
}
