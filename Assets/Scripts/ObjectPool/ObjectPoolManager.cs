using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    private readonly Dictionary<Component, object> pools = new();

    [SerializeField] private int defaultCapacity = 10;
    [SerializeField] private int maxSize = 100;

    public ComponentPool<T> GetPool<T>(T prefab) where T : Component, IPoolable<T>
    {
        if(!pools.TryGetValue(prefab, out object pool))
        {
            pool = new ComponentPool<T>(prefab, transform, defaultCapacity, maxSize);
            pools.Add(prefab, pool);
        }

        return (ComponentPool<T>)pool;
    }
}
