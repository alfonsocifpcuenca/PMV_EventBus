using UnityEngine;

public static class Program
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Main()
    {
        RegisterServices();
    }

    private static void RegisterServices()
    {
        ServiceLocator.Register<IEventService>(() => new EventService());
    }
}
