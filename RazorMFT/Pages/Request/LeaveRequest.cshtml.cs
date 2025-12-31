using Data.Context;
using Domain.Enumerations;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMFT.Models.viewModels;

namespace RazorMFT.Pages.Request
{
    public class LeaveRequestModel : PageModel
    {
       

        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public LeaveRequestModel(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public LeaveRequestViewModel LeaveRequest { get; set; }

        public void OnGet()
        {
            LeaveRequest = new LeaveRequestViewModel
            {
                LeaveDate = DateOnly.FromDateTime(DateTime.Today)
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToPage("/Login/Login");
            }

            // ایجاد رکورد Request عمومی
       
            // ایجاد LeaveRequest جزئی
        

            var request = new Domain.Models.Request
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = user.Id,
                RequestType = RequestType.Leave,
                Status = RequestStatus.Pending,
                Description = LeaveRequest.Description,
                CreatedAt = DateTime.Now,
                LeaveRequest = new LeaveRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    LeaveType = LeaveRequest.LeaveType,
                    LeaveDate = LeaveRequest.LeaveDate,
                    StartTime = LeaveRequest.StartTime,
                    EndTime = LeaveRequest.EndTime,
                    Description = LeaveRequest.Description
                }
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Success/Success");
        }

    }
}
