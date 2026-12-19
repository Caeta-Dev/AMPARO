using System.Text.Json;
using Amparo.Api.Demo;
using Microsoft.AspNetCore.Mvc;

namespace Amparo.Api.Controllers;

[ApiController]
[Route("api/demo/network")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class DemoNetworkController(DemoNetworkStore store) : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var sessionId = GetSessionId();
        return Ok(new
        {
            isSynthetic = true,
            demonstrationLabel = "Dado fictício — demonstração",
            templates = store.TemplatesView,
            records = store.List(sessionId)
        });
    }

    [HttpPost("submissions")]
    [RequestSizeLimit(1024)]
    public async Task<IActionResult> Submit(CancellationToken ct)
    {
        var templateId = await ReadTemplateId(ct);
        if (templateId is null) return Invalid();
        var record = store.Submit(GetSessionId(), templateId);
        return record is null
            ? Problem(statusCode: 409, title: "Modelo inválido ou limite da demonstração atingido.")
            : Ok(new { isSynthetic = true, demonstrationLabel = "Dado fictício — demonstração", record });
    }

    [HttpPost("submissions/{id}/decision")]
    [RequestSizeLimit(1024)]
    public async Task<IActionResult> Decide(string id, CancellationToken ct)
    {
        if (id.Length != 32) return Invalid();
        var decision = await ReadDecision(ct);
        if (decision is null) return Invalid();
        return store.Decide(GetSessionId(), id, decision)
            ? Ok(new { isSynthetic = true, status = decision })
            : Problem(statusCode: 409, title: "Transição indisponível nesta sessão demonstrativa.");
    }

    private async Task<string?> ReadTemplateId(CancellationToken ct)
    {
        try
        {
            using var doc = await JsonDocument.ParseAsync(Request.Body, cancellationToken: ct);
            return doc.RootElement.ValueKind == JsonValueKind.Object &&
                   doc.RootElement.EnumerateObject().Select(p => p.Name).SequenceEqual(["templateId"]) &&
                   doc.RootElement.TryGetProperty("templateId", out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() : null;
        }
        catch (JsonException) { return null; }
    }

    private async Task<string?> ReadDecision(CancellationToken ct)
    {
        try
        {
            using var doc = await JsonDocument.ParseAsync(Request.Body, cancellationToken: ct);
            return doc.RootElement.ValueKind == JsonValueKind.Object &&
                   doc.RootElement.EnumerateObject().Select(p => p.Name).SequenceEqual(["decision"]) &&
                   doc.RootElement.TryGetProperty("decision", out var value) && value.ValueKind == JsonValueKind.String &&
                   value.GetString() is "Approved" or "Rejected" or "Suspended"
                ? value.GetString() : null;
        }
        catch (JsonException) { return null; }
    }

    private ObjectResult Invalid() => Problem(statusCode: 400, title: "Ação inválida.",
        detail: "Use somente os modelos e estados fechados da demonstração.");

    private string GetSessionId()
    {
        HttpContext.Session.SetString("demo-network", "active");
        return HttpContext.Session.Id;
    }
}
