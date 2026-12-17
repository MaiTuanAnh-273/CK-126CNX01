using PetManagementSystem.BLL;
using PetManagementSystem.Helpers;

namespace PetManagementSystem.GUI;

public class frmRegister : Form
{
    private readonly AuthBLL _auth = new();
    private readonly TextBox _fullName = CreateInput("Họ và tên");
    private readonly TextBox _phone = CreateInput("Số điện thoại");
    private readonly TextBox _email = CreateInput("Email (không bắt buộc)");
    private readonly TextBox _address = CreateInput("Địa chỉ");
    private readonly TextBox _username = CreateInput("Tên đăng nhập");
    private readonly TextBox _password = CreateInput("Mật khẩu");
    private readonly TextBox _confirmPassword = CreateInput("Nhập lại mật khẩu");

    public string RegisteredUsername => _username.Text.Trim();

    public frmRegister()
    {
        Text = "PawCare | Đăng ký khách hàng";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(540, 690);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 9.5f);

        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(34, 24, 34, 24) };
        var title = new Label { Text = "Tạo tài khoản khách hàng", Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) };
        var subtitle = new Label { Text = "Đăng ký để theo dõi hồ sơ thú cưng và dịch vụ PawCare.", Dock = DockStyle.Top, Height = 32, ForeColor = Color.FromArgb(105, 118, 130) };
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 14, Padding = new Padding(0, 12, 0, 8) };
        for (var index = 0; index < 14; index++)
            fields.RowStyles.Add(new RowStyle(SizeType.Absolute, index % 2 == 0 ? 25 : 40));
        AddField(fields, 0, "Họ và tên", _fullName);
        AddField(fields, 2, "Số điện thoại", _phone);
        AddField(fields, 4, "Email tùy chọn", _email);
        AddField(fields, 6, "Địa chỉ", _address);
        AddField(fields, 8, "Tên đăng nhập", _username);
        AddField(fields, 10, "Mật khẩu (ít nhất 8 ký tự)", _password);
        AddField(fields, 12, "Xác nhận mật khẩu", _confirmPassword);
        _password.UseSystemPasswordChar = true;
        _confirmPassword.UseSystemPasswordChar = true;

        var actions = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 52, ColumnCount = 2, Padding = new Padding(0, 10, 0, 0) };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        var register = new Button { Text = "TẠO TÀI KHOẢN", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(43, 126, 91), ForeColor = Color.White, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand };
        register.FlatAppearance.BorderSize = 0;
        register.Click += (_, _) => Register();
        var cancel = new Button { Text = "HỦY", Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(240, 244, 246), ForeColor = Color.FromArgb(55, 75, 88), Cursor = Cursors.Hand };
        cancel.FlatAppearance.BorderSize = 0;
        cancel.Click += (_, _) => Close();
        actions.Controls.Add(register, 0, 0);
        actions.Controls.Add(cancel, 1, 0);
        card.Controls.Add(fields);
        card.Controls.Add(actions);
        card.Controls.Add(subtitle);
        card.Controls.Add(title);
        Controls.Add(card);
        AcceptButton = register;
        CancelButton = cancel;
    }

    private void Register()
    {
        if (!string.Equals(_password.Text, _confirmPassword.Text, StringComparison.Ordinal))
        {
            MessageBox.Show(this, "Mật khẩu xác nhận chưa khớp.", "Kiểm tra mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _confirmPassword.Focus();
            return;
        }

        if (!DbHelper.TestConnection(out var connectionMessage))
        {
            MessageBox.Show(this, connectionMessage, "Không kết nối được cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        try
        {
            _auth.RegisterCustomer(_fullName.Text, _phone.Text, _email.Text, _address.Text,
                _username.Text, _password.Text);
            MessageBox.Show(this, "Đăng ký thành công. Hãy đăng nhập bằng tên tài khoản và mật khẩu vừa tạo.", "Tạo tài khoản hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static TextBox CreateInput(string placeholder) => new() { Dock = DockStyle.Fill, PlaceholderText = placeholder };

    private static void AddField(TableLayoutPanel panel, int labelRow, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94), Font = new Font("Segoe UI", 9, FontStyle.Bold) }, 0, labelRow);
        panel.Controls.Add(input, 0, labelRow + 1);
    }
}
