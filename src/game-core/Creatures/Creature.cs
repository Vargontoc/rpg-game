using System;
using System.Linq;
using GameCore.Combat;
using GameCore.Elements;
using GameCore.SpeciesModel;
using GameCore.Validation;

namespace GameCore.Creatures
{
    /// <summary>
    /// Individuo de una especie de fauna, con atributos de combate propios y, si la especie es de
    /// un tipo especial, un tipo concreto. Se compara solo por identificador.
    /// </summary>
    public sealed class Creature : IEquatable<Creature>
    {
        private const string ConcreteTypeName = "tipo concreto";

        /// <param name="concreteType">
        /// Obligatorio y no especial si la especie es de un tipo especial; en otro caso debe omitirse.
        /// </param>
        /// <param name="typeSet">Conjunto al que debe pertenecer el tipo concreto; por defecto, el del juego.</param>
        public Creature(
            string? id,
            Species? species,
            CombatAttributes? attributes,
            ElementType? concreteType = null,
            ElementTypeSet? typeSet = null)
        {
            Id = Guard.RequiredText(id, "identificador");
            Species = Guard.Required(species, "especie");

            if (Species.Category != SpeciesCategory.Fauna)
            {
                throw new DomainValidationException("especie", "El dato 'especie' debe ser de fauna.");
            }

            Attributes = Guard.Required(attributes, "atributos de combate");
            ConcreteType = ValidConcreteType(Species, concreteType, typeSet ?? ElementTypeSet.Game);
        }

        public string Id { get; }

        public Species Species { get; }

        /// <summary>Se fija al crear la criatura; nulo si la especie no es de un tipo especial.</summary>
        public ElementType? ConcreteType { get; }

        public CombatAttributes Attributes { get; private set; }

        /// <summary>Los de su especie. La fauna siempre los tiene.</summary>
        public ElementTypeCombination ElementTypes => Species.ElementTypes!;

        /// <summary>Sustituye el grupo entero; si se rechaza, se conservan los atributos previos.</summary>
        public void ChangeAttributes(CombatAttributes? attributes)
        {
            Attributes = Guard.Required(attributes, "atributos de combate");
        }

        public bool Equals(Creature? other)
        {
            return other is not null && Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Creature);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Creature? left, Creature? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Creature? left, Creature? right)
        {
            return !Equals(left, right);
        }

        private static ElementType? ValidConcreteType(Species species, ElementType? concreteType, ElementTypeSet typeSet)
        {
            if (!species.ElementTypes!.Types.Any(type => type.IsSpecial))
            {
                if (concreteType is not null)
                {
                    throw new DomainValidationException(
                        ConcreteTypeName, "Solo una especie de tipo especial admite 'tipo concreto'.");
                }

                return null;
            }

            var required = Guard.Required(concreteType, ConcreteTypeName);

            if (!typeSet.Contains(required) || required.IsSpecial)
            {
                throw new DomainValidationException(
                    ConcreteTypeName, "El dato 'tipo concreto' debe ser un tipo no especial del conjunto.");
            }

            return required;
        }
    }
}
