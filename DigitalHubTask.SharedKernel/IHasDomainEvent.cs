namespace DigitalHubTask.SharedKernel
{
    public interface IHasDomainEvent
    {
        IReadOnlyList<IDomainEvent> DomainEvents { get; }
        void RaiseDomainEvent(IDomainEvent domainEvent);
        void ClearDomainEvents();
    }
}
