using GameCore.Components;
using GameCore.Entities;
using UnityEngine;
using UnityEngine.InputSystem;

public class SandboxController : MonoBehaviour
{
    [SerializeField] private EntityView playerView;
    [SerializeField] private EntityView creatureView;
    [SerializeField] private EntityView resourceView;

    [SerializeField] private PlayerInput input;

    private Entity _player;
    private MovementComponent _playerMovement = new(5f);
    private HealthComponent  _creatureHealth = new(100);
    private Entity _creature;
    private Entity _resource;
    private InputAction _moveaction;


    private void Start()
    {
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
            _playerMovement.Move(new GameCore.Mathematics.Vector3(move.x, 0, move.y), Time.deltaTime);
        }


    }
}