using System.Xml.Serialization;

namespace PetManagementSystem.Models;

[XmlRoot("User")]
public class UserAccount
{
    public string UserID { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string CustomerID { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}