namespace GameCore.Events
{
    /// <summary>
    /// Fachada pública de la cola de eventos del mundo. Permite publicar y consultar
    /// el número de eventos sin exponer la extracción ni el vaciado de la cola.
    /// </summary>
    public sealed class WorldEvents
    {
        private readonly WorldEventQueue _queue;

        internal WorldEvents(WorldEventQueue queue)
        {
            _queue = queue;
        }

        public int Count => _queue.Count;

        public void Publish(IWorldEvent worldEvent)
        {
            _queue.Publish(worldEvent);
        }
    }
}
