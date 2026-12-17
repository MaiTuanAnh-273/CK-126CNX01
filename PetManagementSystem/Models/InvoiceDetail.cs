namespace PetManagementSystem.Models;

public class InvoiceDetail
{
    public InvoiceDetail()
    {
    }

    public InvoiceDetail(string invoiceID, string itemID, string itemName,
        int quantity, decimal unitPrice, decimal subTotal)
    {
        InvoiceID = invoiceID;
        ItemID = itemID;
        ItemName = itemName;
        Quantity = quantity;
        UnitPrice = unitPrice;
        SubTotal = subTotal;
    }

    public long DetailID { get; set; }
    public string InvoiceID { get; set; } = string.Empty;
    public string ItemType { get; set; } = "Service";
    public string ItemID { get; set; } = string.Empty;
    public string RelatedPetID { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal SubTotal { get; set; }

    [System.Xml.Serialization.XmlIgnore]
    public string InvoiceId { get => InvoiceID; set => InvoiceID = value; }
}
