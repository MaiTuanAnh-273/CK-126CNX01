using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class AppointmentBLL
{
    private static readonly AppointmentDAL Dal = new();
    private static readonly HashSet<string> AllowedStatuses = ["Chờ xác nhận", "Đã xác nhận", "Đang thực hiện", "Từ chối", "Đã hoàn thành", "Đã hủy"];

    public List<Appointment> GetAll() => Dal.GetAll().OrderBy(item => item.AppointmentDate).ToList();

    public static List<Appointment> GetUpcoming(int count) => Dal.GetAll()
        .Where(item => item.AppointmentDate >= DateTime.Now && item.Status == "Chờ xác nhận")
        .OrderBy(item => item.AppointmentDate)
        .Take(count)
        .ToList();

    public void Save(Appointment appointment)
    {
        if (string.IsNullOrWhiteSpace(appointment.AppointmentID)
            || string.IsNullOrWhiteSpace(appointment.CustomerID)
            || string.IsNullOrWhiteSpace(appointment.PetID))
            throw new ArgumentException("Vui lòng nhập mã lịch hẹn, khách hàng và thú cưng.");
        if (!AllowedStatuses.Contains(appointment.Status))
            throw new ArgumentException("Trạng thái lịch hẹn không hợp lệ.");
        if (appointment.AppointmentDate < DateTime.Now.AddMinutes(-5) && appointment.Status == "Chờ xác nhận")
            throw new ArgumentException("Thời gian hẹn không thể nằm trong quá khứ.");
        if (appointment.EstimatedCompletionDate is DateTime estimate && estimate <= appointment.AppointmentDate)
            throw new ArgumentException("Thời gian dự kiến hoàn thành phải sau thời gian hẹn.");
        if ((appointment.Status is "Đã xác nhận" or "Đang thực hiện")
            && (!appointment.EstimatedCompletionDate.HasValue || appointment.EstimatedCompletionDate.Value <= DateTime.Now))
            throw new ArgumentException("Vui lòng nhập thời gian hoàn thành dự kiến trong tương lai.");

        var records = Dal.GetAll();
        var existing = records.FirstOrDefault(item => item.AppointmentID == appointment.AppointmentID);
        if (existing is null)
        {
            if (appointment.Status != "Chờ xác nhận")
                throw new InvalidOperationException("Lịch hẹn mới phải bắt đầu ở trạng thái chờ xác nhận.");
        }
        else
        {
            if (!CanTransition(existing.Status, appointment.Status))
                throw new InvalidOperationException($"Không thể chuyển lịch hẹn từ '{existing.Status}' sang '{appointment.Status}'.");
            records.RemoveAll(item => item.AppointmentID == appointment.AppointmentID);
        }
        records.Add(appointment);
        Dal.SaveAll(records);
    }

    public Appointment BookForCustomer(string customerID, string petID, DateTime appointmentDate, string appointmentType, string note)
    {
        if (string.IsNullOrWhiteSpace(customerID))
            throw new ArgumentException("Không xác định được tài khoản khách hàng.");
        if (appointmentDate <= DateTime.Now)
            throw new ArgumentException("Thời gian hẹn phải ở trong tương lai.");
        if (string.IsNullOrWhiteSpace(appointmentType))
            throw new ArgumentException("Vui lòng chọn nội dung lịch hẹn.");

        var pet = new PetDAL().GetAll().FirstOrDefault(item => item.PetID == petID && item.CustomerID == customerID);
        if (pet is null)
            throw new InvalidOperationException("Thú cưng không thuộc tài khoản khách hàng hiện tại.");
        if (pet.Status != "Đã duyệt")
            throw new InvalidOperationException("Chỉ có thể đặt lịch cho thú cưng đã được duyệt.");

        var appointment = new Appointment
        {
            AppointmentID = $"APT{Guid.NewGuid():N}"[..30].ToUpperInvariant(),
            CustomerID = customerID,
            CustomerName = string.Empty,
            PetID = pet.PetID,
            PetName = pet.PetName,
            AppointmentDate = appointmentDate,
            AppointmentType = appointmentType.Trim(),
            Status = "Chờ xác nhận",
            Note = note.Trim()
        };
        Save(appointment);
        return appointment;
    }

    public void UpdateForCustomer(string customerID, string appointmentID, string petID, DateTime appointmentDate, string appointmentType, string note)
    {
        if (string.IsNullOrWhiteSpace(customerID) || string.IsNullOrWhiteSpace(appointmentID))
            throw new ArgumentException("Không xác định được tài khoản khách hàng hoặc lịch hẹn.");
        if (appointmentDate <= DateTime.Now)
            throw new ArgumentException("Thời gian hẹn phải ở trong tương lai.");
        if (string.IsNullOrWhiteSpace(appointmentType))
            throw new ArgumentException("Vui lòng chọn nội dung lịch hẹn.");

        var appointment = Dal.GetAll().FirstOrDefault(item => item.AppointmentID == appointmentID && item.CustomerID == customerID);
        if (appointment is null)
            throw new InvalidOperationException("Không tìm thấy lịch hẹn thuộc tài khoản hiện tại.");
        if (appointment.Status != "Chờ xác nhận")
            throw new InvalidOperationException("Chỉ có thể chỉnh sửa lịch hẹn đang chờ xác nhận.");

        var pet = new PetDAL().GetAll().FirstOrDefault(item => item.PetID == petID && item.CustomerID == customerID && item.Status == "Đã duyệt");
        if (pet is null)
            throw new InvalidOperationException("Chỉ có thể chọn thú cưng đã được duyệt thuộc tài khoản hiện tại.");

        appointment.PetID = pet.PetID;
        appointment.PetName = pet.PetName;
        appointment.AppointmentDate = appointmentDate;
        appointment.AppointmentType = appointmentType.Trim();
        appointment.Note = note.Trim();
        Dal.UpdateCustomerAppointment(appointment);
    }

    public void DeleteForCustomer(string customerID, string appointmentID)
    {
        if (string.IsNullOrWhiteSpace(customerID) || string.IsNullOrWhiteSpace(appointmentID))
            throw new ArgumentException("Không xác định được tài khoản khách hàng hoặc lịch hẹn.");

        Dal.DeleteCustomerAppointment(customerID, appointmentID);
    }

    public void Delete(string appointmentID)
    {
        Dal.Delete(appointmentID);
    }

    private static bool CanTransition(string currentStatus, string nextStatus)
    {
        if (currentStatus == nextStatus) return true;

        return currentStatus switch
        {
            "Chờ xác nhận" => nextStatus is "Đã xác nhận" or "Từ chối" or "Đã hủy",
            "Đã xác nhận" => nextStatus is "Đang thực hiện" or "Đã hủy",
            "Đang thực hiện" => nextStatus == "Đã hoàn thành",
            _ => false
        };
    }
}