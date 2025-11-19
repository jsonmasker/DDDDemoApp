# Domain-Driven Design Demo Application - Copilot Instructions

This is a comprehensive .NET Core demonstration of Domain-Driven Design (DDD) principles and patterns.

## Project Overview
- **Domain**: E-commerce order management system
- **Architecture**: Clean Architecture with DDD patterns
- **Technology**: .NET 8, Entity Framework Core, MediatR
- **Patterns**: CQRS, Repository, Domain Events, Value Objects

## Project Structure
- `Domain/` - Core business logic, entities, value objects, domain services
- `Application/` - Use cases, CQRS handlers, DTOs, interfaces
- `Infrastructure/` - Data access, external services, repository implementations
- `API/` - Web API controllers, dependency injection, configuration

## Key DDD Concepts Demonstrated
- **Entities**: Order, Customer, Product with identity and lifecycle
- **Value Objects**: Money, Address, OrderStatus with immutability
- **Aggregates**: Order aggregate with consistency boundaries
- **Domain Services**: Complex business logic coordination
- **Repository Pattern**: Data access abstraction
- **Domain Events**: Decoupled communication between aggregates
- **CQRS**: Command Query Responsibility Segregation

## Development Guidelines
- Follow domain model encapsulation - keep business rules in domain
- Use value objects for concepts without identity
- Implement aggregate roots to maintain consistency
- Apply repository pattern for data access abstraction
- Use domain events for cross-aggregate communication
- Separate read/write models with CQRS where beneficial

## Build and Run
```
dotnet restore
dotnet build
dotnet run --project API
```