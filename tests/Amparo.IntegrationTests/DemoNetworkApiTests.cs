using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Amparo.IntegrationTests;

public sealed class DemoNetworkApiTests(CatalogApiFixture fixture) : IClassFixture<CatalogApiFixture>
{
    [Fact]
    public async Task SubmissionPersistsWithinSessionAndCannotBeModeratedFromAnotherSession()
    {
        using var sessionA = fixture.CreateSessionClient();
        using var sessionB = fixture.CreateSessionClient();
        await sessionA.GetAsync("/api/demo/network");
        await sessionB.GetAsync("/api/demo/network");

        using var submitted = await sessionA.PostAsJsonAsync("/api/demo/network/submissions",
            new { templateId = "apoio-comunitario" });
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        using var submittedJson = JsonDocument.Parse(await submitted.Content.ReadAsStringAsync());
        var id = submittedJson.RootElement.GetProperty("record").GetProperty("id").GetString();
        Assert.False(string.IsNullOrWhiteSpace(id));

        using var crossSessionDecision = await sessionB.PostAsJsonAsync(
            $"/api/demo/network/submissions/{id}/decision", new { decision = "Approved" });
        Assert.Equal(HttpStatusCode.Conflict, crossSessionDecision.StatusCode);

        using var stateA = JsonDocument.Parse(await (await sessionA.GetAsync("/api/demo/network")).Content.ReadAsStringAsync());
        using var stateB = JsonDocument.Parse(await (await sessionB.GetAsync("/api/demo/network")).Content.ReadAsStringAsync());
        var recordA = Assert.Single(stateA.RootElement.GetProperty("records").EnumerateArray());
        Assert.Equal(id, recordA.GetProperty("id").GetString());
        Assert.Equal("Pending", recordA.GetProperty("status").GetString());
        Assert.Empty(stateB.RootElement.GetProperty("records").EnumerateArray());
        Assert.True(stateA.RootElement.GetProperty("isSynthetic").GetBoolean());
    }

    [Fact]
    public async Task OnlyPendingRecordsAcceptClosedModerationTransitions()
    {
        using var session = fixture.CreateSessionClient();
        using var submitted = await session.PostAsJsonAsync("/api/demo/network/submissions",
            new { templateId = "orientacao-direitos" });
        using var submittedJson = JsonDocument.Parse(await submitted.Content.ReadAsStringAsync());
        var id = submittedJson.RootElement.GetProperty("record").GetProperty("id").GetString();

        using var invalidDecision = await session.PostAsJsonAsync(
            $"/api/demo/network/submissions/{id}/decision", new { decision = "Contacted" });
        Assert.Equal(HttpStatusCode.BadRequest, invalidDecision.StatusCode);

        using var approved = await session.PostAsJsonAsync(
            $"/api/demo/network/submissions/{id}/decision", new { decision = "Approved" });
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        using var repeated = await session.PostAsJsonAsync(
            $"/api/demo/network/submissions/{id}/decision", new { decision = "Rejected" });
        Assert.Equal(HttpStatusCode.Conflict, repeated.StatusCode);
    }

    [Fact]
    public async Task SubmissionRejectsFreeTextAndUnknownTemplates()
    {
        using var session = fixture.CreateSessionClient();
        using var unknown = await session.PostAsJsonAsync("/api/demo/network/submissions",
            new { templateId = "real-person", name = "Not accepted" });
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
    }
}
