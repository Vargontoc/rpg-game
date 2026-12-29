using System.Collections.Generic;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;

namespace Custom
{
    public sealed class EventHistoryHandler : IWorldEventHandler
    {
        private const int MaxEntries  = 10;
        private readonly Queue<string> _entries = new();

        public IEnumerable<string> Entries => _entries;
        public int TotalProcessed { get; private set; }

        public void Handle(World world, IWorldEvent e)
        {
            TotalProcessed++;
            string entry = e switch
            {
                FoodPlacedEvent f => $"Food placed at {f.Position}",
                _ => e.GetType().Name
            };
            while (_entries.Count >= MaxEntries) _entries.Dequeue();
            _entries.Enqueue(entry);
        }
    }
}