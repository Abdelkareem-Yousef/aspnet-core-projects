using Microsoft.EntityFrameworkCore;
using Smart_ATS.DAL.Contexts;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.DAL.Repositories.Classes
{
    public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
    {

        public AuditLogRepository(AppDBContext context) : base(context) { }

        public async Task<IEnumerable<AuditLog>> SearchAsync(string? userId, string? action, DateTime? from, DateTime? to)
        {
            var query = context.AuditLogs.AsQueryable();

            if (!string.IsNullOrWhiteSpace(userId)) query = query.Where(a => a.UserId == userId);
            if (!string.IsNullOrWhiteSpace(action)) query = query.Where(a => a.Action.Contains(action));
            if (from.HasValue) query = query.Where(a => a.Timestamp >= from.Value);
            if (to.HasValue) query = query.Where(a => a.Timestamp <= to.Value);

            return await query.OrderByDescending(a => a.Timestamp).ToListAsync();
        }

        public async Task LogAsync(string? userId, string action, string entityType, string entityId, string? ipAddress, string? details)
        {
            await context.AuditLogs.AddAsync(new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                IpAddress = ipAddress,
                Details = details,
                Timestamp = DateTime.UtcNow
            });
            await context.SaveChangesAsync();
        }
    }
}
