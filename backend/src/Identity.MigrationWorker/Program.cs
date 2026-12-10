using Identity.Data;
using Identity.MigrationWorker;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddHubModule();
builder.Services.AddHostedService<MigrationRunner>();
var host = builder.Build();
host.Run();
