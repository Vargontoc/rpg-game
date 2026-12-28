using System;
using GameCore.Events;
using GameCore.Map;
using Xunit;

namespace GameCore.Tests.Events
{
    public class WorldEventQueueTests
    {
        private sealed class TestWorldEvent : IWorldEvent
        {
        }

        [Fact]
        public void Publish_IncreasesCount()
        {
            var queue = new WorldEventQueue();
            var first = new TestWorldEvent();
            var second = new TestWorldEvent();

            queue.Publish(first);
            Assert.Equal(1, queue.Count);

            queue.Publish(second);
            Assert.Equal(2, queue.Count);
        }

        [Fact]
        public void TryDequeue_WhenNotEmpty_RemovesEventAndReducesCount()
        {
            var queue = new WorldEventQueue();
            var worldEvent = new TestWorldEvent();
            queue.Publish(worldEvent);

            var dequeued = queue.TryDequeue(out var result);

            Assert.True(dequeued);
            Assert.Same(worldEvent, result);
            Assert.Equal(0, queue.Count);
        }

        [Fact]
        public void TryDequeue_ReturnsEventsInFifoOrder()
        {
            var queue = new WorldEventQueue();
            var first = new TestWorldEvent();
            var second = new TestWorldEvent();
            var third = new TestWorldEvent();
            queue.Publish(first);
            queue.Publish(second);
            queue.Publish(third);

            Assert.True(queue.TryDequeue(out var dequeuedFirst));
            Assert.True(queue.TryDequeue(out var dequeuedSecond));
            Assert.True(queue.TryDequeue(out var dequeuedThird));

            Assert.Same(first, dequeuedFirst);
            Assert.Same(second, dequeuedSecond);
            Assert.Same(third, dequeuedThird);
        }

        [Fact]
        public void TryDequeue_WhenEmpty_ReturnsFalseAndNull()
        {
            var queue = new WorldEventQueue();

            var dequeued = queue.TryDequeue(out var result);

            Assert.False(dequeued);
            Assert.Null(result);
            Assert.Equal(0, queue.Count);
        }

        [Fact]
        public void Publish_Null_ThrowsArgumentNullException()
        {
            var queue = new WorldEventQueue();

            Assert.Throws<ArgumentNullException>(() => queue.Publish(null!));
            Assert.Equal(0, queue.Count);
        }

        [Fact]
        public void Clear_LeavesQueueEmpty()
        {
            var queue = new WorldEventQueue();
            queue.Publish(new TestWorldEvent());
            queue.Publish(new TestWorldEvent());

            queue.Clear();

            Assert.Equal(0, queue.Count);
            Assert.False(queue.TryDequeue(out var result));
            Assert.Null(result);
        }

        [Fact]
        public void TwoWorlds_EachSelfEventQueue()
        {
            var w1 = new World();
            w1.Events.Publish(new TestWorldEvent());
            var w2 = new World();
            w2.Events.Publish(new TestWorldEvent());
            w2.Events.Publish(new TestWorldEvent());
            
            Assert.NotSame(w1.Events, w2.Events);
            Assert.Equal(1, w1.Events.Count);
            Assert.Equal(2, w2.Events.Count);
        }
    }
}
