using UnityEngine;

public class PlayerMoveCommand : ICommand
{
    private readonly Transform _playerPos;
    private Vector3 _prevPos;

    public PlayerMoveCommand(Transform characterTransform)
    {
        _playerPos = characterTransform;
    }

    public void Invoke(Vector2 position)
    {
        if (_playerPos == null)
        {
            return;
        }
        
        _prevPos = _playerPos.position;
        _playerPos.position = new Vector3(position.x, position.y, 0);
    }

    public void Undo()
    {
        if (_playerPos != null)
        {
            _playerPos.position = _prevPos;
        }
    }
}