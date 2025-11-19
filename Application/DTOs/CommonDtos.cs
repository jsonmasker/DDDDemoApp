namespace Application.DTOs
{
    public class CustomerDto
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public AddressDto ShippingAddress { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
    
    public class AddressDto
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
    
    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public AddressDto ShippingAddress { get; set; } = null!;
        public DateTime OrderDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }
        public List<OrderItemDto> OrderItems { get; set; } = new();
        public MoneyDto TotalAmount { get; set; } = null!;
        public int TotalItems { get; set; }
    }
    
    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public MoneyDto UnitPrice { get; set; } = null!;
        public int Quantity { get; set; }
        public MoneyDto TotalPrice { get; set; } = null!;
    }
    
    public class MoneyDto
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
    }
}