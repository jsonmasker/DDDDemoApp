# Domain-Driven Design Demo Application

A comprehensive .NET Core demonstration showcasing Domain-Driven Design (DDD) principles and patterns through an e-commerce order management system.

## 🎯 Overview

This project demonstrates the implementation of Domain-Driven Design concepts in a real-world e-commerce scenario. It showcases how to structure a complex business domain using DDD patterns while maintaining clean architecture principles.

## 🏗️ Architecture

The application follows Clean Architecture principles with these layers:

### Domain Layer (`Domain/`)
The core business logic layer containing:
- **Entities**: `Customer`, `OrderItem` - Objects with identity and lifecycle
- **Value Objects**: `Money`, `Address`, `OrderStatus` - Immutable objects representing concepts
- **Aggregates**: `Order` - Consistency boundaries that encapsulate related entities
- **Domain Events**: `OrderCreatedEvent`, `OrderStatusChangedEvent` - Domain-specific events
- **Domain Services**: `OrderDomainService` - Business logic that doesn't belong to entities
- **Repository Interfaces**: Contracts for data access

### Application Layer (`Application/`)
The orchestration layer containing:
- **Commands**: CQRS write operations (CreateOrder, UpdateCustomer, etc.)
- **Queries**: CQRS read operations (GetOrderById, GetAllCustomers, etc.)
- **Handlers**: Command and query processing logic
- **DTOs**: Data transfer objects for API communication
- **CQRS Interfaces**: Abstractions for command/query separation

### Infrastructure Layer (`Infrastructure/`)
The implementation layer containing:
- **Repository Implementations**: Concrete data access using Entity Framework
- **Database Context**: EF Core configuration and domain event dispatching
- **Entity Configurations**: Database mapping for domain objects

### API Layer (`API/`)
The presentation layer containing:
- **Controllers**: REST API endpoints for customers and orders
- **Dependency Injection**: Service registration and configuration
- **Swagger Documentation**: API documentation and testing interface

## 🔑 Key DDD Concepts Demonstrated

### 1. Entities vs Value Objects
```csharp
// Entity - Has identity and lifecycle
public class Customer : Entity
{
    public Guid Id { get; protected set; }
    public string Email { get; private set; }
    // ... business methods
}

// Value Object - Immutable, compared by value
public class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }
    // ... value comparison logic
}
```

### 2. Aggregates and Aggregate Roots
```csharp
public class Order : AggregateRoot
{
    private readonly List<OrderItem> _orderItems = new();
    
    // Enforces business rules and maintains consistency
    public void AddItem(Guid productId, string productName, Money unitPrice, int quantity)
    {
        if (Status != OrderStatus.Pending)
            throw new InvalidOperationException("Cannot modify order items when order is not pending");
        // ...
    }
}
```

### 3. Domain Events
```csharp
public class OrderCreatedEvent : IDomainEvent
{
    public Guid OrderId { get; }
    public DateTime OccurredOn { get; }
}

// Raised when order is created
AddDomainEvent(new OrderCreatedEvent(Id, CustomerId));
```

### 4. Domain Services
```csharp
public class OrderDomainService : IOrderDomainService
{
    public Task<bool> CanCancelOrderAsync(Order order)
    {
        // Complex business logic that doesn't belong to Order entity
        var canCancel = order.Status == OrderStatus.Pending || 
                       order.Status == OrderStatus.Confirmed;
        return Task.FromResult(canCancel);
    }
}
```

### 5. CQRS Pattern
```csharp
// Command - Writes data
public class CreateOrderCommand : ICommand<Guid>
{
    public Guid CustomerId { get; set; }
    public AddressDto ShippingAddress { get; set; }
}

// Query - Reads data
public class GetOrderByIdQuery : IQuery<OrderDto?>
{
    public Guid OrderId { get; set; }
}
```

### 6. Repository Pattern
```csharp
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(Guid id);
    Task AddAsync(Order order);
    Task UpdateAsync(Order order);
}
```

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK or later
- SQL Server (LocalDB included with Visual Studio)
- Visual Studio 2022 or VS Code

### Running the Application

