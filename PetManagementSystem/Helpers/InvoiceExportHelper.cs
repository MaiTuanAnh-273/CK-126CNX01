using System.Globalization;
using System.Text;
using PetManagementSystem.Models;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace PetManagementSystem.Helpers;

public static class InvoiceExportHelper
{
    public static void ExportCsv(string filePath, Invoice invoice, IReadOnlyCollection<InvoiceDetail> details, string customerName, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var csv = new StringBuilder();
        csv.AppendLine("Hóa đơn PawCare");
        csv.AppendLine($"Mã hóa đơn,{Csv(invoice.InvoiceID)}");
        csv.AppendLine($"Khách hàng,{Csv(customerName)}");
        csv.AppendLine($"Ngày lập,{invoice.CreatedDate:dd/MM/yyyy HH:mm}");
        csv.AppendLine($"Trạng thái,{Csv(status)}");
        csv.AppendLine("Loại,Mã hạng mục,Hạng mục,Số lượng,Đơn giá,Thành tiền");
        foreach (var detail in details)
        {
            var typeLabel = detail.ItemType == "Pet" ? "Thú cưng" : "Dịch vụ";
            csv.AppendLine($"{Csv(typeLabel)},{Csv(detail.ItemID)},{Csv(detail.ItemName)},{detail.Quantity},{detail.UnitPrice.ToString(CultureInfo.InvariantCulture)},{detail.SubTotal.ToString(CultureInfo.InvariantCulture)}");
        }
        csv.AppendLine($"Tổng tiền,,,,,{invoice.TotalAmount.ToString(CultureInfo.InvariantCulture)}");
        File.WriteAllText(filePath, csv.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static void ExportPdf(string filePath, Invoice invoice, IReadOnlyCollection<InvoiceDetail> details, string customerName, string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        using var document = new PdfDocument();
        document.Info.Title = $"Hóa đơn {invoice.InvoiceID}";
        var regular = new XFont("Arial", 10, XFontStyleEx.Regular);
        var bold = new XFont("Arial", 10, XFontStyleEx.Bold);
        var title = new XFont("Arial", 18, XFontStyleEx.Bold);
        var page = document.AddPage();
        page.Size = PdfSharp.PageSize.A4;
        var graphics = XGraphics.FromPdfPage(page);
        var y = DrawPageHeader(graphics, invoice, customerName, status, title, regular, bold);
        var pageNumber = 1;

        foreach (var detail in details)
        {
            if (y > page.Height.Point - 95)
            {
                graphics.Dispose();
                page = document.AddPage();
                page.Size = PdfSharp.PageSize.A4;
                graphics = XGraphics.FromPdfPage(page);
                pageNumber++;
                y = DrawTableHeader(graphics, 55, bold);
                graphics.DrawString($"Hóa đơn {invoice.InvoiceID} (tiếp theo)", bold, XBrushes.Black, new XRect(40, 30, 500, 18), XStringFormats.TopLeft);
            }

            DrawDetail(graphics, y, detail, regular);
            y += 24;
        }

        if (y > page.Height.Point - 75)
        {
            graphics.Dispose();
            page = document.AddPage();
            page.Size = PdfSharp.PageSize.A4;
            graphics = XGraphics.FromPdfPage(page);
            pageNumber++;
            y = 55;
        }

        graphics.DrawLine(XPens.LightGray, 40, y + 4, page.Width.Point - 40, y + 4);
        graphics.DrawString("Tổng tiền", bold, XBrushes.Black, new XRect(360, y + 12, 90, 20), XStringFormats.CenterRight);
        graphics.DrawString($"{invoice.TotalAmount:N0} đ", bold, XBrushes.Black, new XRect(455, y + 12, 100, 20), XStringFormats.CenterRight);
        graphics.DrawString($"Trang {pageNumber}", regular, XBrushes.Gray, new XRect(40, page.Height.Point - 38, page.Width.Point - 80, 16), XStringFormats.Center);
        graphics.Dispose();
        document.Save(filePath);
    }

    private static double DrawPageHeader(XGraphics graphics, Invoice invoice, string customerName, string status, XFont title, XFont regular, XFont bold)
    {
        graphics.DrawString("PAWCARE", title, XBrushes.DarkGreen, new XRect(40, 35, 500, 28), XStringFormats.TopLeft);
        graphics.DrawString("HÓA ĐƠN DỊCH VỤ VÀ CHĂM SÓC THÚ CƯNG", bold, XBrushes.Black, new XRect(40, 72, 515, 20), XStringFormats.TopLeft);
        graphics.DrawString($"Mã hóa đơn: {invoice.InvoiceID}", regular, XBrushes.Black, new XRect(40, 112, 250, 18), XStringFormats.TopLeft);
        graphics.DrawString($"Ngày lập: {invoice.CreatedDate:dd/MM/yyyy HH:mm}", regular, XBrushes.Black, new XRect(300, 112, 255, 18), XStringFormats.TopLeft);
        graphics.DrawString($"Khách hàng: {customerName}", regular, XBrushes.Black, new XRect(40, 136, 515, 18), XStringFormats.TopLeft);
        graphics.DrawString($"Trạng thái: {status}", regular, XBrushes.Black, new XRect(40, 160, 515, 18), XStringFormats.TopLeft);
        return DrawTableHeader(graphics, 198, bold);
    }

    private static double DrawTableHeader(XGraphics graphics, double y, XFont font)
    {
        graphics.DrawLine(XPens.Gray, 40, y, 555, y);
        graphics.DrawString("Loại", font, XBrushes.Black, new XRect(42, y + 4, 60, 18), XStringFormats.CenterLeft);
        graphics.DrawString("Mã", font, XBrushes.Black, new XRect(105, y + 4, 70, 18), XStringFormats.CenterLeft);
        graphics.DrawString("Hạng mục", font, XBrushes.Black, new XRect(178, y + 4, 165, 18), XStringFormats.CenterLeft);
        graphics.DrawString("SL", font, XBrushes.Black, new XRect(346, y + 4, 35, 18), XStringFormats.CenterRight);
        graphics.DrawString("Đơn giá", font, XBrushes.Black, new XRect(384, y + 4, 80, 18), XStringFormats.CenterRight);
        graphics.DrawString("Thành tiền", font, XBrushes.Black, new XRect(467, y + 4, 86, 18), XStringFormats.CenterRight);
        graphics.DrawLine(XPens.Gray, 40, y + 26, 555, y + 26);
        return y + 30;
    }

    private static void DrawDetail(XGraphics graphics, double y, InvoiceDetail detail, XFont font)
    {
        var type = detail.ItemType == "Pet" ? "Thú cưng" : "Dịch vụ";
        graphics.DrawString(type, font, XBrushes.Black, new XRect(42, y, 60, 18), XStringFormats.CenterLeft);
        graphics.DrawString(detail.ItemID, font, XBrushes.Black, new XRect(105, y, 70, 18), XStringFormats.CenterLeft);
        graphics.DrawString(detail.ItemName, font, XBrushes.Black, new XRect(178, y, 165, 18), XStringFormats.CenterLeft);
        graphics.DrawString(detail.Quantity.ToString(CultureInfo.InvariantCulture), font, XBrushes.Black, new XRect(346, y, 35, 18), XStringFormats.CenterRight);
        graphics.DrawString($"{detail.UnitPrice:N0}", font, XBrushes.Black, new XRect(384, y, 80, 18), XStringFormats.CenterRight);
        graphics.DrawString($"{detail.SubTotal:N0}", font, XBrushes.Black, new XRect(467, y, 86, 18), XStringFormats.CenterRight);
    }

    private static string Csv(string? value) => $"\"{(value ?? string.Empty).Replace("\"", "\"\"")}\"";
}
