using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;

namespace PetManagementSystem.DAL;

public class StatisticDAL
{
    public decimal GetTotalPaidRevenue()
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("SELECT COALESCE(SUM(TotalAmount), 0) FROM dbo.Invoices WHERE PaymentStatus=N'Paid';", connection);
        connection.Open();
        return Convert.ToDecimal(command.ExecuteScalar());
    }

    public DataTable GetPetStatistics()
    {
        const string sql = "SELECT Species AS [Loài], [Status] AS [Trạng thái], COUNT(*) AS [Số lượng] FROM dbo.Pets GROUP BY Species, [Status] ORDER BY Species, [Status];";
        return ReadTable(sql);
    }

    public DataTable GetRevenueByDay(DateTime from, DateTime to)
    {
        const string sql = "SELECT CAST(CreatedDate AS date) AS [Ngày], COUNT(*) AS [Số hóa đơn], SUM(TotalAmount) AS [Doanh thu] FROM dbo.Invoices WHERE PaymentStatus=N'Paid' AND CreatedDate>=@From AND CreatedDate<@To GROUP BY CAST(CreatedDate AS date) ORDER BY [Ngày];";
        return ReadTable(sql, command =>
        {
            DbHelper.AddParameter(command, "@From", SqlDbType.DateTime2, from.Date);
            DbHelper.AddParameter(command, "@To", SqlDbType.DateTime2, to.Date.AddDays(1));
        });
    }

    public DataTable GetRevenueByMonth(DateTime from, DateTime to)
    {
        const string sql = "SELECT YEAR(CreatedDate) AS [Năm], MONTH(CreatedDate) AS [Tháng], COUNT(*) AS [Số hóa đơn], SUM(TotalAmount) AS [Doanh thu] FROM dbo.Invoices WHERE PaymentStatus=N'Paid' AND CreatedDate>=@From AND CreatedDate<@To GROUP BY YEAR(CreatedDate), MONTH(CreatedDate) ORDER BY [Năm], [Tháng];";
        return ReadTable(sql, command =>
        {
            DbHelper.AddParameter(command, "@From", SqlDbType.DateTime2, from.Date);
            DbHelper.AddParameter(command, "@To", SqlDbType.DateTime2, to.Date.AddDays(1));
        });
    }

    private static DataTable ReadTable(string sql, Action<SqlCommand>? configure = null)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        configure?.Invoke(command);
        using var adapter = new SqlDataAdapter(command);
        var table = new DataTable();
        adapter.Fill(table);
        return table;
    }
}