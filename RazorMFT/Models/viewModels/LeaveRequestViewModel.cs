using Domain.Enumerations;
using System.ComponentModel.DataAnnotations;

namespace RazorMFT.Models.viewModels
{
    public class LeaveRequestViewModel
    {
        [Required(ErrorMessage = "نوع مرخصی الزامی است")]
        public LeaveType LeaveType { get; set; }

        [Required(ErrorMessage = "تاریخ مرخصی الزامی است")]
        [DataType(DataType.Date)]
        public DateOnly LeaveDate { get; set; }

        [DataType(DataType.Time)]
        public TimeOnly? StartTime { get; set; }

        [DataType(DataType.Time)]
        public TimeOnly? EndTime { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        
    }
}
