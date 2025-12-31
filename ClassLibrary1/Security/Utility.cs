using Microsoft.AspNetCore.Authentication.Cookies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Security
{
    public static class Utility
    {
        // مقدار پیش‌فرض اسکیمای کوکی در ASP.NET Core
        public const string AuthenticationSchema = CookieAuthenticationDefaults.AuthenticationScheme;

        // سازنده static اختیاری، فقط اگر بخوای کار اضافه‌ای انجام بدی
        static Utility()
        {
            // می‌تونی اینجا تنظیمات اولیه بذاری
        }
    }


}
