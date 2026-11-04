using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "New Signal Rack", menuName = "Fracta/Signals/Signal Rack", order = -99)]
public class SignalRack : ScriptableObject
{
    [ReadOnly, SerializeField] 
    private List<string> currentSignals = new List<string>();
    
    private Dictionary<int, ISignal> signals = new ();


    public Signal AddSignal(string signalName)
    {
        Signal signal;
        if (currentSignals.Contains(signalName))
        {
            var key = signalName.GetHashCode();
            var surrogate = signals[key];

            if (surrogate.argumentType == typeof(void))
            {
                signal = surrogate as Signal;
            }
            else
            {
                signal = new Signal();
                signals[key] = signal;
            }
        }
        
        currentSignals.Add(signalName);
        signal = new Signal();
        signals.Add(signalName.GetHashCode(), signal);
        
        return signal;
    }
    
    public Signal<T> AddSignal<T>(string signalName)
    {
        Signal<T> signal;
        if (signals.ContainsKey(signalName.GetHashCode()))
        {
            var key = signalName.GetHashCode();
            var surrogate = signals[key];

            if (surrogate.argumentType == typeof(T))
            {
                signal = surrogate as Signal<T>;
            }
            else
            {
                signal = new Signal<T>();
                signals[key] = signal;
            }
        }
        
        if(!currentSignals.Contains(signalName))
            currentSignals.Add(signalName);
        
        signal = new Signal<T>();
        signals.Add(signalName.GetHashCode(), signal);
        
        return signal;
    }

    public Signal GetSignal(string signalName)
    {
        var key = signalName.GetHashCode();
        
        if(signals.ContainsKey(key) && signals[key].argumentType == typeof(void))
            return signals[key] as Signal;
        
        return AddSignal(signalName);
    }

    public Signal<T> GetSignal<T>(string signalName)
    {
        var key = signalName.GetHashCode();
        
        if(signals.ContainsKey(key) && signals[key].argumentType == typeof(T))
            return signals[key] as Signal<T>;
        
        return AddSignal<T>(signalName);
    }
}