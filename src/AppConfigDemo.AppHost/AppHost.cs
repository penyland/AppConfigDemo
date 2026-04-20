var builder = DistributedApplication.CreateBuilder(args);

var appConfiguration = builder.AddAzureAppConfiguration("appcsdemo")
    .RunAsExisting("appcsdemo", "appconfigdemo");

builder.AddProject<Projects.AppConfigDemo>("appconfigdemo")
    .WithReference(appConfiguration).WaitFor(appConfiguration);

builder.Build().Run();
