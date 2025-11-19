using Application.Commands.Orders;
using Application.Common;
using Domain.Repositories;
using Domain.Services;
using Domain.ValueObjects;

namespace Application.Handlers.Orders
{
    public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, Guid>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IOrderDomainService _orderDomainService;
        
        public CreateOrderCommandHandler(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IOrderDomainService orderDomainService)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _orderDomainService = orderDomainService;
        }
        
        public async Task<Guid> HandleAsync(CreateOrderCommand command)
        {
            var customer = await _customerRepository.GetByIdAsync(command.CustomerId);
            if (customer is null)
                throw new ArgumentException($"Customer with ID {command.CustomerId} not found");
                
            var shippingAddress = Address.Create(
                command.ShippingAddress.Street,
                command.ShippingAddress.City,
                command.ShippingAddress.State,
                command.ShippingAddress.PostalCode,
                command.ShippingAddress.Country
            );
            
            var order = await _orderDomainService.CreateOrderAsync(command.CustomerId, shippingAddress);
            
            await _orderRepository.AddAsync(order);
            
            return order.Id;
        }
    }
    
    public class AddOrderItemCommandHandler : ICommandHandler<AddOrderItemCommand>
    {
        private readonly IOrderRepository _orderRepository;
        
        public AddOrderItemCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task HandleAsync(AddOrderItemCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            var unitPrice = Money.Create(command.UnitPrice.Amount, command.UnitPrice.Currency);
            
            order.AddItem(command.ProductId, command.ProductName, unitPrice, command.Quantity);
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class UpdateOrderItemQuantityCommandHandler : ICommandHandler<UpdateOrderItemQuantityCommand>
    {
        private readonly IOrderRepository _orderRepository;
        
        public UpdateOrderItemQuantityCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task HandleAsync(UpdateOrderItemQuantityCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            order.UpdateItemQuantity(command.ProductId, command.NewQuantity);
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class RemoveOrderItemCommandHandler : ICommandHandler<RemoveOrderItemCommand>
    {
        private readonly IOrderRepository _orderRepository;
        
        public RemoveOrderItemCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task HandleAsync(RemoveOrderItemCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            order.RemoveItem(command.ProductId);
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class ConfirmOrderCommandHandler : ICommandHandler<ConfirmOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDomainService _orderDomainService;
        
        public ConfirmOrderCommandHandler(IOrderRepository orderRepository, IOrderDomainService orderDomainService)
        {
            _orderRepository = orderRepository;
            _orderDomainService = orderDomainService;
        }
        
        public async Task HandleAsync(ConfirmOrderCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            await _orderDomainService.ValidateOrderAsync(order);
            
            order.Confirm();
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class ShipOrderCommandHandler : ICommandHandler<ShipOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        
        public ShipOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task HandleAsync(ShipOrderCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            order.Ship();
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class DeliverOrderCommandHandler : ICommandHandler<DeliverOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        
        public DeliverOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task HandleAsync(DeliverOrderCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            order.MarkAsDelivered();
            
            await _orderRepository.UpdateAsync(order);
        }
    }
    
    public class CancelOrderCommandHandler : ICommandHandler<CancelOrderCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderDomainService _orderDomainService;
        
        public CancelOrderCommandHandler(IOrderRepository orderRepository, IOrderDomainService orderDomainService)
        {
            _orderRepository = orderRepository;
            _orderDomainService = orderDomainService;
        }
        
        public async Task HandleAsync(CancelOrderCommand command)
        {
            var order = await _orderRepository.GetByIdAsync(command.OrderId);
            if (order is null)
                throw new ArgumentException($"Order with ID {command.OrderId} not found");
                
            var canCancel = await _orderDomainService.CanCancelOrderAsync(order);
            if (!canCancel)
                throw new InvalidOperationException("Order cannot be cancelled in its current state");
                
            order.Cancel(command.Reason);
            
            await _orderRepository.UpdateAsync(order);
        }
    }
}