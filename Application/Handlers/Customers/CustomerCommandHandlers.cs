using Application.Commands.Customers;
using Application.Common;
using Application.DTOs;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;

namespace Application.Handlers.Customers
{
    public class CreateCustomerCommandHandler : ICommandHandler<CreateCustomerCommand, Guid>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public CreateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task<Guid> HandleAsync(CreateCustomerCommand command)
        {
            var address = Address.Create(
                command.ShippingAddress.Street,
                command.ShippingAddress.City,
                command.ShippingAddress.State,
                command.ShippingAddress.PostalCode,
                command.ShippingAddress.Country
            );
            
            var customer = Customer.Create(
                command.FirstName,
                command.LastName,
                command.Email,
                address
            );
            
            await _customerRepository.AddAsync(customer);
            
            return customer.Id;
        }
    }
    
    public class UpdateCustomerCommandHandler : ICommandHandler<UpdateCustomerCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public UpdateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task HandleAsync(UpdateCustomerCommand command)
        {
            var customer = await _customerRepository.GetByIdAsync(command.CustomerId);
            if (customer is null)
                throw new ArgumentException($"Customer with ID {command.CustomerId} not found");
                
            customer.UpdateContactInfo(command.FirstName, command.LastName, command.Email);
            
            await _customerRepository.UpdateAsync(customer);
        }
    }
    
    public class UpdateCustomerAddressCommandHandler : ICommandHandler<UpdateCustomerAddressCommand>
    {
        private readonly ICustomerRepository _customerRepository;
        
        public UpdateCustomerAddressCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        
        public async Task HandleAsync(UpdateCustomerAddressCommand command)
        {
            var customer = await _customerRepository.GetByIdAsync(command.CustomerId);
            if (customer is null)
                throw new ArgumentException($"Customer with ID {command.CustomerId} not found");
                
            var newAddress = Address.Create(
                command.NewAddress.Street,
                command.NewAddress.City,
                command.NewAddress.State,
                command.NewAddress.PostalCode,
                command.NewAddress.Country
            );
            
            customer.UpdateShippingAddress(newAddress);
            
            await _customerRepository.UpdateAsync(customer);
        }
    }
}