using UnityEngine;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    private static T instance;

    [SerializeField] private bool persistAcrossScenes;

    public static T Instance => instance;

    public static bool HasInstance => instance != null;

    private void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = (T)this;

        if(persistAcrossScenes)
        {
            transform.SetParent(null);
            DontDestroyOnLoad(gameObject);
        }

        OnSingletonAwake();
    }

    private void OnDestroy()
    {
        if(instance != this)
        {
            return;
        }

        OnSingletonDestroy();
        instance = null;
    }

    protected virtual void OnSingletonAwake() { }

    protected virtual void OnSingletonDestroy() { }
}
