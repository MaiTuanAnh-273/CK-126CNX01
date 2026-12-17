using System.Text;
using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.BLL;
using PetManagementSystem.DAL;

namespace PetManagementSystem.Helpers;

public static class ReportExportHelper
{
    public static void ExportStatisticsCsv(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var statistics = new StatisticDAL();
        var petStatistics = statistics.GetPetStatistics();
        var revenueByDay = statistics.GetRevenueByDay(DateTime.Today.AddYears(-2), DateTime.Today);
        var revenueByMonth = statistics.GetRevenueByMonth(DateTime.Today.AddYears(-2), DateTime.Today);
        var lines = new List<string>
        {
            "Báo cáo thống kê PetManagementSystem",
            $"Ngày xuất,{Csv(DateTime.Now.ToString("dd/MM/yyyy HH:mm"))}",
            "",
            "Thống kê thú cưng",
            "Loài,Trạng thái,Số lượng"
        };
        lines.AddRange(petStatistics.Rows.Cast<DataRow>().Select(row =>
            $"{Csv(Convert.ToString(row["Loài"]))},{Csv(Convert.ToString(row["Trạng thái"]))},{Convert.ToInt32(row["Số lượng"])}"));
        lines.Add("");
        lines.Add("Doanh thu theo ngày");
        lines.Add("Ngày,Số hóa đơn,Doanh thu");
        lines.AddRange(revenueByDay.Rows.Cast<DataRow>().Select(row =>
            $"{Convert.ToDateTime(row["Ngày"]):dd/MM/yyyy},{Convert.ToInt32(row["Số hóa đơn"])},{Convert.ToDecimal(row["Doanh thu"]).ToString(System.Globalization.CultureInfo.InvariantCulture)}"));
        lines.Add("");
        lines.Add("Doanh thu theo tháng");
        lines.Add("Tháng,Số hóa đơn,Doanh thu");
        lines.AddRange(revenueByMonth.Rows.Cast<DataRow>().Select(row =>
            $"{Convert.ToInt32(row["Tháng"]):00}/{Convert.ToInt32(row["Năm"])},{Convert.ToInt32(row["Số hóa đơn"])},{Convert.ToDecimal(row["Doanh thu"]).ToString(System.Globalization.CultureInfo.InvariantCulture)}"));

        File.WriteAllText(filePath, string.Join(Environment.NewLine, lines), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static string BackupXmlFiles(string destinationDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationDirectory);
        var backupDirectory = Path.Combine(destinationDirectory, $"PetManagementSystem_SQL_XML_{DateTime.Now:yyyyMMdd_HHmmss}");
        Directory.CreateDirectory(backupDirectory);
        var tables = new[] { "Users", "Customers", "Pets", "Services", "Appointments", "Invoices", "InvoiceDetails" };
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        foreach (var tableName in tables)
        {
            using var adapter = new SqlDataAdapter($"SELECT * FROM dbo.[{tableName}];", connection);
            var data = new DataSet(tableName);
            adapter.Fill(data, tableName);
            data.WriteXml(Path.Combine(backupDirectory, $"{tableName}.xml"), XmlWriteMode.WriteSchema);
        }
        return backupDirectory;
    }

    private static string Csv(string? value)
    {
        var escaped = (value ?? string.Empty).Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }
}