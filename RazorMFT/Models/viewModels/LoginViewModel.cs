using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class LoginViewModel
    {
        public LoginViewModel():base(){}


      
        [Required(AllowEmptyStrings =false, ErrorMessage ="you did not specify{0}")]
        [StringLength(maximumLength:20,ErrorMessage ="the max lenght of {0} is {1}")]
        [Display(Name = "نام کاربری")]

        public string Username { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [DataType(DataType.Password)]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; }

        [Display(Name = "مرا به خاطر بسپار")]
        public bool RememberMe { get; set; }

    }
}
