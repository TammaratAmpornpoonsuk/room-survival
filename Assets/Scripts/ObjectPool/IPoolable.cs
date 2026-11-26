using System;

public interface IPoolable<T>
{
    void OnSpawn(Action<T> despawnCallback);
    void OnDespawn();
}