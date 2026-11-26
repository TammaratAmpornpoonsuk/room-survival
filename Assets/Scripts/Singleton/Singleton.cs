using System;

public abstract class Singleton<T> where T : Singleton<T>
{
    private static readonly Lazy<T> instance = new(() => (T)Activator.CreateInstance(typeof(T), nonPublic: true));

    public static T Instance => instance.Value;

    public static bool HasInstance => instance.IsValueCreated;

    protected Singleton() { }
}
