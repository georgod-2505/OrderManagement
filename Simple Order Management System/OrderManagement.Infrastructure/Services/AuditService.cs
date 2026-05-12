using Microsoft.EntityFrameworkCore;
using OrderManagement.Domain.Entities;
using OrderManagement.Domain.Interfaces;
using OrderManagement.Infrastructure.Data;
using Serilog;

namespace OrderManagement.Infrastructure.Services
{
    public class AuditService: IAuditService
    {
        private readonly AppDbContext _context;
        public AuditService(AppDbContext context)
        {
            _context = context;
        }
        public async Task LogAsync(string action, string entity, string details,
                            int? userId = null, bool isFailure = false)
        {
            var entry = new AuditLog
            {
                Action = action,
                Entity = entity,
                Details = details,
                UserId = userId,
                IsFailure = isFailure,
                Timestamp = DateTime.UtcNow
            };

            await _context.AuditLogs.AddAsync(entry);
            await _context.SaveChangesAsync();

            if (isFailure)
                Log.Warning("[FAILURE] {Action} on {Entity}: {Details}", action, entity, details);
            else
                Log.Information("[{Action}] {Entity}: {Details}", action, entity, details);
        }
    }
}
