using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Components;
using GameCore.Entities;
using GameCore.Map;
using GameCore.Persistence.Mapper;
using GameCore.Persistence.Mapper.Impl.Generic;
using GameCore.Persistence.Mapper.Impl.Replicator;
using GameCore.Persistence.Snapshots;
using GameCore.Persistence.Validation;
using GameCore.Persistence.Validation.Impl;
using GameCore.Spatial;

namespace GameCore.Persistence
{
    public static class WorldSnapshotMapper
    {
        public const int CurrentVersion = 1;

        private static readonly Dictionary<Type, IComponentMapper> ComponentMappers = new();
        private static readonly Dictionary<Type, IComponentMapper> SnapshotMappers = new();
        private static readonly List<IWorldRestoreValidator> RestoreValidators = new();

        static WorldSnapshotMapper()
        {
            Register(new MovementComponentMapper());
            Register(new HealthComponentMapper());
            Register(new HungerComponentMapper());
            Register(new ResourceComponentMapper());
            Register(new PerceptionComponentMapper());
            Register(new CreatureBehaviourMapper());
            Register(new ReplicatorBehaviourMapper());
            Register(new ReplicatorKnowledgeMapper());
            Register(new ReplicatorMemoryMapper());
            Register(new TamingComponentMapper());

            Register(new TamingWithExistingTamerValidator());
        }

        private static void Register(IComponentMapper mapper)
        {
            ComponentMappers[mapper.ComponentType] = mapper;
            SnapshotMappers[mapper.SnapshotType] = mapper;
        }

        private static void Register(IWorldRestoreValidator validator)
        {
            if (validator != null)
                RestoreValidators.Add(validator);
        }

        public static WorldSnapshot Capture(World world)
        {
            WorldSnapshot snapshot = new WorldSnapshot();
            snapshot.Version = CurrentVersion;

            foreach(Entity e in world.GetAll())
            {
                EntitySnapshot es = new();
                es.Id = e.Id;
                es.Name = e.Name;
                es.Active = e.Active;
                es.Transform = SaveTransform(e.Transform);

                snapshot.Entities.Add(es);

                foreach(var c in e.GetAllComponents())
                {
                    es.Components.Add(GetComponentSnapshot(c));
                }
            }

            return snapshot;
        }

        public static World Restore(WorldSnapshot snapshot)
        {
            if(snapshot == null)
                throw new ArgumentNullException(nameof(snapshot));

            if (snapshot.Version != CurrentVersion)
                throw new NotSupportedException(
                    $"Unsupported snapshot version: {snapshot.Version}");

            World world = new();
            foreach(var es in snapshot.Entities)
            {
                if(SnapshotAlreadyContainsEntity(world, es.Id))
                    throw new Exception("Duplicate entity");

                var entity = new Entity(es.Id, es.Name, es.Active, es.Transform.Position);
                entity.Transform.Rotation = es.Transform.Rotation;
                entity.Transform.Scale = es.Transform.Scale;

                foreach(var cs in es.Components)
                {
                    if(cs == null)
                        throw new Exception("Null component");

                    if(EntityAlreadyContainsComponent(entity, cs.Id))
                        throw new Exception("Duplicate component");

                    entity.AddComponent(GetComponent(cs));
                }

                world.AddEntity(entity);
            }

            for (int i = 0; i < RestoreValidators.Count; i++)
            {
                RestoreValidators[i].Validate(world);
            }

            return world;
        }

        private static Component GetComponent(ComponentSnapshot cs)
        {
            if (cs == null)
                throw new Exception("Null component");

            if (!SnapshotMappers.TryGetValue(cs.GetType(), out var mapper))
                throw new Exception("Unknown component");

            return mapper.FromSnapshot(cs);
        }

        private static ComponentSnapshot GetComponentSnapshot(Component c)
        {
            if (c == null)
                throw new Exception("Null component");

            if (!ComponentMappers.TryGetValue(c.GetType(), out var mapper))
                throw new Exception("Unknown component");

            return mapper.ToSnapshot(c);
        }

        private static TransformSnapshot SaveTransform(SpatialTransform transform)
        {
            TransformSnapshot ts = new();
            ts.Position = transform.Position;
            ts.Rotation = transform.Rotation;
            ts.Scale = transform.Scale;
            return ts;
        }

        

        public static bool EntityAlreadyContainsComponent(Entity e, Guid id)
        {
            return e.GetAllComponents().Any(c => c.Id == id);
        }

        public static bool SnapshotAlreadyContainsEntity(World world, Guid id)
        {
            return world.GetAll().Any(e => e.Id == id);
        }
    }
}
