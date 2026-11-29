using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CrazyZoo.Core.Storage;

public class JsonWorldStorage : IWorldStorage
{
    public async Task SaveAsync(
        WorldDto world,
        string path,
        CancellationToken token = default)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        string json = JsonSerializer.Serialize(world, options);

        await File.WriteAllTextAsync(path, json, token);
    }

    public async Task<WorldDto> LoadAsync(
        string path,
        CancellationToken token = default)
    {
        string json = await File.ReadAllTextAsync(path, token);

        return JsonSerializer.Deserialize<WorldDto>(json)
            ?? throw new InvalidDataException(
                "Invalid JSON file.");
    }
}