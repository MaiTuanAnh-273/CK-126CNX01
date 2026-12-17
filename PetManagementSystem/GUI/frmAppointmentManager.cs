using PetManagementSystem.BLL;
using PetManagementSystem.Models;

namespace PetManagementSystem.GUI;

public class frmAppointmentManager : Form
{
    private readonly AppointmentBLL _bll = new();
    private readonly DataGridView _grid = frmMain.CreateGrid();
    private readonly ComboBox _filter = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 170 };

    public frmAppointmentManager()
    {
        Text = "Lịch hẹn";
        Font = new Font("Segoe UI", 9.5f);
        BackColor = Color.FromArgb(245, 247, 250);
        BuildView();
        LoadAppointments();
    }

    private void BuildView()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, Padding = new Padding(0, 8, 0, 8), WrapContents = false, BackColor = BackColor };
        _filter.Items.AddRange(["Tất cả lịch", "Hôm nay", "Sắp tới", "Chờ xác nhận", "Đã xác nhận", "Đang thực hiện", "Từ chối", "Đã hoàn thành", "Đã hủy"]);
        _filter.SelectedIndex = 0;
        _filter.SelectedIndexChanged += (_, _) => LoadAppointments();
        var add = frmMain.CreateActionButton("+ Đặt lịch", Color.FromArgb(43, 126, 91), Color.White);
        var confirm = frmMain.CreateActionButton("Duyệt lịch", Color.FromArgb(225, 241, 233), Color.FromArgb(36, 112, 82));
        var reject = frmMain.CreateActionButton("Từ chối lịch", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        var startService = frmMain.CreateActionButton("Bắt đầu dịch vụ", Color.FromArgb(234, 241, 238), Color.FromArgb(36, 112, 82));
        var completeService = frmMain.CreateActionButton("Hoàn thành", Color.FromArgb(225, 241, 233), Color.FromArgb(36, 112, 82));
        var edit = frmMain.CreateActionButton("Sửa", Color.White, Color.FromArgb(55, 75, 88));
        var delete = frmMain.CreateActionButton("Xóa", Color.FromArgb(250, 235, 233), Color.FromArgb(166, 65, 60));
        confirm.Enabled = false;
        reject.Enabled = false;
        startService.Enabled = false;
        completeService.Enabled = false;
        add.Click += (_, _) => EditAppointment(null);
        confirm.Click += (_, _) => ConfirmSelected();
        reject.Click += (_, _) => RejectSelected();
        startService.Click += (_, _) => ChangeSelectedStatus("Đang thực hiện");
        completeService.Click += (_, _) => CompleteSelected();
        edit.Click += (_, _) => EditSelected();
        delete.Click += (_, _) => DeleteSelected();
        _grid.SelectionChanged += (_, _) =>
        {
            var pending = _grid.CurrentRow?.Cells[nameof(Appointment.Status)].Value?.ToString() == "Chờ xác nhận";
            var status = _grid.CurrentRow?.Cells[nameof(Appointment.Status)].Value?.ToString();
            confirm.Enabled = pending;
            reject.Enabled = pending;
            startService.Enabled = status == "Đã xác nhận";
            completeService.Enabled = status == "Đang thực hiện";
        };
        toolbar.Controls.Add(_filter);
        toolbar.Controls.Add(add);
        toolbar.Controls.Add(confirm);
        toolbar.Controls.Add(reject);
        toolbar.Controls.Add(startService);
        toolbar.Controls.Add(completeService);
        toolbar.Controls.Add(edit);
        toolbar.Controls.Add(delete);
        Controls.Add(_grid);
        Controls.Add(toolbar);
    }

    private void LoadAppointments()
    {
        if (!IsHandleCreated && Disposing) return;
        var items = _bll.GetAll();
        var selected = _filter.SelectedItem?.ToString();
        if (selected == "Hôm nay") items = items.Where(item => item.AppointmentDate.Date == DateTime.Today).ToList();
        else if (selected == "Sắp tới") items = items.Where(item => item.AppointmentDate >= DateTime.Now).ToList();
        else if (selected is "Chờ xác nhận" or "Đã xác nhận" or "Đang thực hiện" or "Từ chối" or "Đã hoàn thành" or "Đã hủy") items = items.Where(item => item.Status == selected).ToList();
        _grid.DataSource = items.Select(item => new
        {
            item.AppointmentID,
            item.AppointmentDate,
            item.CustomerName,
            item.PetName,
            item.AppointmentType,
            item.Status,
            EstimatedCompletion = item.EstimatedCompletionDate?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa có",
            item.Note
        }).ToList();
        if (_grid.Columns.Count > 0)
        {
            _grid.Columns[nameof(Appointment.AppointmentID)].HeaderText = "Mã lịch";
            _grid.Columns[nameof(Appointment.AppointmentDate)].HeaderText = "Thời gian";
            _grid.Columns[nameof(Appointment.AppointmentDate)].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            _grid.Columns[nameof(Appointment.CustomerName)].HeaderText = "Khách hàng";
            _grid.Columns[nameof(Appointment.PetName)].HeaderText = "Thú cưng";
            _grid.Columns[nameof(Appointment.AppointmentType)].HeaderText = "Nội dung";
            _grid.Columns[nameof(Appointment.Status)].HeaderText = "Trạng thái";
            _grid.Columns["EstimatedCompletion"].HeaderText = "Dự kiến hoàn thành";
            _grid.Columns[nameof(Appointment.Note)].HeaderText = "Ghi chú";
        }
    }

    private void EditSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string id) return;
        EditAppointment(_bll.GetAll().FirstOrDefault(item => item.AppointmentID == id));
    }

    private void ConfirmSelected()
    {
        ChangeSelectedStatus("Đã xác nhận");
    }

    private void RejectSelected()
    {
        UpdatePendingStatus("Từ chối", "Không thể từ chối lịch");
    }

    private void ChangeSelectedStatus(string status)
    {
        if (_grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string id) return;
        var appointment = _bll.GetAll().FirstOrDefault(item => item.AppointmentID == id);
        if (appointment is not null) EditAppointment(appointment, status);
    }

    private void CompleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string id) return;
        var appointment = _bll.GetAll().FirstOrDefault(item => item.AppointmentID == id);
        if (appointment is null || appointment.Status != "Đang thực hiện") return;

        try
        {
            appointment.Status = "Đã hoàn thành";
            _bll.Save(appointment);
            LoadAppointments();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, "Không thể hoàn thành dịch vụ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdatePendingStatus(string status, string errorTitle)
    {
        if (_grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string id) return;
        var appointment = _bll.GetAll().FirstOrDefault(item => item.AppointmentID == id);
        if (appointment is null || appointment.Status != "Chờ xác nhận") return;

        try
        {
            appointment.Status = status;
            _bll.Save(appointment);
            LoadAppointments();
        }
        catch (Exception exception)
        {
            MessageBox.Show(this, exception.Message, errorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void EditAppointment(Appointment? current, string? requestedStatus = null)
    {
        var customers = new CustomerBLL().GetAll();
        var pets = new PetBLL().GetAll();
        if (customers.Count == 0 || pets.Count == 0)
        {
            MessageBox.Show(this, "Cần có ít nhất một khách hàng và một thú cưng trước khi đặt lịch.", "Chưa đủ dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new Form { Text = current is null ? "Đặt lịch hẹn" : "Cập nhật lịch hẹn", StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ClientSize = new Size(500, 500), BackColor = Color.White, Font = Font };
        var fields = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(22), ColumnCount = 2, RowCount = 9 };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (var index = 0; index < 9; index++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 11.1f));

        var idInput = new TextBox { Dock = DockStyle.Fill, Text = current?.AppointmentID ?? $"APT{DateTime.Now:yyMMddHHmmss}" };
        var customer = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = customers, DisplayMember = nameof(Customer.FullName), ValueMember = nameof(Customer.CustomerID) };
        var pet = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DataSource = pets, DisplayMember = nameof(Pet.PetName), ValueMember = nameof(Pet.PetID) };
        var date = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = true, Value = current?.AppointmentDate ?? DateTime.Now.AddHours(1) };
        var type = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        type.Items.AddRange(["Khám sức khỏe", "Tiêm phòng", "Spa / chăm sóc", "Tái khám"]);
        var status = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        status.Items.AddRange(GetStatusOptions(current));
        var initialEstimate = current?.EstimatedCompletionDate ?? current?.AppointmentDate.AddHours(1) ?? DateTime.Now.AddHours(1);
        var estimatedCompletion = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", ShowUpDown = true, ShowCheckBox = true, Checked = current?.EstimatedCompletionDate is not null, Value = initialEstimate };
        var note = new TextBox { Dock = DockStyle.Fill };
        if (current is not null)
        {
            idInput.ReadOnly = true;
            customer.SelectedValue = current.CustomerID;
            pet.SelectedValue = current.PetID;
            type.SelectedItem = current.AppointmentType;
            status.SelectedItem = requestedStatus ?? current.Status;
            note.Text = current.Note;
        }
        else
        {
            type.SelectedIndex = 0;
            status.SelectedIndex = 0;
        }

        AddField(fields, 0, "Mã lịch", idInput);
        AddField(fields, 1, "Khách hàng", customer);
        AddField(fields, 2, "Thú cưng", pet);
        AddField(fields, 3, "Thời gian", date);
        AddField(fields, 4, "Nội dung", type);
        AddField(fields, 5, "Trạng thái", status);
        AddField(fields, 6, "Dự kiến hoàn thành", estimatedCompletion);
        AddField(fields, 7, "Ghi chú", note);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
        var save = frmMain.CreateActionButton("Lưu lịch", Color.FromArgb(43, 126, 91), Color.White);
        var cancel = frmMain.CreateActionButton("Hủy", Color.FromArgb(239, 242, 244), Color.FromArgb(55, 75, 88));
        save.Click += (_, _) =>
        {
            if (customer.SelectedItem is not Customer selectedCustomer || pet.SelectedItem is not Pet selectedPet || type.SelectedItem is null || status.SelectedItem is null)
            {
                MessageBox.Show(dialog, "Vui lòng chọn khách hàng, thú cưng, nội dung và trạng thái.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _bll.Save(new Appointment
                {
                    AppointmentID = idInput.Text.Trim(),
                    CustomerID = selectedCustomer.CustomerID,
                    CustomerName = selectedCustomer.FullName,
                    PetID = selectedPet.PetID,
                    PetName = selectedPet.PetName,
                    AppointmentDate = date.Value,
                    EstimatedCompletionDate = estimatedCompletion.Checked ? estimatedCompletion.Value : null,
                    AppointmentType = type.SelectedItem.ToString()!,
                    Status = status.SelectedItem.ToString()!,
                    Note = note.Text.Trim()
                });
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            catch (Exception exception)
            {
                MessageBox.Show(dialog, exception.Message, "Không thể lưu lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };
        cancel.Click += (_, _) => dialog.Close();
        actions.Controls.Add(save);
        actions.Controls.Add(cancel);
        fields.Controls.Add(actions, 1, 8);
        dialog.Controls.Add(fields);
        if (dialog.ShowDialog(this) == DialogResult.OK) LoadAppointments();
    }

    private static string[] GetStatusOptions(Appointment? appointment)
    {
        if (appointment is null) return ["Chờ xác nhận"];

        return appointment.Status switch
        {
            "Chờ xác nhận" => ["Chờ xác nhận", "Đã xác nhận", "Từ chối", "Đã hủy"],
            "Đã xác nhận" => ["Đã xác nhận", "Đang thực hiện", "Đã hủy"],
            "Đang thực hiện" => ["Đang thực hiện", "Đã hoàn thành"],
            _ => [appointment.Status]
        };
    }

    private void DeleteSelected()
    {
        if (_grid.CurrentRow?.Cells[nameof(Appointment.AppointmentID)].Value is not string id) return;
        if (MessageBox.Show(this, "Bạn có chắc muốn xóa lịch hẹn này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _bll.Delete(id);
            LoadAppointments();
        }
    }

    private static void AddField(TableLayoutPanel panel, int row, string label, Control input)
    {
        panel.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, ForeColor = Color.FromArgb(67, 82, 94) }, 0, row);
        panel.Controls.Add(input, 1, row);
    }
}