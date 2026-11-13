using Microsoft.Extensions.DependencyInjection;

namespace MontVert.BuildingBlocks.Events;

/// <summary>
/// Implémentation minimale : appelle tous les handlers enregistrés, dans le même processus.
/// TODO (risque R5) : remplacer par un outbox persistant dans PostgreSQL une fois la base en place,
/// pour ne perdre aucun événement en cas de crash.
/// </summary>
internal sealed class InProcessEventBus(IServiceProvider serviceProvider) : IEventBus
{
    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent
    {
        using var scope = serviceProvider.CreateScope();
        var handlers = scope.ServiceProvider.GetServices<IIntegrationEventHandler<TEvent>>();
        foreach (var handler in handlers)
        {
            await handler.HandleAsync(@event, cancellationToken);
        }
    }
}

public static class EventBusServiceCollectionExtensions
{
    public static IServiceCollection AddInProcessEventBus(this IServiceCollection services)
        => services.AddSingleton<IEventBus, InProcessEventBus>();
}
