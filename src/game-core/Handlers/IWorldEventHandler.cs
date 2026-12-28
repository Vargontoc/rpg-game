using GameCore.Events;
using GameCore.Map;

namespace GameCore.Handlers
{
    /// <summary>
    /// Manejador de eventos del mundo
    /// </summary>
    public interface IWorldEventHandler
    {
        /// <summary>
        /// Maneja un evento
        /// </summary>
        /// <param name="world">El mundo</param>
        /// <param name="e">El evento</param>
        void Handle(World world, IWorldEvent e);
    }
}