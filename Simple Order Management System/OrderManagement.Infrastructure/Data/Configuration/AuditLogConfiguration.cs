using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Infrastructure.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.Property(a => a.Action).IsRequired().HasMaxLength(255);
            builder.Property(a => a.Entity).IsRequired().HasMaxLength(100);
            builder.Property(a => a.Details).HasMaxLength(1000);

            builder.HasOne(a => a.User)
                   .WithMany(l => l.AuditLogs)
                   .HasForeignKey(a => a.UserId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
