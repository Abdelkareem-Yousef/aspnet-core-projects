using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;
using Smart_ATS.PL.Models;

namespace Smart_ATS.PL.Controllers
{
    [Authorize(Roles = "Candidate")]
    public class CandidateController : AppControllerBase
    {
        // The view folder is named "Candidates", not "Candidate", so the path is given explicitly.
        private const string IndexView = "~/Views/Candidates/Index.cshtml";

        private readonly ICvService _cvService;
        private readonly IApplicationService _applicationService;
        private readonly IJobService _jobService;

        public CandidateController(ICvService cvService, IApplicationService applicationService, IJobService jobService)
        {
            _cvService = cvService;
            _applicationService = applicationService;
            _jobService = jobService;
        }

        /// <summary>My CVs + my applications + open jobs.</summary>
        public async Task<IActionResult> Index()
        {
            var model = new CandidateDashboardViewModel
            {
                Cvs = await _cvService.GetMyCvsAsync(CurrentUserId),
                Applications = await _applicationService.GetMyApplicationsAsync(CurrentUserId),
                OpenJobs = await _jobService.GetOpenJobsAsync(),
                SkillOptions = await _jobService.GetSkillOptionsAsync(),
                MaxCvSizeBytes = _cvService.MaxFileSizeBytes
            };
            return View(IndexView, model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadCv(IFormFile? file)
        {
            if (file is null || file.Length == 0)
            {
                FlashError("Choose a PDF or DOCX file to upload.");
                return RedirectToAction(nameof(Index));
            }

            await using var stream = file.OpenReadStream();
            var result = await _cvService.UploadAsync(CurrentUserId, stream, file.FileName, file.ContentType, file.Length);

            if (!result.Succeeded)
            {
                FlashError(result.ErrorMessage);
            }
            else
            {
                var upload = result.Data!;
                var message = $"CV uploaded. We found {upload.Cv.DetectedSkills.Count} skill(s), " +
                              $"{upload.Cv.ParsedYears} year(s) of experience.";
                if (upload.Warnings.Count > 0)
                    message += " " + string.Join(" ", upload.Warnings);
                FlashSuccess(message);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetDefaultCv(int id)
        {
            Flash(await _cvService.SetDefaultAsync(id, CurrentUserId), "Default CV updated.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCv(int id)
        {
            Flash(await _cvService.DeleteAsync(id, CurrentUserId), "CV deleted. Applications you already sent keep their own copy.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddDeclaredSkill(int cvId, int skillId)
        {
            Flash(await _cvService.AddDeclaredSkillAsync(cvId, CurrentUserId, skillId),
                "Skill added. Skills you add yourself are shown to recruiters but don't change your match score.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveDeclaredSkill(int cvId, int skillId)
        {
            Flash(await _cvService.RemoveDeclaredSkillAsync(cvId, CurrentUserId, skillId), "Skill removed.");
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> DownloadCv(int id)
        {
            var result = await _cvService.OpenFileAsync(id, CurrentUserId);
            if (!result.Succeeded) return NotFound();

            var file = result.Data!;
            return File(file.Content, file.ContentType, file.FileName);
        }
    }
}
