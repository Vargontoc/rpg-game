using GameCore.Components;
using GameCore.Entities;
using TMPro;
using UnityEngine;

namespace GameCore.Views
{
    [RequireComponent(typeof(EntityView))]
    public class HungerView : MonoBehaviour
    {
        private const float BarWidth = 1.1f;
        private const float BarHeight = 0.12f;
        private const float HeightAboveCreature = 1.35f;

        private static Sprite sharedWhiteSprite;

        [SerializeField] private Color hungryColor = new Color(0.9f, 0.2f, 0.2f, 1f);
        [SerializeField] private Color satiatedColor = new Color(0.2f, 0.8f, 0.2f, 1f);

        private EntityView _entityView;
        private Entity _boundEntity;
        private HungerComponent _hunger;
        private CreatureBehaviourComponent _behaviour;

        private Transform _uiRoot;
        private Transform _barFill;
        private SpriteRenderer _barFillRenderer;
        private TextMeshPro _stateText;

        private void Awake()
        {
            _entityView = GetComponent<EntityView>();
            BuildUi();
        }

        private void LateUpdate()
        {
            if (_entityView == null || _uiRoot == null)
            {
                return;
            }

            RefreshBinding();

            if (_boundEntity == null || !_boundEntity.Active || _hunger == null)
            {
                _uiRoot.gameObject.SetActive(false);
                return;
            }

            _uiRoot.gameObject.SetActive(true);
            _uiRoot.position = transform.position + Vector3.up * HeightAboveCreature;

            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                _uiRoot.rotation = mainCamera.transform.rotation;
            }

            float ratio = Mathf.Clamp01(_hunger.SatietyRatio);
            float fillWidth = BarWidth * ratio;
            _barFillRenderer.color = Color.Lerp(hungryColor, satiatedColor, ratio);
            _barFill.localScale = new Vector3(Mathf.Max(fillWidth, 0.0001f), BarHeight, 1f);
            _barFill.localPosition = new Vector3(-BarWidth * 0.5f + fillWidth * 0.5f, 0f, 0f);

            _stateText.text = _behaviour != null ? _behaviour.CurrentState.ToString() : string.Empty;
        }

        private void RefreshBinding()
        {
            if (_entityView.BoundEntity == null)
            {
                _boundEntity = null;
                _hunger = null;
                _behaviour = null;
                return;
            }

            if (ReferenceEquals(_boundEntity, _entityView.BoundEntity))
            {
                return;
            }

            _boundEntity = _entityView.BoundEntity;

            var hungerComponents = _boundEntity.GetComponents<HungerComponent>();
            _hunger = hungerComponents.Count > 0 ? hungerComponents[0] : null;

            var behaviourComponents = _boundEntity.GetComponents<CreatureBehaviourComponent>();
            _behaviour = behaviourComponents.Count > 0 ? behaviourComponents[0] : null;
        }

        private void BuildUi()
        {
            var root = new GameObject("HungerBar");
            root.transform.SetParent(transform, false);
            _uiRoot = root.transform;

            var background = CreateSpriteObject(
                "Background",
                _uiRoot,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector3(BarWidth + 0.04f, BarHeight + 0.04f, 1f),
                1000);

            _barFillRenderer = CreateSpriteObject(
                "Fill",
                _uiRoot,
                hungryColor,
                new Vector3(BarWidth, BarHeight, 1f),
                1001).GetComponent<SpriteRenderer>();
            _barFill = _barFillRenderer.transform;

            var textObject = new GameObject("StateText");
            textObject.transform.SetParent(_uiRoot, false);
            textObject.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            textObject.transform.localScale = Vector3.one * 0.12f;

            _stateText = textObject.AddComponent<TextMeshPro>();
            _stateText.fontSize = 4f;
            _stateText.alignment = TextAlignmentOptions.Center;
            _stateText.color = Color.white;
            _stateText.text = string.Empty;

            var font = TMP_Settings.defaultFontAsset;
            if (font == null)
            {
                font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            }

            if (font != null)
            {
                _stateText.font = font;
            }
        }

        private static GameObject CreateSpriteObject(
            string objectName,
            Transform parent,
            Color color,
            Vector3 scale,
            int sortingOrder)
        {
            var spriteObject = new GameObject(objectName);
            spriteObject.transform.SetParent(parent, false);
            spriteObject.transform.localScale = scale;

            var spriteRenderer = spriteObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = GetSharedWhiteSprite();
            spriteRenderer.color = color;
            spriteRenderer.sortingOrder = sortingOrder;

            return spriteObject;
        }

        private static Sprite GetSharedWhiteSprite()
        {
            if (sharedWhiteSprite != null)
            {
                return sharedWhiteSprite;
            }

            var texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            sharedWhiteSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, 1f, 1f),
                new Vector2(0.5f, 0.5f),
                1f);
            return sharedWhiteSprite;
        }
    }
}
