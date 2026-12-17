using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace PetManagementSystem.Helpers;

public static class XmlHelper<T> where T : class, new()
{
    private static readonly Encoding Utf8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

    internal static string GetPathForCompatibility(string fileName) => GetDataFilePath(fileName);

    internal static List<T> LoadUsingRoot(string fileName, string rootName, string itemName)
    {
        var path = GetDataFilePath(fileName);
        EnsureFileExists(path, rootName);
        var serializer = new XmlSerializer(typeof(T));

        return XDocument.Load(path).Root?.Elements(itemName)
            .Select(element => (T?)serializer.Deserialize(element.CreateReader()))
            .Where(item => item is not null)
            .Cast<T>()
            .ToList() ?? [];
    }

    internal static void SaveUsingRoot(string fileName, string rootName, string itemName, IEnumerable<T> data)
    {
        var serializer = new XmlSerializer(typeof(T));
        var root = new XElement(rootName);

        foreach (var item in data)
        {
            using var stream = new MemoryStream();
            using (var writer = XmlWriter.Create(stream, new XmlWriterSettings
            {
                Encoding = Utf8Encoding,
                Indent = true,
                OmitXmlDeclaration = true
            }))
            {
                serializer.Serialize(writer, item);
            }

            stream.Position = 0;
            var element = XElement.Load(stream);
            element.Name = itemName;
            root.Add(element);
        }

        WriteDocument(GetDataFilePath(fileName), new XDocument(root));
    }

    public static List<T> LoadFromFile(string fileName)
    {
        var path = GetDataFilePath(fileName);
        EnsureFileExists(path, GetCollectionRootName());

        var document = XDocument.Load(path);
        var serializer = new XmlSerializer(typeof(T));
        return document.Root?.Elements()
            .Select(element => (T?)serializer.Deserialize(element.CreateReader()))
            .Where(item => item is not null)
            .Cast<T>()
            .ToList() ?? [];
    }

    public static void SaveToFile(string fileName, List<T> data)
    {
        ArgumentNullException.ThrowIfNull(data);

        var path = GetDataFilePath(fileName);
        var serializer = new XmlSerializer(typeof(T));
        var root = new XElement(GetCollectionRootName());

        foreach (var item in data)
        {
            using var stream = new MemoryStream();
            using (var writer = XmlWriter.Create(stream, new XmlWriterSettings
            {
                Encoding = Utf8Encoding,
                Indent = true,
                OmitXmlDeclaration = true
            }))
            {
                serializer.Serialize(writer, item);
            }

            stream.Position = 0;
            root.Add(XElement.Load(stream));
        }

        WriteDocument(path, new XDocument(root));
    }

    private static string GetDataFilePath(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        if (Path.GetFileName(fileName) != fileName || !string.Equals(Path.GetExtension(fileName), ".xml", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Tên file phải là tên tệp XML, không chứa đường dẫn thư mục.", nameof(fileName));
        }

        var dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        Directory.CreateDirectory(dataDirectory);
        return Path.Combine(dataDirectory, fileName);
    }

    private static void EnsureFileExists(string path, string? rootName = null)
    {
        if (!File.Exists(path))
        {
            WriteDocument(path, new XDocument(new XElement(rootName ?? GetCollectionRootName())));
        }
    }

    private static void WriteDocument(string path, XDocument document)
    {
        using var writer = XmlWriter.Create(path, new XmlWriterSettings
        {
            Encoding = Utf8Encoding,
            Indent = true
        });
        document.Save(writer);
    }

    private static string GetCollectionRootName()
    {
        var itemName = typeof(T).GetCustomAttributes(typeof(XmlRootAttribute), inherit: false)
            .OfType<XmlRootAttribute>()
            .FirstOrDefault()?.ElementName;
        itemName = string.IsNullOrWhiteSpace(itemName) ? typeof(T).Name : itemName;

        return typeof(T).Name switch
        {
            "InvoiceDetail" => "InvoiceDetails",
            _ => $"{itemName}s"
        };
    }
}

public static class XmlHelper
{
    // Các phương thức này giữ tương thích với XmlRepository hiện có.
    public static string GetDataFilePath(string fileName)
    {
        return XmlHelper<object>.GetPathForCompatibility(fileName);
    }

    public static List<T> ReadAll<T>(string fileName, string rootName, string itemName)
        where T : class, new()
    {
        return XmlHelper<T>.LoadUsingRoot(fileName, rootName, itemName);
    }

    public static void WriteAll<T>(string fileName, string rootName, string itemName, IEnumerable<T> items)
        where T : class, new()
    {
        XmlHelper<T>.SaveUsingRoot(fileName, rootName, itemName, items);
    }
}
