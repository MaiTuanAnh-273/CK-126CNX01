using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class InvoiceDAL
{
    public List<Invoice> GetInvoices()
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("SELECT InvoiceID, CustomerID, CreatedDate, TotalAmount, PaymentStatus, Note FROM dbo.Invoices ORDER BY CreatedDate DESC;", connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var invoices = new List<Invoice>();
        while (reader.Read())
        {
            invoices.Add(new Invoice
            {
                InvoiceID = reader.GetString(0),
                CustomerID = reader.GetString(1),
                CreatedDate = reader.GetDateTime(2),
                TotalAmount = reader.GetDecimal(3),
                Status = reader.GetString(4),
                Note = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
            });
        }
        return invoices;
    }

    public List<InvoiceDetail> GetDetails()
    {
        const string sql = "SELECT DetailID, InvoiceID, ItemType, ItemID, RelatedPetID, ItemName, Quantity, UnitPrice, SubTotal FROM dbo.InvoiceDetails ORDER BY DetailID;";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var details = new List<InvoiceDetail>();
        while (reader.Read())
        {
            details.Add(new InvoiceDetail
            {
                DetailID = reader.GetInt64(0),
                InvoiceID = reader.GetString(1),
                ItemType = reader.GetString(2),
                ItemID = reader.GetString(3),
                RelatedPetID = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                ItemName = reader.GetString(5),
                Quantity = reader.GetInt32(6),
                UnitPrice = reader.GetDecimal(7),
                SubTotal = reader.GetDecimal(8)
            });
        }
        return details;
    }

    public void SaveInvoices(IEnumerable<Invoice> invoices)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var invoice in invoices) UpsertInvoice(connection, transaction, invoice);
        transaction.Commit();
    }

    public void SaveDetails(IEnumerable<InvoiceDetail> details)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var detail in details) InsertDetail(connection, transaction, detail);
        transaction.Commit();
    }

    public void SaveInvoiceWithDetails(Invoice invoice, IEnumerable<InvoiceDetail> details)
    {
        var detailList = details.ToList();
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            UpsertInvoice(connection, transaction, invoice);
            using (var delete = new SqlCommand("DELETE FROM dbo.InvoiceDetails WHERE InvoiceID=@InvoiceID;", connection, transaction))
            {
                DbHelper.AddParameter(delete, "@InvoiceID", SqlDbType.NVarChar, invoice.InvoiceID, 30);
                delete.ExecuteNonQuery();
            }
            foreach (var detail in detailList)
            {
                detail.InvoiceID = invoice.InvoiceID;
                InsertDetail(connection, transaction, detail);
            }
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void UpdateUnpaidInvoiceWithDetails(Invoice invoice, IEnumerable<InvoiceDetail> details)
    {
        var detailList = details.ToList();
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            const string sql = "UPDATE dbo.Invoices SET TotalAmount=@TotalAmount, PaymentStatus=@PaymentStatus, Note=@Note WHERE InvoiceID=@InvoiceID AND PaymentStatus=N'Unpaid';";
            using (var update = new SqlCommand(sql, connection, transaction))
            {
                DbHelper.AddParameter(update, "@InvoiceID", SqlDbType.NVarChar, invoice.InvoiceID, 30);
                DbHelper.AddParameter(update, "@TotalAmount", SqlDbType.Decimal, invoice.TotalAmount);
                DbHelper.AddParameter(update, "@PaymentStatus", SqlDbType.NVarChar, invoice.Status, 20);
                DbHelper.AddParameter(update, "@Note", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(invoice.Note) ? null : invoice.Note, 500);
                if (update.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Chỉ có thể chỉnh sửa hóa đơn đang chờ thanh toán.");
            }

            using (var delete = new SqlCommand("DELETE FROM dbo.InvoiceDetails WHERE InvoiceID=@InvoiceID;", connection, transaction))
            {
                DbHelper.AddParameter(delete, "@InvoiceID", SqlDbType.NVarChar, invoice.InvoiceID, 30);
                delete.ExecuteNonQuery();
            }

            foreach (var detail in detailList)
            {
                detail.InvoiceID = invoice.InvoiceID;
                InsertDetail(connection, transaction, detail);
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void DeleteUnpaidInvoice(string invoiceID)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            using var command = new SqlCommand("DELETE FROM dbo.Invoices WHERE InvoiceID=@InvoiceID AND PaymentStatus=N'Unpaid';", connection, transaction);
            DbHelper.AddParameter(command, "@InvoiceID", SqlDbType.NVarChar, invoiceID, 30);
            if (command.ExecuteNonQuery() != 1)
                throw new InvalidOperationException("Chỉ có thể xóa hóa đơn đang chờ thanh toán.");
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static void UpsertInvoice(SqlConnection connection, SqlTransaction transaction, Invoice invoice)
    {
        const string sql = "IF EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceID=@InvoiceID) UPDATE dbo.Invoices SET CustomerID=@CustomerID, CreatedDate=@CreatedDate, TotalAmount=@TotalAmount, PaymentStatus=@PaymentStatus, Note=@Note WHERE InvoiceID=@InvoiceID ELSE INSERT dbo.Invoices(InvoiceID, CustomerID, CreatedDate, TotalAmount, PaymentStatus, Note) VALUES(@InvoiceID, @CustomerID, @CreatedDate, @TotalAmount, @PaymentStatus, @Note);";
        using var command = new SqlCommand(sql, connection, transaction);
        DbHelper.AddParameter(command, "@InvoiceID", SqlDbType.NVarChar, invoice.InvoiceID, 30);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, invoice.CustomerID, 20);
        DbHelper.AddParameter(command, "@CreatedDate", SqlDbType.DateTime2, invoice.CreatedDate);
        DbHelper.AddParameter(command, "@TotalAmount", SqlDbType.Decimal, invoice.TotalAmount);
        DbHelper.AddParameter(command, "@PaymentStatus", SqlDbType.NVarChar, invoice.Status, 20);
        DbHelper.AddParameter(command, "@Note", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(invoice.Note) ? null : invoice.Note, 500);
        command.ExecuteNonQuery();
    }

    private static void InsertDetail(SqlConnection connection, SqlTransaction transaction, InvoiceDetail detail)
    {
        const string sql = "INSERT dbo.InvoiceDetails(InvoiceID, ItemType, ItemID, RelatedPetID, ItemName, Quantity, UnitPrice) VALUES(@InvoiceID, @ItemType, @ItemID, @RelatedPetID, @ItemName, @Quantity, @UnitPrice);";
        using var command = new SqlCommand(sql, connection, transaction);
        DbHelper.AddParameter(command, "@InvoiceID", SqlDbType.NVarChar, detail.InvoiceID, 30);
        DbHelper.AddParameter(command, "@ItemType", SqlDbType.NVarChar, detail.ItemType, 20);
        DbHelper.AddParameter(command, "@ItemID", SqlDbType.NVarChar, detail.ItemID, 20);
        DbHelper.AddParameter(command, "@RelatedPetID", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(detail.RelatedPetID) ? null : detail.RelatedPetID, 20);
        DbHelper.AddParameter(command, "@ItemName", SqlDbType.NVarChar, detail.ItemName, 150);
        DbHelper.AddParameter(command, "@Quantity", SqlDbType.Int, detail.Quantity);
        DbHelper.AddParameter(command, "@UnitPrice", SqlDbType.Decimal, detail.UnitPrice);
        command.ExecuteNonQuery();
    }
}
