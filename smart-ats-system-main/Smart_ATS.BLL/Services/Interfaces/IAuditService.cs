using Smart_ATS.BLL.DTOs;

namespace Smart_ATS.BLL.Services.Interfaces
{
    /// <summary>Append-only audit trail (BR-10). Use the names in Common.AuditActions for the action.</summary>
    public interface IAuditService
    {
        Task LogAsync(string? userId, string action, string entityType, string entityId, string? details = null, string? ipAddress = null);

        Task<IReadOnlyList<AuditLogEntryDto>> SearchAsync(string? userId = null, string? action = null, DateTime? from = null, DateTime? to = null);
    }
}
