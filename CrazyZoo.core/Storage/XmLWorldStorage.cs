using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CrazyZoo.Core.Storage;

public class XmlWorldStorage : IWorldStorage
{
    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        var serializer = new XmlSerializer(typeof(WorldDto));

        using var writer = new StringWriter();

        serializer.Serialize(writer, world);

        await File.WriteAllTextAsync(
            path, writer.ToString(),
            System.Text.Encoding.Unicode, token);
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        string xml = await File.ReadAllTextAsync(path, token);

        var serializer = new XmlSerializer(typeof(WorldDto));

        using var reader = new StringReader(xml);

        return serializer.Deserialize(reader) as WorldDto
            ?? throw new InvalidDataException(
                "Invalid XML file.");
    }
}