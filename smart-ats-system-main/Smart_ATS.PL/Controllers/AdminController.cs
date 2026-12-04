using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.PL.Models;

namespace Smart_ATS.PL.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : AppControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService) => _adminService = adminService;

        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel
            {
                Stats = await _adminService.GetDashboardAsync(),
                PendingRecruiters = await _adminService.GetPendingRecruitersAsync(),
                Users = await _adminService.GetUsersAsync(),
                Skills = await _adminService.GetSkillsAsync(includeInactive: true),
                RecentAudit = (await _adminService.SearchAuditLogAsync()).Take(50).ToList()
            };
            return View(model);
        }

        // ---------------- Recruiters ----------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRecruiter(string id)
        {
            Flash(await _adminService.ApproveRecruiterAsync(id, CurrentUserId), "Recruiter approved.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRecruiter(string id, string? reason)
        {
            Flash(await _adminService.RejectRecruiterAsync(id, CurrentUserId, reason), "Recruiter request rejected.");
            return RedirectToAction(nameof(Index));
        }

        // ---------------- Users ----------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetUserActive(string id, bool isActive)
        {
            Flash(await _adminService.SetUserActiveAsync(id, isActive, CurrentUserId),
                isActive ? "User activated." : "User deactivated and signed out.");
            return RedirectToAction(nameof(Index));
        }

        // ---------------- Skills dictionary ----------------

        /// <param name="aliases">Optional, comma-separated (e.g. "JS, ECMAScript").</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddSkill(string name, string category, string? aliases)
        {
            var aliasList = (aliases ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            Flash(await _adminService.AddSkillAsync(name, category, aliasList, CurrentUserId), $"Skill \"{name}\" added.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddAlias(int skillId, string alias)
        {
            Flash(await _adminService.AddAliasAsync(skillId, alias, CurrentUserId), $"Alias \"{alias}\" added.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetSkillActive(int id, bool isActive)
        {
            Flash(await _adminService.SetSkillActiveAsync(id, isActive, CurrentUserId),
                isActive ? "Skill activated." : "Skill deactivated.");
            return RedirectToAction(nameof(Index));
        }

        // ---------------- Audit log ----------------

        /// <summary>Filtered audit log as JSON (for a search box / table on the admin page).</summary>
        [HttpGet]
        public async Task<IActionResult> AuditLog(string? userId, string? action, DateTime? from, DateTime? to) =>
            Json(await _adminService.SearchAuditLogAsync(userId, action, from, to));
    }
}
