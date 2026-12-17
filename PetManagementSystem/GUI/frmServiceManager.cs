using PetManagementSystem.BLL;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmServiceManager : Form
{
    private readonly ServiceBLL _bll = new();
    private readonly DataGridView _grid = frmMain.CreateGrid();

    public frmServiceManager()
    {
        Text = "Quản lý dịch vụ";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 8, 0, 8), WrapContents = false, BackColor = BackColor };
        var add = frmMain.CreateActionButton("+ Thêm dịch vụ", Color.FromArgb(43, 126, 91), Color.White);
        var edit = frmMain.CreateActionButton("Sửa", Color.White, Color.FromArgb(55, 75, 88));
        var delete = frmMain.CreateActionButton("Xóa", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        add.Click += (_, _) => EditService(null);
        edit.Click += (_, _) => EditSelected();
        delete.Click += (_, _) => DeleteSelected();
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(delete);
        Controls.Add(_grid);
        Controls.Add(toolbar);
        LoadServices();
    }

    private void LoadServices()
    {
        _grid.DataSource = _bll.GetAll().Select(item => new { item.ServiceID, item.ServiceName, item.Category, item.Price, item.DurationMinutes, item.Description }).ToList();
        if (_grid.Columns.Contains(nameof(Service.ServiceID))) _grid.Columns[nameof(Service.ServiceID)].HeaderText = "Mã dịch vụ";
        if (_grid.Columns.Contains(nameof(Service.ServiceName))) _grid.Columns[nameof(Service.ServiceName)].HeaderText = "Tên dịch vụ";
        if (_grid.Columns.Contains(nameof(Service.Category))) _grid.Columns[nameof(Service.Category)].HeaderText = "Nhóm dịch vụ";
        if (_grid.Columns.Contains(nameof(Service.Price)))
        {
            _grid.Columns[nameof(Service.Price)].HeaderText = "Đơn giá (đ)";
            _grid.Columns[nameof(Service.Price)].DefaultCellStyle.Format = "N0";
        }
        if (_grid.Columns.Contains(nameof(Service.DurationMinutes))) _grid.Columns[nameof(Service.DurationMinutes)].HeaderText = "Thời lượng (phút)";
        if (_grid.Columns.Contains(nameof(Service.Description))) _grid.Columns[nameof(Service.Description)].HeaderText = "Mô tả";
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Service.ServiceID)].Value is not string id) return;
        EditService(_bll.GetAll().FirstOrDefault(item => item.ServiceID == id));
    }

    private void EditService(Service? current)
    {
        using var dialog = new Form { Text = current is null ? "Thêm dịch vụ" : "Cập nhật dịch vụ", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(480, 350), BackColor = Color.White, Font = Font };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 7 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < 7; index++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 14.28f));
        var id = new TextBox { Dock = DockStyle.Fill, Text = current?.ServiceID ?? $"SRV{DateTime.Now:yyMMddHHmmss}", ReadOnly = current is not null };
        var name = new TextBox { Dock = DockStyle.Fill, Text = current?.ServiceName ?? "" };
        var category = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        category.Items.AddRange(["Khám bệnh", "Tiêm phòng", "Spa", "Chăm sóc"]);
        category.SelectedItem = current?.Category ?? "Chăm sóc";
        var price = new TextBox { Dock = DockStyle.Fill, Text = current?.Price.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0" };
        var duration = new NumericUpDown { Dock = DockStyle.Fill, Minimum = 1, Maximum = 1440, Value = Math.Clamp(current?.DurationMinutes ?? 30, 1, 1440) };
        var description = new TextBox { Dock = DockStyle.Fill, Text = current?.Description ?? "" };
        AddField(layout, 0, "Mã dịch vụ", id);
        AddField(layout, 1, "Tên dịch vụ", name);
        AddField(layout, 2, "Nhóm", category);
        AddField(layout, 3, "Giá (VNĐ)", price);
        AddField(layout, 4, "Thời lượng", duration);
        AddField(layout, 5, "Mô tả", description);
        var save = frmMain.CreateActionButton("Lưu", Color.FromArgb(43, 126, 91), Color.White);
        save.Click += (_, _) =>
        {
            if (!decimal.TryParse(price.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var amount))
            {
                MessageBox.Show(dialog, "Giá dịch vụ phải là số hợp lệ.", "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _bll.Save(new Service(id.Text.Trim(), name.Text.Trim(), amount, description.Text.Trim())
                {
                    Category = category.SelectedItem?.ToString() ?? "Chăm sóc",
                    DurationMinutes = (int)duration.Value
                });
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, "Không thể lưu dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        layout.Controls.Add(save, 1, 6);
        dialog.Controls.Add(layout);
        if (dialog.ShowDialog(this) == DialogResult.OK) LoadServices();
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Service.ServiceID)].Value is not string id) return;
        if (MessageBox.Show(this, "Bạn có chắc muốn xóa dịch vụ này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _bll.Delete(id);
            LoadServices();
        }
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
        panel.Controls.Add(input, 1, row);
    }
}
