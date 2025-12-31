using Data.Context;
using Domain.Enumerations;
using Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorMFT.Models.viewModels;
namespace RazorMFT.Pages.Request
{
    public class MissionRequestModel : PageModel
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;

        public MissionRequestModel(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public MissionRequestViewModel MissionRequest { get; set; }

        public void OnGet()
        {
            MissionRequest = new MissionRequestViewModel
            {
                StartDate = DateOnly.FromDateTime(DateTime.Today)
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
            //    EmployeeId = user.Id,  // یا هر فیلد مناسب
            //    RequestType = RequestType.Mission,
            //    Status = RequestStatus.Pending,
            //    Description = MissionRequest.Description,
            //    CreatedAt = DateTime.Now
            //};

            //// ایجاد MissionRequest جزئی
            //var missionEntity = new Domain.Models.MissionRequest
            //{
            //    MissionType = MissionRequest.MissionType,
            //    StartDate = MissionRequest.StartDate,
            //    StartTime = MissionRequest.StartTime,
            //    EndTime = MissionRequest.EndTime,
            //    Description = MissionRequest.Description,
            //    Request = request
            //};

            var request = new Domain.Models.Request
            {
                Id = Guid.NewGuid().ToString(),
                EmployeeId = user.Id,  // یا هر فیلد مناسب
                RequestType = RequestType.Mission,
                Status = RequestStatus.Pending,
                Description = MissionRequest.Description,
                CreatedAt = DateTime.Now,
                MissionRequest = new MissionRequest
                {
                    Id = Guid.NewGuid().ToString(),
                    MissionType = MissionRequest.MissionType,
                    StartDate = MissionRequest.StartDate,
                    StartTime = MissionRequest.StartTime,
                    EndTime = MissionRequest.EndTime,
                    Description = MissionRequest.Description
                }
            };

            _context.Requests.Add(request);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Success/Success");
        }
    }
}
