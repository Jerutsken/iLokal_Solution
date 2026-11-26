using Microsoft.AspNetCore.Mvc;
using iLokal.Services;

namespace iLokal.Controllers;

// Lab-level "who am I shopping as" switcher. There is no password login; the choice is kept in a cookie.
public class AccountController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Switch(int? userId, string? returnUrl)
    {
        if (userId.HasValue)
        {
            Response.Cookies.Append(CurrentUser.CookieName, userId.Value.ToString(), new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true,
                IsEssential = true
            });
        }
        else
        {
            Response.Cookies.Delete(CurrentUser.CookieName);
        }

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
        return RedirectToAction("Index", "Home");
    }
}
