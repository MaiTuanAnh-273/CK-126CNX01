using PetManagementSystem.Helpers;

namespace PetManagementSystem.DAL;

public class XmlRepository<T> where T : class, new()
{
    private readonly string _fileName;
    private readonly string _rootName;
    private readonly string _itemName;

    public XmlRepository(string fileName, string rootName, string itemName)
    {
        _fileName = fileName;
        _rootName = rootName;
        _itemName = itemName;
    }

    public List<T> GetAll() => XmlHelper.ReadAll<T>(_fileName, _rootName, _itemName);

    public void SaveAll(IEnumerable<T> items) =>
        XmlHelper.WriteAll(_fileName, _rootName, _itemName, items);
}
