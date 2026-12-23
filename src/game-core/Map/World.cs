using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;

namespace GameCore.Map
{
    /// <summary>
    /// Representa el mundo con sus entidades.
    /// </summary>
    public class World
    {
        /// <summary>
        /// Mapa de entidades por ID.
        /// </summary>
        /// <returns></returns>
        private readonly Dictionary<Guid, Entity> _entities = new();

        /// <summary>
        /// Numero de entidades en el mundo.
        /// </summary>
        public int EntityCount => _entities.Count;
        
        /// <summary>
        /// Agrega una entidad al mundo.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>True si se agregó</returns>
        public bool AddEntity(Entity entity) => _entities.TryAdd(entity.Id, entity);

        /// <summary>
        /// Eliminar una entidad del mundo.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>True si se eliminó</returns>
        public bool RemoveEntity(Entity entity) => _entities.Remove(entity.Id);

        /// <summary>
        /// Eliminar por ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns>True si se eliminó</returns>
        public bool RemoveEntity(Guid id) => _entities.Remove(id);

        /// <summary>
        /// Intenta obtener una entidad por ID.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <returns>True si se encontró</returns>
        public bool TryGetEntity(Guid id, out Entity entity) => _entities.TryGetValue(id, out entity);

        /// <summary>
        /// Obtiene todas las entidades.
        /// </summary>
        /// <returns>Todas las entidades</returns>
        public IEnumerable<Entity> GetAll() => _entities.Values;

        /// <summary>
        /// Obtiene entidades con un componente.
        /// </summary>
        /// <returns>Entidades con el componente</returns>
        public IEnumerable<Entity> GetEntitiesWith<T>() where T : Component
            => _entities.Values.Where(e => e.HasAnyComponent<T>());
    }
}