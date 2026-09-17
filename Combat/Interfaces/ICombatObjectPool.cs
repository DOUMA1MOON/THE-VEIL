namespace Game.Combat.Interfaces;

/// <summary>Engine-owned pool boundary. Combat never owns engine objects.</summary>
public interface ICombatObjectPool<T> where T : class
{
    T Rent();
    void Return(T item);
}
