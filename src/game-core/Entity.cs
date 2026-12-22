using System;
using GameCore.Mathematics;
using GameCore.Spatial;

namespace GameCore
{
    public class Entity
    {
        public SpatialTransform Transform { get; } = new SpatialTransform();
        public string Name { get; private set; }
        public Guid Id { get; } = Guid.NewGuid();
        public bool Active { get; set; }

        public Entity(string name, bool active = true, Vector3 position = default)
        {
            Name = name;
            Active = active;
            Transform.Position = position;
        }



        public override bool Equals(object obj) => obj is Entity go && go.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();
    
    }
}