using PetManagementSystem.BLL;
using PetManagementSystem.DAL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmInvoice : Form
{
    private readonly DataGridView _grid = frmMain.CreateGrid();
    private readonly InvoiceDAL _dal = new();
    private readonly Button _editButton = frmMain.CreateActionButton("Sửa hóa đơn", Color.White, Color.FromArgb(55, 75, 88));
    private readonly Button _deleteButton = frmMain.CreateActionButton("Xóa hóa đơn", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));

    public frmInvoice()
    {
        Text = "Hóa đơn";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 8, 0, 8), WrapContents = false, BackColor = BackColor };
        var create = frmMain.CreateActionButton("+ Lập hóa đơn", Color.FromArgb(43, 126, 91), Color.White);
        var details = frmMain.CreateActionButton("Xem chi tiết", Color.White, Color.FromArgb(55, 75, 88));
        var exportCsv = frmMain.CreateActionButton("Xuất CSV", Color.White, Color.FromArgb(55, 75, 88));
        var exportPdf = frmMain.CreateActionButton("Xuất PDF", Color.White, Color.FromArgb(55, 75, 88));
        _editButton.Enabled = false;
        _deleteButton.Enabled = false;
        create.Click += (_, _) => CreateInvoice();
        details.Click += (_, _) => ShowDetails();
        _editButton.Click += (_, _) => EditSelected();
        _deleteButton.Click += (_, _) => DeleteSelected();
        exportCsv.Click += (_, _) => ExportSelected(false);
        exportPdf.Click += (_, _) => ExportSelected(true);
        _grid.SelectionChanged += (_, _) => UpdateInvoiceActions();
        toolbar.Controls.Add(create);
        toolbar.Controls.Add(details);
        toolbar.Controls.Add(_editButton);
        toolbar.Controls.Add(_deleteButton);
        toolbar.Controls.Add(exportCsv);
        toolbar.Controls.Add(exportPdf);
        Controls.Add(_grid);
        Controls.Add(toolbar);
        LoadInvoices();
    }

    private void LoadInvoices()
    {
        var customers = new CustomerBLL().GetAll().ToDictionary(item => item.CustomerID, item => item.FullName);
        _grid.DataSource = _dal.GetInvoices().OrderByDescending(item => item.CreatedDate).Select(item => new
        {
            item.InvoiceID,
            item.CreatedDate,
            CustomerName = customers.GetValueOrDefault(item.CustomerID, item.CustomerID),
            item.TotalAmount,
            PaymentStatus = item.Status,
            Status = item.Status == "Paid" ? "Đã thanh toán" : item.Status == "Unpaid" ? "Chờ thanh toán" : "Đã hủy",
            item.Note
        }).ToList();
        SetHeader(nameof(Invoice.InvoiceID), "Mã hóa đơn");
        SetHeader(nameof(Invoice.CreatedDate), "Ngày lập");
        SetHeader("CustomerName", "Khách hàng");
        SetHeader(nameof(Invoice.TotalAmount), "Tổng tiền (đ)");
        SetHeader(nameof(Invoice.Status), "Thanh toán");
        SetHeader(nameof(Invoice.Note), "Ghi chú");
        if (_grid.Columns.Contains("PaymentStatus")) _grid.Columns["PaymentStatus"].Visible = false;
        if (_grid.Columns.Contains(nameof(Invoice.CreatedDate))) _grid.Columns[nameof(Invoice.CreatedDate)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        if (_grid.Columns.Contains(nameof(Invoice.TotalAmount))) _grid.Columns[nameof(Invoice.TotalAmount)].DefaultCellStyle.Format = "N0";
        UpdateInvoiceActions();
    }

    private void UpdateInvoiceActions()
    {
        var isUnpaid = _grid.Columns.Contains("PaymentStatus")
            && _grid.CurrentRow?.Cells["PaymentStatus"].Value?.ToString() == "Unpaid";
        _editButton.Enabled = isUnpaid;
        _deleteButton.Enabled = isUnpaid;
    }

    private void CreateInvoice()
    {
        try
        {
            using var dialog = new frmInvoiceCreate();
            if (dialog.ShowDialog(this) == DialogResult.OK)
                LoadInvoices();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể mở lập hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Invoice.InvoiceID)].Value is not string id) return;
        var invoice = _dal.GetInvoices().FirstOrDefault(item => item.InvoiceID == id);
        if (invoice is null || invoice.Status != "Unpaid")
        {
            MessageBox.Show(this, "Chỉ có thể chỉnh sửa hóa đơn chưa thanh toán.", "Không thể sửa hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadInvoices();
            return;
        }

        try
        {
            using var dialog = new frmInvoiceCreate(invoice);
            if (dialog.ShowDialog(this) == DialogResult.OK) LoadInvoices();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể mở chỉnh sửa hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Invoice.InvoiceID)].Value is not string id) return;
        if (MessageBox.Show(this, "Bạn có chắc muốn xóa hóa đơn chưa thanh toán này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            new InvoiceBLL().DeleteUnpaid(id);
            LoadInvoices();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể xóa hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            LoadInvoices();
        }
    }

    private void ShowDetails()
    {
        if (_grid.CurrentRow?.Cells[nameof(Invoice.InvoiceID)].Value is not string id) return;
        var details = _dal.GetDetails().Where(item => item.InvoiceID == id).ToList();
        using var dialog = new Form { Text = $"Chi tiết hóa đơn {id}", StartPosition = FormStartPosition.CenterParent, Size = new Size(760, 430), BackColor = Color.White, Font = Font };
        var grid = frmMain.CreateGrid();
        grid.DataSource = details.Select(item => new { item.ItemType, item.ItemID, item.ItemName, item.RelatedPetID, item.Quantity, item.UnitPrice, item.SubTotal }).ToList();
        SetHeader(grid, nameof(InvoiceDetail.ItemType), "Loại");
        SetHeader(grid, nameof(InvoiceDetail.ItemID), "Mã hạng mục");
        SetHeader(grid, nameof(InvoiceDetail.ItemName), "Hạng mục");
        SetHeader(grid, nameof(InvoiceDetail.RelatedPetID), "Thú cưng liên quan");
        SetHeader(grid, nameof(InvoiceDetail.Quantity), "Số lượng");
        SetHeader(grid, nameof(InvoiceDetail.UnitPrice), "Đơn giá");
        SetHeader(grid, nameof(InvoiceDetail.SubTotal), "Thành tiền");
        if (grid.Columns.Contains(nameof(InvoiceDetail.UnitPrice))) grid.Columns[nameof(InvoiceDetail.UnitPrice)].DefaultCellStyle.Format = "N0";
        if (grid.Columns.Contains(nameof(InvoiceDetail.SubTotal))) grid.Columns[nameof(InvoiceDetail.SubTotal)].DefaultCellStyle.Format = "N0";
        dialog.Controls.Add(grid);
        dialog.ShowDialog(this);
    }

    private void ExportSelected(bool asPdf)
    {
        if (_grid.CurrentRow?.Cells[nameof(Invoice.InvoiceID)].Value is not string id) return;
        var invoice = _dal.GetInvoices().FirstOrDefault(item => item.InvoiceID == id);
        if (invoice is null) return;

        var customer = new CustomerBLL().GetAll().FirstOrDefault(item => item.CustomerID == invoice.CustomerID);
        var details = _dal.GetDetails().Where(item => item.InvoiceID == invoice.InvoiceID).ToList();
        using var picker = new SaveFileDialog
        {
            Title = asPdf ? "Xuất hóa đơn ra PDF" : "Xuất hóa đơn ra CSV",
            Filter = asPdf ? "Tệp PDF (*.pdf)|*.pdf" : "Tệp CSV (*.csv)|*.csv",
            FileName = $"HoaDon_{invoice.InvoiceID}.{(asPdf ? "pdf" : "csv")}",
            AddExtension = true,
            DefaultExt = asPdf ? "pdf" : "csv"
        };
        if (picker.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            var status = invoice.Status switch
            {
                "Paid" => "Đã thanh toán",
                "Unpaid" => "Chờ thanh toán",
                _ => "Đã hủy"
            };
            if (asPdf)
                InvoiceExportHelper.ExportPdf(picker.FileName, invoice, details, customer?.FullName ?? invoice.CustomerID, status);
            else
                InvoiceExportHelper.ExportCsv(picker.FileName, invoice, details, customer?.FullName ?? invoice.CustomerID, status);
            MessageBox.Show(this, "Đã xuất hóa đơn thành công.", "Xuất hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể xuất hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void SetHeader(string key, string title)
    {
        SetHeader(_grid, key, title);
    }

    private static void SetHeader(DataGridView grid, string key, string title)
    {
        if (grid.Columns.Contains(key)) grid.Columns[key].HeaderText = title;
    }
}
