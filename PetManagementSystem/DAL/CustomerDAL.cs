using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class CustomerDAL
{
    public List<Customer> GetAll()
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("SELECT CustomerID, FullName, Phone, Email, [Address] FROM dbo.Customers ORDER BY FullName;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var customers = new List<Customer>();
        while (reader.Read())
        {
            customers.Add(new Customer
            {
                CustomerID = reader.GetString(0),
                FullName = reader.GetString(1),
                Phone = reader.GetString(2),
                Email = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4)
            });
        }
        return customers;
    }

    public void SaveAll(IEnumerable<Customer> customers)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var customer in customers)
        {
            const string sql = "IF EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID=@CustomerID) UPDATE dbo.Customers SET FullName=@FullName, Phone=@Phone, Email=@Email, [Address]=@Address WHERE CustomerID=@CustomerID ELSE INSERT dbo.Customers(CustomerID, FullName, Phone, Email, [Address]) VALUES(@CustomerID, @FullName, @Phone, @Email, @Address);";
            using var command = new SqlCommand(sql, connection, transaction);
            AddParameters(command, customer);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(string customerID)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Customers WHERE CustomerID=@CustomerID;", connection);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, customerID, 20);
        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void AddParameters(SqlCommand command, Customer customer)
    {
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, customer.CustomerID, 20);
        DbHelper.AddParameter(command, "@FullName", SqlDbType.NVarChar, customer.FullName, 150);
        DbHelper.AddParameter(command, "@Phone", SqlDbType.NVarChar, customer.Phone, 30);
        DbHelper.AddParameter(command, "@Email", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email, 254);
        DbHelper.AddParameter(command, "@Address", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address, 300);
    }
}
