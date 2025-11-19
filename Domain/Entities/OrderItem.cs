using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities
{
    public class OrderItem : Entity
    {
        public Guid ProductId { get; private set; }
        public string ProductName { get; private set; } = string.Empty;
        public Money UnitPrice { get; private set; } = null!;
        public int Quantity { get; private set; }
        
        private OrderItem() : base() { }
        
        private OrderItem(Guid productId, string productName, Money unitPrice, int quantity)
            : base()
        {
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
        }
        
        public static OrderItem Create(Guid productId, string productName, Money unitPrice, int quantity)
        {
            if (productId == Guid.Empty)
                throw new ArgumentException("Product ID cannot be empty", nameof(productId));
                
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be null or empty", nameof(productName));
                
            ArgumentNullException.ThrowIfNull(unitPrice);
                
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be positive", nameof(quantity));
                
            return new OrderItem(productId, productName, unitPrice, quantity);
        }
        
        public Money GetTotalPrice()
        {
            return UnitPrice.Multiply(Quantity);
        }
        
        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0)
                throw new ArgumentException("Quantity must be positive", nameof(newQuantity));
                
            Quantity = newQuantity;
        }
    }
}