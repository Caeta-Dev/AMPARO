using Amparo.Application.Catalog;
using Microsoft.AspNetCore.Mvc;

namespace Amparo.Api.Controllers;

[ApiController]
[Route("api")]
[Route("api/demo")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class CatalogController(CatalogService catalog) : ControllerBase
{
    private bool IsSynthetic => Request.Path.StartsWithSegments("/api/demo");

    [HttpGet("municipalities")]
    public async Task<IActionResult> Municipalities(CancellationToken ct)
    {
        if (!HasOnlyParameters()) return InvalidQuery();
        return Ok(await catalog.MunicipalitiesAsync(IsSynthetic, ct));
    }

    [HttpGet("categories")]
    public async Task<IActionResult> Categories(CancellationToken ct)
    {
        if (!HasOnlyParameters()) return InvalidQuery();
        return Ok(await catalog.CategoriesAsync(IsSynthetic, ct));
    }

    [HttpGet("institutions")]
    public async Task<IActionResult> Institutions(CancellationToken ct)
    {
        if (!HasOnlyParameters("municipalityId", "categoryId")) return InvalidQuery();
        try
        {
            return Ok(await catalog.InstitutionsAsync(IsSynthetic,
                Request.Query["municipalityId"].FirstOrDefault(),
                Request.Query["categoryId"].FirstOrDefault(), ct));
        }
        catch (CatalogQueryException)
        {
            return InvalidQuery();
        }
    }

    [HttpGet("institutions/{id}")]
    public async Task<IActionResult> Institution(string id, CancellationToken ct)
    {
        if (!HasOnlyParameters() || id.Length > 80) return InvalidQuery();
        var institution = await catalog.InstitutionAsync(IsSynthetic, id, ct);
        return institution is null
            ? Problem(statusCode: 404, title: "Instituição não encontrada neste catálogo.")
            : Ok(institution);
    }

    private bool HasOnlyParameters(params string[] allowed) => Request.Query.All(entry =>
        allowed.Contains(entry.Key, StringComparer.Ordinal) && entry.Value.Count == 1 &&
        !string.IsNullOrWhiteSpace(entry.Value[0]) && entry.Value[0]!.Length <= 80);

    private ObjectResult InvalidQuery() => Problem(statusCode: 400,
        title: "Parâmetros inválidos.",
        detail: "Use apenas os identificadores de município e categoria oferecidos pelo catálogo.");
}
