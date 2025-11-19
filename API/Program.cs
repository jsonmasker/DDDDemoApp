using Application.Commands.Customers;
using Application.Commands.Orders;
using Application.Common;
using Application.DTOs;
using Application.Handlers.Customers;
using Application.Handlers.Orders;
using Application.Queries.Customers;
using Application.Queries.Orders;
using Domain.Repositories;
using Domain.Services;
using Infrastructure.Persistence;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Server=(localdb)\\mssqllocaldb;Database=DDDDemoApp;Trusted_Connection=true;"));

// Add repositories
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Add domain services
builder.Services.AddScoped<IOrderDomainService, OrderDomainService>();

// Add command handlers
builder.Services.AddScoped<ICommandHandler<CreateCustomerCommand, Guid>, CreateCustomerCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateCustomerCommand>, UpdateCustomerCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateCustomerAddressCommand>, UpdateCustomerAddressCommandHandler>();
builder.Services.AddScoped<ICommandHandler<CreateOrderCommand, Guid>, CreateOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<AddOrderItemCommand>, AddOrderItemCommandHandler>();
builder.Services.AddScoped<ICommandHandler<UpdateOrderItemQuantityCommand>, UpdateOrderItemQuantityCommandHandler>();
builder.Services.AddScoped<ICommandHandler<RemoveOrderItemCommand>, RemoveOrderItemCommandHandler>();
builder.Services.AddScoped<ICommandHandler<ConfirmOrderCommand>, ConfirmOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<ShipOrderCommand>, ShipOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<DeliverOrderCommand>, DeliverOrderCommandHandler>();
builder.Services.AddScoped<ICommandHandler<CancelOrderCommand>, CancelOrderCommandHandler>();

// Add query handlers
builder.Services.AddScoped<IQueryHandler<GetCustomerByIdQuery, CustomerDto?>, GetCustomerByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetCustomerByEmailQuery, CustomerDto?>, GetCustomerByEmailQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllCustomersQuery, IEnumerable<CustomerDto>>, GetAllCustomersQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByIdQuery, OrderDto?>, GetOrderByIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrderByOrderNumberQuery, OrderDto?>, GetOrderByOrderNumberQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetOrdersByCustomerIdQuery, IEnumerable<OrderDto>>, GetOrdersByCustomerIdQueryHandler>();
builder.Services.AddScoped<IQueryHandler<GetAllOrdersQuery, IEnumerable<OrderDto>>, GetAllOrdersQueryHandler>();

// Add OpenAPI and Swagger
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "DDD Demo API",
        Version = "v1",
        Description = "A comprehensive Domain-Driven Design demonstration API for e-commerce order management",
        Contact = new OpenApiContact
        {
            Name = "DDD Demo",
            Email = "demo@example.com"
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DDD Demo API V1");
        c.RoutePrefix = "swagger"; // Serve Swagger UI at /swagger
        c.DocumentTitle = "DDD Demo API Documentation";
        c.DefaultModelsExpandDepth(-1);
        c.DefaultModelRendering(Swashbuckle.AspNetCore.SwaggerUI.ModelRendering.Model);
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

app.Run();
