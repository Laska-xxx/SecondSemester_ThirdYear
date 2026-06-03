using Zenject;

namespace Features
{
    public class BulletPool : MonoMemoryPool<Bullet>
    {
        protected override void OnDespawned(Bullet item)
        {
            item.gameObject.SetActive(false);
        }

        protected override void OnSpawned(Bullet item)
        {
            item.gameObject.SetActive(true);
        }
    }
}