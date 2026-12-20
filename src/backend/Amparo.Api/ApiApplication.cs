using Amparo.Application.Catalog;
using Amparo.Application.Coverage;
using Amparo.Application.Opportunities;
using Amparo.Infrastructure.Catalog;
using Amparo.Infrastructure.Opportunities;

namespace Amparo.Api;

public static class ApiApplication
{
    public static WebApplication Create(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = args,
            ApplicationName = typeof(ApiApplication).Assembly.GetName().Name
        });
        builder.Services.AddControllers();
        builder.Services.AddHealthChecks();
        builder.Services.AddDistributedMemoryCache();
        builder.Services.AddSession(options =>
        {
            options.Cookie.Name = "amparo.demo";
            options.Cookie.HttpOnly = true;
            options.Cookie.IsEssential = false;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
            options.IdleTimeout = TimeSpan.FromMinutes(20);
        });
        builder.Services.AddSingleton<Amparo.Api.Demo.DemoNetworkStore>();
        builder.Services.AddOpenApi();
        builder.Services.AddProblemDetails();
        builder.Services.AddSingleton<TimeProvider>(TimeProvider.System);
        builder.Services.AddSingleton<ICatalogRepository, JsonCatalogRepository>();
        builder.Services.AddSingleton<IOpportunityRepository, JsonOpportunityRepository>();
        var reviewDays = builder.Configuration.GetValue<int?>("Catalog:ReviewIntervalDays") ?? 30;
        if (reviewDays < 1 || reviewDays > 365)
            throw new InvalidOperationException("Intervalo de revisão do catálogo inválido.");
        builder.Services.AddScoped(provider => new OpportunityService(
            provider.GetRequiredService<IOpportunityRepository>(),
            provider.GetRequiredService<TimeProvider>(), reviewDays));
        builder.Services.AddScoped(provider => new CatalogService(
            provider.GetRequiredService<ICatalogRepository>(),
            provider.GetRequiredService<TimeProvider>(), reviewDays));
        builder.Services.AddScoped(provider => new CoverageService(
            provider.GetRequiredService<ICatalogRepository>(),
            provider.GetRequiredService<TimeProvider>(), reviewDays));

        var app = builder.Build();
        app.UseExceptionHandler(handler => handler.Run(context =>
            Results.Problem(statusCode: 500, title: "Não foi possível consultar o serviço.")
                .ExecuteAsync(context)));
        if (app.Environment.IsDevelopment())
            app.MapOpenApi();
        if (builder.Configuration.GetValue<int?>("HTTPS_PORT") is > 0)
            app.UseHttpsRedirection();
        app.UseSession();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthChecks("/health");
        return app;
    }
}
