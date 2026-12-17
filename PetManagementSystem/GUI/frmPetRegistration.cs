using PetManagementSystem.BLL;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public sealed class frmPetRegistration : Form
{
    private readonly PetBLL _petBLL = new();
    private readonly TextBox _name = new() { Dock = DockStyle.Fill };
    private readonly ComboBox _species = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _breed = new() { Dock = DockStyle.Fill };
    private readonly NumericUpDown _age = new() { Dock = DockStyle.Fill, Minimum = 0, Maximum = 600 };
    private readonly ComboBox _gender = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _weight = new() { Dock = DockStyle.Fill, Minimum = 0, Maximum = 300, DecimalPlaces = 2, Increment = 0.1m };
    private readonly TextBox _healthNotes = new() { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };
    private readonly TextBox _imagePath = new() { Dock = DockStyle.Fill, ReadOnly = true };
    private readonly PictureBox _preview = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(246, 248, 249) };

    public frmPetRegistration()
    {
        Text = "Đăng ký thú cưng mới";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(700, 590);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);
        BuildView();
    }

    private void BuildView()
    {
        _species.Items.AddRange(["Chó", "Mèo", "Hamster", "Chim", "Khác"]);
        _species.SelectedIndex = 0;
        _gender.Items.AddRange(["Đực", "Cái", "Khác"]);
        _gender.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 3, RowCount = 9 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
        for (var index = 0; index < 9; index++) layout.RowStyles.Add(new RowStyle(SizeType.Percent, index == 6 ? 23 : 9.6f));
        AddField(layout, 0, "Tên thú cưng", _name);
        AddField(layout, 1, "Loài", _species);
        AddField(layout, 2, "Giống", _breed);
        AddField(layout, 3, "Tuổi (tháng)", _age);
        AddField(layout, 4, "Giới tính", _gender);
        AddField(layout, 5, "Cân nặng (kg)", _weight);
        AddField(layout, 6, "Ghi chú sức khỏe", _healthNotes);
        AddField(layout, 7, "Ảnh đại diện", _imagePath);

        var browse = frmMain.CreateActionButton("Chọn ảnh", Color.FromArgb(234, 241, 238), Color.FromArgb(36, 112, 82));
        browse.Dock = DockStyle.Fill;
        browse.Click += (_, _) => BrowseImage();
        layout.Controls.Add(browse, 2, 7);
        layout.Controls.Add(_preview, 2, 0);
        layout.SetRowSpan(_preview, 4);
        var save = frmMain.CreateActionButton("Gửi hồ sơ chờ duyệt", Color.FromArgb(43, 126, 91), Color.White);
        save.Dock = DockStyle.Fill;
        save.Click += (_, _) => SavePet();
        layout.Controls.Add(save, 1, 8);
        var cancel = frmMain.CreateActionButton("Hủy", Color.FromArgb(240, 244, 246), Color.FromArgb(55, 75, 88));
        cancel.Dock = DockStyle.Fill;
        cancel.Click += (_, _) => Close();
        layout.Controls.Add(cancel, 2, 8);
        Controls.Add(layout);
    }

    private void BrowseImage()
    {
        using var picker = new OpenFileDialog { Title = "Chọn ảnh thú cưng", Filter = "Tệp ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.gif", CheckFileExists = true };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        var directory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "PetImages");
        Directory.CreateDirectory(directory);
        var fileName = $"{Guid.NewGuid():N}{Path.GetExtension(picker.FileName)}";
        var destination = Path.Combine(directory, fileName);
        File.Copy(picker.FileName, destination, overwrite: false);
        _imagePath.Text = fileName;
        using var stream = File.OpenRead(destination);
        using var image = Image.FromStream(stream);
        _preview.Image = new Bitmap(image);
    }

    private void SavePet()
    {
        if (!decimal.TryParse(_weight.Value.ToString(System.Globalization.CultureInfo.InvariantCulture), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var weight))
        {
            MessageBox.Show(this, "Cân nặng không hợp lệ.", "Kiểm tra dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _petBLL.RegisterForCustomer(new Pet
            {
                PetName = _name.Text.Trim(),
                Species = _species.Text,
                Breed = _breed.Text.Trim(),
                Age = (int)_age.Value,
                Gender = _gender.Text,
                Weight = (double)weight,
                ImagePath = _imagePath.Text.Trim(),
                HealthNotes = _healthNotes.Text.Trim()
            }, CurrentSession.CustomerID);
            MessageBox.Show(this, "Đã gửi hồ sơ thú cưng. Nhân viên PawCare sẽ duyệt trước khi hồ sơ được xác nhận.", "Đã gửi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể đăng ký thú cưng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94), Font = new Font("Segoe UI", 9, FontStyle.Bold) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }
}
