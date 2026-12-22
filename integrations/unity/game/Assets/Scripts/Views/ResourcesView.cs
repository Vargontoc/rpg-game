using System.Collections.Generic;
using GameCore.Components;
using GameCore.Entities;
using UnityEngine;

[RequireComponent(typeof(EntityView))]
public class ResourcesView : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;
    private EntityView _entityView;
    private Entity _boundEntity;
    private IReadOnlyList<ResourceComponent> _resources = System.Array.Empty<ResourceComponent>();

    private void Awake()
    {
        _entityView = GetComponent<EntityView>();
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }
    }

    private void LateUpdate()
    {
        if (_entityView == null)
        {
            return;
        }

        if (!ReferenceEquals(_boundEntity, _entityView.BoundEntity))
        {
            _boundEntity = _entityView.BoundEntity;
            _resources = _boundEntity != null
                ? _boundEntity.GetComponents<ResourceComponent>()
                : System.Array.Empty<ResourceComponent>();
        }

        if (targetRenderer == null)
        {
            return;
        }

        bool hasResources = false;
        for (int i = 0; i < _resources.Count; i++)
        {
            if (!_resources[i].IsDepleted)
            {
                hasResources = true;
                break;
            }
        }

        targetRenderer.enabled = hasResources;
    }
}
