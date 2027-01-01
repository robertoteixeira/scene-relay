using SceneRelay.Server.Features.Health;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthEndpoints();

app.Run();

public partial class Program { }
