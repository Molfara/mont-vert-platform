namespace MontVert.BuildingBlocks.Events;

/// <summary>
/// Événement métier publié par un module et consommé par d'autres (ADR-004).
/// Les événements sont déclarés dans le projet *.Contracts du module émetteur.
/// </summary>
public interface IIntegrationEvent
{
    Guid EventId { get; }
    DateTimeOffset OccurredAt { get; }
}

/// <summary>Base pratique pour déclarer un événement sous forme de record.</summary>
public abstract record IntegrationEvent : IIntegrationEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; init; } = DateTimeOffset.UtcNow;
}
