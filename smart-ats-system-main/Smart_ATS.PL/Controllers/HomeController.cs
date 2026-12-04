using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Services.Interfaces;

namespace Smart_ATS.PL.Controllers
{
    public class HomeController : AppControllerBase
    {
        private readonly IJobService _jobService;

        public HomeController(IJobService jobService) => _jobService = jobService;

        /// <summary>Signed-in users go to their dashboard; visitors see the open jobs list.</summary>
        public async Task<IActionResult> Index(string? search)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
                if (User.IsInRole("Recruiter")) return RedirectToAction("Index", "Recruiter");
                if (User.IsInRole("Candidate")) return RedirectToAction("Index", "Candidate");
            }

            ViewData["Search"] = search;
            var jobs = await _jobService.GetOpenJobsAsync(search);
            return View(jobs);
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error() => View();
    }
}
