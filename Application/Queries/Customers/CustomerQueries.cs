using Application.Common;
using Application.DTOs;

namespace Application.Queries.Customers
{
    public class GetCustomerByIdQuery : IQuery<CustomerDto?>
    {
        public Guid CustomerId { get; set; }
    }
    
    public class GetCustomerByEmailQuery : IQuery<CustomerDto?>
    {
        public string Email { get; set; } = string.Empty;
    }
    
    public class GetAllCustomersQuery : IQuery<IEnumerable<CustomerDto>>
    {
    }
}