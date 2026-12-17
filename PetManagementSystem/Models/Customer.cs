namespace PetManagementSystem.Models;

public class Customer
{
    public Customer()
    {
    }

    public Customer(string customerID, string fullName, string phone, string address, string email)
    {
        CustomerID = customerID;
        FullName = fullName;
        Phone = phone;
        Address = address;
        Email = email;
    }

    public string CustomerID { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [System.Xml.Serialization.XmlIgnore]
    public string Id { get => CustomerID; set => CustomerID = value; }
}
