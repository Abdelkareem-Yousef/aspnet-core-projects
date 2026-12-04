using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Smart_ATS.BLL.Common;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.DAL.Entities;
using Smart_ATS.DAL.Enums;
using Smart_ATS.DAL.Repositories.Interfaces;

namespace Smart_ATS.BLL.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private const string RecruiterRole = "Recruiter";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ISkillRepository _skillRepo;
        private readonly IJobRepository _jobRepo;
        private readonly IApplicationRepository _applicationRepo;
        private readonly INotificationService _notifications;
        private readonly IAuditService _audit;

        public AdminService(UserManager<ApplicationUser> userManager, ISkillRepository skillRepo, IJobRepository jobRepo,
            IApplicationRepository applicationRepo, INotificationService notifications, IAuditService audit)
        {
            _userManager = userManager;
            _skillRepo = skillRepo;
            _jobRepo = jobRepo;
            _applicationRepo = applicationRepo;
            _notifications = notifications;
            _audit = audit;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync() => new()
        {
            TotalCandidates = await _userManager.Users.CountAsync(u => u.Role == UserRole.Candidate),
            TotalRecruiters = await _userManager.Users.CountAsync(u => u.Role == UserRole.Recruiter && u.ApprovalStatus == ApprovalStatus.Approved),
            PendingRecruiters = await _userManager.Users.CountAsync(u => u.Role == UserRole.Recruiter && u.ApprovalStatus == ApprovalStatus.Pending),
            OpenJobs = (await _jobRepo.GetOpenJobsAsync()).Count(),
            TotalApplications = (await _applicationRepo.GetAllAsync()).Count(),
            ActiveSkills = (await _skillRepo.GetActiveAsync()).Count()
        };

        // ================= Recruiter approval =================

        public async Task<IReadOnlyList<RecruiterRequestDto>> GetPendingRecruitersAsync()
        {
            var users = await _userManager.Users
                .Where(u => u.Role == UserRole.Recruiter && u.ApprovalStatus == ApprovalStatus.Pending)
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();

            return users.Select(u => new RecruiterRequestDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                CompanyName = u.CompanyName,
                ApprovalStatus = u.ApprovalStatus,
                CreatedAt = u.CreatedAt
            }).ToList();
        }

        public async Task<ServiceResult> ApproveRecruiterAsync(string recruiterId, string adminId)
        {
            var user = await _userManager.FindByIdAsync(recruiterId);
            if (user is null || user.Role != UserRole.Recruiter)
                return ServiceResult.Failure("Recruiter not found.");
            if (user.ApprovalStatus == ApprovalStatus.Approved)
                return ServiceResult.Success();

            user.ApprovalStatus = ApprovalStatus.Approved;
            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
                return ServiceResult.Failure(update.Errors.Select(e => e.Description));

            // Keep the Identity role in step with the Role field, so [Authorize(Roles = "Recruiter")] works.
            if (!await _userManager.IsInRoleAsync(user, RecruiterRole))
            {
                var addRole = await _userManager.AddToRoleAsync(user, RecruiterRole);
                if (!addRole.Succeeded)
                    return ServiceResult.Failure(addRole.Errors.Select(e => e.Description));
            }

            await _audit.LogAsync(adminId, AuditActions.RecruiterApproved, nameof(ApplicationUser), user.Id, user.Email);
            await _notifications.NotifyAsync(user.Id, "Your recruiter account has been approved. You can now post jobs.", "/Recruiter");
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> RejectRecruiterAsync(string recruiterId, string adminId, string? reason = null)
        {
            var user = await _userManager.FindByIdAsync(recruiterId);
            if (user is null || user.Role != UserRole.Recruiter)
                return ServiceResult.Failure("Recruiter not found.");

            user.ApprovalStatus = ApprovalStatus.Rejected;
            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
                return ServiceResult.Failure(update.Errors.Select(e => e.Description));

            await _audit.LogAsync(adminId, AuditActions.RecruiterRejected, nameof(ApplicationUser), user.Id,
                string.IsNullOrWhiteSpace(reason) ? user.Email : $"{user.Email}: {reason.Trim()}");
            await _notifications.NotifyAsync(user.Id,
                "Your recruiter account request was not approved." + (string.IsNullOrWhiteSpace(reason) ? string.Empty : $" Reason: {reason.Trim()}"));
            return ServiceResult.Success();
        }

        // ================= Users =================

        public async Task<IReadOnlyList<UserSummaryDto>> GetUsersAsync(UserRole? role = null)
        {
            var query = _userManager.Users.AsQueryable();
            if (role.HasValue)
                query = query.Where(u => u.Role == role.Value);

            var users = await query.OrderBy(u => u.FullName).ToListAsync();
            return users.Select(u => new UserSummaryDto
            {
                UserId = u.Id,
                FullName = u.FullName,
                Email = u.Email ?? string.Empty,
                Role = u.Role,
                CompanyName = u.CompanyName,
                ApprovalStatus = u.ApprovalStatus,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt
            }).ToList();
        }

        public async Task<ServiceResult> SetUserActiveAsync(string userId, bool isActive, string adminId)
        {
            if (userId == adminId && !isActive)
                return ServiceResult.Failure("You can't deactivate your own account.");

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return ServiceResult.Failure("User not found.");
            if (user.IsActive == isActive)
                return ServiceResult.Success();

            user.IsActive = isActive;
            var update = await _userManager.UpdateAsync(user);
            if (!update.Succeeded)
                return ServiceResult.Failure(update.Errors.Select(e => e.Description));

            // Invalidates existing sign-in cookies, so a deactivated user is logged out on their next request.
            if (!isActive)
                await _userManager.UpdateSecurityStampAsync(user);

            await _audit.LogAsync(adminId, isActive ? AuditActions.UserActivated : AuditActions.UserDeactivated,
                nameof(ApplicationUser), user.Id, user.Email);
            return ServiceResult.Success();
        }

        // ================= Skills dictionary =================

        public async Task<IReadOnlyList<SkillDto>> GetSkillsAsync(bool includeInactive = false)
        {
            var active = (await _skillRepo.GetActiveAsync()).ToList();
            IEnumerable<Skill> skills = active;

            if (includeInactive)
            {
                var activeIds = active.Select(s => s.Id).ToHashSet();
                var inactive = (await _skillRepo.GetAllAsync()).Where(s => !activeIds.Contains(s.Id));
                skills = active.Concat(inactive);
            }

            return skills
                .OrderBy(s => s.Category).ThenBy(s => s.Name)
                .Select(s => new SkillDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Category = s.Category,
                    IsActive = s.IsActive,
                    Aliases = s.Aliases.Select(a => a.Alias).OrderBy(a => a).ToList()
                })
                .ToList();
        }

        public async Task<ServiceResult<int>> AddSkillAsync(string name, string category, IEnumerable<string>? aliases, string adminId)
        {
            name = name?.Trim() ?? string.Empty;
            category = category?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(name))
                return ServiceResult<int>.Failure("Skill name is required.");
            if (name.Length > 100)
                return ServiceResult<int>.Failure("Skill name can be at most 100 characters.");
            if (string.IsNullOrWhiteSpace(category))
                return ServiceResult<int>.Failure("Category is required.");

            if (await _skillRepo.FindByNameOrAliasAsync(name) is not null)
                return ServiceResult<int>.Failure($"\"{name}\" already exists as a skill or an alias.");

            var aliasList = (aliases ?? Enumerable.Empty<string>())
                .Select(a => a.Trim())
                .Where(a => a.Length > 0 && !a.Equals(name, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            foreach (var alias in aliasList)
            {
                if (await _skillRepo.FindByNameOrAliasAsync(alias) is not null)
                    return ServiceResult<int>.Failure($"\"{alias}\" is already used by another skill.");
            }

            var skill = new Skill
            {
                Name = name,
                Category = category,
                IsActive = true,
                Aliases = aliasList.Select(a => new SkillAlias { Alias = a }).ToList()
            };
            await _skillRepo.Addasync(skill);

            await _audit.LogAsync(adminId, AuditActions.SkillAdded, nameof(Skill), skill.Id.ToString(),
                aliasList.Count == 0 ? name : $"{name} (aliases: {string.Join(", ", aliasList)})");
            return ServiceResult<int>.Success(skill.Id);
        }

        public async Task<ServiceResult> AddAliasAsync(int skillId, string alias, string adminId)
        {
            alias = alias?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(alias))
                return ServiceResult.Failure("Alias is required.");

            var skill = await _skillRepo.GetByIdAsync(skillId);
            if (skill is null)
                return ServiceResult.Failure("Skill not found.");

            if (await _skillRepo.FindByNameOrAliasAsync(alias) is not null)
                return ServiceResult.Failure($"\"{alias}\" is already used as a skill name or alias.");

            await _skillRepo.AddAliasAsync(new SkillAlias { SkillId = skillId, Alias = alias });
            await _audit.LogAsync(adminId, AuditActions.SkillAliasAdded, nameof(Skill), skillId.ToString(), $"{skill.Name} <- {alias}");
            return ServiceResult.Success();
        }

        public async Task<ServiceResult> SetSkillActiveAsync(int skillId, bool isActive, string adminId)
        {
            var skill = await _skillRepo.GetByIdAsync(skillId);
            if (skill is null)
                return ServiceResult.Failure("Skill not found.");
            if (skill.IsActive == isActive)
                return ServiceResult.Success();

            skill.IsActive = isActive;
            await _skillRepo.Updateasync(skill);
            await _audit.LogAsync(adminId, isActive ? AuditActions.SkillActivated : AuditActions.SkillDeactivated,
                nameof(Skill), skillId.ToString(), skill.Name);
            return ServiceResult.Success();
        }

        // ================= Audit =================

        public Task<IReadOnlyList<AuditLogEntryDto>> SearchAuditLogAsync(string? userId = null, string? action = null, DateTime? from = null, DateTime? to = null) =>
            _audit.SearchAsync(userId, action, from, to);
    }
}
