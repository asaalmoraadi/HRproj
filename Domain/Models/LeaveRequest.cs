using Domain.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class LeaveRequest
    {
        public string Id { get; set; }

        public LeaveType LeaveType { get; set; }

        public DateOnly LeaveDate { get; set; }

        public TimeOnly? StartTime { get; set; }
        public TimeOnly? EndTime { get; set; }
        public string Description { get; set; } = string.Empty;

        // Navigation
        public string RequestId { get; set; }       // FK به Request
        public Request Request { get; set; } = null!;
     
    }
}
