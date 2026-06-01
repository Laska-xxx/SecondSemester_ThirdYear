namespace Core.OwnEventSystem
{
    public interface IObservable
    {
        void RegisterObserver(IGameEventListener observer);
        void RemoveObserver(IGameEventListener observer);
        void Notify();
    }
}