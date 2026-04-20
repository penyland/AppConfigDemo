namespace AppConfigDemo.Features.AppConfig;

internal static class Helpers
{

    public static void CollectLeafKeys(IConfigurationProvider provider, string? prefix, Dictionary<string, string?> result)
    {
        var childKeys = provider.GetChildKeys([], prefix).Distinct();

        foreach (var key in childKeys)
        {
            var fullKey = prefix is null ? key : ConfigurationPath.Combine(prefix, key);

            if (provider.TryGet(fullKey, out var value))
            {
                // Leaf node — has a direct value
                result[fullKey] = value;
            }
            else
            {

                // Intermediate node — recurse deeper
                CollectLeafKeys(provider, fullKey, result);
            }
        }
    }
}
