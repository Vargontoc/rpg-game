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

    private Entity _player;
    private MovementComponent _playerMovement = new(5f);
    private HealthComponent  _creatureHealth = new(100);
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



        _player = new Entity("player");
        _player.AddComponent(new HealthComponent(100));
        _player.AddComponent(_playerMovement);

        _creature = new Entity("creature");
        _creature.AddComponent(_creatureHealth);
        _creature.AddComponent(new MovementComponent(2f));

        _resource = new Entity("Arbol");
        _resource.AddComponent(new ResourceComponent("wood",50));
        _resource.AddComponent(new ResourceComponent("fruta",10));

        _resource.Transform.Position = new GameCore.Mathematics.Vector3(0, 0, 20);
        playerView.Bind(_player);
        creatureView.Bind(_creature);
        resourceView.Bind(_resource);

        _moveaction = input.actions["Player/Move"];
        _moveaction.Enable();


        _world.AddEntity(_player);
        _world.AddEntity(_creature);
        _world.AddEntity(_resource);

       // SpawnCreatures();
        if (hud != null)
        {
            hud.Bind(_world);
        }
    }


    private void SpawnCreatures()
    {
        if(creaturePrefab == null || columns <= 0) return;

        for(int i = 0; i < creatureCount; i++)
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
        if(Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            _creatureHealth.TakeDamage(10);
        }

        if(Keyboard.current.lKey.wasPressedThisFrame)
        {
            _resource.GetComponents<ResourceComponent>()[0].Collect(5);
        }
        if(Keyboard.current.kKey.wasPressedThisFrame)
        {
            _resource.GetComponents<ResourceComponent>()[1].Collect(2);
        }
        
        Vector2 move = _moveaction.ReadValue<Vector2>();
        if(move.sqrMagnitude > 0f)
        {
            var previous = playerController.transform.position;
            var displacemente = _playerMovement.CalculateDisplacement(new GameCore.Mathematics.Vector3(move.x, 0, move.y), Time.deltaTime);
            CollisionFlags flags = playerController.Move(new Vector3(displacemente.X, displacemente.Y, displacemente.Z));

            var efectiveness = playerController.transform.position - previous;
            playerView.SyncPositionToCore();

            Debug.DrawRay(previous, new Vector3(displacemente.X, displacemente.Y, displacemente.Z), Color.red);
            Debug.DrawRay(previous, efectiveness, Color.green);

            Debug.Log($"flags={flags}, deseado={displacemente}, real={efectiveness}, " +
          $"player={playerController.transform.position}, core={_player.Transform.Position}");
        }   
        _simulation.Update(Time.deltaTime);


    }
}