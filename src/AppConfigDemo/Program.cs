using Infinity.Toolkit.FeatureModules;

var builder = WebApplication.CreateBuilder(args);

builder.AddFeatureModules();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapFeatureModules();

app.Run();