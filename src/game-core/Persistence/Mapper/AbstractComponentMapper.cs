using System;
using System.Collections.Generic;
using GameCore.Components;
using GameCore.Persistence.Snapshots;

namespace GameCore.Persistence.Mapper
{
    public interface IComponentMapper
    {
        Type ComponentType { get; }
        Type SnapshotType { get; }
        ComponentSnapshot ToSnapshot(Component component);
        Component FromSnapshot(ComponentSnapshot snapshot);
    }

    public abstract class AbstractComponentMapper<T1, T2> : IComponentMapper
        where T1 : Component
        where T2 : ComponentSnapshot
    {
        public Type ComponentType => typeof(T1);
        public Type SnapshotType => typeof(T2);

        public IEnumerable<T1> FromSnapshots(IEnumerable<T2> snapshots)
        {
            foreach(var s in snapshots)
                yield return FromSnapshot(s);
        }

        public IEnumerable<T2> ToSnapshots(IEnumerable<T1> components)
        {
            foreach(var c in components)
                yield return ToSnapshot(c);
        }

        public Type getT1() => typeof(T1);
        public Type getT2() => typeof(T2);

        public abstract T2 ToSnapshot(T1 component);
        public abstract T1 FromSnapshot(T2 snapshot);

        ComponentSnapshot IComponentMapper.ToSnapshot(Component component)
        {
            return ToSnapshot((T1)component);
        }

        Component IComponentMapper.FromSnapshot(ComponentSnapshot snapshot)
        {
            return FromSnapshot((T2)snapshot);
        }
    }
}
