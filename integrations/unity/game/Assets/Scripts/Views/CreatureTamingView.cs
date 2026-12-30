using GameCore.Components;
using GameCore.Entities;
using UnityEngine;

namespace Game.Views
{
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(EntityView))]
    public class CreatureTamingView : MonoBehaviour
    {
        private const float MaxTrust = 100f;
        private const float BarWidth = 1.1f;
        private const float BarHeight = 0.11f;
        private const float HeightAboveCreature = 1.75f;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private static Sprite sharedWhiteSprite;
        private static Sprite sharedHeartSprite;

        [SerializeField] private Renderer targetRenderer;
        [SerializeField] private Color progressStartColor = new Color(0.25f, 0.55f, 1f, 1f);
        [SerializeField] private Color progressEndColor = new Color(1f, 0.75f, 0.15f, 1f);
        [SerializeField] private Color wildRendererColor = new Color(0.75f, 0.75f, 0.75f, 1f);
        [SerializeField] private Color tamedRendererColor = new Color(1f, 0.55f, 0.75f, 1f);
        [SerializeField] private Color otherTamerRendererColor = new Color(1f, 0.85f, 0.15f, 1f);
        [SerializeField] private Color heartColor = new Color(1f, 0.2f, 0.35f, 1f);

        private EntityView _entityView;
        private Entity _boundEntity;
        private Entity _player;
        private TamingComponent _taming;
        private MaterialPropertyBlock _propertyBlock;

        private Transform _uiRoot;
        private Transform _barRoot;
        private Transform _barFill;
        private SpriteRenderer _barFillRenderer;
        private GameObject _heartObject;
        private SpriteRenderer _heartRenderer;

        public void BindPlayer(Entity player)
        {
            _player = player;
        }

        public void BindPlayer(EntityView playerView)
        {
            _player = playerView != null ? playerView.BoundEntity : null;
        }

        private void Awake()
        {
            _entityView = GetComponent<EntityView>();
            if (targetRenderer == null)
            {
                targetRenderer = GetComponentInChildren<Renderer>();
            }

            _propertyBlock = new MaterialPropertyBlock();
            BuildUi();
        }

        private void LateUpdate()
        {
            if (_entityView == null || _uiRoot == null)
            {
                return;
            }

            RefreshBinding();

            if (_boundEntity == null || !_boundEntity.Active || _taming == null || _player == null)
            {
                _uiRoot.gameObject.SetActive(false);
                return;
            }

            float trust = _taming.GetTrust(_player.Id);
            float ratio = Mathf.Clamp01(trust / MaxTrust);
            bool tamedByPlayer = _taming.IsTamed && _taming.TamerId == _player.Id;
            bool tamedByOther = _taming.IsTamed && !tamedByPlayer;

            if (tamedByOther)
            {
                // Domesticada por el replicador u otra entidad: sin corazón ni barra,
                // y color amarillo para distinguirla de las domesticadas por el jugador.
                _uiRoot.gameObject.SetActive(false);
                ApplyRendererColor(otherTamerRendererColor);
                return;
            }

            _uiRoot.gameObject.SetActive(true);
            _uiRoot.position = transform.position + Vector3.up * HeightAboveCreature;

            var mainCamera = Camera.main;
            if (mainCamera != null)
            {
                _uiRoot.rotation = mainCamera.transform.rotation;
            }

            if (tamedByPlayer)
            {
                _barRoot.gameObject.SetActive(false);
                _heartObject.SetActive(true);
                _heartRenderer.color = heartColor;
                ApplyRendererColor(tamedRendererColor);
                return;
            }

            _barRoot.gameObject.SetActive(true);
            _heartObject.SetActive(false);

            float fillWidth = BarWidth * ratio;
            _barFillRenderer.color = Color.Lerp(progressStartColor, progressEndColor, ratio);
            _barFill.localScale = new Vector3(Mathf.Max(fillWidth, 0.0001f), BarHeight, 1f);
            _barFill.localPosition = new Vector3(-BarWidth * 0.5f + fillWidth * 0.5f, 0f, 0f);

            ApplyRendererColor(Color.Lerp(wildRendererColor, tamedRendererColor, ratio));
        }

        private void RefreshBinding()
        {
            if (_entityView.BoundEntity == null)
            {
                _boundEntity = null;
                _taming = null;
                return;
            }

            if (!ReferenceEquals(_boundEntity, _entityView.BoundEntity))
            {
                _boundEntity = _entityView.BoundEntity;
                _taming = GetEnabledTamingComponent(_boundEntity);
                return;
            }

            if (_taming == null || !_taming.Enabled)
            {
                _taming = GetEnabledTamingComponent(_boundEntity);
            }
        }

        private static TamingComponent GetEnabledTamingComponent(Entity entity)
        {
            var components = entity.GetComponents<TamingComponent>();
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Enabled)
                {
                    return components[i];
                }
            }

            return null;
        }

        private void ApplyRendererColor(Color color)
        {
            if (targetRenderer == null || _propertyBlock == null)
            {
                return;
            }

            targetRenderer.GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetColor(BaseColorId, color);
            _propertyBlock.SetColor(ColorId, color);
            targetRenderer.SetPropertyBlock(_propertyBlock);
        }

        private void BuildUi()
        {
            var root = new GameObject("TamingUI");
            root.transform.SetParent(transform, false);
            _uiRoot = root.transform;

            var barRoot = new GameObject("GrowthBar");
            barRoot.transform.SetParent(_uiRoot, false);
            _barRoot = barRoot.transform;

            CreateSpriteObject(
                "Background",
                _barRoot,
                new Color(0f, 0f, 0f, 0.7f),
                new Vector3(BarWidth + 0.04f, BarHeight + 0.04f, 1f),
                1000);

            _barFillRenderer = CreateSpriteObject(
                "Fill",
                _barRoot,
                progressStartColor,
                new Vector3(BarWidth, BarHeight, 1f),
                1001).GetComponent<SpriteRenderer>();
            _barFill = _barFillRenderer.transform;

            _heartObject = new GameObject("TamedHeart");
            _heartObject.transform.SetParent(_uiRoot, false);
            _heartObject.transform.localScale = Vector3.one * 0.45f;

            _heartRenderer = _heartObject.AddComponent<SpriteRenderer>();
            _heartRenderer.sprite = GetSharedHeartSprite();
            _heartRenderer.color = heartColor;
            _heartRenderer.sortingOrder = 1002;
            _heartObject.SetActive(false);

            _uiRoot.gameObject.SetActive(false);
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

        private static Sprite GetSharedHeartSprite()
        {
            if (sharedHeartSprite != null)
            {
                return sharedHeartSprite;
            }

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;

            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = ((x + 0.5f) / size * 2f - 1f) * 1.35f;
                    float py = ((y + 0.5f) / size * 2f - 1f) * 1.35f;
                    float a = px * px + py * py - 1f;
                    bool inside = a * a * a - px * px * py * py * py <= 0f;
                    pixels[y * size + x] = inside
                        ? Color.white
                        : new Color(1f, 1f, 1f, 0f);
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            sharedHeartSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, size, size),
                new Vector2(0.5f, 0.5f),
                size);
            return sharedHeartSprite;
        }
    }
}
