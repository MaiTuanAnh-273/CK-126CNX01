using System.Xml.Serialization;

namespace PetManagementSystem.Models;

[XmlRoot("Appointment")]
public class Appointment
{
    public string AppointmentID { get; set; } = string.Empty;
    public string CustomerID { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string PetID { get; set; } = string.Empty;
    public string PetName { get; set; } = string.Empty;
    public DateTime AppointmentDate { get; set; }
    public DateTime? EstimatedCompletionDate { get; set; }
    public string AppointmentType { get; set; } = string.Empty;
    public string Status { get; set; } = "Chờ xác nhận";
    public string Note { get; set; } = string.Empty;
}