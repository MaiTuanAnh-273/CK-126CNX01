namespace PetManagementSystem.Models;

public class Service
{
    public Service()
    {
    }

    public Service(string serviceID, string serviceName, decimal price, string description)
    {
        ServiceID = serviceID;
        ServiceName = serviceName;
        Price = price;
        Description = description;
    }

    public string ServiceID { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string Category { get; set; } = "Chăm sóc";
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; } = 30;
    public string Description { get; set; } = string.Empty;

    [System.Xml.Serialization.XmlIgnore]
    public string Id { get => ServiceID; set => ServiceID = value; }

    [System.Xml.Serialization.XmlIgnore]
    public string Name { get => ServiceName; set => ServiceName = value; }
}
