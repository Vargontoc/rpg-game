using System;
using System.Collections.Generic;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;

namespace GameCore.Systems
{
    /// <summary>
    /// Simula el mundo con los sistemas añadidos.
    /// </summary>
    public class Simulation
    {
        private readonly List<ISimulationSystem> _systems = new();
        private readonly List<IWorldEventHandler> _handlers = new();

        public World World { get; }

        public event Action<IWorldEventHandler, IWorldEvent, Exception>? HandlerFailed;

        public Simulation(World world) => World = world ?? throw new System.ArgumentNullException(nameof(world));

        /// <summary>
        /// Añade un sistema.
        /// </summary>
        public void AddSystem(ISimulationSystem system)
        {
            if(system != null && !_systems.Contains(system))
                _systems.Add(system);
        }

        /// <summary>
        /// Añade un manejador de eventos.
        /// </summary>
        /// <param name="handler">El manejador a añadir</param>
        public void AddHandler(IWorldEventHandler handler)
        {
            if (handler == null)
            {
                return;
            }

            for (int i = 0; i < _handlers.Count; i++)
            {
                if (ReferenceEquals(_handlers[i], handler))
                {
                    return;
                }
            }

            _handlers.Add(handler);
        }

        /// <summary>
        /// Elimina un manejador de eventos por instancia.
        /// </summary>
        public void RemoveHandler(IWorldEventHandler handler)
        {
            if (handler == null)
            {
                return;
            }

            for (int i = 0; i < _handlers.Count; i++)
            {
                if (ReferenceEquals(_handlers[i], handler))
                {
                    _handlers.RemoveAt(i);
                    return;
                }
            }
        }

        /// <summary>
        /// Elimina todos los manejadores de eventos.
        /// </summary>
        public void ClearHandlers()
        {
            _handlers.Clear();
        }

        private void ProcessEvents()
        {
            if (_handlers.Count == 0)
            {
                return;
            }

            var handlers = _handlers.ToArray();
            int count = World.EventQueue.Count;

            while (count-- > 0 && World.EventQueue.TryDequeue(out var worldEvent))
            {
                foreach (var handler in handlers)
                {
                    try
                    {
                        handler.Handle(World, worldEvent!);
                    }
                    catch (Exception exception)
                    {
                        HandlerFailed?.Invoke(handler, worldEvent!, exception);
                    }
                }
            }
        }

        /// <summary>
        /// Actualiza todos los sistemas y después procesa los eventos del mundo.
        /// </summary>
        public void Update(double deltaTime)
        {
            if (!(deltaTime > 0 && double.IsFinite(deltaTime)))
            {
                return;
            }

            foreach (var system in _systems)
            {
                system.Update(World, deltaTime);
            }

            ProcessEvents();
        }
    }
}