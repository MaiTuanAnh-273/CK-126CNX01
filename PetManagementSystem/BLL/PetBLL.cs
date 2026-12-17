using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class PetBLL
{
    private readonly PetDAL _dal = new();
    public List<Pet> GetAll() => _dal.GetAll();

    public void Save(Pet pet, bool updateExisting = false)
    {
        if (string.IsNullOrWhiteSpace(pet.Id) || string.IsNullOrWhiteSpace(pet.Name))
            throw new ArgumentException("Mã và tên thú cưng không được để trống.");
        if (pet.AgeInMonths < 0 || pet.Weight < 0 || pet.Price < 0)
            throw new ArgumentOutOfRangeException(nameof(pet), "Tuổi, cân nặng và giá bán không được âm.");
        var pets = _dal.GetAll();
        if (pets.Any(existing => existing.Id == pet.Id) && !updateExisting)
            throw new InvalidOperationException("Mã thú cưng đã tồn tại.");
        var index = pets.FindIndex(existing => existing.Id == pet.Id);
        if (index >= 0 && updateExisting) pets[index] = pet;
        else pets.Add(pet);
        _dal.SaveAll(pets);
    }

    public void Delete(string petID)
    {
        _dal.Delete(petID);
    }

    public Pet RegisterForCustomer(Pet pet, string customerID)
    {
        if (string.IsNullOrWhiteSpace(customerID))
            throw new ArgumentException("Không xác định được hồ sơ khách hàng đang đăng nhập.");
        if (string.IsNullOrWhiteSpace(pet.PetName) || string.IsNullOrWhiteSpace(pet.Species))
            throw new ArgumentException("Tên thú cưng và loài là thông tin bắt buộc.");
        if (pet.Age < 0 || pet.Weight < 0)
            throw new ArgumentOutOfRangeException(nameof(pet), "Tuổi và cân nặng không được âm.");

        pet.PetID = string.IsNullOrWhiteSpace(pet.PetID)
            ? $"PET{Guid.NewGuid():N}"[..20].ToUpperInvariant()
            : pet.PetID;
        pet.CustomerID = customerID;
        pet.Price = 0;
        pet.Status = "Chờ duyệt";
        pet.ReviewNote = string.Empty;
        _dal.SaveAll([pet]);
        return pet;
    }

    public void ReviewCustomerPet(string petID, bool approve, string rejectionReason = "")
    {
        if (!approve && string.IsNullOrWhiteSpace(rejectionReason))
            throw new ArgumentException("Vui lòng nhập lý do từ chối hồ sơ.");
        _dal.UpdateReviewStatus(petID, approve ? "Đã duyệt" : "Từ chối", approve ? string.Empty : rejectionReason.Trim());
    }
}
