namespace PetManagementSystem.Models;

public static class CurrentSession
{
    public static UserAccount? User { get; private set; }
    public static string UserID => User?.UserID ?? string.Empty;
    public static string Username => User?.Username ?? string.Empty;
    public static string DisplayName => User?.DisplayName ?? string.Empty;
    public static string Role => User?.Role ?? string.Empty;
    public static string CustomerID => User?.CustomerID ?? string.Empty;
    public static bool IsAuthenticated => User is not null;
    public static bool IsCustomer => string.Equals(Role, "Customer", StringComparison.OrdinalIgnoreCase);
    public static bool IsStaff => Role is "Admin" or "Staff";

    public static void Start(UserAccount user)
    {
        ArgumentNullException.ThrowIfNull(user);
        User = user;
    }

    public static void End() => User = null;
}