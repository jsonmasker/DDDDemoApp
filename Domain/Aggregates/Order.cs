using Domain.Common;
using Domain.Entities;
using Domain.Events;
using Domain.ValueObjects;

namespace Domain.Aggregates
{
    public class Order : AggregateRoot
    {
        private readonly List<OrderItem> _orderItems = new();
        
        public Guid CustomerId { get; private set; }
        public string OrderNumber { get; private set; } = string.Empty;
        public OrderStatus Status { get; private set; } = null!;
        public Address ShippingAddress { get; private set; } = null!;
        public DateTime OrderDate { get; private set; }
        public DateTime? ShippedDate { get; private set; }
        public DateTime? DeliveredDate { get; private set; }
        
        public IReadOnlyList<OrderItem> OrderItems => _orderItems.AsReadOnly();
        
        private Order() : base() { }
        
        private Order(Guid customerId, string orderNumber, Address shippingAddress)
            : base()
        {
            CustomerId = customerId;
            OrderNumber = orderNumber;
            Status = OrderStatus.Pending;
            ShippingAddress = shippingAddress;
            OrderDate = DateTime.UtcNow;
            
            AddDomainEvent(new OrderCreatedEvent(Id, CustomerId));
        }
        
        public static Order Create(Guid customerId, Address shippingAddress)
        {
            if (customerId == Guid.Empty)
                throw new ArgumentException("Customer ID cannot be empty", nameof(customerId));
                
            ArgumentNullException.ThrowIfNull(shippingAddress);
            
            var orderNumber = GenerateOrderNumber();
            return new Order(customerId, orderNumber, shippingAddress);
        }
        
        public void AddItem(Guid productId, string productName, Money unitPrice, int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Cannot modify order items when order is not pending");
                
            var existingItem = _orderItems.FirstOrDefault(x => x.ProductId == productId);
            
            if (existingItem is not null)
            {
                existingItem.UpdateQuantity(existingItem.Quantity + quantity);
            }
            else
            {
                var orderItem = OrderItem.Create(productId, productName, unitPrice, quantity);
                _orderItems.Add(orderItem);
            }
        }
        
        public void RemoveItem(Guid productId)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Cannot modify order items when order is not pending");
                
            var item = _orderItems.FirstOrDefault(x => x.ProductId == productId);
            if (item is not null)
            {
                _orderItems.Remove(item);
            }
        }
        
        public void UpdateItemQuantity(Guid productId, int newQuantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException("Cannot modify order items when order is not pending");
                
            var item = _orderItems.FirstOrDefault(x => x.ProductId == productId);
            if (item is null)
                throw new ArgumentException("Order item not found", nameof(productId));
                
            if (newQuantity <= 0)
            {
                _orderItems.Remove(item);
            }
            else
            {
                item.UpdateQuantity(newQuantity);
            }
        }
        
        public void Confirm()
        {
            ChangeStatus(OrderStatus.Confirmed);
        }
        
        public void Ship()
        {
            ChangeStatus(OrderStatus.Shipped);
            ShippedDate = DateTime.UtcNow;
        }
        
        public void MarkAsDelivered()
        {
            ChangeStatus(OrderStatus.Delivered);
            DeliveredDate = DateTime.UtcNow;
        }
        
        public void Cancel(string reason = "")
        {
            var oldStatus = Status;
            ChangeStatus(OrderStatus.Cancelled);
            AddDomainEvent(new OrderCancelledEvent(Id, CustomerId, reason));
        }
        
        public Money GetTotalAmount()
        {
            if (!_orderItems.Any())
                return Money.Zero("USD");
                
            var firstItem = _orderItems.First();
            var total = Money.Zero(firstItem.UnitPrice.Currency);
            
            foreach (var item in _orderItems)
            {
                total = total.Add(item.GetTotalPrice());
            }
            
            return total;
        }
        
        public int GetTotalItems()
        {
            return _orderItems.Sum(x => x.Quantity);
        }
        
        public bool IsEmpty => !_orderItems.Any();
        
        private void ChangeStatus(OrderStatus newStatus)
        {
            if (!Status.CanTransitionTo(newStatus))
                throw new InvalidOperationException($"Cannot change order status from {Status} to {newStatus}");
                
            var oldStatus = Status;
            Status = newStatus;
            
            AddDomainEvent(new OrderStatusChangedEvent(Id, oldStatus.Value, newStatus.Value));
        }
        
        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}";
        }
    }
}