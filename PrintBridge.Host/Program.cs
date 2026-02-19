using PrintBridge.Host.Architecture.Infrastructure;
using PrintBridge.Host.Configurations;

var builder = WebApplication.CreateBuilder(args);

// To run as Windows Service later:
builder.Host.UseWindowsService();

builder.AddConfigurations();
builder.AddInfrastructure();

var app = builder.Build();
app.UseInfrastructure();
app.MapEndpoints();

app.Run();
