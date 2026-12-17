using PetManagementSystem.BLL;
using PetManagementSystem.DAL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace PetManagementSystem.GUI;

public class frmCustomerPortal : Form
{
    private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(28), BackColor = Color.FromArgb(245, 247, 250) };
    private readonly Label _pageTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) };
    private readonly List<Button> _navButtons = [];
    private readonly string _customerID;
    private readonly Customer _customer;
    private Button _profileButton = null!;

    public event EventHandler? LogoutRequested;

    public frmCustomerPortal()
    {
        if (!CurrentSession.IsCustomer || string.IsNullOrWhiteSpace(CurrentSession.CustomerID))
            throw new InvalidOperationException("Tài khoản khách hàng chưa được liên kết hồ sơ hợp lệ.");

        _customerID = CurrentSession.CustomerID;
        _customer = new CustomerDAL().GetAll().FirstOrDefault(item => item.CustomerID == _customerID)
            ?? throw new InvalidOperationException("Không tìm thấy hồ sơ khách hàng đã liên kết với tài khoản.");

        Text = "PawCare | Cổng khách hàng";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 650);
        Size = new Size(1180, 760);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 238, BackColor = Color.FromArgb(21, 37, 51), Padding = new Padding(16, 20, 12, 16) };
        var brand = new Label { Text = "PAWCARE\nKHU VỰC KHÁCH HÀNG", Dock = DockStyle.Top, Height = 76, ForeColor = Color.White, Font = new Font("Segoe UI", 13, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) };
        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 18, 0, 0), BackColor = sidebar.BackColor };
        var logout = frmMain.CreateActionButton("Đăng xuất", Color.FromArgb(50, 66, 79), Color.White);
        logout.Dock = DockStyle.Bottom;
        logout.Width = 194;
        logout.Click += (_, _) => LogoutRequested?.Invoke(this, EventArgs.Empty);
        sidebar.Controls.Add(logout);
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(brand);

        var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(28, 0, 28, 0) };
        _pageTitle.Dock = DockStyle.Left;
        _pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        var user = new Label { Text = $"{CurrentSession.DisplayName}  |  Khách hàng", Dock = DockStyle.Right, AutoSize = false, Width = 330, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(85, 100, 113) };
        header.Controls.Add(user);
        header.Controls.Add(_pageTitle);

        var shell = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        shell.Controls.Add(_content);
        shell.Controls.Add(header);
        Controls.Add(shell);
        Controls.Add(sidebar);

        _profileButton = AddNavigationItem(nav, "Thông tin cá nhân", ShowProfile);
        AddNavigationItem(nav, "Thú cưng của tôi", ShowPets);
        AddNavigationItem(nav, "Lịch hẹn của tôi", ShowAppointments);
        AddNavigationItem(nav, "Hóa đơn của tôi", ShowInvoices);
        ShowProfile();
    }

    private Button AddNavigationItem(Control parent, string text, Action onClick)
    {
        var button = new Button
        {
            Text = "   " + text,
            Width = 194,
            Height = 46,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(212, 221, 229),
            BackColor = Color.FromArgb(21, 37, 51),
            Margin = new Padding(0, 0, 0, 6),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => onClick();
        parent.Controls.Add(button);
        _navButtons.Add(button);
        return button;
    }

    private void Activate(Button selected, string title)
    {
        _pageTitle.Text = title;
        foreach (var button in _navButtons)
        {
            button.BackColor = button == selected ? Color.FromArgb(43, 126, 91) : Color.FromArgb(21, 37, 51);
            button.ForeColor = button == selected ? Color.White : Color.FromArgb(212, 221, 229);
        }
        _content.Controls.Clear();
    }

    private void ShowProfile()
    {
        Activate(_profileButton, "Thông tin cá nhân");
        var panel = new Panel { Dock = DockStyle.Top, Height = 320, BackColor = Color.White, Padding = new Padding(24) };
        panel.Controls.Add(new Label { Text = "Hồ sơ khách hàng", Dock = DockStyle.Top, Height = 48, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        var details = new TableLayoutPanel { Dock = DockStyle.Top, Height = 220, ColumnCount = 2, RowCount = 5, Padding = new Padding(0, 12, 0, 0) };
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        AddProfileField(details, 0, "Mã khách hàng", _customer.CustomerID);
        AddProfileField(details, 1, "Họ và tên", _customer.FullName);
        AddProfileField(details, 2, "Số điện thoại", _customer.Phone);
        AddProfileField(details, 3, "Email", _customer.Email);
        AddProfileField(details, 4, "Địa chỉ", _customer.Address);
        panel.Controls.Add(details);
        _content.Controls.Add(panel);
    }

    private void ShowPets()
    {
        Activate(_navButtons[1], "Thú cưng của tôi");
        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(0, 7, 0, 8), WrapContents = false, BackColor = Color.White };
        var register = frmMain.CreateActionButton("+ Đăng ký thú cưng mới", Color.FromArgb(43, 126, 91), Color.White);
        register.Click += (_, _) =>
        {
            using var dialog = new frmPetRegistration();
            if (dialog.ShowDialog(this) == DialogResult.OK) ShowPets();
        };
        toolbar.Controls.Add(register);

        var pets = new PetDAL().GetAll().Where(item => item.CustomerID == _customerID).ToList();
        var grid = frmMain.CreateGrid();
        grid.DataSource = pets.Select(item => new { item.PetID, item.PetName, item.Species, item.Breed, item.Age, item.Gender, item.Weight, item.Status, item.ReviewNote }).ToList();
        SetHeader(grid, nameof(Pet.PetID), "Mã");
        SetHeader(grid, nameof(Pet.PetName), "Tên thú cưng");
        SetHeader(grid, nameof(Pet.Species), "Loài");
        SetHeader(grid, nameof(Pet.Breed), "Giống");
        SetHeader(grid, nameof(Pet.Age), "Tuổi (tháng)");
        SetHeader(grid, nameof(Pet.Gender), "Giới tính");
        SetHeader(grid, nameof(Pet.Weight), "Cân nặng (kg)");
        SetHeader(grid, nameof(Pet.Status), "Trạng thái");
        SetHeader(grid, nameof(Pet.ReviewNote), "Ghi chú duyệt");
        var preview = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.FromArgb(246, 248, 249) };
        grid.SelectionChanged += (_, _) =>
        {
            var petID = grid.CurrentRow?.Cells[nameof(Pet.PetID)].Value?.ToString();
            PetImageHelper.Load(preview, pets.FirstOrDefault(item => item.PetID == petID)?.ImagePath);
        };
        var petLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = Color.White };
        petLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72));
        petLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28));
        petLayout.Controls.Add(grid, 0, 0);
        petLayout.Controls.Add(preview, 1, 0);
        body.Controls.Add(petLayout);
        body.Controls.Add(toolbar);
        if (pets.Count > 0) PetImageHelper.Load(preview, pets[0].ImagePath);
        _content.Controls.Add(CreateSection("Hồ sơ thú cưng thuộc tài khoản của bạn", body));
    }

    private void ShowAppointments()
    {
        List<Appointment> appointments;
        try
        {
            appointments = new AppointmentDAL().GetAll()
                .Where(item => item.CustomerID == _customerID)
                .OrderByDescending(item => item.AppointmentDate)
                .ToList();
        }
        catch (SqlException exception)
        {
            var message = exception.Number == 207 && exception.Message.Contains("EstimatedCompletionDate", StringComparison.OrdinalIgnoreCase)
                ? "Cơ sở dữ liệu chưa có cột EstimatedCompletionDate. Hãy chạy Database/MigrateAppointmentStatuses.sql trên đúng database PetManagementDB rồi thử lại."
                : $"Không tải được lịch hẹn từ cơ sở dữ liệu. Chi tiết: {exception.Message}";
            MessageBox.Show(this, message, "Lỗi tải lịch hẹn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Activate(_navButtons[2], "Lịch hẹn của tôi");
        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 54, Padding = new Padding(0, 7, 0, 8), WrapContents = false, BackColor = Color.White };
        var book = frmMain.CreateActionButton("+ Đặt lịch hẹn", Color.FromArgb(43, 126, 91), Color.White);
        var refresh = frmMain.CreateActionButton("Làm mới", Color.White, Color.FromArgb(55, 75, 88));
        var edit = frmMain.CreateActionButton("Sửa lịch", Color.White, Color.FromArgb(55, 75, 88));
        var delete = frmMain.CreateActionButton("Xóa lịch", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        edit.Enabled = false;
        delete.Enabled = false;
        book.Click += (_, _) => BookAppointment();
        refresh.Click += (_, _) => ShowAppointments();
        toolbar.Controls.Add(book);
        toolbar.Controls.Add(refresh);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(delete);
        var grid = frmMain.CreateGrid();
        grid.DataSource = appointments.Select(item => new
        {
            item.AppointmentID,
            item.AppointmentDate,
            item.PetName,
            item.AppointmentType,
            Status = item.Status == "Từ chối" ? "Đã từ chối" : item.Status,
            EstimatedCompletion = item.EstimatedCompletionDate?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa có thời gian dự kiến",
            item.Note
        }).ToList();
        if (grid.Columns.Contains(nameof(Appointment.AppointmentID))) grid.Columns[nameof(Appointment.AppointmentID)].Visible = false;
        SetHeader(grid, nameof(Appointment.AppointmentDate), "Thời gian");
        if (grid.Columns.Contains(nameof(Appointment.AppointmentDate))) grid.Columns[nameof(Appointment.AppointmentDate)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        SetHeader(grid, nameof(Appointment.PetName), "Thú cưng");
        SetHeader(grid, nameof(Appointment.AppointmentType), "Dịch vụ");
        SetHeader(grid, nameof(Appointment.Status), "Trạng thái");
        SetHeader(grid, "EstimatedCompletion", "Dự kiến hoàn thành");
        SetHeader(grid, nameof(Appointment.Note), "Ghi chú");
        void UpdateAppointmentActions()
        {
            var appointmentID = grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value?.ToString();
            var isPending = appointments.Any(item => item.AppointmentID == appointmentID && item.Status == "Chờ xác nhận");
            edit.Enabled = isPending;
            delete.Enabled = isPending;
        }
        grid.SelectionChanged += (_, _) => UpdateAppointmentActions();
        UpdateAppointmentActions();
        edit.Click += (_, _) =>
        {
            var appointmentID = grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value?.ToString();
            var appointment = appointments.FirstOrDefault(item => item.AppointmentID == appointmentID);
            if (appointment is not null) EditAppointment(appointment);
        };
        delete.Click += (_, _) => DeleteAppointment(grid);
        body.Controls.Add(grid);
        body.Controls.Add(toolbar);
        _content.Controls.Add(CreateSection("Lịch khám, tiêm phòng và chăm sóc của bạn", body));
    }

    private void BookAppointment()
    {
        EditAppointment(null);
    }

    private void EditAppointment(Appointment? current)
    {
        var pets = new PetBLL().GetAll()
            .Where(item => item.CustomerID == _customerID && item.Status == "Đã duyệt")
            .OrderBy(item => item.PetName)
            .ToList();
        if (pets.Count == 0)
        {
            MessageBox.Show(this, "Bạn cần có thú cưng đã được duyệt trước khi đặt lịch.", "Chưa có thú cưng phù hợp", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new Form { Text = current is null ? "Đặt lịch hẹn" : "Chỉnh sửa lịch hẹn", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(480, 360), BackColor = Color.White, Font = Font };
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 5 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < 5; index++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        var pet = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = pets, DisplayMember = nameof(Pet.PetName), ValueMember = nameof(Pet.PetID) };
        var minimumDate = DateTime.Now.AddMinutes(1);
        var initialDate = current?.AppointmentDate >= minimumDate ? current.AppointmentDate : DateTime.Now.AddHours(1);
        var date = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = true, MinDate = minimumDate, Value = initialDate };
        var type = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        type.Items.AddRange(["Khám sức khỏe", "Tiêm phòng", "Spa / chăm sóc", "Tái khám"]);
        var note = new TextBox { Dock = DockStyle.Fill, Multiline = true, ScrollBars = ScrollBars.Vertical };
        if (current is null)
        {
            type.SelectedIndex = 0;
        }
        else
        {
            pet.SelectedValue = current.PetID;
            type.SelectedItem = current.AppointmentType;
            note.Text = current.Note;
        }
        AddAppointmentField(fields, 0, "Thú cưng", pet);
        AddAppointmentField(fields, 1, "Thời gian", date);
        AddAppointmentField(fields, 2, "Nội dung", type);
        AddAppointmentField(fields, 3, "Ghi chú", note);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = frmMain.CreateActionButton(current is null ? "Gửi yêu cầu" : "Lưu thay đổi", Color.FromArgb(43, 126, 91), Color.White);
        var cancel = frmMain.CreateActionButton("Hủy", Color.FromArgb(239, 242, 244), Color.FromArgb(55, 75, 88));
        save.Click += (_, _) =>
        {
            if (pet.SelectedItem is not Pet selectedPet || type.SelectedItem is null) return;
            try
            {
                var appointmentBLL = new AppointmentBLL();
                if (current is null)
                    appointmentBLL.BookForCustomer(_customerID, selectedPet.PetID, date.Value, type.SelectedItem.ToString()!, note.Text.Trim());
                else
                    appointmentBLL.UpdateForCustomer(_customerID, current.AppointmentID, selectedPet.PetID, date.Value, type.SelectedItem.ToString()!, note.Text.Trim());
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, current is null ? "Không thể đặt lịch" : "Không thể sửa lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        cancel.Click += (_, _) => dialog.Close();
        actions.Controls.Add(save);
        actions.Controls.Add(cancel);
        fields.Controls.Add(actions, 1, 4);
        dialog.Controls.Add(fields);
        if (dialog.ShowDialog(this) == DialogResult.OK) ShowAppointments();
    }

    private void DeleteAppointment(DataGridView grid)
    {
        if (grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string appointmentID) return;
        if (MessageBox.Show(this, "Bạn có chắc muốn xóa lịch hẹn đang chờ xác nhận này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            new AppointmentBLL().DeleteForCustomer(_customerID, appointmentID);
            ShowAppointments();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể xóa lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static void AddAppointmentField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }

    private void ShowInvoices()
    {
        Activate(_navButtons[3], "Hóa đơn của tôi");
        var invoices = new InvoiceDAL().GetInvoices().Where(item => item.CustomerID == _customerID).OrderByDescending(item => item.CreatedDate).ToList();
        var grid = frmMain.CreateGrid();
        grid.DataSource = invoices.Select(item => new
        {
            item.InvoiceID,
            item.CreatedDate,
            item.TotalAmount,
            Status = item.Status == "Paid" ? "Đã thanh toán" : item.Status == "Unpaid" ? "Chờ thanh toán" : "Đã hủy",
            item.Note
        }).ToList();
        SetHeader(grid, nameof(Invoice.InvoiceID), "Mã hóa đơn");
        SetHeader(grid, nameof(Invoice.CreatedDate), "Ngày lập");
        if (grid.Columns.Contains(nameof(Invoice.CreatedDate))) grid.Columns[nameof(Invoice.CreatedDate)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        SetHeader(grid, nameof(Invoice.TotalAmount), "Tổng tiền (đ)");
        if (grid.Columns.Contains(nameof(Invoice.TotalAmount))) grid.Columns[nameof(Invoice.TotalAmount)].DefaultCellStyle.Format = "N0";
        SetHeader(grid, nameof(Invoice.Status), "Trạng thái");
        SetHeader(grid, nameof(Invoice.Note), "Ghi chú");
        _content.Controls.Add(CreateSection("Lịch sử hóa đơn của bạn", grid));
    }

    private static void AddProfileField(TableLayoutPanel panel, int row, string label, string value)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(105, 118, 130) }, 0, row);
        panel.Controls.Add(new Label { Text = value, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(35, 50, 62), Font = new Font("Segoe UI", 10, FontStyle.Bold) }, 1, row);
    }

    private static Control CreateSection(string title, Control content)
    {
        var section = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(18) };
        content.Dock = DockStyle.Fill;
        section.Controls.Add(content);
        section.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 42, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        return section;
    }

    private static void SetHeader(DataGridView grid, string key, string title)
    {
        if (grid.Columns.Contains(key)) grid.Columns[key].HeaderText = title;
    }
}
