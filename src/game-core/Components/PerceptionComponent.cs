using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace GameCore.Components
{
    /// <summary>
    /// Componente de percepción en 3D. El radio y el campo de visión se evalúan desde la
    /// posición y orientación actuales de la entidad en cada actualización del sistema.
    /// </summary>
    public class PerceptionComponent : Component
    {
        /// <summary>
        /// Radio de detección en unidades del mundo (distancia 3D, incluye la altura).
        /// </summary>
        public float DetectionRadius { get; private set; }

        /// <summary>
        /// Campo de visión total en grados: 90 detecta un cono de ±45° respecto a Forward;
        /// 360 detecta en todas las direcciones.
        /// </summary>
        public float FieldOfView { get; private set; }

        private readonly List<Guid> _detectedEntities = new();
        private readonly HashSet<Guid> _detectedEntitySet = new();
        private readonly ReadOnlyCollection<Guid> _detectedEntitiesView;

        /// <summary>
        /// Entidades detectadas en la última actualización. La vista es de solo lectura.
        /// </summary>
        public IReadOnlyCollection<Guid> DetectedEntities => _detectedEntitiesView;

        /// <summary>
        /// Indica si hay entidades detectadas.
        /// </summary>
        public bool HasDetectedEntities => _detectedEntities.Count > 0;

        public PerceptionComponent(float detectionRadius, float fieldOfView, Guid? id = null)
            : base(id ?? Guid.NewGuid())
        {
            if (detectionRadius <= 0 || !float.IsFinite(detectionRadius))
                throw new ArgumentException("Detection radius must be positive and finite");
            if (fieldOfView <= 0 || fieldOfView > 360 || !float.IsFinite(fieldOfView))
                throw new ArgumentException("Field of view must be between 0 and 360 and finite");

            DetectionRadius = detectionRadius;
            FieldOfView = fieldOfView;
            _detectedEntitiesView = _detectedEntities.AsReadOnly();
        }

        public bool IsDetecting(Guid entityId)
        {
            return _detectedEntitySet.Contains(entityId);
        }

        public void UpdateDetectedEntities(IEnumerable<Guid> entities)
        {
            if (entities == null)
                throw new ArgumentNullException(nameof(entities));

            _detectedEntities.Clear();
            _detectedEntitySet.Clear();

            if (entities is IReadOnlyList<Guid> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    AddDetected(list[i]);
                }

                return;
            }

            foreach (var entity in entities)
            {
                AddDetected(entity);
            }
        }

        private void AddDetected(Guid entityId)
        {
            if (_detectedEntitySet.Add(entityId))
                _detectedEntities.Add(entityId);
        }
    }
}
