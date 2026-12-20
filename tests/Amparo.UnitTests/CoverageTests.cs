using Amparo.Application.Catalog;
using Amparo.Application.Coverage;
using Amparo.Domain.Catalog;
using Amparo.Domain.Coverage;

namespace Amparo.UnitTests;

public sealed class CoverageTests
{
    private static readonly DateOnly Today = new(2026, 12, 17);
    private static Institution Institution(string id, params string[] categories) => new(
        id, "Instituição fictícia de teste", "municipio-a", true,
        PublicationStatus.Published, ConfirmationStatus.Confirmed, Today,
        new("Modelo sintético", "docs/catalogo-inicial.md", Today, "Conteúdo sintético de teste"),
        categories.Select(category => new ServiceOffering(category, ["municipio-a"], ServiceModality.InPerson)).ToArray());

    private static CatalogSnapshot Catalog(params Institution[] institutions) => new(1, true,
        [new("municipio-a", "Município fictício A", "RJ"), new("municipio-b", "Município fictício B", "RJ")],
        [new("juridico", "Jurídico"), new("psicossocial", "Psicossocial"),
            new("qualificacao", "Qualificação"), new("protecao", "Proteção")], institutions);

    private static CoverageResult Calculate(CatalogSnapshot catalog, string[]? categories = null,
        string municipality = "municipio-a", ServiceModality? modality = null) => CoverageEngine.Calculate(
            catalog, true, municipality, categories ?? ["juridico", "psicossocial", "qualificacao"], modality, Today, 30);

    [Fact]
    public void ComplementaryServicesCoverAllCategoriesWithoutCountingDuplicates()
    {
        var result = Calculate(Catalog(Institution("a", "juridico", "psicossocial"),
            Institution("b", "qualificacao"), Institution("c", "juridico")));
        var best = result.Alternatives[0];
        Assert.Equal(new[] { "a", "b" }, best.Institutions.Select(x => x.Id));
        Assert.Equal(3, best.CoveredCategoryIds.Count);
        Assert.Empty(best.MissingCategoryIds);
        Assert.DoesNotContain(result.Alternatives,
            x => x.Institutions.Select(i => i.Id).SequenceEqual(new[] { "a", "c" }));
    }

    [Fact]
    public void RepeatedSelectionsAreNormalizedAndUnrequestedCategoriesAreExcluded()
    {
        var result = Calculate(Catalog(Institution("a", "juridico", "psicossocial")), ["juridico", "juridico"]);
        Assert.Equal(new[] { "juridico" }, result.RequestedCategoryIds);
        var alternative = Assert.Single(result.Alternatives);
        Assert.Equal(new[] { "juridico" }, alternative.CoveredCategoryIds);
        Assert.Equal("juridico", Assert.Single(Assert.Single(alternative.Institutions).Offerings).CategoryId);
    }

    [Fact]
    public void FewerInstitutionsWinsWhenCoverageIsEqual()
    {
        var result = Calculate(Catalog(Institution("a", "juridico"), Institution("b", "psicossocial"),
            Institution("z", "juridico", "psicossocial")), ["juridico", "psicossocial"]);
        Assert.Equal("z", Assert.Single(result.Alternatives[0].Institutions).Id);
    }

    [Fact]
    public void IdentifiersBreakTiesIndependentlyOfInputOrder()
    {
        var a = Institution("a", "juridico");
        var b = Institution("b", "juridico");
        var c = Institution("c", "juridico");
        var first = Calculate(Catalog(c, b, a), ["juridico"]);
        var second = Calculate(Catalog(a, c, b), ["juridico"]);
        var expected = new[] { "a", "b", "c" };
        Assert.Equal(expected, first.Alternatives.Select(Key));
        Assert.Equal(expected, second.Alternatives.Select(Key));
    }

