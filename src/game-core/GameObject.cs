using System;
using GameCore.Mathematics;
using GameCore.Spatial;

namespace GameCore
{
    public class GameObject
    {
        public Transform Transform { get; } = new Transform();
        public string Name { get; private set; }
        public Guid Id { get; } = Guid.NewGuid();
        public bool Active { get; set; }

        public GameObject(string name, bool active = true, Vector3 position = default)
        {
            Name = name;
            Active = active;
            Transform.Position = position;
        }



        public override bool Equals(object obj) => obj is GameObject go && go.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();
    
    }
}