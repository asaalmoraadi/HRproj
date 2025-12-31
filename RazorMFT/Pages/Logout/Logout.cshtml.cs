using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Infrastructure.Security;
using System.Security.Permissions;

namespace RazorMFT.Pages.Logout
{
    public class LogoutModel : PageModel
    {
        public async System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult> OnGet()
        {
            await HttpContext.SignOutAsync(scheme: Infrastructure.Security.Utility.AuthenticationSchema);

            return RedirectToPage("/Login/Login");
        }
    }
}
