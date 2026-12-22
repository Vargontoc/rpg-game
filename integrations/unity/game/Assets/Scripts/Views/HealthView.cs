using GameCore.Components;
using GameCore.Entities;
using UnityEngine;

[RequireComponent(typeof(EntityView))]
public class HealthView : MonoBehaviour
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Color fullHealthColor = Color.green;
    [SerializeField] private Color zeroHealthColor = Color.red;

    private EntityView _entityView;
    private Entity _boundEntity;
    private HealthComponent _health;
    private MaterialPropertyBlock _propertyBlock;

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
        if (_entityView == null || _entityView.BoundEntity == null)
        {
            return;
        }

        if (!ReferenceEquals(_boundEntity, _entityView.BoundEntity))
        {
            _boundEntity = _entityView.BoundEntity;
            var healthComponents = _boundEntity.GetComponents<HealthComponent>();
            _health = healthComponents.Count > 0 ? healthComponents[0] : null;
        }

        if (_health == null || targetRenderer == null)
        {
            return;
        }

        bool alive = _health.IsAlive;
        targetRenderer.enabled = alive;

        if (!alive)
        {
            return;
        }

        float ratio = _health.MaxHealth > 0
            ? (float)_health.Health / _health.MaxHealth
            : 0f;

        Color color = Color.Lerp(zeroHealthColor, fullHealthColor, Mathf.Clamp01(ratio));

        targetRenderer.GetPropertyBlock(_propertyBlock);
        _propertyBlock.SetColor(BaseColorId, color);
        _propertyBlock.SetColor(ColorId, color);
        targetRenderer.SetPropertyBlock(_propertyBlock);
    }
}
