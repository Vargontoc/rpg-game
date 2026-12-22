using System;
using System.Collections.Generic;
using GameCore.Clues;
using GameCore.SpeciesModel;
using GameCore.Validation;

namespace GameCore.KnowledgeModel
{
    /// <summary>
    /// Lo que se sabe de una especie: nivel, porcentaje de estudio (solo en estudio) y pistas encontradas.
    /// Nivel y porcentaje se validan y cambian juntos; las pistas son independientes de ambos.
    /// </summary>
    public sealed class Knowledge
    {
        private const string PercentageName = "porcentaje de estudio";

        private readonly List<Clue> _clues = new List<Clue>();

        /// <param name="studyPercentage">
        /// Obligatorio, de 0 a 100, si el nivel es <see cref="KnowledgeLevel.Studying"/>; en otro caso debe omitirse.
        /// </param>
        public Knowledge(Species? species, KnowledgeLevel? level, int? studyPercentage = null)
        {
            Species = Guard.Required(species, "especie");
            Clues = _clues.AsReadOnly();
            ChangeStudy(level, studyPercentage);
        }

        public Species Species { get; }

        public KnowledgeLevel Level { get; private set; }

        /// <summary>Solo lo tiene el nivel en estudio; en los demás es nulo.</summary>
        public int? StudyPercentage { get; private set; }

        /// <summary>Pistas encontradas de la especie, sin repetir. Es de solo lectura.</summary>
        public IReadOnlyCollection<Clue> Clues { get; }

        /// <summary>Registra una pista de esta especie; si ya consta, no tiene efecto.</summary>
        public void RegisterClue(Clue? clue)
        {
            var found = Guard.Required(clue, "pista");

            if (found.Species != Species)
            {
                throw new DomainValidationException("pista", "El dato 'pista' es de otra especie.");
            }

            if (!_clues.Contains(found))
            {
                _clues.Add(found);
            }
        }

        /// <summary>Cambia nivel y porcentaje a la vez; si se rechaza, se conservan los previos.</summary>
        public void ChangeStudy(KnowledgeLevel? level, int? studyPercentage = null)
        {
            var newLevel = Guard.Required(level, "nivel");

            // Un enum admite cualquier entero: hay que descartar los valores no definidos.
            if (!Enum.IsDefined(typeof(KnowledgeLevel), newLevel))
            {
                throw new DomainValidationException("nivel", "El dato 'nivel' no es un nivel de conocimiento.");
            }

            if (newLevel == KnowledgeLevel.Studying)
            {
                var percentage = Guard.Required(studyPercentage, PercentageName);
                Guard.InRange(percentage, PercentageName, min: 0, max: 100);
            }
            else if (studyPercentage is not null)
            {
                throw new DomainValidationException(
                    PercentageName, "Solo el nivel en estudio admite 'porcentaje de estudio'.");
            }

            Level = newLevel;
            StudyPercentage = studyPercentage;
        }
    }
}
