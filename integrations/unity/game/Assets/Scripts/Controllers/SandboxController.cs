using System.Collections.Generic;
using Custom;
using Game.Views;
using GameCore.Actions;
using GameCore.Components;
using GameCore.Components.Replicator;
using GameCore.Entities;
using GameCore.Enums;
using GameCore.Handlers;
using GameCore.HUD;
using GameCore.Map;
using GameCore.Systems;
using GameCore.Systems.Replicator;
using UnityEngine;
using UnityEngine.InputSystem;

public class SandboxController : MonoBehaviour
{
    private const float CreatureRotationSpeed = 720f;

    [Header("World Events")]
    [SerializeField] private EntityView foodPrefab;
    [SerializeField] private float foodPlacementDistance = 2f;
    [SerializeField] private float foodReactionRadius = 5f;

    private readonly PlaceFoodAction _placeFoodAction = new();
    private readonly EventHistoryHandler _eventHistory = new();
    
    private InputAction _placeFoodInput;

    [Header("Jugador")]
    [SerializeField] private EntityView playerView;
    [SerializeField] private PlayerInput input;
    [SerializeField] private SimulationHUD hud;
    [SerializeField] private CharacterController playerController;


    [Header("Criaturas")]
    [SerializeField] private EntityView wolfPrefab;
    [SerializeField] private EntityView wolfView;
    [SerializeField] private float eyeDetectionRadius = 15f;
    [SerializeField] private float eyeFieldOfView = 90f;

    [SerializeField] private int creatureCount = 12;
    [SerializeField] private int columns = 4;
    [SerializeField] private float spacing = 4;



    [Header("Replicador")]
    [SerializeField] private EntityView replicatorView;
    [SerializeField] private ReplicatorHUD replicatorHud;


    private sealed class EyeBinding
    {
        public Entity Entity;
        public Transform Parent;
        public UnityEngine.Vector3 LocalPosition;
        public UnityEngine.Quaternion LocalRotation;
    }

    private readonly List<EyeBinding> _eyeBindings = new();
    private readonly List<EntityView> _creatureViews = new();
    private FoodViewEventHandler _foodViewEventHandler;

    private Entity _player;
    private MovementComponent _playerMovement = new(5f);
    private HealthComponent _creatureHealth = new(100);
    private Entity _creature;
    private Entity _replicator;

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
        _simulation.AddSystem(new CreatureBehaviourSystem());
        _simulation.AddSystem(new ReplicatorLearningSystem());
        _simulation.AddSystem(new ReplicatorBehaviourSystem());

        _simulation.AddHandler(new FoodPlacedEventHandler(foodReactionRadius));
        _simulation.AddHandler(new TamingSystem());
        _simulation.AddHandler(_eventHistory);
        _simulation.AddHandler(new ReplicatorObservationSystem());
        _foodViewEventHandler = new FoodViewEventHandler(foodPrefab);
        _simulation.AddHandler(_foodViewEventHandler);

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
        _creature.AddComponent(new CreatureBehaviourComponent());
        _creature.AddComponent(new TamingComponent());
        _creature.AddComponent(new PerceptionComponent(eyeDetectionRadius, eyeFieldOfView));
    
        var creatureViewToBind = wolfView;
        if (creatureViewToBind != null)
        {
            _creature.Transform.Position = ToCore(creatureViewToBind.transform.position);
            _creature.Transform.Rotation = ToCoreRotation(creatureViewToBind.transform.rotation);
            _creature.Transform.Scale = ToCore(creatureViewToBind.transform.localScale);
            creatureViewToBind.Bind(_creature);
            RegisterCreatureView(creatureViewToBind);
        }

        _replicator =  new Entity(
        "replicator",
        true,
        replicatorView != null ? ToCore(replicatorView.transform.position) : GameCore.Mathematics.Vector3.Zero);
        _replicator.AddComponent(new PerceptionComponent(15, 360));
        _replicator.AddComponent(new ReplicatorMemoryComponent());
        _replicator.AddComponent(new HealthComponent(500));
        _replicator.AddComponent(new ReplicatorKnowledgeComponent());
        _replicator.AddComponent(new ReplicatorBehaviourComponent());

