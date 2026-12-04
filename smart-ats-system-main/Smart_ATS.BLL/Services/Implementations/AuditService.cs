using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class AuditService : IAuditService
    {
        private readonly IAuditLogRepository _auditRepo;

        public AuditService(IAuditLogRepository auditRepo) => _auditRepo = auditRepo;

        public Task LogAsync(string? userId, string action, string entityType, string entityId, string? details = null, string? ipAddress = null) =>
            _auditRepo.LogAsync(userId, action, entityType, entityId, ipAddress, details);

        public async Task<IReadOnlyList<AuditLogEntryDto>> SearchAsync(string? userId = null, string? action = null, DateTime? from = null, DateTime? to = null)
        {
            var entries = await _auditRepo.SearchAsync(userId, action, from, to);
            return entries.Select(a => new AuditLogEntryDto
            {
                Id = a.Id,
                UserId = a.UserId,
                Action = a.Action,
                EntityType = a.EntityType,
                EntityId = a.EntityId,
                IpAddress = a.IpAddress,
                Timestamp = a.Timestamp,
                Details = a.Details
            }).ToList();
        }
    }
}
