using System;
using GameCore.Elements;
using GameCore.Validation;

namespace GameCore.SpeciesModel
{
    /// <summary>
    /// Especie de fauna o flora. La fauna exige tipos elementales y valores base; la flora no los admite.
    /// Se compara solo por identificador.
    /// </summary>
    public sealed class Species : IEquatable<Species>
    {
        public Species(
            string? id,
            string? name,
            SpeciesCategory? category,
            ElementTypeCombination? elementTypes = null,
            BaseValues? baseValues = null)
        {
            Id = Guard.RequiredText(id, "identificador");
            Name = Guard.RequiredText(name, "nombre");
            Category = Guard.Required(category, "categoría");

            // Un enum admite cualquier entero: hay que descartar los valores no definidos.
            if (!Enum.IsDefined(typeof(SpeciesCategory), Category))
            {
                throw new DomainValidationException("categoría", "El dato 'categoría' debe ser fauna o flora.");
            }

            if (Category == SpeciesCategory.Fauna)
            {
                ElementTypes = Guard.Required(elementTypes, "tipos elementales");
                BaseValues = Guard.Required(baseValues, "valores base");
            }
            else if (elementTypes is not null)
            {
                throw new DomainValidationException("tipos elementales", "Una especie de flora no admite 'tipos elementales'.");
            }
            else if (baseValues is not null)
            {
                throw new DomainValidationException("valores base", "Una especie de flora no admite 'valores base'.");
            }
        }

        public string Id { get; }

        public string Name { get; }

        public SpeciesCategory Category { get; }

        /// <summary>Solo la fauna los tiene; en la flora es nulo.</summary>
        public ElementTypeCombination? ElementTypes { get; }

        /// <summary>Solo la fauna los tiene; en la flora es nulo.</summary>
        public BaseValues? BaseValues { get; }

        public bool Equals(Species? other)
        {
            return other is not null && Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Species);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Species? left, Species? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Species? left, Species? right)
        {
            return !Equals(left, right);
        }
    }
}
