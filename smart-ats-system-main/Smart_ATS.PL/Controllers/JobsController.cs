using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.DAL.Enums;
using Smart_ATS.PL.Models;

namespace Smart_ATS.PL.Controllers
{
    public class JobsController : AppControllerBase
    {
        private readonly IJobService _jobService;
        private readonly IMatchingService _matchingService;
        private readonly IApplicationService _applicationService;
        private readonly ICvService _cvService;

        public JobsController(IJobService jobService, IMatchingService matchingService,
            IApplicationService applicationService, ICvService cvService)
        {
            _jobService = jobService;
            _matchingService = matchingService;
            _applicationService = applicationService;
            _cvService = cvService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var canSeeNonPublic = User.IsInRole("Recruiter") || IsAdmin;
            var result = await _jobService.GetDetailsAsync(id, includeNonPublic: canSeeNonPublic);
            if (!result.Succeeded) return NotFound();

            var job = result.Data!;
            // Drafts/closed jobs: only their own recruiter (or an admin) may see them.
            if (job.Status != JobStatus.Open && !IsAdmin && job.RecruiterId != CurrentUserId)
                return NotFound();

            var model = new JobDetailsViewModel { Job = job };

            if (User.IsInRole("Candidate"))
            {
                model.MyCvs = await _cvService.GetMyCvsAsync(CurrentUserId);
                var mine = (await _applicationService.GetMyApplicationsAsync(CurrentUserId))
                    .FirstOrDefault(a => a.JobId == id);
                model.AlreadyApplied = mine is not null;
                model.MyApplicationId = mine?.Id;
            }

            return View(model);
        }

        /// <summary>"How well do I match?" before applying. Nothing is saved.</summary>
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> MatchPreview(int id, int? cvId)
        {
            var job = await _jobService.GetDetailsAsync(id);
            if (!job.Succeeded) return NotFound();

            var report = await _matchingService.PreviewAsync(id, CurrentUserId, cvId);
            if (!report.Succeeded)
            {
                FlashError(report.ErrorMessage);
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(new MatchPreviewViewModel { Job = job.Data!, Report = report.Data!, CvId = cvId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Candidate")]
        public async Task<IActionResult> Apply(ApplyRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                FlashError("Please check the values you entered.");
                return RedirectToAction(nameof(Details), new { id = request.JobId });
            }

            var result = await _applicationService.ApplyAsync(CurrentUserId, request);
            if (!result.Succeeded)
            {
                FlashError(result.ErrorMessage);
                return RedirectToAction(nameof(Details), new { id = request.JobId });
            }

            FlashSuccess("Your application was submitted.");
            return RedirectToAction("Details", "Applications", new { id = result.Data });
        }
    }
}
