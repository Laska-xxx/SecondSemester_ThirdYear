using UnityEngine;

public class SpawnPrefabCommand : ICommand
{
    private readonly GameObject _prefab;
    private GameObject _spawnedObject;

    public SpawnPrefabCommand(GameObject prefab)
    {
        _prefab = prefab;
    }

    public void Invoke(Vector2 position)
    {
        if (_prefab == null)
        {
            return;
        }

        Vector3 spawnPosition = new Vector3(position.x, position.y, 0);
        _spawnedObject = GameObject.Instantiate(_prefab, spawnPosition, Quaternion.identity);
    }

    public void Undo()
    {
        if (_spawnedObject != null)
        {
            GameObject.Destroy(_spawnedObject);
        }
    }
}