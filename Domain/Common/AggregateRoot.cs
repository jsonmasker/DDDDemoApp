using Domain.Common;

namespace Domain.Common
{
    public abstract class AggregateRoot : Entity
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        
        protected AggregateRoot() : base() { }
        protected AggregateRoot(Guid id) : base(id) { }
        
        public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        
        protected void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }
        
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
    
    public interface IDomainEvent
    {
        DateTime OccurredOn { get; }
    }
}