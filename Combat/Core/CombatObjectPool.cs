using System;
using System.Collections.Generic;
using Game.Combat.Interfaces;

namespace Game.Combat.Core;

/// <summary>Engine-agnostic object pool for Combat-owned lightweight runtime objects.</summary>
public sealed class CombatObjectPool<T> : ICombatObjectPool<T> where T : class
{
    private readonly Stack<T> _pool = new();
    private readonly HashSet<T> _pooled = new();
    private readonly Func<T> _factory;
    private readonly int _maxSize;
    public CombatObjectPool(Func<T> factory, int maxSize = 256)
    { _factory = factory ?? throw new ArgumentNullException(nameof(factory)); _maxSize = Math.Max(1, maxSize); }
    public T Rent() { if (_pool.Count == 0) return _factory(); var item = _pool.Pop(); _pooled.Remove(item); return item; }
    public void Return(T item) { if (item is null || _pooled.Contains(item) || _pool.Count >= _maxSize) return; _pooled.Add(item); _pool.Push(item); }
    public int Count => _pool.Count;
    public void Clear() { _pool.Clear(); _pooled.Clear(); }
}
