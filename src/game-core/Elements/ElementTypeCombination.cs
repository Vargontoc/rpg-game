using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Validation;

namespace GameCore.Elements
{
    /// <summary>
    /// Uno o dos tipos elementales distintos de un conjunto; un tipo especial solo puede ir solo.
    /// Se compara por contenido, sin importar el orden.
    /// </summary>
    public sealed record ElementTypeCombination
    {
        private const string DataName = "tipos elementales";

        public ElementTypeCombination(ElementTypeSet set, params ElementType[] types)
        {
            Guard.Required(set, DataName);
            Guard.Required(types, DataName);
            Guard.InRange(types.Length, DataName, min: 1, max: 2);

            if (!types.All(set.Contains))
            {
                throw new DomainValidationException(DataName, "Los tipos elementales deben pertenecer al conjunto.");
            }

            if (types.Distinct().Count() != types.Length)
            {
                throw new DomainValidationException(DataName, "Los tipos elementales no pueden repetirse.");
            }

            if (types.Length > 1 && types.Any(set.IsSpecial))
            {
                throw new DomainValidationException(DataName, "Un tipo elemental especial no admite otro tipo.");
            }

            // Orden fijo para que el orden de entrada no influya.
            Types = Array.AsReadOnly(types.OrderBy(type => type.Name, StringComparer.Ordinal).ToArray());
        }

        public IReadOnlyList<ElementType> Types { get; }

        public bool Equals(ElementTypeCombination? other) => other is not null && Types.SequenceEqual(other.Types);

        public override int GetHashCode() => Types.Aggregate(0, (hash, type) => HashCode.Combine(hash, type));
    }
}
