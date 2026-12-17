using System.Xml.Serialization;

namespace PetManagementSystem.Models;

[XmlRoot("Pet")]
public class Pet
{
    public Pet()
    {
    }

    public Pet(string petID, string petName, string species, string breed, int age,
        string gender, double weight, decimal price, string status, string imagePath, string customerID = "",
        string healthNotes = "", string reviewNote = "")
    {
        PetID = petID;
        PetName = petName;
        Species = species;
        Breed = breed;
        Age = age;
        Gender = gender;
        Weight = weight;
        Price = price;
        Status = status;
        ImagePath = imagePath;
        CustomerID = customerID;
        HealthNotes = healthNotes;
        ReviewNote = reviewNote;
    }

    [XmlElement("PetID", Order = 0)]
    public string PetID { get; set; } = string.Empty;

    [XmlElement("PetName", Order = 1)]
    public string PetName { get; set; } = string.Empty;

    [XmlElement("Species", Order = 2)]
    public string Species { get; set; } = string.Empty;

    [XmlElement("Breed", Order = 3)]
    public string Breed { get; set; } = string.Empty;

    [XmlElement("Age", Order = 4)]
    public int Age { get; set; }

    [XmlElement("Gender", Order = 5)]
    public string Gender { get; set; } = string.Empty;

    [XmlElement("Weight", Order = 6)]
    public double Weight { get; set; }

    [XmlElement("Price", Order = 7)]
    public decimal Price { get; set; }

    [XmlElement("Status", Order = 8)]
    public string Status { get; set; } = string.Empty;

    [XmlElement("ImagePath", Order = 9)]
    public string ImagePath { get; set; } = string.Empty;

    [XmlElement("CustomerID", Order = 10)]
    public string CustomerID { get; set; } = string.Empty;

    [XmlElement("HealthNotes", Order = 11)]
    public string HealthNotes { get; set; } = string.Empty;

    [XmlElement("ReviewNote", Order = 12)]
    public string ReviewNote { get; set; } = string.Empty;

    // Alias tương thích với BLL và form đã có trong project.
    [XmlIgnore]
    public string Id { get => PetID; set => PetID = value; }

    [XmlIgnore]
    public string Name { get => PetName; set => PetName = value; }

    [XmlIgnore]
    public int AgeInMonths { get => Age; set => Age = value; }

    [XmlIgnore]
    public string CustomerId { get => CustomerID; set => CustomerID = value; }

    [XmlIgnore]
    public string Notes { get => HealthNotes; set => HealthNotes = value; }
}
