namespace Self.Api.Middleware.Events;

internal static class EventBusConfiguration
{
    public static void ConfigureEventBusOptions<T>(
        this IServiceCollection services, 
        Action<EventBusOptions<T>> setup) 
        where T : new()
    {
        var _ = new EventBusOptions<T>();
        setup.Invoke(_);
    }
}