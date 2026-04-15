using System;
using System.Collections.Generic;

public static class ServiceLocator
{
    private static readonly Dictionary<Type, Func<object>> _factories = new();
    private static readonly Dictionary<Type, object> _instances = new();

    public static void Register<TInterface>(Func<TInterface> factory)
    {
        var type = typeof(TInterface);
        if (_factories.ContainsKey(type))
            throw new InvalidOperationException($"Service '{type.Name}' already registered.");
        _factories[type] = () => factory();
    }

    public static TInterface Get<TInterface>()
    {
        var type = typeof(TInterface);

        if (_instances.TryGetValue(type, out var existing))
            return (TInterface)existing;

        if (!_factories.TryGetValue(type, out var factory))
            throw new InvalidOperationException($"Service '{type.Name}' not registered.");

        var instance = factory();
        _instances[type] = instance;
        return (TInterface)instance;
    }

    public static void Clear()
    {
        _factories.Clear();
        _instances.Clear();
    }
}