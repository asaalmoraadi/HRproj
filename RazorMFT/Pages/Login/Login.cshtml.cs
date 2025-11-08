using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMFT.Models.viewModels;

namespace RazorMFT.Pages.Login
{
    public class LoginModel : PageModel
    {
        public LoginModel():base() 
        {
            LoginViewModel loginViewModel = new LoginViewModel();
        }
        [BindProperty]
        public LoginViewModel LoginViewModel { get; set; }
        public void OnGet()
        {
       
        }
        public void OnPost() 
        {
            if (ModelState.IsValid == false)
            {   
                return;
            }
        
        }
    }
}
