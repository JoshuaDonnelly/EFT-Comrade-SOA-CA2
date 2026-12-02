using System.Text.Json;

namespace CA_2.Services;

public record ItemInfo(
    string Id,
    string Name,
    string ShortName
);

public class ItemLookupService
{
    private readonly Dictionary<string, ItemInfo> _items;

    public ItemLookupService(IWebHostEnvironment environment)
    {
        var path = Path.Combine(
            environment.ContentRootPath,
            "Data",
            "SeedData",
            "items.en.json"
        );

        if (!File.Exists(path))
            throw new FileNotFoundException(
                "Item catalogue was not found.", path);

        var json = File.ReadAllText(path);

        _items = JsonSerializer.Deserialize<
            Dictionary<string, ItemInfo>>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }
        ) ?? throw new InvalidDataException(
            "Item catalogue could not be read.");
    }

    public ItemInfo? GetItem(string id)
    {
        return _items.GetValueOrDefault(id);
    }
}