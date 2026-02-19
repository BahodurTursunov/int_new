using System.Xml.Serialization;
using System.Xml.Linq;

namespace IntegrationService.Helpers;

public static class XmlHelper
{
    public static async Task SaveXmlToFileAsync<T>(T data, string directoryPath, string filename)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var fullPath = Path.Combine(directoryPath, filename);
        
        // Ensure unique filename if exists
        if (File.Exists(fullPath))
        {
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filename);
            var ext = Path.GetExtension(filename);
            var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
            fullPath = Path.Combine(directoryPath, $"{fileNameWithoutExt}_{uniqueId}{ext}");
        }

        var serializer = new XmlSerializer(typeof(T));
        
        await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(stream, System.Text.Encoding.UTF8);
        
        serializer.Serialize(writer, data);
    }

    public static async Task SaveStringToFileAsync(string content, string directoryPath, string filename)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var fullPath = Path.Combine(directoryPath, filename);

        // Ensure unique filename if exists
        if (File.Exists(fullPath))
        {
            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(filename);
            var ext = Path.GetExtension(filename);
            var uniqueId = Guid.NewGuid().ToString().Substring(0, 8);
            fullPath = Path.Combine(directoryPath, $"{fileNameWithoutExt}_{uniqueId}{ext}");
        }

        await File.WriteAllTextAsync(fullPath, content);
    }

    public static async Task AppendElementToFileAsync(string xmlContent, string elementTagName, string directoryPath, string filename, string rootTagName = "Data")
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var fullPath = Path.Combine(directoryPath, filename);
        XDocument doc;

        if (File.Exists(fullPath))
        {
            try
            {
                doc = XDocument.Load(fullPath);
            }
            catch
            {
                // If file is not valid XML or empty, create new
                doc = new XDocument(new XElement(rootTagName));
            }
        }
        else
        {
            doc = new XDocument(new XElement(rootTagName));
        }

        try
        {
            var incomingRoot = XElement.Parse(xmlContent);
            
            // Extract elements by tag name. Handle cases where the root itself is the element or contains it.
            var elementsToAppend = incomingRoot.Name.LocalName == elementTagName 
                ? new[] { incomingRoot } 
                : incomingRoot.Descendants(elementTagName).ToArray();

            if (elementsToAppend.Any())
            {
                foreach (var element in elementsToAppend)
                {
                    doc.Root?.Add(new XElement(element)); // Clones the element
                }
                
                doc.Save(fullPath);
            }
        }
        catch
        {
            // If parsing fails, fall back to simple string save (optional, but good for robustness)
            // For now, we just skip or log
        }
    }

    public static async Task AppendChildrenToFileAsync(string xmlContent, string parentTagName, string directoryPath, string filename, string rootTagName)
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        var fullPath = Path.Combine(directoryPath, filename);
        XDocument doc;

        if (File.Exists(fullPath))
        {
            try
            {
                doc = XDocument.Load(fullPath);
                // Ensure root name matches if file exists but might be different
                if (doc.Root?.Name.LocalName != rootTagName)
                {
                    doc = new XDocument(new XElement(rootTagName));
                }
            }
            catch
            {
                doc = new XDocument(new XElement(rootTagName));
            }
        }
        else
        {
            doc = new XDocument(new XElement(rootTagName));
        }

        try
        {
            var incomingRoot = XElement.Parse(xmlContent);
            
            // Find the parent element (e.g., <Counterparty>)
            var parentElement = incomingRoot.Name.LocalName == parentTagName 
                ? incomingRoot 
                : incomingRoot.Descendants(parentTagName).FirstOrDefault();

            if (parentElement != null && parentElement.HasElements)
            {
                foreach (var child in parentElement.Elements())
                {
                    doc.Root?.Add(new XElement(child));
                }
                
                doc.Save(fullPath);
            }
        }
        catch
        {
            // Skip on parse error
        }
    }
}
