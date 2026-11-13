namespace MontVert.BuildingBlocks.Events;

/// <summary>Bus d'événements in-process (ADR-004). L'émetteur ne connaît pas ses consommateurs.</summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IIntegrationEvent;
}

/// <summary>Consommateur d'un événement. Implémenté (en internal) dans le module consommateur.</summary>
public interface IIntegrationEventHandler<in TEvent>
    where TEvent : IIntegrationEvent
{
    Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
}
