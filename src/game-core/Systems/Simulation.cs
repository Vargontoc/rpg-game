using System.Collections.Generic;
using GameCore.Map;

namespace GameCore.Systems
{
    /// <summary>
    /// Simula el mundo con los sistemas añadidos.
    /// </summary>
    public class Simulation
    {
        private readonly List<ISimulationSystem> _systems = new();
        public World World { get; }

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
        /// Actualiza todos los sistemas.
        /// </summary>
        public void Update(double deltaTime)
        {
            if(deltaTime > 0 && double.IsFinite(deltaTime))
                foreach (var system in _systems)
                    system.Update(World, deltaTime);
        }
    }
}