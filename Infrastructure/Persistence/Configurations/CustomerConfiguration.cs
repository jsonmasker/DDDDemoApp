using Domain.Aggregates;
using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");
            
            builder.HasKey(c => c.Id);
            
            builder.Property(c => c.FirstName)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(c => c.LastName)
                .IsRequired()
                .HasMaxLength(100);
                
            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(255);
                
            builder.HasIndex(c => c.Email)
                .IsUnique();
                
            builder.Property(c => c.CreatedAt)
                .IsRequired();
                
            // Configure Address value object
            builder.OwnsOne(c => c.ShippingAddress, address =>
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
        }
    }
}