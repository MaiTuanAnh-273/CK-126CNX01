using System.Security.Cryptography;
using System.Text;

namespace PetManagementSystem.Helpers;

public static class SecurityHelper
{
    public static string HashPassword(string password)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(hash);
    }

    public static bool VerifyPassword(string password, string expectedHash) =>
        CryptographicOperations.FixedTimeEquals(
            Convert.FromHexString(HashPassword(password)),
            Convert.FromHexString(expectedHash));
}
