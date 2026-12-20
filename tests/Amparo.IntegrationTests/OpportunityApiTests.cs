using System.Text.Json;

namespace Amparo.IntegrationTests;

public sealed class OpportunityApiTests(CatalogApiFixture fixture) : IClassFixture<CatalogApiFixture>
{
    [Fact]
    public async Task PublicOpportunityCatalogRejectsQueryParameters()
    {
        using var response = await fixture.Client.GetAsync("/api/opportunities?municipalityId=3304557");
        Assert.Equal(System.Net.HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task PublicOpportunityCatalogSeparatesDatedEnrollmentsFromProgramsToConsult()
    {
        using var response = await fixture.Client.GetAsync("/api/opportunities");
        response.EnsureSuccessStatusCode();
        Assert.True(response.Headers.CacheControl?.NoStore);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = json.RootElement;
        var referenceDate = DateOnly.Parse(root.GetProperty("referenceDate").GetString()!);
        var open = root.GetProperty("openEnrollments").EnumerateArray().ToArray();
        var consult = root.GetProperty("catalogsToConsult").EnumerateArray().ToArray();

        Assert.All(open, item => Assert.True(DateOnly.Parse(item.GetProperty("enrollmentDeadline").GetString()!) >= referenceDate));
        Assert.All(consult, item => Assert.Equal(JsonValueKind.Null, item.GetProperty("enrollmentDeadline").ValueKind));
        foreach (var item in open.Concat(consult))
        {
            Assert.Equal("https", new Uri(item.GetProperty("officialUrl").GetString()!).Scheme);
            Assert.True(DateOnly.Parse(item.GetProperty("reviewedOn").GetString()!) <= referenceDate);
            Assert.False(item.TryGetProperty("phone", out _));
            Assert.False(item.TryGetProperty("email", out _));
        }
    }
}
