using CoreApi.Accounts;
using CoreApi.MigrationWorker;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.AddAccountsModule();
builder.Services.AddHostedService<MigrationRunner>();

var host = builder.Build();
host.Run();
