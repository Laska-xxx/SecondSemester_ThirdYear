using System.Collections.Generic;
using UnityEngine;

public class CommandInvoker
{
    [SerializeField] private const int MaxHistorySize = 10; 

    private readonly List<ICommand> _history = new List<ICommand>();
    private readonly Queue<DeferredCommand> _spawnQueue = new Queue<DeferredCommand>();

    public void ExecuteCommand(ICommand command, Vector2 position)
    {
        command.Invoke(position);

        if (_history.Count >= MaxHistorySize)
        {
            _history.RemoveAt(0);
        }

        _history.Add(command);
    }

    public void QueueSpawnCommand(ICommand command, Vector2 position)
    {
        _spawnQueue.Enqueue(new DeferredCommand(command, position));
    }

    public void ExecuteSpawnQueue()
    {
        while (_spawnQueue.Count > 0)
        {
            var deferred = _spawnQueue.Dequeue();
            ExecuteCommand(deferred.Command, deferred.Position);
        }
    }

    public void Undo()
    {
        if (_history.Count > 0)
        {
            int lastIndex = _history.Count - 1;
            ICommand lastCommand = _history[lastIndex];

            lastCommand.Undo();
            _history.RemoveAt(lastIndex);
        }
    }

    private struct DeferredCommand
    {
        public ICommand Command { get; }
        public Vector2 Position { get; }

        public DeferredCommand(ICommand command, Vector2 position)
        {
            Command = command;
            Position = position;
        }
    }
}
