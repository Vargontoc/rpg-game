using GameCore.Validation;

namespace GameCore.Elements
{
    /// <summary>Tipo elemental. Se compara por contenido.</summary>
    public sealed record ElementType
    {
        public ElementType(string name, bool isSpecial = false)
        {
            Name = Guard.RequiredText(name, "nombre");
            IsSpecial = isSpecial;
        }

        public string Name { get; }

        public bool IsSpecial { get; }
    }
}
