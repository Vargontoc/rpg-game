using System.Collections.Generic;
using GameCore.Events;
using GameCore.Handlers;
using GameCore.Map;
using UnityEngine;

namespace Custom
{
    public class FoodViewEventHandler : IWorldEventHandler
    {
        private readonly EntityView _foodPrefab;
        private readonly Transform _parent;
        private readonly Dictionary<System.Guid, EntityView> _views = new();
        private readonly List<System.Guid> _removedIds = new();

        public FoodViewEventHandler(EntityView foodPrefab, Transform parent = null)
        {
            _foodPrefab = foodPrefab;
            _parent = parent;
        }

        public void Handle(World world, IWorldEvent e)
        {
            if (world == null || _foodPrefab == null || e is not FoodPlacedEvent fpe)
            {
                return;
            }

            // Recuperar la entidad de alimento del mundo
            if (!world.TryGetEntity(fpe.Food, out var food) || food == null || !food.Active)
            {
                return;
            }

            if (_views.TryGetValue(food.Id, out var existing) && existing != null)
            {
                return;
            }

            // Instanciar su prefab
            var scale = _foodPrefab.transform.localScale;
            food.Transform.Scale = new GameCore.Mathematics.Vector3(scale.x, scale.y, scale.z);

            // Vincular la instancia mediante EntityView.Bind()
            var instance = _parent != null
                ? Object.Instantiate(_foodPrefab, _parent)
                : Object.Instantiate(_foodPrefab);
            instance.Bind(food);

            // Registrar la vista para su posterior eliminación
            _views[food.Id] = instance;
        }

        public void Cleanup(World world)
        {
            if (_views.Count == 0)
            {
                return;
            }

            _removedIds.Clear();

            foreach (var pair in _views)
            {
                var view = pair.Value;
                if (view == null ||
                    world == null ||
                    !world.TryGetEntity(pair.Key, out var entity) ||
                    entity == null ||
                    !entity.Active)
                {
                    _removedIds.Add(pair.Key);
                }
            }

            for (int i = 0; i < _removedIds.Count; i++)
            {
                var id = _removedIds[i];
                if (_views.TryGetValue(id, out var view) && view != null)
                {
                    Object.Destroy(view.gameObject);
                }

                _views.Remove(id);
            }

            _removedIds.Clear();
        }
    }
}
