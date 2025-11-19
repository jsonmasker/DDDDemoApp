using Application.Common;
using Application.DTOs;

namespace Application.Queries.Orders
{
    public class GetOrderByIdQuery : IQuery<OrderDto?>
    {
        public Guid OrderId { get; set; }
    }
    
    public class GetOrderByOrderNumberQuery : IQuery<OrderDto?>
    {
        public string OrderNumber { get; set; } = string.Empty;
    }
    
    public class GetOrdersByCustomerIdQuery : IQuery<IEnumerable<OrderDto>>
    {
        public Guid CustomerId { get; set; }
    }
    
    public class GetAllOrdersQuery : IQuery<IEnumerable<OrderDto>>
    {
    }
    
    public class GetOrdersByStatusQuery : IQuery<IEnumerable<OrderDto>>
    {
        public string Status { get; set; } = string.Empty;
    }
}