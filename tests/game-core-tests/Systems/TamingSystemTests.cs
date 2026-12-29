using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;
using GameCore.Systems;
using Xunit;

namespace GameCore.Tests.Systems
{
    public class TamingSystemTests
    {
        private sealed class OtherEvent : IWorldEvent
        {
        }

        private sealed class RecordingHandler : IWorldEventHandler
        {
            public List<IWorldEvent> Received { get; } = new();

            public void Handle(World world, IWorldEvent e)
            {
                Received.Add(e);
            }
        }

        private static (World World, Entity Provider, Entity Creature, TamingComponent Taming) CreateTamingScenario()
        {
            var world = new World();
            var provider = new Entity("player");
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            creature.AddComponent(taming);
            world.AddEntity(provider);
            world.AddEntity(creature);
            return (world, provider, creature, taming);
        }

        [Fact]
        public void Handle_OtherEvent_IsIgnored()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            var system = new TamingSystem();

            system.Handle(world, new OtherEvent());

            Assert.Equal(0f, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_WildFood_DoesNotIncreaseTrust()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            var system = new TamingSystem();
            var wildFood = new FoodConsumedEvent(creature.Id, Guid.NewGuid(), quantity: 1000);

            system.Handle(world, wildFood);

            Assert.Equal(0f, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
            Assert.Null(taming.TamerId);
            Assert.Equal(0, world.Events.Count);
        }

        [Theory]
        [InlineData(1, 20f)]
        [InlineData(2, 40f)]
        [InlineData(3, 60f)]
        public void Handle_ValidProvider_IncreasesTrustProportionallyToConsumedQuantity(
            int quantity,
            float expectedTrust)
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            var system = new TamingSystem();
            var consumed = new FoodConsumedEvent(creature.Id, Guid.NewGuid(), quantity, provider.Id);

            system.Handle(world, consumed);

            Assert.Equal(expectedTrust, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_MultipleConsumptions_AccumulatesTrust()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            var system = new TamingSystem();

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1, provider.Id));
            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 2, provider.Id));

            Assert.Equal(60f, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
        }

        [Fact]
        public void Handle_UnknownProvider_IsIgnored()
        {
            var world = new World();
            var creature = new Entity("creature");
            var taming = new TamingComponent();
            creature.AddComponent(taming);
            world.AddEntity(creature);
            var system = new TamingSystem();
            var unknownProviderId = Guid.NewGuid();

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1000, unknownProviderId));

            Assert.Equal(0f, taming.GetTrust(unknownProviderId));
            Assert.False(taming.IsTamed);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_InactiveProvider_IsIgnored()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            provider.Active = false;
            var system = new TamingSystem();

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1000, provider.Id));

            Assert.Equal(0f, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_CreatureWithoutTamingComponent_IsIgnored()
        {
            var world = new World();
            var provider = new Entity("player");
            var creature = new Entity("creature");
            world.AddEntity(provider);
            world.AddEntity(creature);
            var system = new TamingSystem();

            var exception = Record.Exception(
                () => system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1000, provider.Id)));

            Assert.Null(exception);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_DisabledTamingComponent_IsIgnored()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            taming.Enabled = false;
            var system = new TamingSystem();

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1000, provider.Id));

            Assert.Equal(0f, taming.GetTrust(provider.Id));
            Assert.False(taming.IsTamed);
            Assert.Null(taming.TamerId);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Handle_ReachingThreshold_SetsTamerAndPublishesTamedEventOnce()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            taming.IncreaseTrust(provider.Id, 90f);
            var system = new TamingSystem();

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1, provider.Id));

            Assert.Equal(100f, taming.GetTrust(provider.Id));
            Assert.True(taming.IsTamed);
            Assert.Equal(provider.Id, taming.TamerId);
            Assert.Equal(1, world.Events.Count);

            system.Handle(world, new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1, provider.Id));

            Assert.Equal(100f, taming.GetTrust(provider.Id));
            Assert.Equal(provider.Id, taming.TamerId);
            Assert.Equal(1, world.Events.Count);

            var simulation = new Simulation(world);
            var recording = new RecordingHandler();
            simulation.AddHandler(recording);
            simulation.Update(1d);

            var tamed = Assert.IsType<CreatureTamedEvent>(Assert.Single(recording.Received));
            Assert.Equal(creature.Id, tamed.CreatureId);
            Assert.Equal(provider.Id, tamed.TamerId);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Simulation_TamingHandler_DoesNotPreventOtherHandlersFromWorking()
        {
            var (world, provider, creature, taming) = CreateTamingScenario();
            taming.IncreaseTrust(provider.Id, 90f);
            var simulation = new Simulation(world);
            var recording = new RecordingHandler();
            simulation.AddHandler(new TamingSystem());
            simulation.AddHandler(recording);
            var consumed = new FoodConsumedEvent(creature.Id, Guid.NewGuid(), 1, provider.Id);
            world.Events.Publish(consumed);

            simulation.Update(1d);

            Assert.True(taming.IsTamed);
            Assert.Equal(provider.Id, taming.TamerId);
            Assert.Same(consumed, Assert.Single(recording.Received));
            Assert.Equal(1, world.Events.Count);

            simulation.Update(1d);

            Assert.Equal(2, recording.Received.Count);
            Assert.Single(recording.Received.OfType<CreatureTamedEvent>());
            Assert.Equal(0, world.Events.Count);
        }
    }
}
