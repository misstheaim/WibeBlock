using Identity.Data;
using Identity.MigrationWorker;
using Identity.MigrationWorker.OpenId;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddHubModule();

var openIdSettings = builder.Configuration.GetSection("OpenId").Get<OpenIdSettings>()
    ?? throw new InvalidOperationException("Configuration section 'OpenId' is missing");
builder.Services.AddSingleton(openIdSettings);
builder.Services.AddOpenIddict().AddOpenIddictStores();
builder.Services.AddScoped<OpenIdSeeder>();

builder.Services.AddHostedService<MigrationRunner>();
var host = builder.Build();
host.Run();
