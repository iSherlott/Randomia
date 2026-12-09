using System;
using System.Collections.Generic;

namespace Core.Events;

public class EventBus
{
    private readonly Dictionary<Type, List<Action<GameEvent>>> _subs = new();

    public void Subscribe<T>(Action<T> handler) where T : GameEvent
    {
        var type = typeof(T);
        if (!_subs.ContainsKey(type))
            _subs[type] = new();

        _subs[type].Add(e => handler((T)e));
    }

    public void Publish(GameEvent evt)
    {
        var type = evt.GetType();
        if (!_subs.ContainsKey(type)) return;

        foreach (var h in _subs[type])
            h(evt);
    }
}
