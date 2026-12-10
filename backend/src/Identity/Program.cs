using Identity.Data;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();
builder.AddHubModule();
builder.Services.AddIdentityCore<User>().AddIdentityStore();

var app = builder.Build();

app.MapDefaultEndpoints();

app.Run();
