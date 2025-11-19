using Domain.Common;

namespace Domain.ValueObjects
{
    public class OrderStatus : ValueObject
    {
        public static readonly OrderStatus Pending = new("Pending");
        public static readonly OrderStatus Confirmed = new("Confirmed");
        public static readonly OrderStatus Shipped = new("Shipped");
        public static readonly OrderStatus Delivered = new("Delivered");
        public static readonly OrderStatus Cancelled = new("Cancelled");
        
        public string Value { get; }
        
        private OrderStatus(string value)
        {
            Value = value;
        }
        
        public static OrderStatus FromString(string value)
        {
            return value switch
            {
                "Pending" => Pending,
                "Confirmed" => Confirmed,
                "Shipped" => Shipped,
                "Delivered" => Delivered,
                "Cancelled" => Cancelled,
                _ => throw new ArgumentException($"Invalid order status: {value}", nameof(value))
            };
        }
        
        public bool CanTransitionTo(OrderStatus newStatus)
        {
            return (this, newStatus) switch
            {
                (var current, var next) when current == next => false,
                (var current, _) when current == Cancelled => false,
                (var current, _) when current == Delivered => false,
                (var pending, var confirmed) when pending == Pending && confirmed == Confirmed => true,
                (var pending, var cancelled) when pending == Pending && cancelled == Cancelled => true,
                (var confirmed, var shipped) when confirmed == Confirmed && shipped == Shipped => true,
                (var confirmed, var cancelled) when confirmed == Confirmed && cancelled == Cancelled => true,
                (var shipped, var delivered) when shipped == Shipped && delivered == Delivered => true,
                _ => false
            };
        }
        
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
        
        public override string ToString()
        {
            return Value;
        }
    }
}