        if(replicatorView != null)
        {
            _replicator.Transform.Position = ToCore(replicatorView.transform.position);
            _replicator.Transform.Rotation = ToCoreRotation(replicatorView.transform.rotation);
            _replicator.Transform.Scale = ToCore(replicatorView.transform.localScale);
            replicatorView.Bind(_replicator);
        }


        _moveaction = input.actions["Player/Move"];
        _placeFoodInput = input.actions["Player/PlaceFood"];
        _moveaction.Enable();

        _world.AddEntity(_player);
        _world.AddEntity(_creature);
        _world.AddEntity(_replicator);
        if (_resource != null)
        {
            _world.AddEntity(_resource);
        }

        BindEyes(wolfView);

        SpawnCreatures();
        if (hud != null)
        {
            hud.Bind(_world, _eventHistory);
        }

        if (replicatorHud == null)
        {
            replicatorHud = FindFirstObjectByType<ReplicatorHUD>(FindObjectsInactive.Include);
        }

        if (replicatorHud != null)
        {
            replicatorHud.Bind(_world, _replicator, replicatorView);
        }
    }

    private void ResolveWolfView()
    {
        if (wolfView != null && !wolfView.gameObject.scene.IsValid())
        {
            wolfView = null;
        }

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

    private void BindEyes(EntityView rootView)
    {
        if (rootView == null)
        {
            return;
        }

        var perceptionViews = rootView.GetComponentsInChildren<PerceptionView>(true);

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

    private void PlaceFood()
    {
        var position = _player.Transform.Position + _player.Transform.Forward * foodPlacementDistance;
        _placeFoodAction.TryExecute(_world, _player.Id, position, 20, out _);
    }

    private void SyncCreatureTransformsFromUnity()
    {
        for (int i = 0; i < _creatureViews.Count; i++)
        {
            var view = _creatureViews[i];
            if (view == null || view.BoundEntity == null)
            {
                continue;
            }

            view.SyncPositionToCore();
            view.BoundEntity.Transform.Rotation = ToCoreRotation(view.transform.rotation);
        }
    }

    private void SyncCreatureTransformsToUnity()
    {
        for (int i = 0; i < _creatureViews.Count; i++)
        {
            var view = _creatureViews[i];
            if (view != null && view.BoundEntity != null)
            {
                view.SyncTransform();
            }
        }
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
        var template = wolfPrefab != null ? wolfPrefab : wolfView;
        if (template == null || columns <= 0) return;

        for (int i = 0; i < creatureCount; i++)
        {
            var entity = new Entity("creature_" + i);
            entity.AddComponent(new HungerComponent(100f, UnityEngine.Random.Range(1f, 5f)));
            entity.AddComponent(new HealthComponent(100));
            entity.AddComponent(new CreatureBehaviourComponent());
            entity.AddComponent(new TamingComponent());
            entity.AddComponent(new MovementComponent(2f));
            entity.AddComponent(new PerceptionComponent(eyeDetectionRadius, eyeFieldOfView));

            int column = i % columns;
            int row = i / columns;
            entity.Transform.Position = new GameCore.Mathematics.Vector3(
                spacing + column * spacing,
                0,
                spacing + row * spacing);

            _world.AddEntity(entity);
            var instance = Instantiate(template);
            entity.Transform.Scale = ToCore(instance.transform.localScale);
            instance.Bind(entity);
            RegisterCreatureView(instance);
            BindEyes(instance);
        }
    }

    private void OnDestroy()
    {
        _moveaction?.Disable();
        _placeFoodInput?.Disable();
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

        if (_moveaction != null && playerController != null)
        {
            Vector2 move = _moveaction.ReadValue<Vector2>();
            if (move.sqrMagnitude > 0f)
            {
                var previous = playerController.transform.position;
                var displacemente = _playerMovement.CalculateDisplacement(
                    new GameCore.Mathematics.Vector3(move.x, 0, move.y),
                    Time.deltaTime);
                playerController.Move(new Vector3(displacemente.X, displacemente.Y, displacemente.Z));

                var efectiveness = playerController.transform.position - previous;

#if UNITY_EDITOR
                Debug.DrawRay(previous, new Vector3(displacemente.X, displacemente.Y, displacemente.Z), Color.red);
                Debug.DrawRay(previous, efectiveness, Color.green);
#endif
            }
        }

        if (playerView != null)
        {
            playerView.SyncPositionToCore();
            if (_player != null)
            {
                _player.Transform.Rotation = ToCoreRotation(playerView.transform.rotation);
            }
        }

        SyncCreatureTransformsFromUnity();

        if (_placeFoodInput != null && _placeFoodInput.WasPressedThisFrame())
        {
            PlaceFood();
        }

        SyncEyesFromUnity();
        _simulation.Update(Time.deltaTime);
        ExecuteCreatureMovement(Time.deltaTime);
        SyncCreatureTransformsToUnity();
        SyncEyesFromUnity();
        _foodViewEventHandler?.Cleanup(_world);
    }

    private void RegisterCreatureView(EntityView view)
    {
        _creatureViews.Add(view);
        BindTamingView(view);
        var colliders = view.GetComponentsInChildren<Collider>(true);
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i].gameObject != view.gameObject)
            {
                colliders[i].enabled = false;
            }
        }
    }

    private void BindTamingView(EntityView view)
    {
        if (view == null)
        {
            return;
        }

        var tamingViews = view.GetComponentsInChildren<CreatureTamingView>(true);
        if (tamingViews.Length == 0)
        {
            tamingViews = new[] { view.gameObject.AddComponent<CreatureTamingView>() };
        }

        for (int i = 0; i < tamingViews.Length; i++)
        {
            tamingViews[i].BindPlayer(_player);
        }
    }

    private void ExecuteCreatureMovement(float deltaTime)
    {
        if (!(deltaTime > 0f) || !float.IsFinite(deltaTime))
        {
            return;
        }

        for (int i = 0; i < _creatureViews.Count; i++)
        {
            var view = _creatureViews[i];
            if (view == null)
            {
                continue;
            }

            var entity = view.BoundEntity;
            if (entity == null || !entity.Active || !view.gameObject.activeInHierarchy)
            {
                continue;
            }

            var movement = GetEnabledMovementComponent(entity);
            var behaviour = GetEnabledBehaviourComponent(entity);
            if (movement == null || behaviour == null)
            {
                continue;
            }

            var controller = view.GetComponent<CharacterController>();
            if (controller == null || !controller.enabled || !controller.gameObject.activeInHierarchy)
            {
                continue;
            }

            var desired = behaviour.DesiredDirection;
            var direction = new UnityEngine.Vector3(desired.X, desired.Y, desired.Z);

            if (direction.sqrMagnitude <= 0.0001f)
            {
                continue;
            }

            var horizontalDirection = new UnityEngine.Vector3(direction.x, 0f, direction.z);
            if (horizontalDirection.sqrMagnitude > 0.0001f)
            {
                var targetRotation = Quaternion.LookRotation(horizontalDirection, Vector3.up);
                view.transform.rotation = Quaternion.RotateTowards(
                    view.transform.rotation,
                    targetRotation,
                    CreatureRotationSpeed * deltaTime);
                entity.Transform.Rotation = ToCoreRotation(view.transform.rotation);
            }

            var displacement = movement.CalculateDisplacement(ToCore(direction), deltaTime);
            if (displacement.X == 0f && displacement.Y == 0f && displacement.Z == 0f)
            {
                continue;
            }

            controller.Move(new UnityEngine.Vector3(
                displacement.X,
                displacement.Y,
                displacement.Z));
            view.SyncPositionToCore();
        }
    }

    private static MovementComponent GetEnabledMovementComponent(Entity entity)
    {
        var components = entity.GetComponents<MovementComponent>();
        for (int i = 0; i < components.Count; i++)
        {
            if (components[i].Enabled)
            {
                return components[i];
            }
        }

        return null;
    }

    private static CreatureBehaviourComponent GetEnabledBehaviourComponent(Entity entity)
    {
        var components = entity.GetComponents<CreatureBehaviourComponent>();
        for (int i = 0; i < components.Count; i++)
        {
            if (components[i].Enabled)
            {
                return components[i];
            }
        }

        return null;
    }
}
