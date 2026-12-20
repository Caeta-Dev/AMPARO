using System.Net;
using System.Text.Json;
using Amparo.Api;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;

namespace Amparo.IntegrationTests;

public sealed class CatalogApiFixture : IAsyncLifetime
{
    private WebApplication? application;
    public HttpClient Client { get; private set; } = null!;
    public Uri BaseAddress { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        application = ApiApplication.Create([
            "--urls", "http://127.0.0.1:0", "--environment", "Testing",
            "--Logging:LogLevel:Default", "None"]);
        await application.StartAsync().WaitAsync(TimeSpan.FromSeconds(20));
        var addresses = application.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses;
        BaseAddress = new Uri(addresses.Single());
        Client = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            BaseAddress = BaseAddress, Timeout = TimeSpan.FromSeconds(10)
        };
    }

    public HttpClient CreateSessionClient() => new(new HttpClientHandler
    {
        AllowAutoRedirect = false,
        UseCookies = true,
        CookieContainer = new System.Net.CookieContainer()
    }) { BaseAddress = BaseAddress, Timeout = TimeSpan.FromSeconds(10) };

    public async Task DisposeAsync()
    {
        Client?.Dispose();
        if (application is not null) await application.DisposeAsync();
    }
}

public sealed class CatalogApiTests(CatalogApiFixture fixture) : IClassFixture<CatalogApiFixture>
{
    [Fact]
    public async Task HealthReturnsOnlyHealthy()
    {
        using var response = await fixture.Client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("/api/municipalities", 1)]
    [InlineData("/api/categories", 5)]
    [InlineData("/api/demo/municipalities", 1)]
    [InlineData("/api/demo/categories", 5)]
    public async Task ClosedSelectionsAreAvailable(string path, int count)
    {
        using var response = await fixture.Client.GetAsync(path);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(count, json.RootElement.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task PublicCatalogContainsOnlyCuratedNonSyntheticRecords()
    {
        using var response = await fixture.Client.GetAsync("/api/institutions?municipalityId=3304557&categoryId=juridico");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("isSynthetic").GetBoolean());
        var items = json.RootElement.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(5, items.Length);
        Assert.All(items, item => Assert.False(item.GetProperty("isSynthetic").GetBoolean()));
        var item = Assert.Single(items, x => x.GetProperty("id").GetString() == "nudem-rj");
        Assert.Equal("nudem-rj", item.GetProperty("id").GetString());
        Assert.False(item.GetProperty("isSynthetic").GetBoolean());
        Assert.Equal("https://defensoria.rj.def.br/Cidadao/NUDEM", item.GetProperty("source").GetProperty("reference").GetString());
        Assert.Equal("2026-12-17", item.GetProperty("source").GetProperty("consultedOn").GetString());
        Assert.Equal("juridico", Assert.Single(item.GetProperty("offerings").EnumerateArray()).GetProperty("categoryId").GetString());
        Assert.Equal("Avenida Marechal Câmara, 271, Centro, Rio de Janeiro, RJ", item.GetProperty("publicAddress").GetString());
        var location = item.GetProperty("publicLocation");
        Assert.Equal(-22.907662638811, location.GetProperty("latitude").GetDouble(), 8);
        Assert.Equal(-43.170380270002, location.GetProperty("longitude").GetDouble(), 8);
        Assert.Equal("CC BY 4.0 — Prefeitura da Cidade do Rio de Janeiro, Instituto Pereira Passos",
            location.GetProperty("source").GetProperty("license").GetString());
        Assert.False(item.TryGetProperty("phone", out _));
        Assert.DoesNotContain("demo-instituicao", json.RootElement.GetRawText());
    }

    [Fact]
    public async Task PublicCatalogPsychosocialServicesHaveOfficialSourceAndAddress()
    {
        using var response = await fixture.Client.GetAsync("/api/institutions?categoryId=psicossocial");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var items = json.RootElement.GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal(4, items.Length);
        Assert.All(items, item =>
        {
            Assert.False(item.GetProperty("isSynthetic").GetBoolean());
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("publicAddress").GetString()));
            Assert.StartsWith("https://", item.GetProperty("source").GetProperty("reference").GetString());
            Assert.Contains(item.GetProperty("offerings").EnumerateArray(), offering =>
                offering.GetProperty("categoryId").GetString() == "psicossocial");
        });
    }

    [Fact]
    public async Task PublicCatalogDoesNotClaimUnverifiedCategories()
    {
        using var response = await fixture.Client.GetAsync("/api/institutions?categoryId=protecao");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Empty(json.RootElement.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task DemoFilterReturnsMarkedRecordsAndSourceMetadata()
    {
        using var response = await fixture.Client.GetAsync("/api/demo/institutions?municipalityId=3304557&categoryId=juridico");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("isSynthetic").GetBoolean());
        var items = json.RootElement.GetProperty("items");
        Assert.Equal(2, items.GetArrayLength());
        foreach (var item in items.EnumerateArray())
        {
            Assert.True(item.GetProperty("isSynthetic").GetBoolean());
            Assert.Equal("Dado fictício — demonstração", item.GetProperty("demonstrationLabel").GetString());
            Assert.False(string.IsNullOrWhiteSpace(item.GetProperty("source").GetProperty("reference").GetString()));
            Assert.Equal("2026-12-16", item.GetProperty("source").GetProperty("consultedOn").GetString());
            Assert.False(item.TryGetProperty("address", out _));
            Assert.Equal(JsonValueKind.Null, item.GetProperty("publicAddress").ValueKind);
            Assert.Equal(JsonValueKind.Null, item.GetProperty("publicLocation").ValueKind);
            Assert.False(item.TryGetProperty("phone", out _));
        }
    }

    [Fact]
    public async Task ValidCategoryWithoutRecordsReturnsEmptyList()
    {
        using var response = await fixture.Client.GetAsync("/api/demo/institutions?categoryId=protecao");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task DemoDetailIsMarked()
    {
        using var response = await fixture.Client.GetAsync("/api/demo/institutions/demo-instituicao-a");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Dado fictício — demonstração", json.RootElement.GetProperty("demonstrationLabel").GetString());
    }

    [Theory]
    [InlineData("/api/institutions/demo-instituicao-a")]
    [InlineData("/api/demo/institutions/unknown")]
    public async Task UnknownOrCrossCatalogDetailReturns404(string path)
    {
        using var response = await fixture.Client.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/demo/institutions?categoryId=unknown")]
    [InlineData("/api/demo/institutions?municipalityId=unknown")]
    [InlineData("/api/demo/institutions?categoryId=")]
    [InlineData("/api/demo/institutions?categoryId=juridico&categoryId=protecao")]
    [InlineData("/api/demo/institutions?unexpected=test-value")]
    [InlineData("/api/demo/institutions?isSynthetic=false")]
    [InlineData("/api/demo/categories?unexpected=test-value")]
    public async Task InvalidAndUnexpectedParametersReturnProblemDetails(string path)
    {
        using var response = await fixture.Client.GetAsync(path);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var body = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("test-value", body);
        Assert.DoesNotContain("Exception", body);
    }
}
