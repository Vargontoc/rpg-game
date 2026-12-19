namespace GameCore.Validation
{
    /// <summary>
    /// Comprobaciones compartidas. Cada una devuelve el valor aceptado o lanza
    /// <see cref="DomainValidationException"/> con el nombre del dato.
    /// </summary>
    public static class Guard
    {
        public static string RequiredText(string? value, string dataName)
        {
            if (value is null || string.IsNullOrWhiteSpace(value))
            {
                throw new DomainValidationException(dataName, $"El dato '{dataName}' es un texto obligatorio.");
            }

            return value;
        }

        public static T Required<T>(T? value, string dataName)
            where T : class
        {
            return value ?? throw Missing(dataName);
        }

        public static T Required<T>(T? value, string dataName)
            where T : struct
        {
            return value ?? throw Missing(dataName);
        }

        /// <summary>Intervalo con límites incluidos; sin <paramref name="max"/> no hay máximo.</summary>
        public static int InRange(int value, string dataName, int min, int? max = null)
        {
            if (value < min || value > max)
            {
                var range = max is null ? $"mayor o igual que {min}" : $"entre {min} y {max}";
                throw new DomainValidationException(dataName, $"El dato '{dataName}' debe estar {range}.");
            }

            return value;
        }

        private static DomainValidationException Missing(string dataName)
        {
            return new DomainValidationException(dataName, $"El dato '{dataName}' es obligatorio.");
        }
    }
}
