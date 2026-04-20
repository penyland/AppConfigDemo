using Azure.Identity;
using Infinity.Toolkit.FeatureModules;
using Microsoft.FeatureManagement;

namespace AppConfigDemo.Features.AppConfig;

public class AppConfigModule : WebFeatureModule
{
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
                .Select("AppConfigDemo:*")
                .Select("AppConfigDemo:*", labelFilter: "Development")
                .TrimKeyPrefix("AppConfigDemo:");

            options
                .ConfigureRefresh(refreshOptions =>
                // Detect changes in all keys that start with "AppConfigDemo:" and have the label "Development", and refresh the configuration if any of those keys change.
                    refreshOptions.RegisterAll());

            options.ConfigureKeyVault(kvOptions =>
            {
                kvOptions.SetCredential(new DefaultAzureCredential());
            });

            options.UseFeatureFlags();
        },
        configureSettings:
        settings =>
        {
            settings.Credential = new DefaultAzureCredential();
        });

        builder.Services.AddFeatureManagement();
        builder.Services.AddAzureAppConfiguration();
    }

    public override void MapEndpoints(WebApplication app)
    {
        // Use Azure App Configuration middleware for dynamic configuration refresh.
        app.UseAzureAppConfiguration();

        app.MapGet("/featureflag1", async (IFeatureManager featureManager) =>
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
