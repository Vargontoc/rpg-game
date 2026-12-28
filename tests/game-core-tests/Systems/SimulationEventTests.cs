using System;
using System.Collections.Generic;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;
using GameCore.Systems;
using Xunit;

namespace GameCore.Tests.Systems
{
    public class SimulationEventTests
    {
        private sealed class TestWorldEvent : IWorldEvent
        {
            public TestWorldEvent(string name)
            {
                Name = name;
            }

            public string Name { get; }
        }

        private sealed class RecordingHandler : IWorldEventHandler
        {
            private readonly Action<World, IWorldEvent>? _onHandle;

            public RecordingHandler(Action<World, IWorldEvent>? onHandle = null)
            {
                _onHandle = onHandle;
            }

            public List<IWorldEvent> Received { get; } = new();

            public void Handle(World world, IWorldEvent e)
            {
                Received.Add(e);
                _onHandle?.Invoke(world, e);
            }
        }

        private sealed class RecordingSystem : ISimulationSystem
        {
            private readonly List<string> _order;
            private readonly Action<World>? _onUpdate;

            public RecordingSystem(List<string> order, Action<World>? onUpdate = null)
            {
                _order = order;
                _onUpdate = onUpdate;
            }

            public void Update(World world, double deltaTime)
            {
                _order.Add("system");
                _onUpdate?.Invoke(world);
            }
        }

        private sealed class ThrowingHandler : IWorldEventHandler
        {
            public void Handle(World world, IWorldEvent e)
            {
                throw new InvalidOperationException("handler failure");
            }
        }

        [Fact]
        public void Update_DeliversPublishedEventToHandler()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var worldEvent = new TestWorldEvent("event");
            var handler = new RecordingHandler();
            world.Events.Publish(worldEvent);
            simulation.AddHandler(handler);

            simulation.Update(1d);

            Assert.Same(worldEvent, Assert.Single(handler.Received));
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Update_DeliversSameEventToMultipleHandlers()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var worldEvent = new TestWorldEvent("event");
            var first = new RecordingHandler();
            var second = new RecordingHandler();
            world.Events.Publish(worldEvent);
            simulation.AddHandler(first);
            simulation.AddHandler(second);

            simulation.Update(1d);

            Assert.Same(worldEvent, Assert.Single(first.Received));
            Assert.Same(worldEvent, Assert.Single(second.Received));
        }

        [Fact]
        public void Update_ProcessesEventsInFifoOrder()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var first = new TestWorldEvent("first");
            var second = new TestWorldEvent("second");
            var third = new TestWorldEvent("third");
            var handler = new RecordingHandler();
            world.Events.Publish(first);
            world.Events.Publish(second);
            world.Events.Publish(third);
            simulation.AddHandler(handler);

            simulation.Update(1d);

