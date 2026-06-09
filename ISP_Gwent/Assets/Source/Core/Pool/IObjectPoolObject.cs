namespace Core.Pool
{
    public interface IObjectPoolObject
    {
        void OnGet();
        void OnRelease();
    }
}