using PetManagementSystem.BLL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmLogin : Form
{
    private readonly AuthBLL _auth = new();
    private readonly TextBox _username = new() { Dock = DockStyle.Fill, PlaceholderText = "Tên đăng nhập, mã khách hoặc số điện thoại" };
    private readonly TextBox _password = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true, PlaceholderText = "Nhập mật khẩu" };
    private readonly ComboBox _loginMode = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

    public frmLogin()
    {
        Text = "PawCare | Đăng nhập";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(900, 640);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        var brand = new Panel { Dock = DockStyle.Left, Width = 320, BackColor = Color.FromArgb(21, 37, 51), Padding = new Padding(30) };
        var brandLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 34));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 28));
        brandLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        brandLayout.Controls.Add(new Label
        {
            Text = "PAWCARE",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 25, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.BottomLeft,
            AutoEllipsis = false
        }, 0, 0);
        brandLayout.Controls.Add(new Label
        {
            Text = "Chăm sóc tận tâm,\nquản lý dễ dàng.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(226, 236, 231),
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = false
        }, 0, 1);
        brandLayout.Controls.Add(new Label
        {
            Text = "Hệ thống quản lý phòng khám\nvà cửa hàng thú cưng.",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(180, 195, 205),
            TextAlign = ContentAlignment.TopLeft,
            AutoEllipsis = false
        }, 0, 2);
        brand.Controls.Add(brandLayout);

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(44, 38, 44, 26), BackColor = Color.White };
        var title = new Label { Text = "Đăng nhập tài khoản", Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) };
        var subtitle = new Label { Text = "Chọn khu vực đăng nhập để tiếp tục.", Dock = DockStyle.Top, Height = 34, ForeColor = Color.FromArgb(105, 118, 130) };
        var fields = new TableLayoutPanel { Dock = DockStyle.Top, Height = 242, ColumnCount = 1, RowCount = 6, Padding = new Padding(0, 20, 0, 0) };
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        _loginMode.Items.AddRange(["Nhân viên / Quản trị", "Khách hàng"]);
        _loginMode.SelectedIndex = 1;
        AddLabeledControl(fields, 0, "Khu vực đăng nhập");
        fields.Controls.Add(_loginMode, 0, 1);
        AddLabeledControl(fields, 2, "Tài khoản");
        fields.Controls.Add(_username, 0, 3);
        AddLabeledControl(fields, 4, "Mật khẩu");
        var passwordPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        passwordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        passwordPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86));
        var reveal = new Button { Text = "Hiện", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(240, 244, 246), ForeColor = Color.FromArgb(55, 75, 88), Cursor = Cursors.Hand };
        reveal.FlatAppearance.BorderSize = 0;
        reveal.Click += (_, _) => { _password.UseSystemPasswordChar = !_password.UseSystemPasswordChar; reveal.Text = _password.UseSystemPasswordChar ? "Hiện" : "Ẩn"; };
        passwordPanel.Controls.Add(_password, 0, 0);
        passwordPanel.Controls.Add(reveal, 1, 0);
        fields.Controls.Add(passwordPanel, 0, 5);

        var actions = new TableLayoutPanel { Dock = DockStyle.Top, Height = 146, ColumnCount = 1, RowCount = 3, Padding = new Padding(0, 12, 0, 0) };
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        actions.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        var signIn = new Button { Text = "ĐĂNG NHẬP", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(43, 126, 91), ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), Cursor = Cursors.Hand };
        signIn.FlatAppearance.BorderSize = 0;
        signIn.Click += (_, _) => SignIn();
        var demo = new Button { Text = "Điền nhanh tài khoản mẫu", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Color.FromArgb(43, 126, 91), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        demo.FlatAppearance.BorderSize = 0;
        demo.Click += (_, _) => FillDemo();
        var register = new LinkLabel { Text = "Đăng ký tài khoản khách hàng", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, LinkColor = Color.FromArgb(43, 126, 91), ActiveLinkColor = Color.FromArgb(25, 90, 63), Font = new Font("Segoe UI", 9.5f, FontStyle.Bold) };
        register.LinkClicked += (_, _) => OpenRegistration();
        actions.Controls.Add(signIn, 0, 0);
        actions.Controls.Add(demo, 0, 1);
        actions.Controls.Add(register, 0, 2);
        _loginMode.SelectedIndexChanged += (_, _) => { _username.PlaceholderText = _loginMode.SelectedIndex == 1 ? "Số điện thoại, mã khách, tên hoặc username" : "Tên đăng nhập nhân viên"; };
        AcceptButton = signIn;

        content.Controls.Add(actions);
        content.Controls.Add(fields);
        content.Controls.Add(subtitle);
        content.Controls.Add(title);
        Controls.Add(content);
        Controls.Add(brand);
    }

    private void SignIn()
    {
        if (string.IsNullOrWhiteSpace(_username.Text) || string.IsNullOrWhiteSpace(_password.Text))
        {
            MessageBox.Show(this, "Vui lòng nhập đầy đủ tài khoản và mật khẩu.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!DbHelper.TestConnection(out var connectionMessage))
            {
                MessageBox.Show(this, connectionMessage, "Không kết nối được cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var mode = _loginMode.SelectedIndex == 1 ? "Customer" : "Staff";
            var account = _auth.Authenticate(_username.Text, _password.Text, mode);
            if (account is null)
            {
                var otherMode = mode == "Customer" ? "Staff" : "Customer";
                if (_auth.Authenticate(_username.Text, _password.Text, otherMode) is not null)
                {
                    var requiredMode = otherMode == "Customer" ? "Khách hàng" : "Nhân viên / Quản trị";
                    MessageBox.Show(this, $"Tài khoản đã được đăng ký. Hãy chọn khu vực đăng nhập: {requiredMode}.", "Chọn đúng loại tài khoản", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                MessageBox.Show(this, "Tài khoản hoặc mật khẩu không chính xác, hoặc tài khoản chưa được kích hoạt.", "Đăng nhập không thành công", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _password.Clear();
                _password.Focus();
                return;
            }

            CurrentSession.Start(account);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, $"Không thể đọc dữ liệu đăng nhập: {exception.Message}", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void FillDemo()
    {
        if (_loginMode.SelectedIndex == 1)
        {
            _username.Text = "0901234567";
            _password.Text = "Customer123!";
        }
        else
        {
            _username.Text = "admin";
            _password.Text = "PawCare123!";
        }
    }

    private void OpenRegistration()
    {
        using var register = new frmRegister();
        if (register.ShowDialog(this) != DialogResult.OK) return;
        _loginMode.SelectedIndex = 1;
        _username.Text = register.RegisteredUsername;
        _password.Clear();
        _password.Focus();
    }

    private static void AddLabeledControl(TableLayoutPanel panel, int row, string text)
    {
        panel.Controls.Add(new Label { Text = text, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94), Font = new Font("Segoe UI", 9, FontStyle.Bold) }, 0, row);
    }
}
