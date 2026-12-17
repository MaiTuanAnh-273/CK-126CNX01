using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class AppointmentDAL
{
    public List<Appointment> GetAll()
    {
        const string sql = "SELECT a.AppointmentID, a.CustomerID, c.FullName, a.PetID, p.PetName, a.AppointmentDate, a.EstimatedCompletionDate, a.ServiceType, a.[Status], a.Notes FROM dbo.Appointments a INNER JOIN dbo.Customers c ON c.CustomerID=a.CustomerID INNER JOIN dbo.Pets p ON p.PetID=a.PetID ORDER BY a.AppointmentDate;";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var appointments = new List<Appointment>();
        while (reader.Read())
        {
            appointments.Add(new Appointment
            {
                AppointmentID = reader.GetString(0),
                CustomerID = reader.GetString(1),
                CustomerName = reader.GetString(2),
                PetID = reader.GetString(3),
                PetName = reader.GetString(4),
                AppointmentDate = reader.GetDateTime(5),
                EstimatedCompletionDate = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                AppointmentType = reader.GetString(7),
                Status = reader.GetString(8),
                Note = reader.IsDBNull(9) ? string.Empty : reader.GetString(9)
            });
        }
        return appointments;
    }

    public void SaveAll(IEnumerable<Appointment> appointments)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var appointment in appointments)
        {
            const string sql = "IF EXISTS (SELECT 1 FROM dbo.Appointments WHERE AppointmentID=@AppointmentID) UPDATE dbo.Appointments SET PetID=@PetID, CustomerID=@CustomerID, AppointmentDate=@AppointmentDate, EstimatedCompletionDate=@EstimatedCompletionDate, ServiceType=@ServiceType, [Status]=@Status, Notes=@Notes WHERE AppointmentID=@AppointmentID ELSE INSERT dbo.Appointments(AppointmentID, PetID, CustomerID, AppointmentDate, EstimatedCompletionDate, ServiceType, [Status], Notes) VALUES(@AppointmentID, @PetID, @CustomerID, @AppointmentDate, @EstimatedCompletionDate, @ServiceType, @Status, @Notes);";
            using var command = new SqlCommand(sql, connection, transaction);
            DbHelper.AddParameter(command, "@AppointmentID", SqlDbType.NVarChar, appointment.AppointmentID, 30);
            DbHelper.AddParameter(command, "@PetID", SqlDbType.NVarChar, appointment.PetID, 20);
            DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, appointment.CustomerID, 20);
            DbHelper.AddParameter(command, "@AppointmentDate", SqlDbType.DateTime2, appointment.AppointmentDate);
            DbHelper.AddParameter(command, "@EstimatedCompletionDate", SqlDbType.DateTime2, appointment.EstimatedCompletionDate);
            DbHelper.AddParameter(command, "@ServiceType", SqlDbType.NVarChar, appointment.AppointmentType, 100);
            DbHelper.AddParameter(command, "@Status", SqlDbType.NVarChar, appointment.Status, 30);
            DbHelper.AddParameter(command, "@Notes", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(appointment.Note) ? null : appointment.Note, 500);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(string appointmentID)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Appointments WHERE AppointmentID=@AppointmentID;", connection);
        DbHelper.AddParameter(command, "@AppointmentID", SqlDbType.NVarChar, appointmentID, 30);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateCustomerAppointment(Appointment appointment)
    {
        const string sql = "UPDATE dbo.Appointments SET PetID=@PetID, AppointmentDate=@AppointmentDate, ServiceType=@ServiceType, Notes=@Notes WHERE AppointmentID=@AppointmentID AND CustomerID=@CustomerID AND [Status]=N'Chờ xác nhận';";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        DbHelper.AddParameter(command, "@AppointmentID", SqlDbType.NVarChar, appointment.AppointmentID, 30);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, appointment.CustomerID, 20);
        DbHelper.AddParameter(command, "@PetID", SqlDbType.NVarChar, appointment.PetID, 20);
        DbHelper.AddParameter(command, "@AppointmentDate", SqlDbType.DateTime2, appointment.AppointmentDate);
        DbHelper.AddParameter(command, "@ServiceType", SqlDbType.NVarChar, appointment.AppointmentType, 100);
        DbHelper.AddParameter(command, "@Notes", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(appointment.Note) ? null : appointment.Note, 500);
        connection.Open();
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Lịch hẹn không còn ở trạng thái chờ xác nhận hoặc không thuộc tài khoản hiện tại.");
    }

    public void DeleteCustomerAppointment(string customerID, string appointmentID)
    {
        const string sql = "DELETE FROM dbo.Appointments WHERE AppointmentID=@AppointmentID AND CustomerID=@CustomerID AND [Status]=N'Chờ xác nhận';";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        DbHelper.AddParameter(command, "@AppointmentID", SqlDbType.NVarChar, appointmentID, 30);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, customerID, 20);
        connection.Open();
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Chỉ có thể xóa lịch hẹn đang chờ xác nhận thuộc tài khoản hiện tại.");
    }
}