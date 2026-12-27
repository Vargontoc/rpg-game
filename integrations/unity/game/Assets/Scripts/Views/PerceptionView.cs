using GameCore.Components;
using GameCore.Entities;
using UnityEngine;

namespace Game.Views
{
    [RequireComponent(typeof(EntityView))]
    public class PerceptionView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Color idleColor = Color.white;
        [SerializeField] private Color detectedColor = Color.red;
        [SerializeField] private EntityView targetView;

        private EntityView _entityView;
        private Entity _boundEntity;
        private PerceptionComponent _perception;
        private MaterialPropertyBlock _propertyBlock;

        public void SetTarget(EntityView target)
        {
            targetView = target;
        }

        private void Awake()
        {
            _entityView = GetComponent<EntityView>();
            if (targetRenderer == null)
            {
                targetRenderer = GetComponentInChildren<Renderer>();
            }

            _propertyBlock = new MaterialPropertyBlock();
        }

        private void LateUpdate()
        {
            RefreshBinding();
            if (_perception == null || targetRenderer == null)
            {
                return;
            }

            var color = IsTargetDetected() ? detectedColor : idleColor;
            targetRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(BaseColorId, color);
            _propertyBlock.SetColor(ColorId, color);
            targetRenderer.SetPropertyBlock(_propertyBlock);
        }

        private void OnDrawGizmos()
        {
            if (!isActiveAndEnabled)
            {
                return;
            }

            if (_entityView == null)
            {
                _entityView = GetComponent<EntityView>();
            }

            RefreshBinding();
            if (_perception == null || !_perception.Enabled || _boundEntity == null || !_boundEntity.Active)
            {
                return;
            }

            var origin = transform.position;
            var radius = _perception.DetectionRadius;
            Gizmos.color = IsTargetDetected() ? detectedColor : idleColor;

            // El radio del Core se representa como una esfera 3D.
            Gizmos.DrawWireSphere(origin, radius);

            if (_perception.FieldOfView >= 360f)
            {
                return;
            }

            // Cono 3D alrededor de transform.forward con apertura total FieldOfView.
            var halfAngle = _perception.FieldOfView * 0.5f * Mathf.Deg2Rad;
            var sinHalf = Mathf.Sin(halfAngle);
            var cosHalf = Mathf.Cos(halfAngle);
            var axis = transform.forward;
            var right = transform.right;
            var up = transform.up;

            const int segments = 32;
            var previousPoint = Vector3.zero;
            for (int i = 0; i <= segments; i++)
            {
                var azimuth = (i / (float)segments) * Mathf.PI * 2f;
                var direction = axis * cosHalf +
                                (right * Mathf.Cos(azimuth) + up * Mathf.Sin(azimuth)) * sinHalf;
                var point = origin + direction * radius;

                if (i > 0)
                {
                    Gizmos.DrawLine(previousPoint, point);
                }

                if (i < segments && i % (segments / 4) == 0)
                {
                    Gizmos.DrawLine(origin, point);
                }

                previousPoint = point;
            }
        }

        private bool IsTargetDetected()
        {
            if (_perception == null)
            {
                return false;
            }

            if (targetView == null || targetView.BoundEntity == null)
            {
                return _perception.HasDetectedEntities;
            }

            return _perception.IsDetecting(targetView.BoundEntity.Id);
        }

        private void RefreshBinding()
        {
            if (_entityView == null || _entityView.BoundEntity == null)
            {
                _boundEntity = null;
                _perception = null;
                return;
            }

            if (!ReferenceEquals(_boundEntity, _entityView.BoundEntity))
            {
                _boundEntity = _entityView.BoundEntity;
                var perceptionComponents = _boundEntity.GetComponents<PerceptionComponent>();
                _perception = perceptionComponents.Count > 0 ? perceptionComponents[0] : null;
            }
        }
    }
}
