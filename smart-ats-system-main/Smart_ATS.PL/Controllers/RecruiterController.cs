using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.DTOs;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.PL.Models;

namespace Smart_ATS.PL.Controllers
{
    [Authorize(Roles = "Recruiter")]
    public class RecruiterController : AppControllerBase
    {
        // The view folder is spelled "Recriuter" in the project, so the paths are given explicitly.
        // If you rename the folder to "Recruiter", these can become plain View(...) calls.
        private const string IndexView = "~/Views/Recriuter/Index.cshtml";
        private const string JobFormView = "~/Views/Recriuter/JobForm.cshtml";

        private readonly IJobService _jobService;
        private readonly IApplicationService _applicationService;

        public RecruiterController(IJobService jobService, IApplicationService applicationService)
        {
            _jobService = jobService;
            _applicationService = applicationService;
        }

        /// <summary>My jobs, plus the ranked applications for the selected job (FR-DASH-01).</summary>
        public async Task<IActionResult> Index(int? jobId)
        {
            var jobs = await _jobService.GetRecruiterJobsAsync(CurrentUserId);
            var selectedId = jobId ?? jobs.FirstOrDefault()?.Id;

            var model = new RecruiterDashboardViewModel { Jobs = jobs, SelectedJobId = selectedId };

            if (selectedId.HasValue && jobs.Any(j => j.Id == selectedId.Value))
            {
                var details = await _jobService.GetDetailsAsync(selectedId.Value, includeNonPublic: true);
                model.SelectedJob = details.Data;

                var ranked = await _applicationService.GetRankedForJobAsync(selectedId.Value, CurrentUserId);
                if (ranked.Succeeded) model.Applications = ranked.Data!;
            }

            return View(IndexView, model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateJob()
        {
            await LoadSkillOptionsAsync();
            return View(JobFormView, new JobEditDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateJob(JobEditDto model)
        {
            if (!ModelState.IsValid)
            {
                await LoadSkillOptionsAsync();
                return View(JobFormView, model);
            }

            var result = await _jobService.CreateAsync(CurrentUserId, model);
            if (!result.Succeeded)
            {
                AddErrors(result);
                await LoadSkillOptionsAsync();
                return View(JobFormView, model);
            }

            FlashSuccess(model.PublishNow ? "Job published." : "Job saved as a draft.");
            return RedirectToAction(nameof(Index), new { jobId = result.Data });
        }

        [HttpGet]
        public async Task<IActionResult> EditJob(int id)
        {
            var result = await _jobService.GetForEditAsync(id, CurrentUserId);
            if (!result.Succeeded) return NotFound();

            await LoadSkillOptionsAsync();
            return View(JobFormView, result.Data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditJob(int id, JobEditDto model)
        {
            model.Id = id;
            if (!ModelState.IsValid)
            {
                await LoadSkillOptionsAsync();
                return View(JobFormView, model);
            }

            var result = await _jobService.UpdateAsync(CurrentUserId, model);
            if (!result.Succeeded)
            {
                AddErrors(result);
                await LoadSkillOptionsAsync();
                return View(JobFormView, model);
            }

            FlashSuccess("Job updated.");
            return RedirectToAction(nameof(Index), new { jobId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PublishJob(int id)
        {
            Flash(await _jobService.PublishAsync(id, CurrentUserId), "Job published.");
            return RedirectToAction(nameof(Index), new { jobId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CloseJob(int id)
        {
            Flash(await _jobService.CloseAsync(id, CurrentUserId), "Job closed. It no longer accepts applications.");
            return RedirectToAction(nameof(Index), new { jobId = id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ArchiveJob(int id)
        {
            Flash(await _jobService.ArchiveAsync(id, CurrentUserId), "Job archived.");
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadSkillOptionsAsync() =>
            ViewBag.Skills = await _jobService.GetSkillOptionsAsync();
    }
}
