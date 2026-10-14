namespace Game.Scripts.Pool
{
    public interface IObjectPool<T>
    {
        T Get();
        void Release(T element);
    }
}