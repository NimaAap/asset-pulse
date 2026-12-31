using AssetPulse.Api.ExceptionHandling;
using AssetPulse.Application;
using AssetPulse.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info = new()
        {
            Title = "AssetPulse API",
            Version = "v1",
            Description = "Industrial asset monitoring and management platform."
        };

        return Task.CompletedTask;
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

builder.Services.AddApplication();

var connectionString = builder.Configuration
    .GetConnectionString("AssetPulse")
    ?? throw new InvalidOperationException(
        "AssetPulse connection string is missing.");

builder.Services.AddInfrastructure(connectionString);

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "AssetPulse API v1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program
{
}