using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class UserDAL
{
    public List<UserAccount> GetAll()
    {
        const string sql = "SELECT UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive FROM dbo.Users ORDER BY UserID;";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var users = new List<UserAccount>();
        while (reader.Read())
        {
            users.Add(new UserAccount
            {
                UserID = reader.GetString(0),
                Username = reader.GetString(1),
                PasswordHash = reader.GetString(2).Trim(),
                DisplayName = reader.GetString(3),
                Role = reader.GetString(4),
                CustomerID = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                IsActive = reader.GetBoolean(6)
            });
        }
        return users;
    }

    public void SaveAll(IEnumerable<UserAccount> users)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var user in users)
        {
            const string sql = "IF EXISTS (SELECT 1 FROM dbo.Users WHERE UserID=@UserID) UPDATE dbo.Users SET Username=@Username, PasswordHash=@PasswordHash, FullName=@FullName, [Role]=@Role, CustomerID=@CustomerID, IsActive=@IsActive WHERE UserID=@UserID ELSE INSERT dbo.Users(UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive) VALUES(@UserID, @Username, @PasswordHash, @FullName, @Role, @CustomerID, @IsActive);";
            using var command = new SqlCommand(sql, connection, transaction);
            AddUserParameters(command, user);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(string userID)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Users WHERE UserID=@UserID;", connection);
        DbHelper.AddParameter(command, "@UserID", SqlDbType.NVarChar, userID, 20);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public UserAccount RegisterCustomer(Customer customer, string username, string passwordHash)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using (var usernameCheck = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE Username=@Username;", connection, transaction))
            {
                DbHelper.AddParameter(usernameCheck, "@Username", SqlDbType.NVarChar, username, 80);
                if (Convert.ToInt32(usernameCheck.ExecuteScalar()) > 0)
                    throw new InvalidOperationException("Tên đăng nhập đã được sử dụng. Vui lòng chọn tên khác.");
            }

            string customerID;
            using (var customerLookup = new SqlCommand("SELECT CustomerID FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK) WHERE Phone=@Phone;", connection, transaction))
            {
                DbHelper.AddParameter(customerLookup, "@Phone", SqlDbType.NVarChar, customer.Phone, 30);
                var existingID = customerLookup.ExecuteScalar();
                if (existingID is null || existingID == DBNull.Value)
                {
                    customerID = CreateID("CUS");
                    using var insertCustomer = new SqlCommand("INSERT dbo.Customers(CustomerID, FullName, Phone, Email, [Address]) VALUES(@CustomerID, @FullName, @Phone, @Email, @Address);", connection, transaction);
                    DbHelper.AddParameter(insertCustomer, "@CustomerID", SqlDbType.NVarChar, customerID, 20);
                    DbHelper.AddParameter(insertCustomer, "@FullName", SqlDbType.NVarChar, customer.FullName, 150);
                    DbHelper.AddParameter(insertCustomer, "@Phone", SqlDbType.NVarChar, customer.Phone, 30);
                    DbHelper.AddParameter(insertCustomer, "@Email", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(customer.Email) ? null : customer.Email, 254);
                    DbHelper.AddParameter(insertCustomer, "@Address", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(customer.Address) ? null : customer.Address, 300);
                    insertCustomer.ExecuteNonQuery();
                }
                else
                {
                    customerID = Convert.ToString(existingID)!;
                    using var accountCheck = new SqlCommand("SELECT COUNT(*) FROM dbo.Users WITH (UPDLOCK, HOLDLOCK) WHERE CustomerID=@CustomerID AND [Role]=N'Customer';", connection, transaction);
                    DbHelper.AddParameter(accountCheck, "@CustomerID", SqlDbType.NVarChar, customerID, 20);
                    if (Convert.ToInt32(accountCheck.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Số điện thoại này đã được liên kết với một tài khoản khách hàng.");
                }
            }

            var user = new UserAccount
            {
                UserID = CreateID("USR"),
                Username = username,
                PasswordHash = passwordHash,
                DisplayName = customer.FullName,
                Role = "Customer",
                CustomerID = customerID,
                IsActive = true
            };

            using (var insertUser = new SqlCommand("INSERT dbo.Users(UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive) VALUES(@UserID, @Username, @PasswordHash, @FullName, N'Customer', @CustomerID, 1);", connection, transaction))
            {
                DbHelper.AddParameter(insertUser, "@UserID", SqlDbType.NVarChar, user.UserID, 20);
                DbHelper.AddParameter(insertUser, "@Username", SqlDbType.NVarChar, user.Username, 80);
                DbHelper.AddParameter(insertUser, "@PasswordHash", SqlDbType.Char, user.PasswordHash, 64);
                DbHelper.AddParameter(insertUser, "@FullName", SqlDbType.NVarChar, user.DisplayName, 150);
                DbHelper.AddParameter(insertUser, "@CustomerID", SqlDbType.NVarChar, user.CustomerID, 20);
                insertUser.ExecuteNonQuery();
            }

            transaction.Commit();
            return user;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static string CreateID(string prefix) => prefix + Guid.NewGuid().ToString("N")[..17].ToUpperInvariant();

    private static void AddUserParameters(SqlCommand command, UserAccount user)
    {
        DbHelper.AddParameter(command, "@UserID", SqlDbType.NVarChar, user.UserID, 20);
        DbHelper.AddParameter(command, "@Username", SqlDbType.NVarChar, user.Username, 80);
        DbHelper.AddParameter(command, "@PasswordHash", SqlDbType.Char, user.PasswordHash, 64);
        DbHelper.AddParameter(command, "@FullName", SqlDbType.NVarChar, user.DisplayName, 150);
        DbHelper.AddParameter(command, "@Role", SqlDbType.NVarChar, user.Role, 20);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(user.CustomerID) ? null : user.CustomerID, 20);
        DbHelper.AddParameter(command, "@IsActive", SqlDbType.Bit, user.IsActive);
    }
}