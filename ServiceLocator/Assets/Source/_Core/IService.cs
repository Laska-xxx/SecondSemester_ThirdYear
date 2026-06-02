namespace Core
{
    public interface IService
    {
        T GetService<T>();
    }
}