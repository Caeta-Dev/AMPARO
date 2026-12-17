using System.Text.Json;
using Amparo.Application.Coverage;
using Amparo.Domain.Catalog;
using Amparo.Domain.Coverage;
using Microsoft.AspNetCore.Mvc;

namespace Amparo.Api.Controllers;

[ApiController]
[Route("api/coverage")]
[Route("api/demo/coverage")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CoverageController(CoverageService coverage) : ControllerBase
{
    [HttpPost("preview")]
    [Consumes("application/json")]
    [RequestSizeLimit(4096)]
    public async Task<IActionResult> Preview(CancellationToken ct)
    {
        if (Request.Query.Count != 0) return InvalidSelection();
        try
        {
            using var document = await JsonDocument.ParseAsync(Request.Body,
                new JsonDocumentOptions { MaxDepth = 8 }, ct);
            var request = ReadRequest(document.RootElement);
            return Ok(await coverage.PreviewAsync(Request.Path.StartsWithSegments("/api/demo"), request, ct));
        }
        catch (JsonException) { return InvalidSelection(); }
        catch (CoverageInputException) { return InvalidSelection(); }
        catch (BadHttpRequestException exception) when (exception.StatusCode == StatusCodes.Status413PayloadTooLarge)
        {
            return Problem(statusCode: 413, title: "Requisição acima do limite permitido.");
        }
    }

    private static CoverageRequest ReadRequest(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object) throw new CoverageInputException();
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in root.EnumerateObject())
            if (property.Name is not ("municipalityId" or "categoryIds" or "modality") || !keys.Add(property.Name))
                throw new CoverageInputException();
        if (!root.TryGetProperty("municipalityId", out var municipality) || municipality.ValueKind != JsonValueKind.String ||
            !root.TryGetProperty("categoryIds", out var categories) || categories.ValueKind != JsonValueKind.Array ||
            categories.GetArrayLength() is < 1 or > CoverageEngine.MaxCategorySelections)
            throw new CoverageInputException();
        var categoryIds = new List<string>();
        foreach (var category in categories.EnumerateArray())
        {
            if (category.ValueKind != JsonValueKind.String) throw new CoverageInputException();
            categoryIds.Add(category.GetString()!);
        }
        ServiceModality? modality = null;
        if (root.TryGetProperty("modality", out var value) && value.ValueKind != JsonValueKind.Null)
        {
            if (value.ValueKind != JsonValueKind.String) throw new CoverageInputException();
            modality = value.GetString() switch
            {
                "InPerson" => ServiceModality.InPerson,
                "Remote" => ServiceModality.Remote,
                "Hybrid" => ServiceModality.Hybrid,
                _ => throw new CoverageInputException()
            };
        }
        return new(municipality.GetString()!, categoryIds, modality);
    }

    private ObjectResult InvalidSelection() => Problem(statusCode: 400, title: "Seleção de cobertura inválida.",
        detail: "Use município e categorias do catálogo e, opcionalmente, modalidade InPerson, Remote ou Hybrid. Não envie outros campos.");
}
