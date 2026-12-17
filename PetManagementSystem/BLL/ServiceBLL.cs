using PetManagementSystem.DAL;
using PetManagementSystem.Models;

namespace PetManagementSystem.BLL;

public class ServiceBLL
{
    private readonly ServiceDAL _dal = new();
    public List<Service> GetAll() => _dal.GetAll();

    public void Save(Service service)
    {
        if (string.IsNullOrWhiteSpace(service.ServiceID) || string.IsNullOrWhiteSpace(service.ServiceName))
            throw new ArgumentException("Mã và tên dịch vụ không được để trống.");
        if (service.Price < 0)
            throw new ArgumentOutOfRangeException(nameof(service), "Giá dịch vụ không được âm.");
        var services = _dal.GetAll();
        var index = services.FindIndex(item => item.ServiceID == service.ServiceID);
        if (index >= 0) services[index] = service;
        else services.Add(service);
        _dal.SaveAll(services);
    }

    public void Delete(string serviceID)
    {
        _dal.Delete(serviceID);
    }
}
