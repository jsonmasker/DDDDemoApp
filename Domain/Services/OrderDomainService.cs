using Domain.Aggregates;
using Domain.Entities;
using Domain.ValueObjects;

namespace Domain.Services
{
    public interface IOrderDomainService
    {
        Task<Order> CreateOrderAsync(Guid customerId, Address shippingAddress);
        Task<bool> CanCancelOrderAsync(Order order);
        Task<Money> CalculateOrderTotalAsync(Order order);
        Task ValidateOrderAsync(Order order);
    }
    
    public class OrderDomainService : IOrderDomainService
    {
        public Task<Order> CreateOrderAsync(Guid customerId, Address shippingAddress)
        {
            var order = Order.Create(customerId, shippingAddress);
            return Task.FromResult(order);
        }
        
        public Task<bool> CanCancelOrderAsync(Order order)
        {
            // Business rule: Can only cancel pending or confirmed orders
            var canCancel = order.Status == OrderStatus.Pending || 
                           order.Status == OrderStatus.Confirmed;
            return Task.FromResult(canCancel);
        }
        
        public Task<Money> CalculateOrderTotalAsync(Order order)
        {
            var total = order.GetTotalAmount();
            
            // Here you could add business logic for:
            // - Discounts
            // - Taxes
            // - Shipping costs
            // - Promotions
            
            return Task.FromResult(total);
        }
        
        public Task ValidateOrderAsync(Order order)
        {
            if (order.IsEmpty)
            {
                throw new InvalidOperationException("Order must contain at least one item");
            }
            
            if (order.GetTotalAmount().Amount <= 0)
            {
                throw new InvalidOperationException("Order total must be greater than zero");
            }
            
            // Add more validation rules as needed
            
            return Task.CompletedTask;
        }
    }
}