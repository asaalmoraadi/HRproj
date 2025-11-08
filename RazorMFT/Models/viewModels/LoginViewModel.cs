using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class LoginViewModel
    {
        public LoginViewModel():base(){}


        [Display(Name ="user name")]
        [Required(AllowEmptyStrings =false, ErrorMessage ="you did not specify{0}")]
        [StringLength(maximumLength:20,ErrorMessage ="the max lenght of {0} is {1}")]

        public string? Username { get; set; }

    }
}
