using System.Security.Cryptography;
using System.Text;

namespace iLokal.Data;

// Simple SHA-256 hashing for the lab. A real production app would use ASP.NET Core Identity.
public static class PasswordHelper
{
    public static string Hash(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}
