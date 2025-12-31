using Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class OvertimeRequestViewModel
    {
        [Required(ErrorMessage = "نوع مجوز الزامی است")]
        public OvertimeType OvertimeType { get; set; }

        [Required(ErrorMessage = "تاریخ الزامی است")]
        [DataType(DataType.Date)]
        public DateOnly Date { get; set; }

        [Range(1, 24, ErrorMessage = "ساعت باید بین 1 تا 24 باشد")]
        public int Hours { get; set; }

       
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
