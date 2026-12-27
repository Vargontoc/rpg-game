using System.Collections.Generic;
using Game.Views;
using GameCore.Components;
using GameCore.Entities;
using GameCore.HUD;
using GameCore.Map;
using GameCore.Systems;
using UnityEngine;
using UnityEngine.InputSystem;

public class SandboxController : MonoBehaviour
{
    [SerializeField] private EntityView playerView;
    [SerializeField] private EntityView creatureView;
    [SerializeField] private EntityView resourceView;
    [SerializeField] private PlayerInput input;

    [SerializeField] private SimulationHUD hud;


    [SerializeField] private EntityView creaturePrefab;
    [SerializeField] private int creatureCount = 50;
    [SerializeField] private int columns = 10;
    [SerializeField] private float spacing = 2f;

    [SerializeField] private CharacterController playerController;

    [Header("Percepción")]
    [SerializeField] private EntityView wolfView;
    [SerializeField] private float eyeDetectionRadius = 15f;
    [SerializeField] private float eyeFieldOfView = 90f;

    private sealed class EyeBinding
    {
        public Entity Entity;
        public Transform Parent;
        public UnityEngine.Vector3 LocalPosition;
        public UnityEngine.Quaternion LocalRotation;
    }

    private readonly List<EyeBinding> _eyeBindings = new();

    private Entity _player;
    private MovementComponent _playerMovement = new(5f);
    private HealthComponent _creatureHealth = new(100);
    private Entity _creature;
    private Entity _resource;
    private InputAction _moveaction;

    private World _world = new();
    private Simulation _simulation;

    private void Start()
    {
        _world = new();
        _simulation = new(_world);
        _simulation.AddSystem(new HungerSystem());
        _simulation.AddSystem(new PerceptionSystem());

        ResolveWolfView();

        _player = new Entity("player", true, ToCore(playerView.transform.position));
        _player.Transform.Rotation = ToCoreRotation(playerView.transform.rotation);
        _player.AddComponent(new HealthComponent(100));
        _player.AddComponent(_playerMovement);
        playerView.Bind(_player);

        _creature = new Entity(
            "wolf",
            true,
            wolfView != null ? ToCore(wolfView.transform.position) : GameCore.Mathematics.Vector3.Zero);
        _creature.AddComponent(_creatureHealth);
        _creature.AddComponent(new MovementComponent(2f));
        _creature.AddComponent(new HungerComponent(100f, 1f));

        var creatureViewToBind = wolfView != null ? wolfView : creatureView;
        if (creatureViewToBind != null)
        {
            _creature.Transform.Position = ToCore(creatureViewToBind.transform.position);
            _creature.Transform.Rotation = ToCoreRotation(creatureViewToBind.transform.rotation);
            _creature.Transform.Scale = ToCore(creatureViewToBind.transform.localScale);
            creatureViewToBind.Bind(_creature);
        }

        if (resourceView != null)
        {
            _resource = new Entity("Arbol", true, new GameCore.Mathematics.Vector3(0, 0, 20));
            _resource.AddComponent(new ResourceComponent("wood", 50));
            _resource.AddComponent(new ResourceComponent("fruta", 10));
            resourceView.Bind(_resource);
        }

        _moveaction = input.actions["Player/Move"];
        _moveaction.Enable();

        _world.AddEntity(_player);
        _world.AddEntity(_creature);
        if (_resource != null)
        {
            _world.AddEntity(_resource);
        }

        BindEyes();

        // SpawnCreatures();
        if (hud != null)
        {
            hud.Bind(_world);
        }
    }

    private void ResolveWolfView()
    {
        if (wolfView == null)
        {
            var wolfObject = GameObject.Find("Wolf");
            if (wolfObject != null)
            {
                wolfView = wolfObject.GetComponent<EntityView>();
            }
        }

        if (wolfView != null)
        {
            return;
        }

        var perceptionViews = FindObjectsByType<PerceptionView>(FindObjectsInactive.Exclude);
        if (perceptionViews.Length > 0 && perceptionViews[0].transform.parent != null)
        {
            wolfView = perceptionViews[0].transform.parent.GetComponent<EntityView>();
        }
    }

