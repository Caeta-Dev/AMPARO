var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    application = "Hackathon Deploy Lab",
    status = "online"
}));

app.MapHealthChecks("/health");

app.MapGet("/version", () => Results.Ok(new
{
    version = "1.0.0"
}));

app.Run();