namespace Core
{
    public interface IObserver
    {
        void UpdateState(float normalizedTime);
    }
}