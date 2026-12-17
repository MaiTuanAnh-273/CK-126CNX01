using System.Data;
using Microsoft.Data.SqlClient;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.DAL;

public class PetDAL
{
    public List<Pet> GetAll()
    {
        const string sql = "SELECT PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID, HealthNotes, ReviewNote FROM dbo.Pets ORDER BY PetName;";
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand(sql, connection);
        connection.Open();
        using var reader = command.ExecuteReader();
        var pets = new List<Pet>();
        while (reader.Read())
        {
            pets.Add(new Pet
            {
                PetID = reader.GetString(0),
                PetName = reader.GetString(1),
                Species = reader.GetString(2),
                Breed = reader.IsDBNull(3) ? string.Empty : reader.GetString(3),
                Age = reader.GetInt32(4),
                Gender = reader.GetString(5),
                Weight = (double)reader.GetDecimal(6),
                Price = reader.GetDecimal(7),
                Status = reader.GetString(8),
                ImagePath = reader.IsDBNull(9) ? string.Empty : reader.GetString(9),
                CustomerID = reader.IsDBNull(10) ? string.Empty : reader.GetString(10),
                HealthNotes = reader.IsDBNull(11) ? string.Empty : reader.GetString(11),
                ReviewNote = reader.IsDBNull(12) ? string.Empty : reader.GetString(12)
            });
        }
        return pets;
    }

    public void SaveAll(IEnumerable<Pet> pets)
    {
        using var connection = DbHelper.CreateConnection();
        connection.Open();
        using var transaction = connection.BeginTransaction();
        foreach (var pet in pets)
        {
            const string sql = "IF EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID=@PetID) UPDATE dbo.Pets SET PetName=@PetName, Species=@Species, Breed=@Breed, Age=@Age, Gender=@Gender, Weight=@Weight, Price=@Price, [Status]=@Status, ImagePath=@ImagePath, CustomerID=@CustomerID, HealthNotes=@HealthNotes, ReviewNote=@ReviewNote WHERE PetID=@PetID ELSE INSERT dbo.Pets(PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID, HealthNotes, ReviewNote) VALUES(@PetID, @PetName, @Species, @Breed, @Age, @Gender, @Weight, @Price, @Status, @ImagePath, @CustomerID, @HealthNotes, @ReviewNote);";
            using var command = new SqlCommand(sql, connection, transaction);
            AddParameters(command, pet);
            command.ExecuteNonQuery();
        }
        transaction.Commit();
    }

    public void Delete(string petID)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("DELETE FROM dbo.Pets WHERE PetID=@PetID;", connection);
        DbHelper.AddParameter(command, "@PetID", SqlDbType.NVarChar, petID, 20);
        connection.Open();
        command.ExecuteNonQuery();
    }

    public void UpdateReviewStatus(string petID, string status, string reviewNote)
    {
        using var connection = DbHelper.CreateConnection();
        using var command = new SqlCommand("UPDATE dbo.Pets SET [Status]=@Status, ReviewNote=@ReviewNote WHERE PetID=@PetID AND [Status]=N'Chờ duyệt';", connection);
        DbHelper.AddParameter(command, "@PetID", SqlDbType.NVarChar, petID, 20);
        DbHelper.AddParameter(command, "@Status", SqlDbType.NVarChar, status, 30);
        DbHelper.AddParameter(command, "@ReviewNote", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(reviewNote) ? null : reviewNote, 500);
        connection.Open();
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Hồ sơ không còn ở trạng thái chờ duyệt hoặc không tồn tại.");
    }

    private static void AddParameters(SqlCommand command, Pet pet)
    {
        DbHelper.AddParameter(command, "@PetID", SqlDbType.NVarChar, pet.PetID, 20);
        DbHelper.AddParameter(command, "@PetName", SqlDbType.NVarChar, pet.PetName, 100);
        DbHelper.AddParameter(command, "@Species", SqlDbType.NVarChar, pet.Species, 50);
        DbHelper.AddParameter(command, "@Breed", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(pet.Breed) ? null : pet.Breed, 100);
        DbHelper.AddParameter(command, "@Age", SqlDbType.Int, pet.Age);
        DbHelper.AddParameter(command, "@Gender", SqlDbType.NVarChar, pet.Gender, 20);
        DbHelper.AddParameter(command, "@Weight", SqlDbType.Decimal, (decimal)pet.Weight);
        DbHelper.AddParameter(command, "@Price", SqlDbType.Decimal, pet.Price);
        DbHelper.AddParameter(command, "@Status", SqlDbType.NVarChar, pet.Status, 30);
        DbHelper.AddParameter(command, "@ImagePath", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(pet.ImagePath) ? null : pet.ImagePath, 260);
        DbHelper.AddParameter(command, "@CustomerID", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(pet.CustomerID) ? null : pet.CustomerID, 20);
        DbHelper.AddParameter(command, "@HealthNotes", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(pet.HealthNotes) ? null : pet.HealthNotes, 500);
        DbHelper.AddParameter(command, "@ReviewNote", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(pet.ReviewNote) ? null : pet.ReviewNote, 500);
    }
}
