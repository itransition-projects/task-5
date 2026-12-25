using System.Security.Cryptography;
using System.Text;

namespace Backend.Application.Common.Security;

internal static class TokenHasher
{
    public static string Sha256(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
