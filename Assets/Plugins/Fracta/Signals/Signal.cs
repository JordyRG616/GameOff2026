using System;

public interface ISignal
{
    public Type argumentType { get; }
}

public class Signal : ISignal
{
    private Action callback = () => { };
    
    public Type argumentType => typeof(void);

    
    public void Fire()
    {
        callback?.Invoke();
    }
    
    public void Enlist(Action callback)
    {
        this.callback += callback;
    }

    public void Delist(Action callback)
    {
        this.callback -= callback;
    }
}

public class Signal<T> : ISignal
{
    private Action<T> callback = _ => { };

    public Type argumentType => typeof(T);


    public void Fire(T arg)
    {
        callback?.Invoke(arg);
    }

    public void Enlist(Action<T> callback)
    {
        this.callback += callback;
    }

    public void Delist(Action<T> callback)
    {
        this.callback -= callback;
    }
}

public class OrderedSignal : ISignal
{
    public Type argumentType => typeof(void);

    
    public void Fire()
    {
    }
    
    public void Enlist(Action callback)
    {
    }

    public void Delist(Action callback)
    {
    }
}