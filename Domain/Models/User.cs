using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Domain.Models
{
    public class User: IdentityUser
    {
        // Personal Information
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Work Information
        public string Department { get; set; }
        public string Position { get; set; }
    }
}
