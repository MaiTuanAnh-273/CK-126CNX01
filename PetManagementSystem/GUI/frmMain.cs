using PetManagementSystem.BLL;
using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmMain : Form
{
    private readonly Panel _content = new() { Dock = DockStyle.Fill, Padding = new Padding(28), BackColor = Color.FromArgb(245, 247, 250) };
    private readonly Label _pageTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) };
    private readonly Button _dashboardButton;
    private readonly List<Button> _navButtons = [];
    private Action _refreshCurrent = () => { };

    public event EventHandler? LogoutRequested;

    public frmMain()
    {
        Text = "PawCare | Quản lý thú cưng";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1050, 680);
        Size = new Size(1320, 820);
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);

        var sidebar = new Panel { Dock = DockStyle.Left, Width = 238, BackColor = Color.FromArgb(21, 37, 51), Padding = new Padding(16, 20, 12, 16) };
        var brand = new Label { Text = "PAWCARE\nPET CLINIC", Dock = DockStyle.Top, Height = 76, ForeColor = Color.White, Font = new Font("Segoe UI", 15, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 0) };
        var nav = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(0, 18, 0, 0), BackColor = sidebar.BackColor };
        sidebar.Controls.Add(nav);
        sidebar.Controls.Add(brand);

        var header = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = Color.White, Padding = new Padding(28, 0, 28, 0) };
        _pageTitle.Dock = DockStyle.Left;
        _pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        var user = new Label { Text = $"{CurrentSession.DisplayName}  |  {GetRoleLabel(CurrentSession.Role)}", Dock = DockStyle.Right, AutoSize = false, Width = 280, TextAlign = ContentAlignment.MiddleRight, ForeColor = Color.FromArgb(85, 100, 113) };
        var logout = CreateActionButton("Đăng xuất", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        logout.Dock = DockStyle.Right;
        logout.Width = 108;
        logout.Margin = new Padding(12, 18, 12, 18);
        logout.Click += (_, _) => LogoutRequested?.Invoke(this, EventArgs.Empty);
        var refresh = CreateActionButton("Làm mới", Color.FromArgb(234, 241, 238), Color.FromArgb(36, 112, 82));
        refresh.Dock = DockStyle.Right;
        refresh.Width = 108;
        refresh.Margin = new Padding(0, 18, 18, 18);
        refresh.Click += (_, _) => _refreshCurrent();
        header.Controls.Add(user);
        header.Controls.Add(logout);
        header.Controls.Add(refresh);
        header.Controls.Add(_pageTitle);

        var shell = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        shell.Controls.Add(_content);
        shell.Controls.Add(header);
        Controls.Add(shell);
        Controls.Add(sidebar);

        _dashboardButton = AddNavigationItem(nav, "Tổng quan", ShowDashboard);
        AddNavigationItem(nav, "Thú cưng", () => ShowForm("Thú cưng", () => new frmPetManager()));
        AddNavigationItem(nav, "Khách hàng", () => ShowForm("Khách hàng", () => new frmCustomerManager()));
        AddNavigationItem(nav, "Lịch hẹn", () => ShowForm("Lịch hẹn", () => new frmAppointmentManager()));
        AddNavigationItem(nav, "Dịch vụ", () => ShowForm("Dịch vụ", () => new frmServiceManager()));
        AddNavigationItem(nav, "Hóa đơn", () => ShowForm("Hóa đơn", () => new frmInvoice()));
        AddNavigationItem(nav, "Thống kê", () => ShowForm("Thống kê", () => new frmStatistic()));

        ShowDashboard();
    }

    private static string GetRoleLabel(string role) => role switch
    {
        "Admin" => "Quản trị viên",
        "Staff" => "Nhân viên",
        _ => role
    };

    private Button AddNavigationItem(Control parent, string text, Action onClick)
    {
        var button = new Button
        {
            Text = "   " + text,
            Width = 194,
            Height = 46,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 10, FontStyle.Regular),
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

    private void ShowDashboard()
    {
        _refreshCurrent = ShowDashboard;
        ActivateNavigation(_dashboardButton);
        _pageTitle.Text = "Tổng quan";
        _content.Controls.Clear();

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = _content.BackColor };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
        var intro = new Panel { Dock = DockStyle.Fill };
        intro.Controls.Add(new Label { Text = "Xin chào, hôm nay cửa hàng thế nào?", Dock = DockStyle.Top, Height = 34, Font = new Font("Segoe UI", 17, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) });
        intro.Controls.Add(new Label { Text = DateTime.Now.ToString("dddd, dd/MM/yyyy", new System.Globalization.CultureInfo("vi-VN")), Dock = DockStyle.Top, Height = 28, ForeColor = Color.FromArgb(105, 118, 130) });
        layout.Controls.Add(intro, 0, 0);

        var metrics = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false, AutoScroll = true, BackColor = _content.BackColor, Padding = new Padding(0, 8, 0, 16) };
        var pets = new PetBLL().GetAll();
        var customers = new CustomerBLL().GetAll();
        var revenue = new StatisticDAL().GetTotalPaidRevenue();
        metrics.Controls.Add(CreateMetric("Tổng thú cưng", pets.Count.ToString("N0"), "Trong hồ sơ", Color.FromArgb(43, 126, 91)));
        metrics.Controls.Add(CreateMetric("Sẵn sàng chăm sóc", pets.Count(pet => pet.Status == "Sẵn sàng").ToString("N0"), "Có thể tiếp nhận", Color.FromArgb(210, 135, 49)));
        metrics.Controls.Add(CreateMetric("Chờ duyệt", pets.Count(pet => pet.Status == "Chờ duyệt").ToString("N0"), "Hồ sơ khách hàng", Color.FromArgb(190, 112, 52)));
        metrics.Controls.Add(CreateMetric("Khách hàng", customers.Count.ToString("N0"), "Đang quản lý", Color.FromArgb(64, 117, 163)));
        metrics.Controls.Add(CreateMetric("Doanh thu", revenue.ToString("N0") + " đ", "Hóa đơn đã thanh toán", Color.FromArgb(177, 82, 77)));
        layout.Controls.Add(metrics, 0, 1);

        var lower = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, BackColor = _content.BackColor };
        lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        lower.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        var recent = CreateGrid();
        recent.DataSource = pets.Take(8).Select(pet => new { Mã = pet.PetID, Tên = pet.PetName, Loài = pet.Species, Giống = pet.Breed, Trạng_thái = pet.Status }).ToList();
        lower.Controls.Add(CreateSection("Thú cưng mới cập nhật", recent), 0, 0);
        var reminders = new ListBox { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 10), BackColor = Color.White, ForeColor = Color.FromArgb(57, 72, 84), ItemHeight = 30 };
        var upcoming = AppointmentBLL.GetUpcoming(5);
        if (upcoming.Count == 0)
        {
            reminders.Items.Add("Chưa có lịch hẹn sắp tới");
        }
        else
        {
            foreach (var appointment in upcoming)
                reminders.Items.Add($"{appointment.AppointmentDate:dd/MM HH:mm}  ·  {appointment.PetName}  ·  {appointment.AppointmentType}");
        }
        lower.Controls.Add(CreateSection("Lịch hẹn sắp tới", reminders), 1, 0);
        layout.Controls.Add(lower, 0, 2);
        _content.Controls.Add(layout);
    }

    private void ShowForm(string title, Func<Form> createForm)
    {
        _refreshCurrent = () => ShowForm(title, createForm);
        _pageTitle.Text = title;
        var selected = _navButtons.First(button => button.Text.Trim() == title);
        ActivateNavigation(selected);
        _content.Controls.Clear();
        var child = createForm();
        child.TopLevel = false;
        child.FormBorderStyle = FormBorderStyle.None;
        child.Dock = DockStyle.Fill;
        _content.Controls.Add(child);
        child.Show();
    }

    private void ActivateNavigation(Button selected)
    {
        foreach (var button in _navButtons)
        {
            button.BackColor = button == selected ? Color.FromArgb(43, 126, 91) : Color.FromArgb(21, 37, 51);
            button.ForeColor = button == selected ? Color.White : Color.FromArgb(212, 221, 229);
        }
    }

    private static Panel CreateMetric(string title, string value, string note, Color accent)
    {
        var card = new Panel { Width = 230, Height = 126, BackColor = Color.White, Margin = new Padding(0, 0, 14, 0), Padding = new Padding(18) };
        card.Controls.Add(new Panel { Dock = DockStyle.Left, Width = 4, BackColor = accent });
        card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 27, ForeColor = Color.FromArgb(92, 106, 118), Font = new Font("Segoe UI", 9.5f) });
        card.Controls.Add(new Label { Text = value, Dock = DockStyle.Top, Height = 44, ForeColor = Color.FromArgb(25, 39, 52), Font = new Font("Segoe UI", 21, FontStyle.Bold) });
        card.Controls.Add(new Label { Text = note, Dock = DockStyle.Top, Height = 24, ForeColor = accent, Font = new Font("Segoe UI", 8.5f) });
        return card;
    }

    private static Control CreateSection(string title, Control content)
    {
        var section = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(16), Margin = new Padding(0, 0, 14, 0) };
        var heading = new Label { Text = title, Dock = DockStyle.Top, Height = 38, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(25, 39, 52) };
        content.Dock = DockStyle.Fill;
        section.Controls.Add(content);
        section.Controls.Add(heading);
        return section;
    }

    internal static DataGridView CreateGrid() => new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
        EnableHeadersVisualStyles = false,
        ColumnHeadersHeight = 42,
        RowTemplate = { Height = 36 },
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        RowHeadersVisible = false,
        GridColor = Color.FromArgb(232, 236, 239),
        Font = new Font("Segoe UI", 9.5f),
        DefaultCellStyle = { SelectionBackColor = Color.FromArgb(225, 241, 233), SelectionForeColor = Color.FromArgb(25, 39, 52), Padding = new Padding(6, 0, 6, 0) },
        AlternatingRowsDefaultCellStyle = { BackColor = Color.FromArgb(248, 250, 251) },
        ColumnHeadersDefaultCellStyle = { BackColor = Color.FromArgb(240, 244, 246), ForeColor = Color.FromArgb(68, 82, 94), Font = new Font("Segoe UI", 9, FontStyle.Bold), Padding = new Padding(6, 0, 6, 0) }
    };

    internal static Button CreateActionButton(string text, Color background, Color foreground)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 36, FlatStyle = FlatStyle.Flat, BackColor = background, ForeColor = foreground, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Cursor = Cursors.Hand, Padding = new Padding(10, 0, 10, 0) };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }
}
