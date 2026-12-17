using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class ServiceDAL
{
    public List<Service> GetAll()
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("SELECT ServiceID, ServiceName, Category, Price, DurationMinutes, [Description] FROM dbo.Services ORDER BY ServiceName;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var services = new List<Service>();
        while (reader.Read())
        {
            services.Add(new Service
            {
                ServiceID = reader.GetString(0),
                ServiceName = reader.GetString(1),
                Category = reader.GetString(2),
                Price = reader.GetDecimal(3),
                DurationMinutes = reader.GetInt32(4),
                Description = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
            });
        }
        return services;
    }

    public void SaveAll(IEnumerable<Service> services)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var service in services)
        {
            const string sql = "IF EXISTS (SELECT 1 FROM dbo.Services WHERE ServiceID=@ServiceID) UPDATE dbo.Services SET ServiceName=@ServiceName, Category=@Category, Price=@Price, DurationMinutes=@DurationMinutes, [Description]=@Description WHERE ServiceID=@ServiceID ELSE INSERT dbo.Services(ServiceID, ServiceName, Category, Price, DurationMinutes, [Description]) VALUES(@ServiceID, @ServiceName, @Category, @Price, @DurationMinutes, @Description);";
            using var command = new SqlCommand(sql, connection, transaction);
            AddParameters(command, service);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(string serviceID)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Services WHERE ServiceID=@ServiceID;", connection);
        DbHelper.AddParameter(command, "@ServiceID", SqlDbType.NVarChar, serviceID, 20);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void AddParameters(SqlCommand command, Service service)
    {
        DbHelper.AddParameter(command, "@ServiceID", SqlDbType.NVarChar, service.ServiceID, 20);
        DbHelper.AddParameter(command, "@ServiceName", SqlDbType.NVarChar, service.ServiceName, 150);
        DbHelper.AddParameter(command, "@Category", SqlDbType.NVarChar, service.Category, 80);
        DbHelper.AddParameter(command, "@Price", SqlDbType.Decimal, service.Price);
        DbHelper.AddParameter(command, "@DurationMinutes", SqlDbType.Int, service.DurationMinutes);
        DbHelper.AddParameter(command, "@Description", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(service.Description) ? null : service.Description, 500);
    }
}
