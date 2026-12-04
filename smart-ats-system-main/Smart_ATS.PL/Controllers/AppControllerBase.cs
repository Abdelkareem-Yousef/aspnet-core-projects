using Microsoft.AspNetCore.Mvc;
using Smart_ATS.BLL.Common;
using System.Security.Claims;

namespace Smart_ATS.PL.Controllers
{
    /// <summary>Small helpers shared by every controller: current user id and flash messages.</summary>
    public abstract class AppControllerBase : Controller
    {
        public const string SuccessKey = "Success";
        public const string ErrorKey = "Error";

        /// <summary>The signed-in user's id (AspNetUsers.Id), or "" when anonymous.</summary>
        protected string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        protected bool IsAdmin => User.IsInRole("Admin");

        protected void FlashSuccess(string message) => TempData[SuccessKey] = message;

        protected void FlashError(string message) => TempData[ErrorKey] = message;

        /// <summary>Shows the result as a flash message: the success text, or the service's errors.</summary>
        protected void Flash(ServiceResult result, string successMessage)
        {
            if (result.Succeeded) FlashSuccess(successMessage);
            else FlashError(result.ErrorMessage);
        }

        /// <summary>Copies a failed result's errors into ModelState, for redisplaying a form.</summary>
        protected void AddErrors(ServiceResult result)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error);
        }
    }
}
