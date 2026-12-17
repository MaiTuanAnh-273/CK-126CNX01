using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class EmployeeDAL
{
    public List<Employee> GetAll()
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("SELECT UserID, FullName, Username, [Role], IsActive FROM dbo.Users WHERE [Role] IN (N'Admin', N'Staff') ORDER BY FullName;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var employees = new List<Employee>();
        while (reader.Read())
        {
            employees.Add(new Employee
            {
                Id = reader.GetString(0),
                FullName = reader.GetString(1),
                Email = reader.GetString(2),
                Role = reader.GetString(3),
                IsActive = reader.GetBoolean(4)
            });
        }
        return employees;
    }

    public void SaveAll(IEnumerable<Employee> employees)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var employee in employees)
        {
            const string sql = "UPDATE dbo.Users SET FullName=@FullName, [Role]=@Role, IsActive=@IsActive WHERE UserID=@UserID AND [Role] IN (N'Admin', N'Staff');";
            using var command = new SqlCommand(sql, connection, transaction);
            DbHelper.AddParameter(command, "@UserID", SqlDbType.NVarChar, employee.Id, 20);
            DbHelper.AddParameter(command, "@FullName", SqlDbType.NVarChar, employee.FullName, 150);
            DbHelper.AddParameter(command, "@Role", SqlDbType.NVarChar, employee.Role, 20);
            DbHelper.AddParameter(command, "@IsActive", SqlDbType.Bit, employee.IsActive);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }
}
