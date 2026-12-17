using PetManagementSystem.BLL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmPetManager : Form
{
    private readonly PetBLL _bll = new();
    private readonly DataGridView _grid = frmMain.CreateGrid();
    private readonly TextBox _search = new() { Width = 220, PlaceholderText = "Tìm mã hoặc tên thú cưng" };
    private readonly ComboBox _species = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _status = new() { Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly PictureBox _imagePreview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(246, 248, 249) };
    private List<Pet> _visiblePets = [];

    public frmPetManager()
    {
        Text = "Quản lý thú cưng";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildView();
        LoadPets();
    }

    private void BuildView()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 96, Padding = new Padding(0, 8, 0, 8), WrapContents = true, BackColor = BackColor };
        _species.Items.AddRange(["Tất cả loài", "Chó", "Mèo", "Hamster", "Khác"]);
        _species.SelectedIndex = 0;
        _status.Items.AddRange(["Tất cả trạng thái", "Chờ duyệt", "Đã duyệt", "Từ chối", "Sẵn sàng", "Đã bán", "Đang điều trị"]);
        _status.SelectedIndex = 0;
        _species.SelectedIndexChanged += (_, _) => LoadPets();
        _status.SelectedIndexChanged += (_, _) => LoadPets();
        _search.TextChanged += (_, _) => LoadPets();
        var add = frmMain.CreateActionButton("+ Thêm thú cưng", Color.FromArgb(43, 126, 91), Color.White);
        var edit = frmMain.CreateActionButton("Sửa", Color.White, Color.FromArgb(55, 75, 88));
        var delete = frmMain.CreateActionButton("Xóa", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        var approve = frmMain.CreateActionButton("Duyệt hồ sơ", Color.FromArgb(225, 241, 233), Color.FromArgb(36, 112, 82));
        var reject = frmMain.CreateActionButton("Từ chối", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        approve.Enabled = false;
        reject.Enabled = false;
        add.Click += (_, _) => EditPet(null);
        edit.Click += (_, _) => EditSelected();
        delete.Click += (_, _) => DeleteSelected();
        approve.Click += (_, _) => ReviewSelected(true);
        reject.Click += (_, _) => ReviewSelected(false);
        _grid.SelectionChanged += (_, _) =>
        {
            var currentRow = _grid.CurrentRow;
            var pending = currentRow?.Cells[nameof(Pet.Status)].Value?.ToString() == "Chờ duyệt";
            approve.Enabled = pending;
            reject.Enabled = pending;
            var petID = currentRow?.Cells[nameof(Pet.PetID)].Value?.ToString();
            PetImageHelper.Load(_imagePreview, _visiblePets.FirstOrDefault(pet => pet.PetID == petID)?.ImagePath);
        };
        toolbar.Controls.Add(_search);
        toolbar.Controls.Add(_species);
        toolbar.Controls.Add(_status);
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(delete);
        toolbar.Controls.Add(approve);
        toolbar.Controls.Add(reject);
        var imagePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8), BackColor = Color.White };
        imagePanel.Controls.Add(_imagePreview);
        imagePanel.Controls.Add(new Label { Text = "Ảnh thú cưng", Dock = DockStyle.Top, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.FromArgb(67, 82, 94) });
        var content = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        content.Controls.Add(_grid, 0, 0);
        content.Controls.Add(imagePanel, 1, 0);
        Controls.Add(content);
        Controls.Add(toolbar);
    }

    private void LoadPets()
    {
        var term = _search.Text.Trim();
        var selectedSpecies = _species.SelectedItem?.ToString();
        var selectedStatus = _status.SelectedItem?.ToString();
        _visiblePets = _bll.GetAll().Where(pet =>
            (pet.PetID.Contains(term, StringComparison.OrdinalIgnoreCase) || pet.PetName.Contains(term, StringComparison.OrdinalIgnoreCase))
            && (selectedSpecies is "Tất cả loài" or null || pet.Species == selectedSpecies || selectedSpecies == "Khác" && pet.Species is not "Chó" and not "Mèo" and not "Hamster")
            && (selectedStatus is "Tất cả trạng thái" or null || pet.Status == selectedStatus)).ToList();
        _grid.DataSource = _visiblePets.Select(pet => new { pet.PetID, pet.PetName, pet.Species, pet.Breed, pet.Age, pet.Gender, pet.Weight, pet.Price, pet.Status, pet.CustomerID, pet.HealthNotes, pet.ReviewNote }).ToList();
        SetHeader(nameof(Pet.PetID), "Mã");
        SetHeader(nameof(Pet.PetName), "Tên thú cưng");
        SetHeader(nameof(Pet.Species), "Loài");
        SetHeader(nameof(Pet.Breed), "Giống");
        SetHeader(nameof(Pet.Age), "Tuổi (tháng)");
        SetHeader(nameof(Pet.Gender), "Giới tính");
        SetHeader(nameof(Pet.Weight), "Cân nặng (kg)");
        SetHeader(nameof(Pet.Price), "Giá (đ)");
        SetHeader(nameof(Pet.Status), "Trạng thái");
        SetHeader(nameof(Pet.CustomerID), "Mã chủ nuôi");
        SetHeader(nameof(Pet.HealthNotes), "Ghi chú sức khỏe");
        SetHeader(nameof(Pet.ReviewNote), "Lý do từ chối");
        if (_grid.Columns.Contains(nameof(Pet.Price))) _grid.Columns[nameof(Pet.Price)].DefaultCellStyle.Format = "N0";
    }

    private void SetHeader(string key, string title)
    {
        if (_grid.Columns.Contains(key)) _grid.Columns[key].HeaderText = title;
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Pet.PetID)].Value is not string id) return;
        EditPet(_bll.GetAll().FirstOrDefault(pet => pet.PetID == id));
    }

    private void EditPet(Pet? current)
    {
        using var dialog = new Form { Text = current is null ? "Thêm thú cưng" : "Cập nhật thú cưng", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(620, 560), BackColor = Color.White, Font = Font };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 3, RowCount = 11 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        for (var index = 0; index < 11; index++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, 9.09f));
        var id = Input(current?.PetID ?? $"PET{DateTime.Now:yyMMddHHmmss}");
        var name = Input(current?.PetName ?? "");
        var species = Select(["Chó", "Mèo", "Hamster", "Khác"], current?.Species ?? "Chó");
        var breed = Input(current?.Breed ?? "");
        var age = Input(current?.Age.ToString() ?? "0");
        var gender = Select(["Đực", "Cái"], current?.Gender ?? "Đực");
        var weight = Input(current?.Weight.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0");
        var price = Input(current?.Price.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "0");
        var status = Select(["Sẵn sàng", "Đã bán", "Đang điều trị", "Chờ duyệt", "Đã duyệt", "Từ chối"], current?.Status ?? "Sẵn sàng");
        var customer = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        customer.Items.Add(new CustomerChoice("", "Thú cưng của cửa hàng"));
        foreach (var item in new CustomerBLL().GetAll()) customer.Items.Add(new CustomerChoice(item.CustomerID, item.FullName));
        customer.DisplayMember = nameof(CustomerChoice.Name);
        customer.ValueMember = nameof(CustomerChoice.ID);
        customer.SelectedIndex = 0;
        if (!string.IsNullOrEmpty(current?.CustomerID))
            for (var index = 0; index < customer.Items.Count; index++)
                if (((CustomerChoice)customer.Items[index]!).ID == current.CustomerID) customer.SelectedIndex = index;
        var imagePath = Input(current?.ImagePath ?? "");
        var image = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(246, 248, 249) };
        PetImageHelper.Load(image, current?.ImagePath);
        var browse = frmMain.CreateActionButton("Chọn ảnh", Color.FromArgb(234, 241, 238), Color.FromArgb(36, 112, 82));
        browse.Dock = DockStyle.Fill;
        browse.Click += (_, _) => SelectPetImage(dialog, image, imagePath);
        AddField(layout, 0, "Mã thú cưng", id);
        AddField(layout, 1, "Tên", name);
        AddField(layout, 2, "Loài", species);
        AddField(layout, 3, "Giống", breed);
        AddField(layout, 4, "Tuổi (tháng)", age);
        AddField(layout, 5, "Giới tính", gender);
        AddField(layout, 6, "Cân nặng (kg)", weight);
        AddField(layout, 7, "Giá (VNĐ)", price);
        AddField(layout, 8, "Trạng thái", status);
        AddField(layout, 9, "Chủ nuôi", customer);
        AddField(layout, 10, "Ảnh đại diện", imagePath);
        layout.Controls.Add(image, 2, 0);
        layout.SetRowSpan(image, 4);
        layout.Controls.Add(browse, 2, 4);
        var save = frmMain.CreateActionButton("Lưu", Color.FromArgb(43, 126, 91), Color.White);
        save.Dock = DockStyle.Fill;
        layout.Controls.Add(save, 2, 6);
        layout.SetRowSpan(save, 2);
        save.Click += (_, _) =>
        {
            if (!int.TryParse(age.Text, out var ageMonths)
                || !double.TryParse(weight.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var weightKg)
                || !decimal.TryParse(price.Text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var priceValue))
            {
                MessageBox.Show(dialog, "Tuổi, cân nặng hoặc giá chưa đúng định dạng số.", "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var selectedCustomer = customer.SelectedItem as CustomerChoice;
            try
            {
                _bll.Save(new Pet(id.Text.Trim(), name.Text.Trim(), species.Text, breed.Text.Trim(), ageMonths,
                    gender.Text, weightKg, priceValue, status.Text, imagePath.Text.Trim(), selectedCustomer?.ID ?? ""), updateExisting: current is not null);
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, "Không thể lưu thú cưng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        dialog.Controls.Add(layout);
        if (dialog.ShowDialog(this) == DialogResult.OK) LoadPets();
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Pet.PetID)].Value is not string id) return;
        if (MessageBox.Show(this, "Bạn có chắc muốn xóa hồ sơ thú cưng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            try
            {
                _bll.Delete(id);
                LoadPets();
            }
            catch (Exception exception)
            {
                MessageBox.Show(this, $"Không thể xóa thú cưng vì dữ liệu đang được sử dụng. {exception.Message}", "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    private void ReviewSelected(bool approve)
    {
        if (_grid.CurrentRow?.Cells[nameof(Pet.PetID)].Value is not string petID) return;
        var reason = string.Empty;
        if (!approve)
        {
            reason = PromptForRejectionReason();
            if (reason is null) return;
        }

        try
        {
            _bll.ReviewCustomerPet(petID, approve, reason);
            LoadPets();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể cập nhật hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private string? PromptForRejectionReason()
    {
        using var dialog = new Form { Text = "Lý do từ chối", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(460, 190), Font = Font, BackColor = Color.White };
        var reason = new TextBox { Dock = DockStyle.Top, Height = 74, Multiline = true, ScrollBars = ScrollBars.Vertical };
        var save = frmMain.CreateActionButton("Xác nhận từ chối", Color.FromArgb(166, 65, 60), Color.White);
        var cancel = frmMain.CreateActionButton("Hủy", Color.FromArgb(240, 244, 246), Color.FromArgb(55, 75, 88));
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        dialog.Controls.Add(reason);
        dialog.Controls.Add(new Label { Text = "Nhập nội dung để khách hàng biết lý do hồ sơ bị từ chối.", Dock = DockStyle.Top, Height = 34, TextAlign = ContentAlignment.MiddleLeft });
        dialog.Controls.Add(buttons);
        save.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(reason.Text))
            {
                MessageBox.Show(dialog, "Lý do từ chối không được để trống.", "Thiếu lý do", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            dialog.DialogResult = DialogResult.OK;
            dialog.Close();
        };
        cancel.Click += (_, _) => dialog.Close();
        return dialog.ShowDialog(this) == DialogResult.OK ? reason.Text.Trim() : null;
    }

    private static void SelectPetImage(IWin32Window owner, PictureBox preview, TextBox pathInput)
    {
        using var picker = new OpenFileDialog { Title = "Chọn ảnh thú cưng", Filter = "Tệp ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif", CheckFileExists = true };
        if (picker.ShowDialog(owner) != DialogResult.OK) return;
        var imageDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "PetImages");
        Directory.CreateDirectory(imageDirectory);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(picker.FileName)}";
        File.Copy(picker.FileName, Path.Combine(imageDirectory, fileName), overwrite: false);
        pathInput.Text = fileName;
        PetImageHelper.Load(preview, fileName);
    }

    private static TextBox Input(string value) => new() { Dock = DockStyle.Fill, Text = value };

    private static ComboBox Select(string[] items, string selected)
    {
        var combo = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        combo.Items.AddRange(items);
        combo.SelectedItem = selected;
        return combo;
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    private sealed record CustomerChoice(string ID, string Name);
}