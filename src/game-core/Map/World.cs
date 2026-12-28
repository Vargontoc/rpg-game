using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Events;
using GameCore.Mathematics;

namespace GameCore.Map
{
    /// <summary>
    /// Representa el mundo con sus entidades.
    /// </summary>
    public class World
    {
        /// <summary>
        /// Cola de eventos del mundo, solo accesible para su publicación desde fuera del Core.
        /// </summary>
        public WorldEvents Events { get; }

        internal WorldEventQueue EventQueue { get; } = new();

        public World()
        {
            Events = new WorldEvents(EventQueue);
        }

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
        public bool AddEntity(Entity entity)
        {
            if(entity == null) throw new ArgumentNullException(nameof(entity));
            return _entities.TryAdd(entity.Id, entity);
        }

        /// <summary>
        /// Eliminar una entidad del mundo.
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>True si se eliminó</returns>
        public bool RemoveEntity(Entity entity)
        {
            if(entity == null) throw new ArgumentNullException(nameof(entity));
            return _entities.Remove(entity.Id);
        }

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

        /// <summary>
        /// Llena una lista reutilizable con las entidades que tienen el componente indicado.
        /// </summary>
        public void CollectEntitiesWith<T>(List<Entity> results) where T : Component
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            results.Clear();
            foreach (var entity in _entities.Values)
            {
                if (entity.HasAnyComponent<T>())
                {
                    results.Add(entity);
                }
            }
        }

        /// <summary>
        /// Obtiene entidades dentro de un radio.
        /// </summary>
        /// <param name="origin">Punto de origen</param>
        /// <param name="radius">Radio</param>
        /// <param name="excludeIds">Entidades a excluir</param>
        /// <returns>Entidades dentro del radio</returns>
        public IEnumerable<Entity> GetEntitiesInRadius(Vector3 origin, float radius, IEnumerable<Guid>? excludeIds = null)
        {
            if (radius < 0 || !float.IsFinite(radius))
            {
                throw new ArgumentException("Radius must be non-negative and finite", nameof(radius));
            }

            float squaredRadius = radius * radius;
            HashSet<Guid>? excluded = excludeIds is null ? null : new HashSet<Guid>(excludeIds);

            return _entities.Values.Where(entity =>
                entity.Active &&
                (excluded is null || !excluded.Contains(entity.Id)) &&
                Vector3.SqrDistance(entity.Transform.Position, origin) <= squaredRadius);
        }

        public IEnumerable<Entity> GetEntitiesInRadius<T>(
            Vector3 origin,
            float radius,
            IEnumerable<Guid>? excludeIds = null) where T : Component
        {
            return GetEntitiesInRadius(origin, radius, excludeIds)
                .Where(entity => entity.HasAnyComponent<T>());
        }

        /// <summary>
        /// Llena una lista reutilizable con las entidades dentro de un radio 3D, sin LINQ
        /// ni asignaciones auxiliares. Excluye entidades inactivas y el Id indicado.
        /// </summary>
        public void CollectEntitiesInRadius(
            Vector3 origin,
            float radius,
            Guid? excludeEntityId,
            List<Entity> results)
        {
            if (results == null)
            {
                throw new ArgumentNullException(nameof(results));
            }

            if (radius < 0 || !float.IsFinite(radius))
            {
                throw new ArgumentException("Radius must be non-negative and finite", nameof(radius));
            }

            float squaredRadius = radius * radius;
            results.Clear();

            foreach (var entity in _entities.Values)
            {
                if (!entity.Active)
                {
                    continue;
                }

                if (excludeEntityId.HasValue && entity.Id == excludeEntityId.Value)
                {
                    continue;
                }

                if (Vector3.SqrDistance(entity.Transform.Position, origin) <= squaredRadius)
                {
                    results.Add(entity);
                }
            }
        }
    }
}