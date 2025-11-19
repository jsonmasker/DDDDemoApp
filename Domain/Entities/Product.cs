using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class Product : Entity
    {
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public Money Price { get; private set; } = null!;
        public string Category { get; private set; } = string.Empty;
        public int StockQuantity { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        
        private Product() : base() { }
        
        private Product(string name, string description, Money price, string category, int stockQuantity)
            : base()
        {
            Name = name;
            Description = description;
            Price = price;
            Category = category;
            StockQuantity = stockQuantity;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        
        public static Product Create(string name, string description, Money price, string category, int stockQuantity = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be null or empty", nameof(name));
                
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Product description cannot be null or empty", nameof(description));
                
            ArgumentNullException.ThrowIfNull(price);
                
            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Product category cannot be null or empty", nameof(category));
                
            if (stockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(stockQuantity));
                
            return new Product(name, description, price, category, stockQuantity);
        }
        
        public void UpdatePrice(Money newPrice)
        {
            ArgumentNullException.ThrowIfNull(newPrice);
            Price = newPrice;
        }
        
        public void UpdateStock(int quantity)
        {
            if (quantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative", nameof(quantity));
                
            StockQuantity = quantity;
        }
        
        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity to add must be positive", nameof(quantity));
                
            StockQuantity += quantity;
        }
        
        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity to remove must be positive", nameof(quantity));
                
            if (StockQuantity < quantity)
                throw new InvalidOperationException("Insufficient stock available");
                
            StockQuantity -= quantity;
        }
        
        public void Activate()
        {
            IsActive = true;
        }
        
        public void Deactivate()
        {
            IsActive = false;
        }
        
        public bool IsInStock => StockQuantity > 0;
        public bool IsAvailable => IsActive && IsInStock;
    }
}