using Application.Common;
using Application.DTOs;

namespace Application.Commands.Orders
{
    public class CreateOrderCommand : ICommand<Guid>
    {
        public Guid CustomerId { get; set; }
        public AddressDto ShippingAddress { get; set; } = null!;
    }
    
    public class AddOrderItemCommand : ICommand
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public MoneyDto UnitPrice { get; set; } = null!;
        public int Quantity { get; set; }
    }
    
    public class UpdateOrderItemQuantityCommand : ICommand
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int NewQuantity { get; set; }
    }
    
    public class RemoveOrderItemCommand : ICommand
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
    }
    
    public class ConfirmOrderCommand : ICommand
    {
        public Guid OrderId { get; set; }
    }
    
    public class ShipOrderCommand : ICommand
    {
        public Guid OrderId { get; set; }
    }
    
    public class DeliverOrderCommand : ICommand
    {
        public Guid OrderId { get; set; }
    }
    
    public class CancelOrderCommand : ICommand
    {
        public Guid OrderId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}