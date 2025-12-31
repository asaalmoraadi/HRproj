using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "نام کاربری الزامی است")]
        public string Username { get; set; } = string.Empty;
        // Personal Information
        [Required(ErrorMessage = "نام الزامی است")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "نام خانوادگی الزامی است")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "ایمیل الزامی است")]
        [EmailAddress(ErrorMessage = "ایمیل معتبر نیست")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "شماره موبایل معتبر نیست")]
        public string PhoneNumber { get; set; }

        // Work Information
        [Required(ErrorMessage = "دپارتمان الزامی است")]
        public string Department { get; set; }

        [Required(ErrorMessage = "سمت شغلی الزامی است")]
        public string Position { get; set; }

        // Security
        [Required(ErrorMessage = "رمز عبور الزامی است")]
        [MinLength(6, ErrorMessage = "حداقل ۶ کاراکتر")]
        public string Password { get; set; }

        [Required(ErrorMessage = "تکرار رمز عبور الزامی است")]
        [Compare("Password", ErrorMessage = "رمز عبور و تکرار آن مطابقت ندارند")]
        public string ConfirmPassword { get; set; }

        // Terms (اختیاری برای ارسال)
        public bool AgreeTerms { get; set; }
        public bool RememberMe { get; set; } = false;
    }
}
