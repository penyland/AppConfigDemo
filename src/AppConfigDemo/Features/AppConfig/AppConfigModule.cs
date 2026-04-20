using Azure.Identity;
using Infinity.Toolkit.FeatureModules;
using Microsoft.AspNetCore.Mvc;
using Microsoft.FeatureManagement;

namespace AppConfigDemo.Features.AppConfig;

public class AppConfigModule : WebFeatureModule
{
    const string RootKey = "AppConfigDemo1";
    const string Label = "Development";

    public override IModuleInfo ModuleInfo => new FeatureModuleInfo(nameof(AppConfigModule), "1.0.0");

    public override void RegisterModule(IHostApplicationBuilder builder)
    {
        //builder.Configuration.AddAzureAppConfiguration(options =>
        //{
        //    options
        //      .Connect(new Uri("https://appcsdemo.azconfig.io"), new DefaultAzureCredential())
        //      .ConfigureKeyVault(kvOptions => kvOptions.SetCredential(new DefaultAzureCredential()));
        //});

        builder.AddAzureAppConfiguration(connectionName: "appcsdemo", configureOptions: options =>
        {
            options
                .Select($"{RootKey}:*")
                .Select($"{RootKey}:*", labelFilter: Label)
                .TrimKeyPrefix($"{RootKey}:");

            // Always include global keys
            options.Select("Global:*").TrimKeyPrefix("Global:");

            // Detect changes in all selected keys and refresh the configuration if any of those keys change.
            options.ConfigureRefresh(refreshOptions =>
            {
                //refreshOptions.Register("SentinelKey").SetRefreshInterval(TimeSpan.FromSeconds(30));

                refreshOptions.RegisterAll();
            });

            options.ConfigureKeyVault(kvOptions =>
            {
                kvOptions.SetCredential(new DefaultAzureCredential());
            });

            options.UseFeatureFlags();
        });

        builder.Services.AddFeatureManagement();
        builder.Services.AddAzureAppConfiguration();
    }

    public override void MapEndpoints(WebApplication app)
    {
        // Use Azure App Configuration middleware for dynamic configuration refresh.
        app.UseAzureAppConfiguration();

        app.MapGet("kv", async ([FromServices] IConfiguration configuration) =>
        {
            var root = (IConfigurationRoot)configuration;
            var azureAppConfigProvider = root.Providers.FirstOrDefault(p => p.GetType().Name == "AzureAppConfigurationProvider");

            var keyValues = new Dictionary<string, string?>();
            Helpers.CollectLeafKeys(azureAppConfigProvider!, prefix: null, keyValues);

            return Results.Ok(new
            {
                Provider = azureAppConfigProvider?.GetType().Name,
                KeyValues = keyValues
            });
        });

        app.MapGet("/featureswitch1", async (IFeatureManager featureManager) =>
        {
            if (await featureManager.IsEnabledAsync("FeatureSwitch1"))
            {
                return Results.Ok("FeatureSwitch1 is enabled!");

            }
            else
            {
                return Results.Ok("FeatureSwitch1 is disabled.");
            }
        });
    }
}
