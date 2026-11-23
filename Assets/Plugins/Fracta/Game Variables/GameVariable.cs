using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameVariables
{
    private static List<IGameVariable> variables = new List<IGameVariable>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Clear()
    {
        variables = new List<IGameVariable>();
    }

    public static void Register(IGameVariable variable)
    {
        variables.Add(variable);
    }

    public static GameVariable<T> GetVariable<T>(string name)
    {
        var variable = variables.Find(x => x.Name == name);

        if (variable == null)
        {
            variable = new GameVariable<T>(name, default);
            variables.Add(variable);
        }
        
        return variable as GameVariable<T>;
    }

    public static string GetVariableAsString(string name)
    {
        var variable = variables.Find(x => x.Name == name);

        if (variable == null)
        {
            Debug.Log("No variable found with name: " + name);
            return null;
        }
        
        return variable.AsString;
    }

    public static async void SubscribeToVariableChanged(string name, Action callback)
    {
        IGameVariable variable = null;

        while (variable == null)
        {
            variable = variables.Find(x => x.Name == name);
            await Awaitable.NextFrameAsync();
        }
        
        variable.OnValueChangedVoid += callback;
    }
}

public interface IGameVariable
{
    public Action OnValueChangedVoid {get; set; }
    public string Name { get; }
    public string AsString { get; }
}

public class GameVariable<T> : IGameVariable
{
    public Signal<T> OnValueChanged = new();
    public Action OnValueChangedVoid { get; set; }
    
    private string _name;
    private T _value;

    public string Name => _name;
    public string AsString => _value.ToString();

    public T Value
    {
        get => _value;
        set
        {
            _value = value;
            OnValueChanged.Fire(_value);
            OnValueChangedVoid?.Invoke();
        }
    }

    private GameVariable() {}

    internal GameVariable(string name, T value)
    {
        _name = name;
        _value = value;
    }
    
    public static explicit operator T(GameVariable<T> variable) => variable.Value;

    public static implicit operator GameVariable<T>(string name)
    {
        return GameVariables.GetVariable<T>(name);
    }
}
