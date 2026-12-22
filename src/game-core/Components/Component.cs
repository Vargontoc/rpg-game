namespace GameCore.Components
{
    using System;
    using GameCore.Entities;

    public abstract class Component
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Entity? Owner { get; internal set; }
        public bool Enabled { get; set;} = true;

        public override bool Equals(object obj) => obj is Component c && c.Id == Id;
        public override int GetHashCode() => Id.GetHashCode();

    }
}