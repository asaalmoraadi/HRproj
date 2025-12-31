using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Data.Context;
using Domain.Models;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Database (InMemory)
// =======================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("RazorMFTDb"));

// =======================
// Identity
// =======================
builder.Services
    .AddIdentity<User, IdentityRole>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// =======================
// Authentication / Authorization
// =======================
builder.Services.AddAuthentication();

builder.Services.AddAuthorization(options =>
{
    // 🔒 همه صفحات نیاز به لاگین دارند (مگر AllowAnonymous)
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

// =======================
// Cookie settings (Login as first page)
// =======================
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Login/Login";
    options.AccessDeniedPath = "/Login/Login";
    options.LogoutPath = "/Logout";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
});

// =======================
// Razor Pages
// =======================
builder.Services.AddRazorPages();

var app = builder.Build();

// =======================
// Middleware pipeline
// =======================
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
