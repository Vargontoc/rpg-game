using System;

namespace GameCore.Validation
{
    /// <summary>Rechazo común del dominio: identifica el dato inválido.</summary>
    public sealed class DomainValidationException : Exception
    {
        public DomainValidationException(string invalidData, string message)
            : base(message)
        {
            InvalidData = invalidData;
        }

        /// <summary>Nombre del dato rechazado.</summary>
        public string InvalidData { get; }
    }
}
