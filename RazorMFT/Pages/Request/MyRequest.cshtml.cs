using Data.Context;
using Domain.Enumerations;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace RazorMFT.Pages.Request
{
    public class MyRequestModel : PageModel
    {
        //private readonly AppDbContext _context;
        //private readonly UserManager<User> _userManager;

        //public MyRequestModel(AppDbContext context, UserManager<User> userManager)
        //{
        //    _context = context;
        //    _userManager = userManager;
        //}

        //public List<Domain.Models.Request> Requests { get; set; } = new List<Domain.Models.Request>();

        //// Filter properties (BindProperty optional if used in form post)
        //[BindProperty(SupportsGet = true)]
        //public string? RequestTypeFilter { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public string? StatusFilter { get; set; }

        //[BindProperty(SupportsGet = true)]
        //public DateTime? FromDate { get; set; }

        //public async Task OnGetAsync()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    if (user == null)
        //    {
        //        Requests = new List<Domain.Models.Request>();
        //        return;
        //    }

        //    var query = _context.Requests
        //        .Where(r => r.EmployeeId == user.Id)
        //        .AsQueryable();

        //    // فیلتر نوع درخواست
        //    if (!string.IsNullOrEmpty(RequestTypeFilter))
        //    {
        //        if (Enum.TryParse<RequestType>(RequestTypeFilter, true, out var requestType))
        //        {
        //            query = query.Where(r => r.RequestType == requestType);
        //        }
        //    }

        //    // فیلتر وضعیت
        //    if (!string.IsNullOrEmpty(StatusFilter))
        //    {
        //        if (Enum.TryParse<RequestStatus>(StatusFilter, true, out var status))
        //        {
        //            query = query.Where(r => r.Status == status);
        //        }
        //    }

        //    // فیلتر تاریخ
        //    if (FromDate.HasValue)
        //    {
        //        query = query.Where(r => r.CreatedAt.Date >= FromDate.Value.Date);
        //    }

        //    // Load navigation properties
        //    Requests = query
        //        .OrderByDescending(r => r.CreatedAt)
        //        .ToList();
        //}
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public MyRequestModel(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<Domain.Models.Request> Requests { get; private set; } = new();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            Requests = await _context.Requests
                .Include(r => r.LeaveRequest)
                .Include(r => r.MissionRequest)
                .Include(r => r.OvertimeRequest)
                .Where(r => r.EmployeeId == user.Id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }
    }
}
