using System.Net.Mail;
using System.Text.RegularExpressions;

namespace PetManagementSystem.Helpers;

public static class Validator
{
    public static bool IsValidPhone(string value) =>
        Regex.IsMatch(value ?? string.Empty, @"^\+?[0-9 .()-]{8,15}$");

    public static bool IsValidEmail(string value)
    {
        try
        {
            _ = new MailAddress(value);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }

    public static bool IsNonNegative(decimal value) => value >= 0;
    public static bool IsNonNegative(int value) => value >= 0;
}
