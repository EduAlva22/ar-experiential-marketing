using System;
using System.Collections.Generic;

public static class EventBus
{
    private static Dictionary<Type, Action<object>> eventDictionary = new Dictionary<Type, Action<object>>();

    public static void Subscribe<T>(Action<T> action)
    {
        if (!eventDictionary.ContainsKey(typeof(T)))
        {
            eventDictionary.Add(typeof(T), null);
        }
        eventDictionary[typeof(T)] += obj => action((T)obj);
    }

    public static void Unsubscribe<T>(Action<T> action)
    {
        if (eventDictionary.ContainsKey(typeof(T)))
        {
            eventDictionary[typeof(T)] -= obj => action((T)obj);
        }
    }

    public static void Publish<T>(T message)
    {
        if (eventDictionary.ContainsKey(typeof(T)))
        {
            eventDictionary[typeof(T)]?.Invoke(message);
        }
    }
    public static void Clear()
    {
        eventDictionary.Clear();
    }
}
