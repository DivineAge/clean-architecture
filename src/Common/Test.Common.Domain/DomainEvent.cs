namespace Test.Common.Domain;

public abstract class DomainEvent : IDomainEvent
{
    protected DomainEvent()
    {
        Id = Guid.NewGuid();
        OccurredOnUtc = DateTime.UtcNow;
    }
    protected DomainEvent(Guid id, DateTime occurredOn)
    {
        Id = id;
        OccurredOnUtc = occurredOn;
    }

    public Guid Id { get; init; }
    public DateTime OccurredOnUtc { get; init; }
}
