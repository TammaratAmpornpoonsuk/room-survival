using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolService
{
    private readonly Dictionary<Component, object> pools = new();

    private const int DEFAULT_CAPACITY = 10;
    private const int MAX_SIZE = 100;

    public ComponentPool<T> GetPool<T>(T prefab) where T : Component, IPoolable<T>
    {
        if(!pools.TryGetValue(prefab, out object pool))
        {
            pool = new ComponentPool<T>(prefab, null, DEFAULT_CAPACITY, MAX_SIZE);
            pools.Add(prefab, pool);
        }

        return (ComponentPool<T>)pool;
    }
}
