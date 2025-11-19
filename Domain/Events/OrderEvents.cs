using Domain.Common;

namespace Domain.Events
{
    public class OrderCreatedEvent : IDomainEvent
    {
        public Guid OrderId { get; }
        public Guid CustomerId { get; }
        public DateTime OccurredOn { get; }
        
        public OrderCreatedEvent(Guid orderId, Guid customerId)
        {
            OrderId = orderId;
            CustomerId = customerId;
            OccurredOn = DateTime.UtcNow;
        }
    }
    
    public class OrderStatusChangedEvent : IDomainEvent
    {
        public Guid OrderId { get; }
        public string OldStatus { get; }
        public string NewStatus { get; }
        public DateTime OccurredOn { get; }
        
        public OrderStatusChangedEvent(Guid orderId, string oldStatus, string newStatus)
        {
            OrderId = orderId;
            OldStatus = oldStatus;
            NewStatus = newStatus;
            OccurredOn = DateTime.UtcNow;
        }
    }
    
    public class OrderCancelledEvent : IDomainEvent
    {
        public Guid OrderId { get; }
        public Guid CustomerId { get; }
        public string Reason { get; }
        public DateTime OccurredOn { get; }
        
        public OrderCancelledEvent(Guid orderId, Guid customerId, string reason)
        {
            OrderId = orderId;
            CustomerId = customerId;
            Reason = reason;
            OccurredOn = DateTime.UtcNow;
        }
    }
}