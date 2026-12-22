using System;
using System.Collections.Generic;
using GameCore.Bonds;
using GameCore.Creatures;
using GameCore.KnowledgeModel;
using GameCore.SpeciesModel;
using GameCore.Validation;

namespace GameCore.Players
{
    /// <summary>
    /// Quien juega, con sus atributos, sus conocimientos (como máximo uno por especie) y sus vínculos
    /// (como máximo uno por criatura). Se compara solo por identificador.
    /// </summary>
    public sealed class Player : IEquatable<Player>
    {
        private const string AttributesName = "atributos del jugador";
        private const string KnowledgeName = "conocimiento";
        private const string BondName = "vínculo";

        private readonly Dictionary<Species, Knowledge> _knowledge = new Dictionary<Species, Knowledge>();
        private readonly Dictionary<Creature, Bond> _bonds = new Dictionary<Creature, Bond>();

        public Player(string? id, PlayerAttributes? attributes)
        {
            Id = Guard.RequiredText(id, "identificador");
            Attributes = Guard.Required(attributes, AttributesName);
        }

        public string Id { get; }

        public PlayerAttributes Attributes { get; private set; }

        /// <summary>Sustituye el grupo entero; si se rechaza, se conservan los atributos previos.</summary>
        public void ChangeAttributes(PlayerAttributes? attributes)
        {
            Attributes = Guard.Required(attributes, AttributesName);
        }

        /// <summary>Conocimientos registrados. Es de solo lectura.</summary>
        public IReadOnlyCollection<Knowledge> RegisteredKnowledge => _knowledge.Values;

        /// <summary>Registra un conocimiento; si ya hay uno de su especie, se rechaza y se conserva el existente.</summary>
        public void AddKnowledge(Knowledge? knowledge)
        {
            var added = Guard.Required(knowledge, KnowledgeName);

            if (_knowledge.ContainsKey(added.Species))
            {
                throw new DomainValidationException(KnowledgeName, "Ya hay un 'conocimiento' de esa especie.");
            }

            _knowledge.Add(added.Species, added);
        }

        /// <summary>
        /// Devuelve el conocimiento registrado de la especie. Si no lo hay, devuelve uno nuevo, desconocido
        /// y sin pistas, que no queda registrado.
        /// </summary>
        public Knowledge GetKnowledge(Species? species)
        {
            var wanted = Guard.Required(species, "especie");

            return _knowledge.TryGetValue(wanted, out var registered)
                ? registered
                : new Knowledge(wanted, KnowledgeLevel.Unknown);
        }

        /// <summary>Vínculos registrados. Es de solo lectura.</summary>
        public IReadOnlyCollection<Bond> RegisteredBonds => _bonds.Values;

        /// <summary>
        /// Registra un vínculo de este jugador. Se rechaza si es de otro jugador o si ya hay uno con su
        /// criatura, en cuyo caso se conserva el existente.
        /// </summary>
        public void AddBond(Bond? bond)
        {
            var added = Guard.Required(bond, BondName);

            if (!Equals(added.Player))
            {
                throw new DomainValidationException("jugador", "El 'jugador' del vínculo es otro.");
            }

            if (_bonds.ContainsKey(added.Creature))
            {
                throw new DomainValidationException(BondName, "Ya hay un 'vínculo' con esa criatura.");
            }

            _bonds.Add(added.Creature, added);
        }

        public bool Equals(Player? other)
        {
            return other is not null && Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Player);
        }

        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        public static bool operator ==(Player? left, Player? right)
        {
            return Equals(left, right);
        }

        public static bool operator !=(Player? left, Player? right)
        {
            return !Equals(left, right);
        }
    }
}
