using GameCore.Map;

namespace GameCore.Systems
{
    /// <summary>
    /// Actualiza el mundo cada frame.
    /// </summary>
    public interface ISimulationSystem
    {
        /// <summary>
        /// Actualiza el mundo.
        /// </summary>
        /// <param name="world">El mundo a actualizar</param>
        /// <param name="deltaTime">Tiempo desde el último frame</param>
        void Update(World world, double deltaTime);
    }
}