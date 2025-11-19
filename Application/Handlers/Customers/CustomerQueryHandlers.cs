using Application.Common;
using Application.DTOs;
using Application.Queries.Customers;
using Domain.Repositories;

namespace Application.Handlers.Customers
{
    public class GetCustomerByIdQueryHandler : IQueryHandler<GetCustomerByIdQuery, CustomerDto?>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task<CustomerDto?> HandleAsync(GetCustomerByIdQuery query)
        {
            var customer = await _customerRepository.GetByIdAsync(query.CustomerId);
            
            if (customer is null)
                return null;
                
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                FullName = customer.FullName,
                CreatedAt = customer.CreatedAt,
                ShippingAddress = new AddressDto
                {
                    Street = customer.ShippingAddress.Street,
                    City = customer.ShippingAddress.City,
                    State = customer.ShippingAddress.State,
                    PostalCode = customer.ShippingAddress.PostalCode,
                    Country = customer.ShippingAddress.Country
                }
            };
        }
    }
    
    public class GetCustomerByEmailQueryHandler : IQueryHandler<GetCustomerByEmailQuery, CustomerDto?>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public GetCustomerByEmailQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task<CustomerDto?> HandleAsync(GetCustomerByEmailQuery query)
        {
            var customer = await _customerRepository.GetByEmailAsync(query.Email);
            
            if (customer is null)
                return null;
                
            return new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                FullName = customer.FullName,
                CreatedAt = customer.CreatedAt,
                ShippingAddress = new AddressDto
                {
                    Street = customer.ShippingAddress.Street,
                    City = customer.ShippingAddress.City,
                    State = customer.ShippingAddress.State,
                    PostalCode = customer.ShippingAddress.PostalCode,
                    Country = customer.ShippingAddress.Country
                }
            };
        }
    }
    
    public class GetAllCustomersQueryHandler : IQueryHandler<GetAllCustomersQuery, IEnumerable<CustomerDto>>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public GetAllCustomersQueryHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task<IEnumerable<CustomerDto>> HandleAsync(GetAllCustomersQuery query)
        {
            var customers = await _customerRepository.GetAllAsync();
            
            return customers.Select(customer => new CustomerDto
            {
                Id = customer.Id,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                FullName = customer.FullName,
                CreatedAt = customer.CreatedAt,
                ShippingAddress = new AddressDto
                {
                    Street = customer.ShippingAddress.Street,
                    City = customer.ShippingAddress.City,
                    State = customer.ShippingAddress.State,
                    PostalCode = customer.ShippingAddress.PostalCode,
                    Country = customer.ShippingAddress.Country
                }
            });
        }
    }
}