    [Fact]
    public void NoAlternativeContainsMoreThanThreeInstitutions()
    {
        var result = Calculate(Catalog(Institution("a", "juridico"), Institution("b", "psicossocial"),
            Institution("c", "qualificacao"), Institution("d", "protecao")),
            ["juridico", "psicossocial", "qualificacao", "protecao"]);
        Assert.Equal(14, result.Alternatives.Count);
        Assert.All(result.Alternatives, x => Assert.InRange(x.Institutions.Count, 1, 3));
        Assert.All(result.Alternatives, x => Assert.NotEmpty(x.MissingCategoryIds));
        Assert.Equal(3, result.Alternatives[0].CoveredCategoryIds.Count);
        Assert.Equal(result.Alternatives.Count, result.Alternatives.Select(Key).Distinct().Count());
    }

    [Fact]
    public void AlternativesWithSameCoverageKeepOnlyMinimalInstitutionSets()
    {
        var result = Calculate(Catalog(Institution("a", "juridico", "psicossocial"),
            Institution("b", "juridico", "psicossocial"), Institution("c", "juridico")),
            ["juridico", "psicossocial"]);

        Assert.Equal(new[] { "a", "b", "c" }, result.Alternatives.Select(Key));
        Assert.All(result.Alternatives, x => Assert.Single(x.Institutions));
    }

    [Fact]
    public void PartialCoverageListsMissingCategories()
    {
        var best = Assert.Single(Calculate(Catalog(Institution("a", "juridico"))).Alternatives);
        Assert.Equal(new[] { "psicossocial", "qualificacao" }, best.MissingCategoryIds);
    }

    [Fact]
    public void ServicesWithNoRequestedCategoriesProduceNoAlternatives() =>
        Assert.Empty(Calculate(Catalog(Institution("a", "protecao"))).Alternatives);

    [Fact]
    public void SuspendedDraftUnconfirmedAndSourceLessInstitutionsAreExcluded()
    {
        var a = Institution("a", "juridico");
        var result = Calculate(Catalog(
            a with { Status = PublicationStatus.Suspended },
            a with { Id = "b", Status = PublicationStatus.Draft },
            a with { Id = "c", Confirmation = ConfirmationStatus.Pending },
            a with { Id = "d", Source = null }));
        Assert.Empty(result.Alternatives);
    }

    [Fact]
    public void PublicRecordsAreExcludedFromSyntheticPreview() =>
        Assert.Empty(Calculate(Catalog(Institution("a", "juridico") with { IsSynthetic = false })).Alternatives);

    [Fact]
    public void SyntheticRecordsAreExcludedFromPublicPreview()
    {
        var catalog = Catalog(Institution("a", "juridico")) with { IsSynthetic = false };
        var result = CoverageEngine.Calculate(catalog, false, "municipio-a", ["juridico"], null, Today, 30);
        Assert.Empty(result.Alternatives);
    }

    [Fact]
    public void MismatchedCatalogClassificationIsAnError() =>
        Assert.Throws<InvalidOperationException>(() => CoverageEngine.Calculate(Catalog(), false,
            "municipio-a", ["juridico"], null, Today, 30));

    [Fact]
    public void ExpiredPublicConfirmationAndSourceAreExcluded()
    {
        var record = Institution("a", "juridico") with
        {
            IsSynthetic = false,
            Source = new("Fonte sintética de teste", "https://example.org/institution", Today, "Teste")
        };
        var catalog = Catalog(record) with { IsSynthetic = false };
        Assert.Single(CoverageEngine.Calculate(catalog, false, "municipio-a", ["juridico"], null, Today, 30).Alternatives);
        foreach (var expired in new[] {
            record with { ConfirmedOn = Today.AddDays(-31) },
            record with { Source = record.Source! with { ConsultedOn = Today.AddDays(-31) } } })
        {
            var expiredCatalog = catalog with { Institutions = new[] { expired } };
            Assert.Empty(CoverageEngine.Calculate(expiredCatalog, false, "municipio-a", ["juridico"], null, Today, 30).Alternatives);
        }
    }

