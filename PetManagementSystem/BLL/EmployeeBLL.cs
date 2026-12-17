using PetManagementSystem.DAL;
using PetManagementSystem.Helpers;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class EmployeeBLL
{
    private readonly EmployeeDAL _dal = new();

    public Employee? Authenticate(string employeeId, string password)
    {
        var employee = _dal.GetAll().FirstOrDefault(item => item.Id == employeeId && item.IsActive);
        return employee is not null && SecurityHelper.VerifyPassword(password, employee.PasswordHash)
            ? employee
            : null;
    }
}
