namespace HW11
{
    public interface IPoolable
    {
        bool IsActive { get; }
        void Activate();
        void Deactivate();
        void Reset();
    }
}
