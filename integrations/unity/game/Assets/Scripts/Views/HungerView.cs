using GameCore.Components;
using GameCore.Entities;
using UnityEngine;

namespace GameCore.Views
{   
    [RequireComponent(typeof(EntityView))]
    public class HungerView : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [SerializeField] private Renderer renderer;

        [SerializeField] private Color hungrColor = Color.red;
        [SerializeField] private Color satiatedColor = Color.green;

        private HungerComponent hunger;

        private EntityView _entityView;
        private Entity _boundEntity;
        private MaterialPropertyBlock _propertyBlock;
        private void Awake()
        {
            _entityView = GetComponent<EntityView>();
            if(renderer == null) renderer = GetComponent<Renderer>();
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
                var hungerComponents = _boundEntity.GetComponents<HungerComponent>();
                hunger = hungerComponents.Count > 0 ? hungerComponents[0] : null;
            }

            if(hunger == null || renderer == null)
            {
                return;
            }

            if(!_boundEntity.Active)
                return;

            Color color = Color.Lerp(hungrColor, satiatedColor, hunger.SatietyRatio);

            renderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(BaseColorId, color);
            _propertyBlock.SetColor(ColorId, color);
            renderer.SetPropertyBlock(_propertyBlock);
        }
    }
}