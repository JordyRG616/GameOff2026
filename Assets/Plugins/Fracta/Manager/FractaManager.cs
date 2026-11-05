using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class FractaManager : MonoBehaviour
{
    private static Dictionary<string, FractaManager> ManagerMatrix = new();
    private static List<FractaManager> Managers => ManagerMatrix.Values.ToList();
    

    public static T GetManager<T>() where T : FractaManager
    {
        var key = typeof(T).Name;
        
        if (ManagerMatrix.ContainsKey(key))
            return ManagerMatrix[key] as T;
        
        throw new UnityException($"Manager of type {key} not found");
    }
    
    protected virtual void Awake()
    {
        var key = GetType().Name;
        ManagerMatrix.Add(key, this);
    }

    protected virtual void OnDestroy()
    {
        var key = GetType().Name;
        ManagerMatrix.Remove(key);
    }
}
