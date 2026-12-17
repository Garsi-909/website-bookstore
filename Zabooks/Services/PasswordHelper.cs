using System.Security.Cryptography;
using System.Text;

namespace Zabooks.Services;
public static class PasswordHelper
{
    public static string Sha256(string s)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
}
