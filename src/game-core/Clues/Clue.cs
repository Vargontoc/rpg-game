using System;
using GameCore.SpeciesModel;
using GameCore.Validation;

namespace GameCore.Clues
{
    /// <summary>
    /// Pista de una especie, de fauna o de flora. Se compara solo por identificador.
    /// </summary>
    public sealed class Clue : IEquatable<Clue>
    {
        public Clue(string? id, Species? species)
        {
            Id = Guard.RequiredText(id, "identificador");
            Species = Guard.Required(species, "especie");
        }

        public string Id { get; }

        public Species Species { get; }

        public bool Equals(Clue? other)
        {
            return other is not null && Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Clue);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Clue? left, Clue? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Clue? left, Clue? right)
        {
            return !Equals(left, right);
        }
    }
}
