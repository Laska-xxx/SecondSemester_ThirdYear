using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform playerPos;
    
    private Camera _mainCamera;
    private CommandInvoker _invoker;
    private GameInputs _inputs;

    private void Awake()
    {
        _invoker = new CommandInvoker();
        _inputs = new GameInputs();
        _mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        _inputs.Game.Enable();

        _inputs.Game.MovePlayer.performed += OnMovePlayer;
        _inputs.Game.SpawnObj.performed += OnSpawnObj;
        _inputs.Game.PerformSpawn.performed += OnConfirmQueue;
        _inputs.Game.Undo.performed += OnUndo;
    }

    private void OnDisable()
    {
        _inputs.Game.MovePlayer.performed -= OnMovePlayer;
        _inputs.Game.SpawnObj.performed -= OnSpawnObj;
        _inputs.Game.PerformSpawn.performed -= OnConfirmQueue;
        _inputs.Game.Undo.performed -= OnUndo;

        _inputs.Game.Disable();
    }

    private Vector2 GetMousePos()
    {
        Vector2 screenPos = _inputs.Game.MousePos.ReadValue<Vector2>();
        return _mainCamera.ScreenToWorldPoint(screenPos);
    }

    private void OnMovePlayer(InputAction.CallbackContext context)
    {
        ICommand moveCommand = new PlayerMoveCommand(playerPos);
        _invoker.ExecuteCommand(moveCommand, GetMousePos());
    }

    private void OnSpawnObj(InputAction.CallbackContext context)
    {
        ICommand spawnCommand = new SpawnPrefabCommand(prefab);
        _invoker.QueueSpawnCommand(spawnCommand, GetMousePos());
    }

    private void OnConfirmQueue(InputAction.CallbackContext context)
    {
        _invoker.ExecuteSpawnQueue();
    }

    private void OnUndo(InputAction.CallbackContext context)
    {
        _invoker.Undo();
    }
}