    private void BindEyes()
    {
        var perceptionViews = FindObjectsByType<PerceptionView>(FindObjectsInactive.Exclude);

        foreach (var perceptionView in perceptionViews)
        {
            var view = perceptionView.GetComponent<EntityView>();
            if (view == null)
            {
                continue;
            }

            perceptionView.SetTarget(playerView);

            var eye = new Entity(view.name);
            eye.AddComponent(new PerceptionComponent(eyeDetectionRadius, eyeFieldOfView));
            eye.Transform.Position = ToCore(view.transform.position);
            eye.Transform.Rotation = ToCoreRotation(view.transform.rotation);
            eye.Transform.Scale = ToCore(view.transform.localScale);

            var binding = new EyeBinding
            {
                Entity = eye,
                Parent = view.transform.parent,
                LocalPosition = view.transform.localPosition,
                LocalRotation = view.transform.localRotation,
            };

            view.Bind(eye);
            _world.AddEntity(eye);
            _eyeBindings.Add(binding);
        }
    }

    private static GameCore.Mathematics.Vector3 ToCore(UnityEngine.Vector3 value)
    {
        return new GameCore.Mathematics.Vector3(value.x, value.y, value.z);
    }

    private static System.Numerics.Quaternion ToCoreRotation(UnityEngine.Quaternion value)
    {
        return new System.Numerics.Quaternion(value.x, value.y, value.z, value.w);
    }

    private void SyncEyesFromUnity()
    {
        for (int i = 0; i < _eyeBindings.Count; i++)
        {
            var binding = _eyeBindings[i];
            if (binding.Entity == null)
            {
                continue;
            }

            UnityEngine.Vector3 worldPosition;
            UnityEngine.Quaternion worldRotation;

            if (binding.Parent != null)
            {
                worldPosition = binding.Parent.TransformPoint(binding.LocalPosition);
                worldRotation = binding.Parent.rotation * binding.LocalRotation;
            }
            else
            {
                worldPosition = binding.LocalPosition;
                worldRotation = binding.LocalRotation;
            }

            binding.Entity.Transform.Position = ToCore(worldPosition);
            binding.Entity.Transform.Rotation = ToCoreRotation(worldRotation);
        }
    }

    private void SpawnCreatures()
    {
        if (creaturePrefab == null || columns <= 0) return;

        for (int i = 0; i < creatureCount; i++)
        {
            var entity = new Entity("creature_" + i);
            entity.AddComponent(new HungerComponent(100f, UnityEngine.Random.Range(1f, 5f)));

            int column = i % columns;
            int row = i / columns;
            entity.Transform.Position = new GameCore.Mathematics.Vector3(column * spacing, 0, row * spacing);

            _world.AddEntity(entity);
            var instance = Instantiate(creaturePrefab);
            instance.Bind(entity);
        }
    }

    private void OnDestroy()
    {
        _moveaction?.Disable();
    }

    private void Update()
    {
        if (Keyboard.current != null)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                _creatureHealth.TakeDamage(10);
            }

            if (Keyboard.current.lKey.wasPressedThisFrame && _resource != null)
            {
                _resource.GetComponents<ResourceComponent>()[0].Collect(5);
            }

            if (Keyboard.current.kKey.wasPressedThisFrame && _resource != null)
            {
                _resource.GetComponents<ResourceComponent>()[1].Collect(2);
            }
        }

        if (_moveaction != null)
        {
            Vector2 move = _moveaction.ReadValue<Vector2>();
            if (move.sqrMagnitude > 0f)
            {
                var previous = playerController.transform.position;
                var displacemente = _playerMovement.CalculateDisplacement(
                    new GameCore.Mathematics.Vector3(move.x, 0, move.y),
                    Time.deltaTime);
                CollisionFlags flags = playerController.Move(new Vector3(displacemente.X, displacemente.Y, displacemente.Z));

                var efectiveness = playerController.transform.position - previous;
                playerView.SyncPositionToCore();

                Debug.DrawRay(previous, new Vector3(displacemente.X, displacemente.Y, displacemente.Z), Color.red);
                Debug.DrawRay(previous, efectiveness, Color.green);

                Debug.Log($"flags={flags}, deseado={displacemente}, real={efectiveness}, " +
                          $"player={playerController.transform.position}, core={_player.Transform.Position}");
            }
        }

        if (wolfView != null)
        {
            wolfView.SyncPositionToCore();
        }

        SyncEyesFromUnity();
        _simulation.Update(Time.deltaTime);
    }
}
