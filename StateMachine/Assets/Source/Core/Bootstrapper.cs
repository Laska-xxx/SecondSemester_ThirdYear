using Player;
using Core;
using GameState;
using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [SerializeField] private HUDView hudView;

    [Header("Player")]
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerGraphic playerGraphic;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject redZoneObject;

    [Header("Bullet")]
    [SerializeField] private GameObject projectilePrefab;

    private StateMachine _gameStateMachine;
    private StateMachine _playerStateMachine;
    private InputListener _inputListener;
    private PlayerStateInitializer _playerStateInitializer;

    private void Awake()
    {
        _inputListener = new InputListener();
        _inputListener.EnableSystemInput();

        playerMovement.Init(_inputListener);

        PlayerComponents playerComponents = new PlayerComponents(
            playerMovement.gameObject,
            playerGraphic.SpriteRenderers,
            firePoint,
            redZoneObject,
            projectilePrefab
        );

        _playerStateMachine = new StateMachine();
        _gameStateMachine = new StateMachine();

        _playerStateMachine.OnStateChanged += OnPlayerStateChanged;

        _playerStateInitializer = new PlayerStateInitializer(_playerStateMachine, playerComponents, _inputListener);

        GameContext gameContext = new GameContext(_inputListener, playerMovement, playerComponents, _playerStateMachine);
        _gameStateMachine.ChangeState(new GameplayState(gameContext, _gameStateMachine));
    }

    private void Update()
    {
        _gameStateMachine?.Update();
        _playerStateMachine?.Update();
    }

    private void OnPlayerStateChanged(BaseState state)
    {
        if (state != null)
        {
            hudView.UpdateStateDisplay(state.GetType().Name);
        }
    }

    private void OnDestroy()
    {
        _playerStateMachine.OnStateChanged -= OnPlayerStateChanged;

        _inputListener?.Dispose();
        _playerStateInitializer?.Dispose();
    }
}
