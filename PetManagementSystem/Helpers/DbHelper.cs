using System.Configuration;
using System.Runtime.InteropServices;
using Microsoft.Data.SqlClient;

namespace PetManagementSystem.Helpers;

public static class DbHelper
{
    public static SqlConnection CreateConnection()
    {
        var authenticationMode = ConfigurationManager.AppSettings["SqlAuthenticationMode"] ?? "Windows";
        var defaultName = authenticationMode.Equals("Sql", StringComparison.OrdinalIgnoreCase)
            ? "PetManagementDB.Sql"
            : "PetManagementDB.Windows";
        var connectionName = ConfigurationManager.AppSettings["SqlConnectionStringName"] ?? defaultName;
        var configuredConnection = ConfigurationManager.ConnectionStrings[connectionName]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(configuredConnection))
        {
            throw new InvalidOperationException($"Không tìm thấy chuỗi kết nối '{connectionName}' trong App.config.");
        }

        return new SqlConnection(configuredConnection);
    }

    public static void AddParameter(SqlCommand command, string name, System.Data.SqlDbType type, object? value, int size = 0)
    {
        var parameter = size > 0 ? command.Parameters.Add(name, type, size) : command.Parameters.Add(name, type);
        parameter.Value = value ?? DBNull.Value;
    }

    public static bool TestConnection(out string message)
    {
        try
        {
            using var connection = CreateConnection();
            connection.Open();
            if (!HasAuthenticationSchema(connection))
            {
                message = "Đã kết nối SQL Server nhưng thiếu bảng Users/Customers hoặc cột bắt buộc. Hãy chạy Database/PetManagementDB.sql trong SSMS trên đúng database.";
                return false;
            }
            message = "Kết nối SQL Server thành công.";
            return true;
        }
        catch (PlatformNotSupportedException exception)
        {
            message = $"SqlClient runtime không tương thích ({RuntimeInformation.FrameworkDescription}). PawCare cần Microsoft.Data.SqlClient 7.0.1 trên net8.0-windows. Hãy dừng phiên debug cũ, Clean/Rebuild solution và chạy file mới; tránh nạp DLL trong Windows PowerShell 5.1/.NET Framework. Chi tiết: {exception.Message}";
            return false;
        }
        catch (SqlException exception)
        {
            message = exception.Number switch
            {
                18456 => "SQL Server từ chối đăng nhập. Hãy kiểm tra tài khoản, mật khẩu và chế độ SQL Server Authentication.",
                4060 => "Không tìm thấy database PetManagementDB. Hãy chạy script Database/PetManagementDB.sql trong SSMS.",
                _ => $"Không kết nối được SQL Server. Hãy bật dịch vụ SQL Server, kiểm tra tên Server/Instance trong App.config và bật TCP/IP nếu kết nối qua mạng. Chi tiết: {exception.Message}"
            };
            return false;
        }
        catch (ConfigurationErrorsException)
        {
            message = "Không đọc được App.config. Hãy kiểm tra mục connectionStrings và tên kết nối SqlConnectionStringName.";
            return false;
        }
        catch (Exception exception)
        {
            message = $"Lỗi kết nối cơ sở dữ liệu: {exception.Message}";
            return false;
        }
    }

    private static bool HasAuthenticationSchema(SqlConnection connection)
    {
        const string sql = "SELECT CASE WHEN OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL AND OBJECT_ID(N'dbo.Customers', N'U') IS NOT NULL AND COL_LENGTH(N'dbo.Users', N'Username') IS NOT NULL AND COL_LENGTH(N'dbo.Users', N'PasswordHash') IS NOT NULL AND COL_LENGTH(N'dbo.Users', N'CustomerID') IS NOT NULL AND COL_LENGTH(N'dbo.Customers', N'Phone') IS NOT NULL THEN 1 ELSE 0 END;";
        using var command = new SqlCommand(sql, connection);
        return Convert.ToInt32(command.ExecuteScalar()) == 1;
    }
}
