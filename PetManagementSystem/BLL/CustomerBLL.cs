using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class CustomerBLL
{
    private readonly CustomerDAL _dal = new();
    public List<Customer> GetAll() => _dal.GetAll();

    public void Save(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.CustomerID) || string.IsNullOrWhiteSpace(customer.FullName))
            throw new ArgumentException("Mã và họ tên khách hàng không được để trống.");
        if (!string.IsNullOrWhiteSpace(customer.Email) && !customer.Email.Contains('@'))
            throw new ArgumentException("Email chưa đúng định dạng.");
        if (!string.IsNullOrWhiteSpace(customer.Phone) && customer.Phone.Any(character => !char.IsDigit(character) && character != '+'))
            throw new ArgumentException("Số điện thoại chỉ gồm chữ số và dấu +.");

        var customers = _dal.GetAll();
        var index = customers.FindIndex(item => item.CustomerID == customer.CustomerID);
        if (index >= 0) customers[index] = customer;
        else customers.Add(customer);
        _dal.SaveAll(customers);
    }

    public void Delete(string customerID)
    {
        _dal.Delete(customerID);
    }
}
