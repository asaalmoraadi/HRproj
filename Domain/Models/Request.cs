using Domain.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Request
    {
        public string Id { get; set; }

        public string EmployeeId { get; set; }

        public RequestType RequestType { get; set; }

        public RequestStatus Status { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation Properties
        public LeaveRequest? LeaveRequest { get; set; }
        public MissionRequest? MissionRequest { get; set; }
        public OvertimeRequest? OvertimeRequest { get; set; }
    }
}
