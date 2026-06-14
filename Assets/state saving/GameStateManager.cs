using UnityEngine;
using System.Collections.Generic;

public class GameStateManager : MonoBehaviour
{
    public static GameStateManager Instance;

    private Dictionary<string, object> stateData = new Dictionary<string, object>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Save<T>(string key, T value)
    {
        if (stateData.ContainsKey(key))
            stateData[key] = value;
        else
            stateData.Add(key, value);
    }

    public T Load<T>(string key, T defaultValue = default)
    {
        if (stateData.ContainsKey(key))
            return (T)stateData[key];
        return defaultValue;
    }

    public bool HasKey(string key)
    {
        return stateData.ContainsKey(key);
    }

    public void ClearAllState()
    {
        stateData.Clear();
    }
}
