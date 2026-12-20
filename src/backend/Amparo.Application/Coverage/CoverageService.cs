using Amparo.Application.Catalog;
using Amparo.Domain.Catalog;
using Amparo.Domain.Coverage;

namespace Amparo.Application.Coverage;

public sealed record CoverageRequest(string MunicipalityId, IReadOnlyList<string> CategoryIds, ServiceModality? Modality);
public sealed record CoverageAlternativeDto(
    bool IsSynthetic, string? DemonstrationLabel, IReadOnlyList<InstitutionDto> Institutions,
    IReadOnlyList<string> CoveredCategoryIds, IReadOnlyList<string> MissingCategoryIds, int CoveredCount);
public sealed record CoveragePreviewDto(
    bool IsSynthetic, string? DemonstrationLabel, string MunicipalityId, DateOnly ReferenceDate,
    string? Modality, IReadOnlyList<string> RequestedCategoryIds, int RequestedCount,
    IReadOnlyList<string> CoveredCategoryIds, IReadOnlyList<string> MissingCategoryIds,
    IReadOnlyList<CoverageAlternativeDto> Alternatives, string Criteria, string Notice);

public sealed class CoverageService(ICatalogRepository repository, TimeProvider timeProvider, int reviewIntervalDays = 30)
{
    public async Task<CoveragePreviewDto> PreviewAsync(bool synthetic, CoverageRequest request, CancellationToken ct)
    {
        var catalog = await repository.ReadAsync(synthetic, ct);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var result = CoverageEngine.Calculate(catalog, synthetic, request.MunicipalityId,
            request.CategoryIds, request.Modality, today, reviewIntervalDays, ct);
        var alternatives = result.Alternatives.Select(x => new CoverageAlternativeDto(
            synthetic, synthetic ? CatalogService.DemoLabel : null,
            x.Institutions.Select(CatalogService.ToDto).ToArray(),
            x.CoveredCategoryIds, x.MissingCategoryIds, x.CoveredCategoryIds.Count)).ToArray();
        var first = alternatives.FirstOrDefault();
        return new(synthetic, synthetic ? CatalogService.DemoLabel : null,
            request.MunicipalityId, today, request.Modality?.ToString(), result.RequestedCategoryIds,
            result.RequestedCategoryIds.Count, first?.CoveredCategoryIds ?? Array.Empty<string>(),
            first?.MissingCategoryIds ?? result.RequestedCategoryIds, alternatives,
            "Maior cobertura temática, menor quantidade de instituições e desempate por identificador. Combinações que não ampliam a cobertura são omitidas; empates mínimos são preservados. Até três instituições por alternativa.",
            synthetic
                ? "Dado fictício — demonstração. As lacunas se referem apenas ao catálogo deste exemplo. Não há atendimento ou contato real."
                : "Cobertura temática no catálogo, sem garantia de vaga, atendimento ou proteção. Confirme disponibilidade e condições com a instituição. Lacunas no catálogo não indicam inexistência de serviços.");
    }
}
