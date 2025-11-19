using Domain.Aggregates;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            
            builder.HasKey(o => o.Id);
            
            builder.Property(o => o.CustomerId)
                .IsRequired();
                
            builder.Property(o => o.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);
                
            builder.HasIndex(o => o.OrderNumber)
                .IsUnique();
                
            builder.Property(o => o.OrderDate)
                .IsRequired();
                
            builder.Property(o => o.ShippedDate);
            builder.Property(o => o.DeliveredDate);
            
            // Configure Status value object
            builder.Property(o => o.Status)
                .IsRequired()
                .HasMaxLength(50)
                .HasConversion(
                    status => status.Value,
                    value => OrderStatus.FromString(value));
                    
            // Configure ShippingAddress value object
            builder.OwnsOne(o => o.ShippingAddress, address =>
            {
                address.Property(a => a.Street)
                    .IsRequired()
                    .HasMaxLength(200)
                    .HasColumnName("ShippingStreet");
                    
                address.Property(a => a.City)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("ShippingCity");
                    
                address.Property(a => a.State)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("ShippingState");
                    
                address.Property(a => a.PostalCode)
                    .IsRequired()
                    .HasMaxLength(20)
                    .HasColumnName("ShippingPostalCode");
                    
                address.Property(a => a.Country)
                    .IsRequired()
                    .HasMaxLength(100)
                    .HasColumnName("ShippingCountry");
            });
            
            // Configure OrderItems collection using backing field
            builder.HasMany<OrderItem>()
                .WithOne()
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade);
                
            // Ignore domain events for persistence
            builder.Ignore(o => o.DomainEvents);
        }
    }
    
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            
            builder.HasKey(oi => oi.Id);
            
            builder.Property<Guid>("OrderId")
                .IsRequired();
                
            builder.Property(oi => oi.ProductId)
                .IsRequired();
                
            builder.Property(oi => oi.ProductName)
                .IsRequired()
                .HasMaxLength(200);
                
            builder.Property(oi => oi.Quantity)
                .IsRequired();
                
            // Configure Money value object
            builder.OwnsOne(oi => oi.UnitPrice, money =>
            {
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)")
                    .HasColumnName("UnitPriceAmount");
                    
                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3)
                    .HasColumnName("UnitPriceCurrency");
            });
        }
    }
}