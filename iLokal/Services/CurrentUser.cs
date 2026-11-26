using Microsoft.EntityFrameworkCore;
using iLokal.Data;

namespace iLokal.Services;

// The app has no login screen yet. Instead, the navbar has a "Shopping as" switcher that stores
// the chosen UserID in a cookie. No cookie (or an unknown user) means the visitor is a guest.
public static class CurrentUser
{
    public const string CookieName = "ilokal_user";

    public static async Task<int?> GetIdAsync(HttpContext http, AppDbContext db)
    {
        if (!int.TryParse(http.Request.Cookies[CookieName], out var id)) return null;
        bool exists = await db.Users.AnyAsync(u => u.UserID == id);
        return exists ? (int?)id : null;
    }
}
