using Data.Context;
using Domain.Enumerations;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMFT.Models.viewModels;

namespace RazorMFT.Pages.Request
{
    public class OvertimePermissionModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public OvertimePermissionModel(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public OvertimeRequestViewModel OvertimeRequest { get; set; }

        public void OnGet()
        {
            OvertimeRequest = new OvertimeRequestViewModel
            {
                Date = DateOnly.FromDateTime(DateTime.Today)
            };
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            // ایجاد رکورد Request عمومی
            //var request = new Domain.Models.Request
            //{
            //    EmployeeId = user.Id, // یا هر فیلد مناسب
            //    RequestType = RequestType.Overtime,
            //    Status = RequestStatus.Pending,
            //    Description = OvertimeRequest.Description,
            //    CreatedAt = DateTime.Now
            //};

            //// ایجاد OvertimeRequest جزئی
            //var overtimeEntity = new OvertimeRequest
            //{
            //    OvertimeType = OvertimeRequest.OvertimeType,
            //    Date = OvertimeRequest.Date,
            //    Hours = OvertimeRequest.Hours,
            //    Request = request
            //};

            var request = new Domain.Models.Request
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = user.Id, // یا هر فیلد مناسب
                RequestType = RequestType.Overtime,
                Status = RequestStatus.Pending,
                Description = OvertimeRequest.Description,
                CreatedAt = DateTime.Now,
                OvertimeRequest = new OvertimeRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    OvertimeType = OvertimeRequest.OvertimeType,
                    Date = OvertimeRequest.Date,
                    Hours = OvertimeRequest.Hours,
                }
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Success/Success");
        }
    }
}
