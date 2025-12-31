using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMFT.Models.viewModels;
using System.Globalization;

namespace RazorMFT.Pages.Login
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;

        public LoginModel(SignInManager<User> signInManager)
        {
            _signInManager = signInManager;
        }

        [BindProperty]
        public LoginViewModel LoginViewModel { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var result = await _signInManager.PasswordSignInAsync(
                LoginViewModel.Username,
                LoginViewModel.Password,
                LoginViewModel.RememberMe,
                lockoutOnFailure: false
            );

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty,
                CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "fa"
                 ? "نام کاربری یا رمز عبور اشتباه است"
                 : "Invalid username or password");
                return Page();
            }

            return RedirectToPage("/Index");
        }
    }
}
