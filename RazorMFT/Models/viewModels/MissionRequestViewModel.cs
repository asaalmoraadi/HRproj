using Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class MissionRequestViewModel
    {
        [Required(ErrorMessage = "نوع ماموریت الزامی است")]
        public MissionType MissionType { get; set; }

        [Required(ErrorMessage = "تاریخ شروع الزامی است")]
        [DataType(DataType.Date)]
        public DateOnly StartDate { get; set; }

        [Required(ErrorMessage = "ساعت شروع الزامی است")]
        [DataType(DataType.Time)]
        public TimeOnly StartTime { get; set; }

        [Required(ErrorMessage = "ساعت پایان الزامی است")]
        [DataType(DataType.Time)]
        public TimeOnly EndTime { get; set; }


        [Required(ErrorMessage = "توضیحات الزامی است")]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
