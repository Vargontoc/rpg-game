using System.Collections.Generic;

namespace GameCore.Events
{
    /// <summary>
    /// Cola FIFO de eventos del mundo. Es segura para publicar y extraer desde varios hilos.
    /// </summary>
    public sealed class WorldEventQueue
    {
        private readonly Queue<IWorldEvent> _events = new();
        private readonly object _sync = new();

        /// <summary>
        /// Obtiene el número de eventos en la cola.
        /// </summary>
        public int Count
        {
            get
            {
                lock (_sync)
                {
                    return _events.Count;
                }
            }
        }

        /// <summary>
        /// Publica un evento.
        /// </summary>
        public void Publish(IWorldEvent e)
        {
            if (e == null)
                throw new System.ArgumentNullException(nameof(e));

            lock (_sync)
            {
                _events.Enqueue(e);
            }
        }

        /// <summary>
        /// Intenta sacar un evento de la cola.
        /// </summary>
        public bool TryDequeue(out IWorldEvent? e)
        {
            lock (_sync)
            {
                if (_events.Count > 0)
                {
                    e = _events.Dequeue();
                    return true;
                }

                e = null;
                return false;
            }
        }

        /// <summary>
        /// Limpia la cola.
        /// </summary>
        public void Clear()
        {
            lock (_sync)
            {
                _events.Clear();
            }
        }
    }
}