    [Fact]
    public void GeographyAndModalityMustMatchTheSameOffering()
    {
        var record = Institution("a", "juridico") with { Offerings = [
            new("juridico", ["municipio-a"], ServiceModality.InPerson),
            new("psicossocial", ["municipio-b"], ServiceModality.Remote)] };
        Assert.Empty(Calculate(Catalog(record), modality: ServiceModality.Remote).Alternatives);
        var result = Calculate(Catalog(record), municipality: "municipio-b", modality: ServiceModality.Remote);
        Assert.Equal(new[] { "psicossocial" }, Assert.Single(result.Alternatives).CoveredCategoryIds);
    }

    [Theory]
    [InlineData(ServiceModality.InPerson, true)]
    [InlineData(ServiceModality.Remote, true)]
    [InlineData(ServiceModality.Hybrid, true)]
    public void HybridOfferingMatchesSupportedModalities(ServiceModality modality, bool expected)
    {
        var record = Institution("a", "juridico") with { Offerings = [new("juridico", ["municipio-a"], ServiceModality.Hybrid)] };
        Assert.Equal(expected, Calculate(Catalog(record), modality: modality).Alternatives.Count == 1);
    }

    [Fact]
    public void ExplicitHybridSelectionExcludesInPersonOnlyOfferings() =>
        Assert.Empty(Calculate(Catalog(Institution("a", "juridico")), modality: ServiceModality.Hybrid).Alternatives);

    [Fact]
    public void MunicipalitySelectionUsesServiceScopeRegardlessOfHeadquarters()
    {
        var record = Institution("a", "juridico") with { Offerings = [new("juridico", ["municipio-b"], ServiceModality.Remote)] };
        Assert.Single(Calculate(Catalog(record), municipality: "municipio-b").Alternatives);
    }

    [Theory]
    [InlineData("")]
    [InlineData("unknown")]
    public void InvalidMunicipalityIsRejected(string municipality) =>
        Assert.Throws<CoverageInputException>(() => Calculate(Catalog(), municipality: municipality));

    [Fact]
    public void InvalidAndExcessiveCategorySelectionsAreRejected()
    {
        foreach (var categories in new[] { Array.Empty<string>(), new[] { "unknown" }, new[] { "" }, Enumerable.Repeat("juridico", 33).ToArray() })
            Assert.Throws<CoverageInputException>(() => Calculate(Catalog(), categories));
        Assert.Throws<CoverageInputException>(() => Calculate(Catalog(), modality: (ServiceModality)99));
    }

    [Fact]
    public void CancellationIsObserved()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Assert.Throws<OperationCanceledException>(() => CoverageEngine.Calculate(Catalog(), true,
            "municipio-a", ["juridico"], null, Today, 30, cancellation.Token));
    }

    [Fact]
    public async Task EmptyCatalogReturnsAllRequestedCategoriesAsGaps()
    {
        var service = new CoverageService(new MemoryCatalog(Catalog()), new FixedTimeProvider());
        var response = await service.PreviewAsync(true, new("municipio-a", ["juridico", "qualificacao", "juridico"], null), default);
        Assert.Empty(response.Alternatives);
        Assert.Empty(response.CoveredCategoryIds);
        Assert.Equal(new[] { "juridico", "qualificacao" }, response.MissingCategoryIds);
        Assert.Equal(2, response.RequestedCount);
        Assert.Equal(Today, response.ReferenceDate);
        Assert.Equal(CatalogService.DemoLabel, response.DemonstrationLabel);
    }

    private static string Key(CoverageAlternative alternative) => string.Join("+", alternative.Institutions.Select(x => x.Id));
    private sealed class MemoryCatalog(CatalogSnapshot catalog) : ICatalogRepository
    {
        public Task<CatalogSnapshot> ReadAsync(bool synthetic, CancellationToken cancellationToken) => Task.FromResult(catalog);
    }
    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 17, 12, 0, 0, TimeSpan.Zero);
    }
}
