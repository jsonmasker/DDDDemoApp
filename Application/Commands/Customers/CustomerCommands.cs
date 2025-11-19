using Application.Common;
using Application.DTOs;

namespace Application.Commands.Customers
{
    public class CreateCustomerCommand : ICommand<Guid>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public AddressDto ShippingAddress { get; set; } = null!;
    }
    
    public class UpdateCustomerCommand : ICommand
    {
        public Guid CustomerId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
    
    public class UpdateCustomerAddressCommand : ICommand
    {
        public Guid CustomerId { get; set; }
        public AddressDto NewAddress { get; set; } = null!;
    }
}