1. **Clone and Navigate**
   ```bash
   git clone <repository-url>
   cd DDDDemoApp
   ```

2. **Restore Dependencies**
   ```bash
   dotnet restore
   ```

3. **Build the Solution**
   ```bash
   dotnet build
   ```

4. **Run the API**
   ```bash
   dotnet run --project API
   ```

5. **Access the API**
   - Swagger UI: `http://localhost:5047/swagger` - Interactive API documentation
   - OpenAPI Spec: `http://localhost:5047/openapi/v1.json` - Machine-readable API spec
   - API Base URL: `http://localhost:5047/api`

### Database Setup
The application uses Entity Framework with LocalDB. The database is automatically created on first run using `EnsureCreated()`.

## 📋 API Endpoints

### Customers
- `GET /api/customers` - Get all customers
- `GET /api/customers/{id}` - Get customer by ID
- `GET /api/customers/by-email/{email}` - Get customer by email
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{id}` - Update customer
- `PUT /api/customers/{id}/address` - Update customer address

### Orders
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID  
- `GET /api/orders/by-order-number/{orderNumber}` - Get order by number
- `GET /api/orders/by-customer/{customerId}` - Get orders by customer
- `POST /api/orders` - Create new order
- `POST /api/orders/{id}/items` - Add item to order
- `PUT /api/orders/{id}/items/{productId}/quantity` - Update item quantity
- `DELETE /api/orders/{id}/items/{productId}` - Remove item from order
- `POST /api/orders/{id}/confirm` - Confirm order
- `POST /api/orders/{id}/ship` - Ship order
- `POST /api/orders/{id}/deliver` - Mark order as delivered
- `POST /api/orders/{id}/cancel` - Cancel order

## 💡 Example Usage

### Create a Customer
```json
POST /api/customers
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@example.com",
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Anytown",
    "state": "CA",
    "postalCode": "12345",
    "country": "USA"
  }
}
```

### Create an Order
```json
POST /api/orders
{
  "customerId": "guid-here",
  "shippingAddress": {
    "street": "123 Main St",
    "city": "Anytown", 
    "state": "CA",
    "postalCode": "12345",
    "country": "USA"
  }
}
```

### Add Item to Order
```json
POST /api/orders/{orderId}/items
{
  "productId": "guid-here",
  "productName": "Sample Product",
  "unitPrice": {
    "amount": 29.99,
    "currency": "USD"
  },
  "quantity": 2
}
```

## 🎓 Learning Objectives

This demo illustrates:

1. **Domain Modeling**: How to identify and model core business concepts
2. **Aggregate Design**: Maintaining consistency boundaries and invariants
3. **Value Objects**: Implementing immutable domain concepts
4. **Domain Events**: Decoupling business logic through events
5. **Repository Pattern**: Abstracting data access from domain logic
6. **CQRS**: Separating read and write operations
7. **Clean Architecture**: Organizing code by responsibility layers
8. **Dependency Injection**: Managing dependencies and testability

## 🔧 Technical Features

- **.NET 9**: Latest .NET features and performance improvements
- **Entity Framework Core 9**: Modern ORM with advanced mapping capabilities
- **Clean Architecture**: Separation of concerns across layers
- **CQRS Pattern**: Command Query Responsibility Segregation
- **Domain Events**: Event-driven architecture within aggregates
- **Value Objects**: Proper implementation with equality semantics
- **Repository Pattern**: Clean data access abstraction
- **Swagger/OpenAPI**: Interactive API documentation with Swagger UI
- **Dependency Injection**: Built-in .NET DI container

## 📚 Further Reading

- [Domain-Driven Design by Eric Evans](https://domainlanguage.com/ddd/)
- [Implementing Domain-Driven Design by Vaughn Vernon](https://vaughnvernon.co/)
- [Clean Architecture by Robert Martin](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
- [Microsoft .NET Application Architecture Guides](https://docs.microsoft.com/en-us/dotnet/architecture/)

## 🤝 Contributing

This is a demonstration project. Feel free to fork and experiment with different DDD patterns and implementations!

## 📄 License

This project is provided for educational purposes. Use it as a reference for implementing DDD in your own projects.