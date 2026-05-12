using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Data.Configurations;

public class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.Property(ol => ol.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Ignore(ol => ol.LineTotal);

        builder.HasOne(ol => ol.Order)
               .WithMany(o => o.OrderLines)
               .HasForeignKey(ol => ol.OrderId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(ol => ol.Product)
               .WithMany(p => p.OrderLines)
               .HasForeignKey(ol => ol.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}