            Assert.Equal(new IWorldEvent[] { first, second, third }, handler.Received);
        }

        [Fact]
        public void AddHandler_SameInstanceTwice_RegistersOnlyOnce()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var handler = new RecordingHandler();
            simulation.AddHandler(handler);
            simulation.AddHandler(handler);
            world.Events.Publish(new TestWorldEvent("event"));

            simulation.Update(1d);

            Assert.Single(handler.Received);
        }

        [Fact]
        public void SecondUpdate_DoesNotRedeliverConsumedEvents()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var worldEvent = new TestWorldEvent("event");
            var handler = new RecordingHandler();
            world.Events.Publish(worldEvent);
            simulation.AddHandler(handler);

            simulation.Update(1d);
            simulation.Update(1d);

            Assert.Single(handler.Received);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void EventPublishedByHandler_IsProcessedNextCycle()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var first = new TestWorldEvent("first");
            var second = new TestWorldEvent("second");
            var handler = new RecordingHandler((currentWorld, worldEvent) =>
            {
                if (ReferenceEquals(worldEvent, first))
                {
                    currentWorld.Events.Publish(second);
                }
            });
            world.Events.Publish(first);
            simulation.AddHandler(handler);

            simulation.Update(1d);
            Assert.Same(first, Assert.Single(handler.Received));
            Assert.Equal(1, world.Events.Count);

            simulation.Update(1d);
            Assert.Equal(new IWorldEvent[] { first, second }, handler.Received);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void Update_RunsSystemsBeforeProcessingEvents()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var order = new List<string>();
            simulation.AddSystem(new RecordingSystem(order));
            simulation.AddHandler(new RecordingHandler((_, _) => order.Add("handler")));
            world.Events.Publish(new TestWorldEvent("event"));

            simulation.Update(1d);

            Assert.Equal(new[] { "system", "handler" }, order);
        }

        [Theory]
        [InlineData(0d)]
        [InlineData(-1d)]
        [InlineData(double.NaN)]
        [InlineData(double.PositiveInfinity)]
        [InlineData(double.NegativeInfinity)]
        public void Update_InvalidDeltaTime_DoesNotProcessEventsOrSystems(double deltaTime)
        {
            var world = new World();
            var simulation = new Simulation(world);
            var order = new List<string>();
            var handler = new RecordingHandler();
            simulation.AddSystem(new RecordingSystem(order));
            simulation.AddHandler(handler);
            world.Events.Publish(new TestWorldEvent("event"));

            simulation.Update(deltaTime);

            Assert.Empty(handler.Received);
            Assert.Empty(order);
            Assert.Equal(1, world.Events.Count);
        }

        [Fact]
        public void EventPublishedWithoutHandlers_IsKeptUntilHandlerIsRegistered()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var worldEvent = new TestWorldEvent("event");
            var handler = new RecordingHandler();
            world.Events.Publish(worldEvent);

            simulation.Update(1d);
            Assert.Equal(1, world.Events.Count);

            simulation.AddHandler(handler);
            simulation.Update(1d);

            Assert.Same(worldEvent, Assert.Single(handler.Received));
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void HandlerException_DoesNotPreventRemainingHandlersFromReceivingEvents()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var first = new TestWorldEvent("first");
            var second = new TestWorldEvent("second");
            var throwing = new ThrowingHandler();
            var recording = new RecordingHandler();
            int failedCount = 0;
            simulation.HandlerFailed += (_, _, _) => failedCount++;
            simulation.AddHandler(throwing);
            simulation.AddHandler(recording);
            world.Events.Publish(first);
            world.Events.Publish(second);

            var exception = Record.Exception(() => simulation.Update(1d));

            Assert.Null(exception);
            Assert.Equal(2, failedCount);
            Assert.Equal(new IWorldEvent[] { first, second }, recording.Received);
            Assert.Equal(0, world.Events.Count);
        }

        [Fact]
        public void AddHandlerDuringEventProcessing_DoesNotThrowAndAppliesNextCycle()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var first = new TestWorldEvent("first");
            var second = new TestWorldEvent("second");
            var addedLater = new RecordingHandler();
            var addingHandler = new RecordingHandler((currentWorld, _) =>
            {
                simulation.AddHandler(addedLater);
            });
            simulation.AddHandler(addingHandler);
            world.Events.Publish(first);

            var exception = Record.Exception(() => simulation.Update(1d));

            Assert.Null(exception);
            Assert.Same(first, Assert.Single(addingHandler.Received));
            Assert.Empty(addedLater.Received);

            world.Events.Publish(second);
            simulation.Update(1d);

            Assert.Equal(new IWorldEvent[] { first, second }, addingHandler.Received);
            Assert.Same(second, Assert.Single(addedLater.Received));
        }

        [Fact]
        public void RemoveHandler_StopsDeliveringEventsToThatInstance()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var removed = new RecordingHandler();
            var kept = new RecordingHandler();
            simulation.AddHandler(removed);
            simulation.AddHandler(kept);
            simulation.RemoveHandler(removed);
            world.Events.Publish(new TestWorldEvent("event"));

            simulation.Update(1d);

            Assert.Empty(removed.Received);
            Assert.Single(kept.Received);
        }

        [Fact]
        public void ClearHandlers_StopsDeliveringEventsAndKeepsQueue()
        {
            var world = new World();
            var simulation = new Simulation(world);
            var handler = new RecordingHandler();
            simulation.AddHandler(handler);
            simulation.ClearHandlers();
            world.Events.Publish(new TestWorldEvent("event"));

            simulation.Update(1d);

            Assert.Empty(handler.Received);
            Assert.Equal(1, world.Events.Count);
        }
    }
}
