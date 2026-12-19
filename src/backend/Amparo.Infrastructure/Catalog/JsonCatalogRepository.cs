using System.Text.Json;
using System.Text.Json.Serialization;
using Amparo.Application.Catalog;
using Amparo.Domain.Catalog;

namespace Amparo.Infrastructure.Catalog;

public sealed class JsonCatalogRepository : ICatalogRepository
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    public async Task<CatalogSnapshot> ReadAsync(bool synthetic, CancellationToken cancellationToken)
    {
        var name = synthetic ? "demo.json" : "public.json";
        await using var stream = typeof(JsonCatalogRepository).Assembly.GetManifestResourceStream(
            $"Amparo.Infrastructure.Catalog.Data.{name}")
            ?? throw new InvalidDataException("Catálogo indisponível.");
        var catalog = await JsonSerializer.DeserializeAsync<CatalogSnapshot>(stream, Options, cancellationToken)
            ?? throw new InvalidDataException("Catálogo inválido.");
        Validate(catalog, synthetic);
        return catalog;
    }

    private static void Validate(CatalogSnapshot catalog, bool synthetic)
    {
        var municipalities = catalog.Municipalities.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        var categories = catalog.Categories.Select(x => x.Id).ToHashSet(StringComparer.Ordinal);
        if (catalog.SchemaVersion != 1 || catalog.IsSynthetic != synthetic ||
            municipalities.Count != catalog.Municipalities.Count ||
            categories.Count != catalog.Categories.Count ||
            catalog.Institutions.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count() != catalog.Institutions.Count ||
            catalog.Municipalities.Any(x => string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Name) || x.State.Length != 2) ||
            catalog.Categories.Any(x => string.IsNullOrWhiteSpace(x.Id) || string.IsNullOrWhiteSpace(x.Label)) ||
            catalog.Institutions.Any(x => x.IsSynthetic != synthetic || string.IsNullOrWhiteSpace(x.Id) ||
                string.IsNullOrWhiteSpace(x.Name) || !municipalities.Contains(x.MunicipalityId) ||
                x.Offerings.Any(o => !categories.Contains(o.CategoryId) || o.MunicipalityIds.Count == 0 ||
                    o.MunicipalityIds.Any(id => !municipalities.Contains(id)))))
            throw new InvalidDataException("Catálogo inválido.");
    }
}
