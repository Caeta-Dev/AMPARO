using System.Net;
using System.Text;
using System.Text.Json;

namespace Amparo.IntegrationTests;

public sealed class CoverageApiTests(CatalogApiFixture fixture) : IClassFixture<CatalogApiFixture>
{
    private const string CompleteRequest = """{"municipalityId":"3304557","categoryIds":["juridico","psicossocial","qualificacao"]}""";

    [Fact]
    public async Task DemoReturnsComplementaryInstitutionsAndSourceMetadata()
    {
        using var response = await Post("/api/demo/coverage/preview", CompleteRequest);
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        Assert.True(root.GetProperty("isSynthetic").GetBoolean());
        Assert.Equal("Dado fictício — demonstração", root.GetProperty("demonstrationLabel").GetString());
        Assert.Equal(3, root.GetProperty("requestedCount").GetInt32());
        Assert.Equal(0, root.GetProperty("missingCategoryIds").GetArrayLength());
        var best = root.GetProperty("alternatives")[0];
        Assert.Equal(3, best.GetProperty("coveredCount").GetInt32());
        Assert.Equal(new[] { "demo-instituicao-a", "demo-instituicao-b" },
            best.GetProperty("institutions").EnumerateArray().Select(x => x.GetProperty("id").GetString()));
        foreach (var alternative in root.GetProperty("alternatives").EnumerateArray())
        {
            Assert.True(alternative.GetProperty("isSynthetic").GetBoolean());
            Assert.Equal("Dado fictício — demonstração", alternative.GetProperty("demonstrationLabel").GetString());
            Assert.InRange(alternative.GetProperty("institutions").GetArrayLength(), 1, 3);
            foreach (var institution in alternative.GetProperty("institutions").EnumerateArray())
            {
                Assert.True(institution.GetProperty("isSynthetic").GetBoolean());
                Assert.Equal("docs/catalogo-inicial.md", institution.GetProperty("source").GetProperty("reference").GetString());
                Assert.False(institution.TryGetProperty("address", out _));
            }
        }
    }

    [Fact]
    public async Task PublicPreviewUsesCuratedServicesAndReturnsExplicitGaps()
    {
        using var response = await Post("/api/coverage/preview", CompleteRequest);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.False(json.RootElement.GetProperty("isSynthetic").GetBoolean());
        var best = json.RootElement.GetProperty("alternatives")[0];
        Assert.InRange(best.GetProperty("institutions").GetArrayLength(), 1, 2);
        Assert.Equal(new[] { "juridico", "psicossocial" },
            best.GetProperty("coveredCategoryIds").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(new[] { "qualificacao" },
            best.GetProperty("missingCategoryIds").EnumerateArray().Select(x => x.GetString()));
        var alternatives = json.RootElement.GetProperty("alternatives").EnumerateArray().ToArray();
        Assert.Equal(5, alternatives.Length);
        Assert.Equal(5, alternatives.SelectMany(x => x.GetProperty("institutions").EnumerateArray())
            .Select(x => x.GetProperty("id").GetString()).Distinct().Count());
        Assert.DoesNotContain("demo-instituicao", json.RootElement.GetRawText());
    }

    [Fact]
    public async Task DuplicateCategoriesAreCountedOnce()
    {
        using var response = await Post("/api/demo/coverage/preview",
            """{"municipalityId":"3304557","categoryIds":["juridico","juridico"]}""");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(1, json.RootElement.GetProperty("requestedCount").GetInt32());
        Assert.Equal(1, json.RootElement.GetProperty("coveredCategoryIds").GetArrayLength());
    }

    [Fact]
    public async Task UnsupportedCategoryRemainsMissingInEveryAlternative()
    {
        using var response = await Post("/api/demo/coverage/preview",
            """{"municipalityId":"3304557","categoryIds":["juridico","protecao"]}""");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("protecao", json.RootElement.GetProperty("missingCategoryIds")[0].GetString());
        foreach (var alternative in json.RootElement.GetProperty("alternatives").EnumerateArray())
            Assert.Equal("protecao", alternative.GetProperty("missingCategoryIds")[0].GetString());
    }

    [Fact]
    public async Task RemoteSelectionIncludesHybridAndRemoteOfferings()
    {
        using var response = await Post("/api/demo/coverage/preview",
            """{"municipalityId":"3304557","categoryIds":["juridico","qualificacao"],"modality":"Remote"}""");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var best = json.RootElement.GetProperty("alternatives")[0];
        Assert.Equal(new[] { "demo-instituicao-b", "demo-instituicao-c" },
            best.GetProperty("institutions").EnumerateArray().Select(x => x.GetProperty("id").GetString()));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":[]}""")]
    [InlineData("""{"municipalityId":null,"categoryIds":["juridico"]}""")]
    [InlineData("""{"municipalityId":"unknown","categoryIds":["juridico"]}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["unknown"]}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":[null]}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":"juridico"}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"modality":"0"}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"modality":0}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"modality":"unknown"}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"isSynthetic":false}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"unexpected":"test-only-value"}""")]
    [InlineData("""{"municipalityId":"3304557","categoryIds":["juridico"],"categoryIds":["protecao"]}""")]
    public async Task InvalidPayloadsReturnGenericProblemDetails(string body)
    {
        using var response = await Post("/api/demo/coverage/preview", body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var result = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("test-only-value", result);
        Assert.DoesNotContain("Exception", result);
    }

    [Fact]
    public async Task QueryParametersCannotChangeThePreviewMode()
    {
        using var response = await Post("/api/coverage/preview?isSynthetic=true", CompleteRequest);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ExcessiveCategoryCountIsRejected()
    {
        var body = JsonSerializer.Serialize(new { municipalityId = "3304557", categoryIds = Enumerable.Repeat("juridico", 33) });
        using var response = await Post("/api/demo/coverage/preview", body);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task MaximumAllowedCategoryCountIsAcceptedAndNormalized()
    {
        var body = JsonSerializer.Serialize(new { municipalityId = "3304557", categoryIds = Enumerable.Repeat("juridico", 32) });
        using var response = await Post("/api/demo/coverage/preview", body);
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(1, json.RootElement.GetProperty("requestedCount").GetInt32());
    }

    [Fact]
    public async Task OversizedRequestIsRejected()
    {
        using var response = await Post("/api/demo/coverage/preview", CompleteRequest + new string(' ', 5000));
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task NonJsonContentIsRejected()
    {
        using var content = new StringContent(CompleteRequest, Encoding.UTF8, "text/plain");
        using var response = await fixture.Client.PostAsync("/api/demo/coverage/preview", content);
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task PreviewDoesNotModifyTheCatalog()
    {
        var before = await fixture.Client.GetStringAsync("/api/demo/institutions");
        using var response = await Post("/api/demo/coverage/preview", CompleteRequest);
        response.EnsureSuccessStatusCode();
        Assert.Equal(before, await fixture.Client.GetStringAsync("/api/demo/institutions"));
    }

    private async Task<HttpResponseMessage> Post(string path, string body)
    {
        using var content = new StringContent(body, Encoding.UTF8, "application/json");
        return await fixture.Client.PostAsync(path, content);
    }
}
