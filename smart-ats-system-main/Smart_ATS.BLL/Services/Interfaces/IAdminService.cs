using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.DAL.Enums;

namespace Smart_ATS.BLL.Services.Interfaces
{
    public interface IAdminService
    {
        Task<AdminDashboardDto> GetDashboardAsync();

        // ---- Recruiter approval (FR-AUTH-02) ----
        Task<IReadOnlyList<RecruiterRequestDto>> GetPendingRecruitersAsync();
        Task<ServiceResult> ApproveRecruiterAsync(string recruiterId, string adminId);
        Task<ServiceResult> RejectRecruiterAsync(string recruiterId, string adminId, string? reason = null);

        // ---- Users ----
        Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(UserRole? role = null);
        /// <summary>Deactivating also signs the user out everywhere (security stamp is reset).</summary>
        Task<ServiceResult> SetUserActiveAsync(string userId, bool isActive, string adminId);

        // ---- Skills dictionary (FR-ADMIN-03) ----
        Task<IReadOnlyList<SkillDto>> GetSkillsAsync(bool includeInactive = false);
        /// <returns>The new skill's id.</returns>
        Task<ServiceResult<int>> AddSkillAsync(string name, string category, IEnumerable<string>? aliases, string adminId);
        Task<ServiceResult> AddAliasAsync(int skillId, string alias, string adminId);
        Task<ServiceResult> SetSkillActiveAsync(int skillId, bool isActive, string adminId);

        // ---- Audit log ----
        Task<IReadOnlyList<AuditLogEntryDto>> SearchAuditLogAsync(string? userId = null, string? action = null, DateTime? from = null, DateTime? to = null);
    }
}
