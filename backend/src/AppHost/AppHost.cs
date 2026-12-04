var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres").WithHostPort(5432).WithDataVolume("wibeblock-postgres-data");
var coreApiDb = postgres.AddDatabase("coreapi-db", "coreapi");
var migrations = builder.AddDotnetProject("coreapi-migrations", "../CoreApi.MigrationWorker/CoreApi.MigrationWorker.csproj")
    .WithReference(coreApiDb)
    .WaitFor(coreApiDb);

var coreApi = builder.AddDotnetProject("coreapi", "../CoreApi/CoreApi.csproj")
    .WithHttpHealthCheck("/health")
    .WithReference(coreApiDb)
    .WaitFor(coreApiDb)
    .WaitForCompletion(migrations);

builder.AddViteApp("platform", "../../../apps/platform")
    .WithPnpm()
    .WithEnvironment("API_BASE_URL", coreApi.GetEndpoint("https"))
    .WithEnvironment("API_MOCKS", "off")
    .WithEnvironment("NODE_OPTIONS", "--import ./instrumentation.ts");

builder.Build().Run();
