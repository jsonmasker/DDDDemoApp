using Application.Common;
using Application.DTOs;
using Application.Queries.Orders;
using Domain.Repositories;

namespace Application.Handlers.Orders
{
    public class GetOrderByIdQueryHandler : IQueryHandler<GetOrderByIdQuery, OrderDto?>
    {
        private readonly IOrderRepository _orderRepository;
        
        public GetOrderByIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task<OrderDto?> HandleAsync(GetOrderByIdQuery query)
        {
            var order = await _orderRepository.GetByIdAsync(query.OrderId);
            
            if (order is null)
                return null;
                
            return MapToDto(order);
        }
        
        private static OrderDto MapToDto(Domain.Aggregates.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.Value,
                OrderDate = order.OrderDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                ShippingAddress = new AddressDto
                {
                    Street = order.ShippingAddress.Street,
                    City = order.ShippingAddress.City,
                    State = order.ShippingAddress.State,
                    PostalCode = order.ShippingAddress.PostalCode,
                    Country = order.ShippingAddress.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = new MoneyDto
                    {
                        Amount = item.UnitPrice.Amount,
                        Currency = item.UnitPrice.Currency
                    },
                    TotalPrice = new MoneyDto
                    {
                        Amount = item.GetTotalPrice().Amount,
                        Currency = item.GetTotalPrice().Currency
                    }
                }).ToList(),
                TotalAmount = new MoneyDto
                {
                    Amount = order.GetTotalAmount().Amount,
                    Currency = order.GetTotalAmount().Currency
                },
                TotalItems = order.GetTotalItems()
            };
        }
    }
    
    public class GetOrderByOrderNumberQueryHandler : IQueryHandler<GetOrderByOrderNumberQuery, OrderDto?>
    {
        private readonly IOrderRepository _orderRepository;
        
        public GetOrderByOrderNumberQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task<OrderDto?> HandleAsync(GetOrderByOrderNumberQuery query)
        {
            var order = await _orderRepository.GetByOrderNumberAsync(query.OrderNumber);
            
            if (order is null)
                return null;
                
            return MapToDto(order);
        }
        
        private static OrderDto MapToDto(Domain.Aggregates.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.Value,
                OrderDate = order.OrderDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                ShippingAddress = new AddressDto
                {
                    Street = order.ShippingAddress.Street,
                    City = order.ShippingAddress.City,
                    State = order.ShippingAddress.State,
                    PostalCode = order.ShippingAddress.PostalCode,
                    Country = order.ShippingAddress.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = new MoneyDto
                    {
                        Amount = item.UnitPrice.Amount,
                        Currency = item.UnitPrice.Currency
                    },
                    TotalPrice = new MoneyDto
                    {
                        Amount = item.GetTotalPrice().Amount,
                        Currency = item.GetTotalPrice().Currency
                    }
                }).ToList(),
                TotalAmount = new MoneyDto
                {
                    Amount = order.GetTotalAmount().Amount,
                    Currency = order.GetTotalAmount().Currency
                },
                TotalItems = order.GetTotalItems()
            };
        }
    }
    
    public class GetOrdersByCustomerIdQueryHandler : IQueryHandler<GetOrdersByCustomerIdQuery, IEnumerable<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;
        
        public GetOrdersByCustomerIdQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task<IEnumerable<OrderDto>> HandleAsync(GetOrdersByCustomerIdQuery query)
        {
            var orders = await _orderRepository.GetByCustomerIdAsync(query.CustomerId);
            
            return orders.Select(MapToDto);
        }
        
        private static OrderDto MapToDto(Domain.Aggregates.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.Value,
                OrderDate = order.OrderDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                ShippingAddress = new AddressDto
                {
                    Street = order.ShippingAddress.Street,
                    City = order.ShippingAddress.City,
                    State = order.ShippingAddress.State,
                    PostalCode = order.ShippingAddress.PostalCode,
                    Country = order.ShippingAddress.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = new MoneyDto
                    {
                        Amount = item.UnitPrice.Amount,
                        Currency = item.UnitPrice.Currency
                    },
                    TotalPrice = new MoneyDto
                    {
                        Amount = item.GetTotalPrice().Amount,
                        Currency = item.GetTotalPrice().Currency
                    }
                }).ToList(),
                TotalAmount = new MoneyDto
                {
                    Amount = order.GetTotalAmount().Amount,
                    Currency = order.GetTotalAmount().Currency
                },
                TotalItems = order.GetTotalItems()
            };
        }
    }
    
    public class GetAllOrdersQueryHandler : IQueryHandler<GetAllOrdersQuery, IEnumerable<OrderDto>>
    {
        private readonly IOrderRepository _orderRepository;
        
        public GetAllOrdersQueryHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        
        public async Task<IEnumerable<OrderDto>> HandleAsync(GetAllOrdersQuery query)
        {
            var orders = await _orderRepository.GetAllAsync();
            
            return orders.Select(MapToDto);
        }
        
        private static OrderDto MapToDto(Domain.Aggregates.Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                OrderNumber = order.OrderNumber,
                Status = order.Status.Value,
                OrderDate = order.OrderDate,
                ShippedDate = order.ShippedDate,
                DeliveredDate = order.DeliveredDate,
                ShippingAddress = new AddressDto
                {
                    Street = order.ShippingAddress.Street,
                    City = order.ShippingAddress.City,
                    State = order.ShippingAddress.State,
                    PostalCode = order.ShippingAddress.PostalCode,
                    Country = order.ShippingAddress.Country
                },
                OrderItems = order.OrderItems.Select(item => new OrderItemDto
                {
                    Id = item.Id,
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = new MoneyDto
                    {
                        Amount = item.UnitPrice.Amount,
                        Currency = item.UnitPrice.Currency
                    },
                    TotalPrice = new MoneyDto
                    {
                        Amount = item.GetTotalPrice().Amount,
                        Currency = item.GetTotalPrice().Currency
                    }
                }).ToList(),
                TotalAmount = new MoneyDto
                {
                    Amount = order.GetTotalAmount().Amount,
                    Currency = order.GetTotalAmount().Currency
                },
                TotalItems = order.GetTotalItems()
            };
        }
    }
}