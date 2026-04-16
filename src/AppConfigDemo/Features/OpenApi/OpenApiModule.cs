using Infinity.Toolkit.FeatureModules;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using System.Reflection;

namespace AppConfigDemo.Features.OpenApi;

public class OpenApiModule : IWebFeatureModule
{
    public IModuleInfo ModuleInfo { get; } = new FeatureModuleInfo(typeof(OpenApiModule).FullName, Assembly.GetExecutingAssembly().GetName().Version?.ToString());

    public void RegisterModule(IHostApplicationBuilder builder)
    {
        builder.Services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, serviceProvider, _) =>
            {
                document.Info.Title = builder.Configuration["OpenApi:Info:Title"];
                document.Info.Version = $"Version {Assembly.GetExecutingAssembly().GetName().Version?.ToString()}";
                document.Info.Description = $"{builder.Configuration["OpenApi:Info:Description"]} - Environment: {builder.Environment.EnvironmentName}";
                document.Info.AddExtension("x-environment", new JsonNodeExtension(builder.Environment.EnvironmentName));

                document.Servers = [];
                return Task.CompletedTask;
            });
        });
    }

    public void MapEndpoints(WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference("/", options =>
            {
                options.WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl);
            });
        }
    }
}
