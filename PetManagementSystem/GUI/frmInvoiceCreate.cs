using System.ComponentModel;
using PetManagementSystem.DAL;
using PetManagementSystem.BLL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public sealed class frmInvoiceCreate : Form
{
    private readonly InvoiceBLL _invoiceBLL = new();
    private readonly List<Customer> _customers;
    private readonly List<Service> _services;
    private readonly List<Pet> _pets;
    private readonly Invoice? _existingInvoice;
    private readonly List<InvoiceDetail> _existingDetails;
    private readonly BindingList<InvoiceLine> _lines = [];
    private readonly ComboBox _customerPicker = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _relatedPetPicker = new() { Width = 190, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _itemTypePicker = new() { Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _itemPicker = new() { Width = 270, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _quantity = new() { Width = 70, Minimum = 1, Maximum = 999, Value = 1 };
    private readonly Label _customerInfo = new() { Dock = DockStyle.Fill, ForeColor = Color.FromArgb(95, 109, 121), TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label _unitPrice = new() { Width = 110, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(43, 126, 91), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
    private readonly Label _total = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(43, 126, 91), Font = new Font("Segoe UI", 16, FontStyle.Bold), Text = "0 đ" };
    private readonly DataGridView _detailsGrid = frmMain.CreateGrid();
    private readonly ComboBox _paymentStatus = new() { Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _note = new() { Dock = DockStyle.Fill, PlaceholderText = "Ghi chú hóa đơn (tùy chọn)" };
    private readonly TextBox _invoiceID = new() { Dock = DockStyle.Fill, ReadOnly = true };

    public frmInvoiceCreate(Invoice? invoice = null)
    {
        if (invoice is not null && invoice.Status != "Unpaid")
            throw new InvalidOperationException("Chỉ có thể chỉnh sửa hóa đơn đang chờ thanh toán.");

        _existingInvoice = invoice;
        _customers = new CustomerBLL().GetAll();
        _services = new ServiceBLL().GetAll();
        _pets = new PetBLL().GetAll();
        _existingDetails = invoice is null
            ? []
            : new InvoiceDAL().GetDetails().Where(detail => detail.InvoiceID == invoice.InvoiceID).ToList();
        if (_customers.Count == 0)
            throw new InvalidOperationException("Chưa có khách hàng để lập hóa đơn.");

        Text = invoice is null ? "PawCare | Lập hóa đơn" : $"PawCare | Sửa hóa đơn {invoice.InvoiceID}";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(920, 640);
        Size = new Size(1080, 740);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);
        _invoiceID.Text = invoice?.InvoiceID ?? $"INV{DateTime.Now:yyyyMMddHHmmssfff}";
        BuildView();
        if (invoice is not null) LoadExistingInvoice(invoice);
    }

    private void BuildView()
    {
        _customerPicker.DataSource = _customers.Select(customer => new CustomerOption(customer)).ToList();
        _customerPicker.DisplayMember = nameof(CustomerOption.DisplayName);
        _customerPicker.SelectedIndexChanged += (_, _) => UpdateCustomerDetails();
        _itemTypePicker.Items.AddRange(["Dịch vụ", "Thú cưng shop"]);
        _itemTypePicker.SelectedIndex = 0;
        _itemTypePicker.SelectedIndexChanged += (_, _) => LoadCatalog();
        _itemPicker.SelectedIndexChanged += (_, _) => UpdateUnitPrice();
        _paymentStatus.Items.AddRange([new PaymentOption("Chờ thanh toán", "Unpaid"), new PaymentOption("Đã thanh toán", "Paid")]);
        _paymentStatus.DisplayMember = nameof(PaymentOption.Label);
        _paymentStatus.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(22), BackColor = BackColor };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        layout.Controls.Add(BuildCustomerPanel(), 0, 0);
        layout.Controls.Add(BuildItemPanel(), 0, 1);
        layout.Controls.Add(BuildDetailsPanel(), 0, 2);
        layout.Controls.Add(BuildPaymentPanel(), 0, 3);
        layout.Controls.Add(BuildFooter(), 0, 4);
        Controls.Add(layout);
        LoadCatalog();
        UpdateCustomerDetails();
        RefreshTotal();
    }

    private void LoadExistingInvoice(Invoice invoice)
    {
        var customerIndex = _customers.FindIndex(customer => customer.CustomerID == invoice.CustomerID);
        if (customerIndex < 0)
            throw new InvalidOperationException("Không tìm thấy khách hàng của hóa đơn.");

        _customerPicker.SelectedIndex = customerIndex;
        _customerPicker.Enabled = false;
        _paymentStatus.SelectedItem = _paymentStatus.Items.Cast<PaymentOption>().FirstOrDefault(option => option.Value == invoice.Status);
        _note.Text = invoice.Note;
        foreach (var detail in _existingDetails)
        {
            var relatedPet = _pets.FirstOrDefault(pet => pet.PetID == detail.RelatedPetID);
            _lines.Add(new InvoiceLine(detail.ItemID, detail.ItemType, detail.ItemName, detail.UnitPrice, detail.Quantity,
                string.IsNullOrWhiteSpace(detail.RelatedPetID) ? null : detail.RelatedPetID, relatedPet?.PetName));
        }
        RefreshTotal();
    }

    private Control BuildCustomerPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, BackColor = Color.White, Padding = new Padding(14) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(Heading("Khách hàng"), 0, 0);
        panel.Controls.Add(Heading("Mã hóa đơn"), 1, 0);
        panel.Controls.Add(_customerPicker, 0, 1);
        panel.Controls.Add(_invoiceID, 1, 1);
        panel.Controls.Add(_customerInfo, 0, 2);
        panel.SetColumnSpan(_customerInfo, 2);
        return panel;
    }

    private Control BuildItemPanel()
    {
        var row = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), WrapContents = false };
        var add = frmMain.CreateActionButton("Thêm vào hóa đơn", Color.FromArgb(43, 126, 91), Color.White);
        add.Click += (_, _) => AddLine();
        row.Controls.Add(_itemTypePicker);
        row.Controls.Add(_itemPicker);
        row.Controls.Add(_relatedPetPicker);
        row.Controls.Add(_quantity);
        row.Controls.Add(_unitPrice);
        row.Controls.Add(add);
        return row;
    }

    private Control BuildDetailsPanel()
    {
        _detailsGrid.DataSource = _lines;
        _detailsGrid.AutoGenerateColumns = false;
        _detailsGrid.Columns.Clear();
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.ItemTypeLabel), HeaderText = "Loại", ReadOnly = true, FillWeight = 65 });
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.ItemName), HeaderText = "Hạng mục", ReadOnly = true, FillWeight = 150 });
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.RelatedPetName), HeaderText = "Thú cưng", ReadOnly = true, FillWeight = 100 });
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.Quantity), HeaderText = "SL", ReadOnly = true, FillWeight = 45 });
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.UnitPrice), HeaderText = "Đơn giá", ReadOnly = true, FillWeight = 90, DefaultCellStyle = { Format = "N0" } });
        _detailsGrid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(InvoiceLine.SubTotal), HeaderText = "Thành tiền", ReadOnly = true, FillWeight = 100, DefaultCellStyle = { Format = "N0" } });
        _detailsGrid.Columns.Add(new DataGridViewButtonColumn { Name = "RemoveLine", HeaderText = "", Text = "Xóa", UseColumnTextForButtonValue = true, ReadOnly = true, FillWeight = 55 });
        _detailsGrid.CellContentClick += (_, eventArgs) =>
        {
            if (eventArgs.RowIndex < 0 || _detailsGrid.Columns[eventArgs.ColumnIndex].Name != "RemoveLine") return;
            _lines.RemoveAt(eventArgs.RowIndex);
            RefreshTotal();
        };
        return Section("Chi tiết hóa đơn", _detailsGrid);
    }

    private Control BuildPaymentPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2, BackColor = Color.White, Padding = new Padding(10, 6, 10, 6) };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190));
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        panel.Controls.Add(Heading("Thanh toán"), 0, 0);
        panel.Controls.Add(Heading("Ghi chú"), 1, 0);
        panel.Controls.Add(_paymentStatus, 0, 1);
        panel.Controls.Add(_note, 1, 1);
        panel.Controls.Add(_total, 2, 1);
        return panel;
    }

    private Control BuildFooter()
    {
        var footer = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false, Padding = new Padding(0, 8, 0, 0) };
        var save = frmMain.CreateActionButton(_existingInvoice is null ? "Lưu & Xuất hóa đơn" : "Lưu thay đổi", Color.FromArgb(43, 126, 91), Color.White);
        var cancel = frmMain.CreateActionButton("Hủy", Color.White, Color.FromArgb(55, 75, 88));
        save.Click += (_, _) => SaveInvoice();
        cancel.Click += (_, _) => Close();
        footer.Controls.Add(save);
        footer.Controls.Add(cancel);
        return footer;
    }

    private void UpdateCustomerDetails()
    {
        if (_customerPicker.SelectedItem is not CustomerOption option) return;
        _customerInfo.Text = $"SĐT: {option.Customer.Phone}    Email: {option.Customer.Email}";
        var pets = _pets.Where(pet => pet.CustomerID == option.Customer.CustomerID && pet.Status is not "Chờ duyệt" and not "Từ chối").ToList();
        var petOptions = new List<RelatedPetOption> { new(null, "Không gắn thú cưng") };
        petOptions.AddRange(pets.Select(pet => new RelatedPetOption(pet, $"{pet.PetName} ({pet.Species})")));
        _relatedPetPicker.DataSource = petOptions;
        _relatedPetPicker.DisplayMember = nameof(RelatedPetOption.Label);
    }

    private void LoadCatalog()
    {
        var isPet = _itemTypePicker.SelectedIndex == 1;
        _quantity.Maximum = isPet ? 1 : 999;
        _quantity.Value = 1;
        var options = isPet
            ? _pets.Where(pet => string.IsNullOrWhiteSpace(pet.CustomerID) && pet.Status == "Sẵn sàng")
                .Select(pet => new InvoiceItemOption(pet.PetID, pet.PetName, pet.Price, "Pet")).ToList()
            : _services.Select(service => new InvoiceItemOption(service.ServiceID, service.ServiceName, service.Price, "Service")).ToList();
        _itemPicker.DataSource = options;
        _itemPicker.DisplayMember = nameof(InvoiceItemOption.Name);
        _itemPicker.Enabled = options.Count > 0;
        UpdateUnitPrice();
    }

    private void UpdateUnitPrice() => _unitPrice.Text = _itemPicker.SelectedItem is InvoiceItemOption item ? $"{item.Price:N0} đ" : "Không có hạng mục";

    private void AddLine()
    {
        if (_itemPicker.SelectedItem is not InvoiceItemOption item)
        {
            MessageBox.Show(this, "Không có dịch vụ hoặc thú cưng phù hợp để thêm.", "Chưa có hạng mục", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        var relatedPet = (_relatedPetPicker.SelectedItem as RelatedPetOption)?.Pet;
        if (item.ItemType == "Pet") relatedPet = null;
        var existing = _lines.FirstOrDefault(line => line.ItemID == item.ID && line.RelatedPetID == relatedPet?.PetID);
        if (existing is null)
            _lines.Add(new InvoiceLine(item.ID, item.ItemType, item.Name, item.Price, (int)_quantity.Value, relatedPet?.PetID, relatedPet?.PetName));
        else
            existing.Quantity += (int)_quantity.Value;
        _detailsGrid.Refresh();
        RefreshTotal();
    }

    private void RefreshTotal() => _total.Text = $"{_lines.Sum(line => line.SubTotal):N0} đ";

    private void SaveInvoice()
    {
        if (_customerPicker.SelectedItem is not CustomerOption customer || _lines.Count == 0)
        {
            MessageBox.Show(this, "Hãy chọn khách hàng và thêm ít nhất một hạng mục.", "Chưa đủ thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var payment = (PaymentOption)_paymentStatus.SelectedItem!;
        var invoice = new Invoice(_invoiceID.Text, customer.Customer.CustomerID, _existingInvoice?.CreatedDate ?? DateTime.Now, 0, _note.Text.Trim()) { Status = payment.Value };
        var details = _lines.Select(line => new InvoiceDetail(invoice.InvoiceID, line.ItemID, line.ItemName, line.Quantity, line.UnitPrice, line.SubTotal)
        {
            ItemType = line.ItemType,
            RelatedPetID = line.RelatedPetID ?? string.Empty
        }).ToList();
        try
        {
            if (_existingInvoice is null)
                _invoiceBLL.Save(invoice, details);
            else
                _invoiceBLL.UpdateUnpaid(invoice, details);

            DialogResult = DialogResult.OK;
            if (_existingInvoice is null)
            {
                try
                {
                    ExportInvoice(invoice, details, customer.Customer.FullName, payment.Label);
                }
                catch (Exception exportException)
                {
                    MessageBox.Show(this, $"Hóa đơn đã lưu, nhưng không thể xuất file: {exportException.Message}", "Lưu thành công", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể lưu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ExportInvoice(Invoice invoice, IReadOnlyCollection<InvoiceDetail> details, string customerName, string status)
    {
        using var picker = new SaveFileDialog { Title = "Xuất hóa đơn ra CSV", Filter = "Tệp CSV (*.csv)|*.csv", FileName = $"HoaDon_{invoice.InvoiceID}.csv", AddExtension = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        InvoiceExportHelper.ExportCsv(picker.FileName, invoice, details, customerName, status);
    }

    private static Label Heading(string text) => new() { Text = text, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(67, 82, 94), Font = new Font("Segoe UI", 9, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };

    private static Control Section(string title, Control content)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12) };
        content.Dock = DockStyle.Fill;
        panel.Controls.Add(content);
        panel.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 32, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        return panel;
    }

    private sealed record CustomerOption(Customer Customer)
    {
        public string DisplayName => $"{Customer.FullName}  |  {Customer.Phone}";
    }

    private sealed record RelatedPetOption(Pet? Pet, string Label);
    private sealed record InvoiceItemOption(string ID, string Name, decimal Price, string ItemType);
    private sealed record PaymentOption(string Label, string Value);

    private sealed class InvoiceLine(string itemID, string itemType, string itemName, decimal unitPrice, int quantity, string? relatedPetID, string? relatedPetName)
    {
        public string ItemID { get; } = itemID;
        public string ItemType { get; } = itemType;
        public string ItemName { get; } = itemName;
        public string? RelatedPetID { get; } = relatedPetID;
        public string RelatedPetName { get; } = relatedPetName ?? "-";
        public int Quantity { get; set; } = quantity;
        public decimal UnitPrice { get; } = unitPrice;
        public decimal SubTotal => UnitPrice * Quantity;
        public string ItemTypeLabel => ItemType == "Pet" ? "Thú cưng" : "Dịch vụ";
    }
}
