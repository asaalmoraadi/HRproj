using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Domain.Models;

namespace Data.Context
{
    
    public class AppDbContext: IdentityDbContext<Domain.Models.User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Request> Requests { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<MissionRequest> MissionRequests { get; set; }
        public DbSet<OvertimeRequest> OvertimeRequests { get; set; }



    }
}
