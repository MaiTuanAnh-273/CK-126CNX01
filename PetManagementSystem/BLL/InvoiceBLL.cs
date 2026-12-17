using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class InvoiceBLL
{
    private readonly InvoiceDAL _dal = new();

    public decimal CalculateTotal(IEnumerable<InvoiceDetail> details) =>
        details.Sum(detail => detail.UnitPrice * detail.Quantity);

    public void Save(Invoice invoice, IEnumerable<InvoiceDetail> details)
    {
        var detailList = ValidateAndPrepare(invoice, details);
        _dal.SaveInvoiceWithDetails(invoice, detailList);
    }

    public void UpdateUnpaid(Invoice invoice, IEnumerable<InvoiceDetail> details)
    {
        if (invoice.Status is not "Unpaid" and not "Paid")
            throw new ArgumentException("Hóa đơn chỉ có thể chuyển sang trạng thái chờ hoặc đã thanh toán.");

        var detailList = ValidateAndPrepare(invoice, details);
        _dal.UpdateUnpaidInvoiceWithDetails(invoice, detailList);
    }

    public void DeleteUnpaid(string invoiceID)
    {
        if (string.IsNullOrWhiteSpace(invoiceID))
            throw new ArgumentException("Mã hóa đơn không được để trống.");

        _dal.DeleteUnpaidInvoice(invoiceID);
    }

    private List<InvoiceDetail> ValidateAndPrepare(Invoice invoice, IEnumerable<InvoiceDetail> details)
    {
        var detailList = details.ToList();
        if (string.IsNullOrWhiteSpace(invoice.InvoiceID) || string.IsNullOrWhiteSpace(invoice.CustomerID))
            throw new ArgumentException("Mã hóa đơn và khách hàng không được để trống.");
        if (invoice.Status is not "Unpaid" and not "Paid")
            throw new ArgumentException("Trạng thái thanh toán không hợp lệ.");
        if (detailList.Count == 0)
            throw new ArgumentException("Hóa đơn cần có ít nhất một dịch vụ hoặc mặt hàng.");
        if (detailList.Any(detail => detail.Quantity <= 0 || detail.UnitPrice < 0))
            throw new ArgumentException("Số lượng phải dương và đơn giá không được âm.");

        var pets = new PetDAL().GetAll();
        var serviceIDs = new ServiceDAL().GetAll().Select(service => service.ServiceID).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var detail in detailList)
        {
            if (detail.ItemType == "Pet" && !pets.Any(pet => pet.PetID == detail.ItemID && string.IsNullOrWhiteSpace(pet.CustomerID) && pet.Status == "Sẵn sàng"))
                throw new InvalidOperationException("Thú cưng bán trong hóa đơn không còn sẵn sàng hoặc không thuộc cửa hàng.");
            if (detail.ItemType == "Service" && !serviceIDs.Contains(detail.ItemID))
                throw new InvalidOperationException("Dịch vụ được chọn không còn tồn tại.");
            if (detail.ItemType is not "Pet" and not "Service")
                throw new ArgumentException("Loại hạng mục hóa đơn không hợp lệ.");
            if (!string.IsNullOrWhiteSpace(detail.RelatedPetID)
                && !pets.Any(pet => pet.PetID == detail.RelatedPetID && pet.CustomerID == invoice.CustomerID))
                throw new InvalidOperationException("Thú cưng liên quan không thuộc khách hàng đang lập hóa đơn.");
            detail.InvoiceID = invoice.InvoiceID;
            detail.SubTotal = detail.UnitPrice * detail.Quantity;
        }

        invoice.TotalAmount = CalculateTotal(detailList);
        return detailList;
    }
}
