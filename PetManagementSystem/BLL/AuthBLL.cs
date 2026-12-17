using PetManagementSystem.DAL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class AuthBLL
{
    private readonly UserDAL _userDAL = new();
    private readonly CustomerDAL _customerDAL = new();

    public UserAccount? Authenticate(string identifier, string password, string loginMode)
    {
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            return null;

        var users = _userDAL.GetAll().Where(user => user.IsActive).ToList();
        IEnumerable<UserAccount> candidates;

        if (loginMode == "Customer")
        {
            var customers = _customerDAL.GetAll();
            var matchedCustomerIDs = customers
                .Where(customer => Matches(identifier, customer.CustomerID)
                    || Matches(identifier, customer.Phone)
                    || Matches(identifier, customer.FullName))
                .Select(customer => customer.CustomerID)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            candidates = users.Where(user => user.Role == "Customer"
                && (matchedCustomerIDs.Contains(user.CustomerID) || Matches(identifier, user.Username)));
        }
        else
        {
            candidates = users.Where(user => user.Role is "Admin" or "Staff"
                && Matches(identifier, user.Username));
        }

        foreach (var account in candidates)
        {
            if (string.IsNullOrWhiteSpace(account.PasswordHash)) continue;
            try
            {
                if (!SecurityHelper.VerifyPassword(password, account.PasswordHash)) continue;
            }
            catch (FormatException)
            {
                continue;
            }

            if (account.Role == "Customer"
                && !_customerDAL.GetAll().Any(customer => customer.CustomerID == account.CustomerID))
                return null;

            return account;
        }

        return null;
    }

    public UserAccount RegisterCustomer(string fullName, string phone, string? email, string address, string username, string password)
    {
        fullName = fullName.Trim();
        phone = phone.Trim();
        email = email?.Trim() ?? string.Empty;
        address = address.Trim();
        username = username.Trim();

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone)
            || string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(username)
            || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("Vui lòng nhập họ tên, số điện thoại, địa chỉ, tên đăng nhập và mật khẩu.");
        if (phone.Length > 30 || phone.Any(character => !char.IsDigit(character) && character != '+'))
            throw new ArgumentException("Số điện thoại chỉ gồm chữ số và dấu +, tối đa 30 ký tự.");
        if (!string.IsNullOrWhiteSpace(email)
            && (!System.Net.Mail.MailAddress.TryCreate(email, out var addressValue) || addressValue.Address != email))
            throw new ArgumentException("Email chưa đúng định dạng.");
        if (username.Length < 4 || username.Length > 80 || username.Any(char.IsWhiteSpace))
            throw new ArgumentException("Tên đăng nhập phải dài 4-80 ký tự và không chứa khoảng trắng.");
        if (password.Length < 8)
            throw new ArgumentException("Mật khẩu cần có ít nhất 8 ký tự.");

        var customer = new Customer
        {
            FullName = fullName,
            Phone = phone,
            Email = email,
            Address = address
        };
        return _userDAL.RegisterCustomer(customer, username, SecurityHelper.HashPassword(password));
    }

    private static bool Matches(string input, string value) =>
        string.Equals(input.Trim(), value?.Trim(), StringComparison.OrdinalIgnoreCase);
}