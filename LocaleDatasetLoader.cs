using System.Text.Json;
using FFStore.Records;

namespace FFStore;

public static class LocaleDatasetLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IReadOnlyDictionary<string, LocaleDataset> LoadFromDirectory(string directoryPath)
    {
        var result = new Dictionary<string, LocaleDataset>(StringComparer.OrdinalIgnoreCase);

        if (!Directory.Exists(directoryPath))
            return result;

        foreach (string file in Directory.GetFiles(directoryPath, "*.json"))
        {
            var dataset = JsonSerializer.Deserialize<LocaleDataset>(File.ReadAllText(file), JsonOptions);
            if (dataset is null)
                continue;

            string localeKey = Path.GetFileNameWithoutExtension(file);
            result[localeKey] = dataset;
        }

        return result;
    }
}