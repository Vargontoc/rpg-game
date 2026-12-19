using System.Collections.Generic;
using System.Linq;
using GameCore.Validation;

namespace GameCore.Elements
{
    /// <summary>
    /// Conjunto inmutable de tipos elementales. <see cref="Game"/> es el del juego;
    /// se pueden crear otros (por ejemplo, ampliados para pruebas) sin alterarlo.
    /// </summary>
    public sealed class ElementTypeSet
    {
        public static ElementType Fire { get; } = new ElementType("Fuego");
        public static ElementType Water { get; } = new ElementType("Agua");
        public static ElementType Plant { get; } = new ElementType("Planta");
        public static ElementType Ice { get; } = new ElementType("Hielo");
        public static ElementType Poison { get; } = new ElementType("Veneno");
        public static ElementType Chaos { get; } = new ElementType("Caos", isSpecial: true);

        // Debe declararse después de los tipos: los inicializadores estáticos siguen el orden del código.
        public static ElementTypeSet Game { get; } =
            new ElementTypeSet(new[] { Fire, Water, Plant, Ice, Poison, Chaos });

        public ElementTypeSet(IEnumerable<ElementType> types)
        {
            Types = Guard.Required(types, "tipos elementales")
                .Select(type => Guard.Required(type, "tipos elementales"))
                .Distinct()
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyCollection<ElementType> Types { get; }

        public bool Contains(ElementType type) => Types.Contains(type);

        /// <summary>Un tipo ajeno al conjunto no consta como especial.</summary>
        public bool IsSpecial(ElementType type) => Contains(type) && type.IsSpecial;
    }
}
