namespace UltimateTowerDefense
{
    public interface IPoolable
    {
        void OnSpawn(WeaponPoolManager pool);
        void OnDespawn();
    }
}