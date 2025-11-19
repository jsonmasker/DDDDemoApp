using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Customer : Entity
    {
        public string FirstName { get; private set; } = string.Empty;
        public string LastName { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public Address ShippingAddress { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }
        
        private Customer() : base() { }
        
        private Customer(string firstName, string lastName, string email, Address shippingAddress)
            : base()
        {
            FirstName = firstName;
            LastName = lastName;
            Email = email;
            ShippingAddress = shippingAddress;
            CreatedAt = DateTime.UtcNow;
        }
        
        public static Customer Create(string firstName, string lastName, string email, Address shippingAddress)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name cannot be null or empty", nameof(firstName));
                
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));
                
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty", nameof(email));
                
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format", nameof(email));
                
            ArgumentNullException.ThrowIfNull(shippingAddress);
                
            return new Customer(firstName, lastName, email, shippingAddress);
        }
        
        public void UpdateShippingAddress(Address newAddress)
        {
            ArgumentNullException.ThrowIfNull(newAddress);
                
            ShippingAddress = newAddress;
        }
        
        public void UpdateContactInfo(string firstName, string lastName, string email)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name cannot be null or empty", nameof(firstName));
                
            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));
                
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty", nameof(email));
                
            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format", nameof(email));
                
            FirstName = firstName;
            LastName = lastName;
            Email = email;
        }
        
        public string FullName => $"{FirstName} {LastName}";
        
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}