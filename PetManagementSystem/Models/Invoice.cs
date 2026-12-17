namespace PetManagementSystem.Models;

public class Invoice
{
    public Invoice()
    {
    }

    public Invoice(string invoiceID, string customerID, DateTime createdDate, decimal totalAmount, string note)
    {
        InvoiceID = invoiceID;
        CustomerID = customerID;
        CreatedDate = createdDate;
        TotalAmount = totalAmount;
        Note = note;
    }

    public string InvoiceID { get; set; } = string.Empty;
    public string CustomerID { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public decimal TotalAmount { get; set; }
    public string Note { get; set; } = string.Empty;

    [System.Xml.Serialization.XmlIgnore]
    public string Id { get => InvoiceID; set => InvoiceID = value; }

    [System.Xml.Serialization.XmlIgnore]
    public string CustomerId { get => CustomerID; set => CustomerID = value; }

    [System.Xml.Serialization.XmlIgnore]
    public DateTime CreatedAt { get => CreatedDate; set => CreatedDate = value; }

    public string Status { get; set; } = "Unpaid";
}
