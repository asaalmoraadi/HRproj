using Domain.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class OvertimeRequest
    {
        public string Id { get; set; }

        public OvertimeType OvertimeType { get; set; }

        public DateOnly Date { get; set; }

        public int Hours { get; set; }
        public string Description { get; set; } = string.Empty;

        // Navigation
        public string RequestId { get; set; }       // FK به Request
        public Request Request { get; set; } = null!;
    }
}
