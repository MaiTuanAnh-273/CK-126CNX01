using PetManagementSystem.BLL;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmCustomerManager : Form
{
    private readonly CustomerBLL _bll = new();
    private readonly DataGridView _grid = frmMain.CreateGrid();
    private readonly DataGridView _petsGrid = frmMain.CreateGrid();
    private readonly TextBox _search = new() { Width = 280, PlaceholderText = "Tìm theo tên hoặc số điện thoại" };

    public frmCustomerManager()
    {
        Text = "Quản lý khách hàng";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildView();
        LoadCustomers();
    }

    private void BuildView()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 8, 0, 8), WrapContents = false, BackColor = BackColor };
        _search.TextChanged += (_, _) => LoadCustomers();
        var add = frmMain.CreateActionButton("+ Thêm khách hàng", Color.FromArgb(43, 126, 91), Color.White);
        var edit = frmMain.CreateActionButton("Sửa", Color.White, Color.FromArgb(55, 75, 88));
        var delete = frmMain.CreateActionButton("Xóa", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        add.Click += (_, _) => EditCustomer(null);
        edit.Click += (_, _) => EditSelected();
        delete.Click += (_, _) => DeleteSelected();
        toolbar.Controls.Add(_search);
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(delete);

        var split = new SplitContainer { Size = new Size(900, 600), Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 340, BackColor = BackColor, Panel1MinSize = 140, Panel2MinSize = 120 };
        split.Panel1.Controls.Add(_grid);
        var petsPanel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14) };
        petsPanel.Controls.Add(_petsGrid);
        petsPanel.Controls.Add(new Label { Text = "Thú cưng của khách hàng đang chọn", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        split.Panel2.Controls.Add(petsPanel);
        _grid.SelectionChanged += (_, _) => LoadCustomerPets();
        Controls.Add(split);
        Controls.Add(toolbar);
    }

    private void LoadCustomers()
    {
        var term = _search.Text.Trim();
        _grid.DataSource = _bll.GetAll()
            .Where(item => item.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) || item.Phone.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(item => new { item.CustomerID, item.FullName, item.Phone, item.Email, item.Address })
            .ToList();
        SetHeader(nameof(Customer.CustomerID), "Mã khách");
        SetHeader(nameof(Customer.FullName), "Họ và tên");
        SetHeader(nameof(Customer.Phone), "Điện thoại");
        SetHeader(nameof(Customer.Email), "Email");
        SetHeader(nameof(Customer.Address), "Địa chỉ");
        LoadCustomerPets();
    }

    private void SetHeader(string key, string title)
    {
        if (_grid.Columns.Contains(key)) _grid.Columns[key].HeaderText = title;
    }

    private void LoadCustomerPets()
    {
        if (_grid.CurrentRow?.Cells[nameof(Customer.CustomerID)].Value is not string id) { _petsGrid.DataSource = null; return; }
        _petsGrid.DataSource = new PetBLL().GetAll().Where(pet => pet.CustomerID == id)
            .Select(pet => new { pet.PetID, pet.PetName, pet.Species, pet.Breed, pet.Status }).ToList();
        SetPetHeader(nameof(Pet.PetID), "Mã");
        SetPetHeader(nameof(Pet.PetName), "Tên thú cưng");
        SetPetHeader(nameof(Pet.Species), "Loài");
        SetPetHeader(nameof(Pet.Breed), "Giống");
        SetPetHeader(nameof(Pet.Status), "Trạng thái");
    }

    private void SetPetHeader(string key, string title)
    {
        if (_petsGrid.Columns.Contains(key)) _petsGrid.Columns[key].HeaderText = title;
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Customer.CustomerID)].Value is not string id) return;
        EditCustomer(_bll.GetAll().FirstOrDefault(item => item.CustomerID == id));
    }

    private void EditCustomer(Customer? current)
    {
        using var dialog = new Form { Text = current is null ? "Thêm khách hàng" : "Cập nhật khách hàng", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(510, 360), BackColor = Color.White, Font = Font };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(24), ColumnCount = 2, RowCount = 6 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < 6; index++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 16.66f));
        var id = new TextBox { Dock = DockStyle.Fill, Text = current?.CustomerID ?? $"CUS{DateTime.Now:yyMMddHHmmss}", ReadOnly = current is not null };
        var name = new TextBox { Dock = DockStyle.Fill, Text = current?.FullName ?? "" };
        var phone = new TextBox { Dock = DockStyle.Fill, Text = current?.Phone ?? "" };
        var email = new TextBox { Dock = DockStyle.Fill, Text = current?.Email ?? "" };
        var address = new TextBox { Dock = DockStyle.Fill, Text = current?.Address ?? "" };
        AddField(layout, 0, "Mã khách", id);
        AddField(layout, 1, "Họ và tên", name);
        AddField(layout, 2, "Điện thoại", phone);
        AddField(layout, 3, "Email", email);
        AddField(layout, 4, "Địa chỉ", address);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = frmMain.CreateActionButton("Lưu khách hàng", Color.FromArgb(43, 126, 91), Color.White);
        var cancel = frmMain.CreateActionButton("Hủy", Color.FromArgb(239, 242, 244), Color.FromArgb(55, 75, 88));
        save.Click += (_, _) =>
        {
            try
            {
                _bll.Save(new Customer(id.Text.Trim(), name.Text.Trim(), phone.Text.Trim(), address.Text.Trim(), email.Text.Trim()));
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, "Không thể lưu khách hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        cancel.Click += (_, _) => dialog.Close();
        actions.Controls.Add(save);
        actions.Controls.Add(cancel);
        layout.Controls.Add(actions, 1, 5);
        dialog.Controls.Add(layout);
        if (dialog.ShowDialog(this) == DialogResult.OK) LoadCustomers();
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Customer.CustomerID)].Value is not string id) return;
        if (MessageBox.Show(this, "Xóa khách hàng sẽ không xóa hồ sơ thú cưng. Bạn có muốn tiếp tục?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try
            {
                _bll.Delete(id);
                LoadCustomers();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, $"Không thể xóa khách hàng vì đang có lịch hẹn, hóa đơn hoặc tài khoản liên kết. {exception.Message}", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }
}
