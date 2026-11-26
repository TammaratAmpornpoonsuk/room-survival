using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class ComponentPool<T> where T : Component, IPoolable<T>
{
    private readonly T prefab;
    private readonly Transform root;
    private readonly ObjectPool<T> pool;
    private readonly Action<T> releaseCallback;

    public ComponentPool(T prefab, Transform root, int defaultCapacity, int maxSize)
    {
        this.prefab = prefab;
        this.root = root;
        releaseCallback = Release;
        pool = new ObjectPool<T>(Create, null, OnRelease, OnDestroyItem, collectionCheck: true, defaultCapacity, maxSize);
    }

    public T Spawn(Vector3 position, Quaternion rotation, Transform parent = null)
    {
        T item = pool.Get();
        item.transform.SetParent(parent != null ? parent : root, false);
        item.transform.SetPositionAndRotation(position, rotation);
        item.gameObject.SetActive(true);
        item.OnSpawn(releaseCallback);
        return item;
    }

    public void Release(T item) => pool.Release(item);

    public void Prewarm(int count)
    {
        using(ListPool<T>.Get(out List<T> temp))
        {
            for(int i = 0; i < count; i++)
            {
                temp.Add(pool.Get());
            }

            foreach(T item in temp)
            {
                pool.Release(item);
            }
        }
    }

    public void Clear() => pool.Clear();

    private T Create()
    {
        T item = GameObject.Instantiate(prefab, root);
        item.gameObject.SetActive(false);
        return item;
    }

    private void OnRelease(T item)
    {
        item.OnDespawn();
        item.gameObject.SetActive(false);
        item.transform.SetParent(root, false);
    }

    private void OnDestroyItem(T item)
    {
        if(item != null)
        {
            GameObject.Destroy(item.gameObject);
        }
    }
}