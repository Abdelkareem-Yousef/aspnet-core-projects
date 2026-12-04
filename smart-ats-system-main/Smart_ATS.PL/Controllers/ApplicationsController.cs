using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;

namespace Smart_ATS.PL.Controllers
{
    [Authorize]
    public class ApplicationsController : AppControllerBase
    {
        private readonly IApplicationService _applicationService;

        public ApplicationsController(IApplicationService applicationService) => _applicationService = applicationService;

        /// <summary>The candidate who applied, the job's recruiter, or an admin. Notes are hidden from the candidate.</summary>
        public async Task<IActionResult> Details(int id)
        {
            var result = await _applicationService.GetDetailsAsync(id, CurrentUserId, IsAdmin);
            if (!result.Succeeded) return NotFound();
            return View(result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> ChangeStage(ChangeStageDto model)
        {
            Flash(await _applicationService.ChangeStageAsync(CurrentUserId, model), "Stage updated. The candidate has been notified.");
            return RedirectToAction(nameof(Details), new { id = model.ApplicationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> ScheduleInterview(ScheduleInterviewDto model)
        {
            Flash(await _applicationService.ScheduleInterviewAsync(CurrentUserId, model), "Interview scheduled. The candidate has been notified.");
            return RedirectToAction(nameof(Details), new { id = model.ApplicationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> AddNote(int id, string note)
        {
            Flash(await _applicationService.AddNoteAsync(id, CurrentUserId, note), "Note added.");
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>BR-06: recalculates with the job's current weights. The form should ask the recruiter to confirm first.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Recruiter")]
        public async Task<IActionResult> Recompute(int id)
        {
            var result = await _applicationService.RecomputeScoreAsync(id, CurrentUserId);
            if (result.Succeeded)
                FlashSuccess($"Score recalculated: {(result.Data!.Score?.ToString() ?? "undetermined")}.");
            else
                FlashError(result.ErrorMessage);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Withdraw(int id)
        {
            Flash(await _applicationService.WithdrawAsync(id, CurrentUserId), "Your application was withdrawn.");
            return RedirectToAction(nameof(Details), new { id });
        }

        /// <summary>The frozen CV copy that was submitted with this application.</summary>
        [HttpGet]
        public async Task<IActionResult> DownloadCv(int id)
        {
            var result = await _applicationService.OpenCvSnapshotAsync(id, CurrentUserId, IsAdmin);
            if (!result.Succeeded) return NotFound();

            var file = result.Data!;
            return File(file.Content, file.ContentType, file.FileName);
        }
    }
}
