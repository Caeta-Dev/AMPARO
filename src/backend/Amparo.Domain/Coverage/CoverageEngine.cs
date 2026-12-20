using Amparo.Domain.Catalog;

namespace Amparo.Domain.Coverage;

public sealed class CoverageInputException : Exception
{
    public CoverageInputException() : base("Seleção de cobertura inválida.") { }
}

public sealed record CoverageAlternative(
    IReadOnlyList<Institution> Institutions,
    IReadOnlyList<string> CoveredCategoryIds,
    IReadOnlyList<string> MissingCategoryIds);

public sealed record CoverageResult(
    IReadOnlyList<string> RequestedCategoryIds,
    IReadOnlyList<CoverageAlternative> Alternatives);

public static class CoverageEngine
{
    public const int MaxInstitutionsPerAlternative = 3;
    public const int MaxCategorySelections = 32;

    public static CoverageResult Calculate(
        CatalogSnapshot catalog, bool synthetic, string municipalityId,
        IReadOnlyList<string> categoryIds, ServiceModality? modality,
        DateOnly today, int reviewIntervalDays, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (catalog.IsSynthetic != synthetic)
            throw new InvalidOperationException("Classificação do catálogo incompatível.");
        if (string.IsNullOrWhiteSpace(municipalityId) || municipalityId.Length > 80 ||
            !catalog.Municipalities.Any(x => x.Id == municipalityId) ||
            categoryIds.Count is < 1 or > MaxCategorySelections ||
            categoryIds.Any(id => string.IsNullOrWhiteSpace(id) || id.Length > 80 ||
                !catalog.Categories.Any(x => x.Id == id)) ||
            (modality.HasValue && !Enum.IsDefined(modality.Value)))
            throw new CoverageInputException();

        var requested = categoryIds.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        var candidates = catalog.Institutions
            .Where(x => x.IsEligible(synthetic, today, reviewIntervalDays))
            .Select(x =>
            {
                var offerings = x.Offerings.Where(o => o.MunicipalityIds.Contains(municipalityId) &&
                    MatchesModality(o.Modality, modality) && requested.Contains(o.CategoryId, StringComparer.Ordinal)).ToArray();
                return new Candidate(x with { Offerings = offerings },
                    offerings.Select(o => o.CategoryId).ToHashSet(StringComparer.Ordinal));
            })
            .Where(x => x.CategoryIds.Count > 0)
            .OrderBy(x => x.Institution.Id, StringComparer.Ordinal).ToArray();

        var alternatives = new List<CoverageAlternative>();
        var selected = new List<Candidate>(MaxInstitutionsPerAlternative);
        Visit(0);
        alternatives.Sort(CompareAlternatives);
        return new(requested, RemoveRedundantAlternatives(alternatives));

        void Visit(int start)
        {
            cancellationToken.ThrowIfCancellationRequested();
            for (var index = start; index < candidates.Length; index++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                selected.Add(candidates[index]);
                var union = selected.SelectMany(x => x.CategoryIds).ToHashSet(StringComparer.Ordinal);
                alternatives.Add(new(selected.Select(x => x.Institution).ToArray(),
                    requested.Where(union.Contains).ToArray(), requested.Where(id => !union.Contains(id)).ToArray()));
                if (selected.Count < MaxInstitutionsPerAlternative)
                    Visit(index + 1);
                selected.RemoveAt(selected.Count - 1);
            }
        }
    }

    private static bool MatchesModality(ServiceModality actual, ServiceModality? requested) =>
        requested is null || actual == requested ||
        (actual == ServiceModality.Hybrid && requested is ServiceModality.InPerson or ServiceModality.Remote);

    private static int CompareAlternatives(CoverageAlternative left, CoverageAlternative right)
    {
        var comparison = right.CoveredCategoryIds.Count.CompareTo(left.CoveredCategoryIds.Count);
        if (comparison != 0) return comparison;
        comparison = left.Institutions.Count.CompareTo(right.Institutions.Count);
        if (comparison != 0) return comparison;
        for (var index = 0; index < left.Institutions.Count; index++)
        {
            comparison = StringComparer.Ordinal.Compare(left.Institutions[index].Id, right.Institutions[index].Id);
            if (comparison != 0) return comparison;
        }
        return 0;
    }

    private static CoverageAlternative[] RemoveRedundantAlternatives(List<CoverageAlternative> alternatives)
    {
        var minimalInstitutionCounts = new Dictionary<string, int>(StringComparer.Ordinal);
        var result = new List<CoverageAlternative>();
        foreach (var alternative in alternatives)
        {
            var coverageKey = string.Join("\0", alternative.CoveredCategoryIds);
            if (!minimalInstitutionCounts.TryGetValue(coverageKey, out var minimumCount))
            {
                minimalInstitutionCounts.Add(coverageKey, alternative.Institutions.Count);
                result.Add(alternative);
            }
            else if (alternative.Institutions.Count == minimumCount)
            {
                result.Add(alternative);
            }
        }

        return result.ToArray();
    }

    private sealed record Candidate(Institution Institution, HashSet<string> CategoryIds);
}
