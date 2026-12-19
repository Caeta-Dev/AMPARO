using Amparo.Application.Catalog;
using Amparo.Domain.Catalog;

namespace Amparo.UnitTests;

public sealed class CatalogTests
{
    private static readonly DateOnly Today = new(2026, 12, 16);
    private static Institution Eligible(bool synthetic = false) => new(
        "institution-a", "Instituição de teste", "municipio-a", synthetic,
        PublicationStatus.Published, ConfirmationStatus.Confirmed, Today,
        new("Fonte de teste", "https://example.org/institution", Today, "Fonte sintética de teste"),
        [new("juridico", ["municipio-a"], ServiceModality.InPerson)]);

    [Fact]
    public void ConfirmedPublicInstitutionWithSourceIsEligible() =>
        Assert.True(Eligible().IsEligible(false, Today, 30));

    [Theory]
    [InlineData(PublicationStatus.Draft)]
    [InlineData(PublicationStatus.Suspended)]
    public void UnpublishedInstitutionIsExcluded(PublicationStatus status) =>
        Assert.False((Eligible() with { Status = status }).IsEligible(false, Today, 30));

    [Fact]
    public void MissingSourceIsExcluded() =>
        Assert.False((Eligible() with { Source = null }).IsEligible(false, Today, 30));

    [Fact]
    public void IncompleteSourceIsExcluded()
    {
        var institution = Eligible();
        Assert.False((institution with { Source = institution.Source! with { Reference = "" } })
            .IsEligible(false, Today, 30));
        Assert.False((institution with { Source = institution.Source! with { License = "" } })
            .IsEligible(false, Today, 30));
    }

    [Fact]
    public void InstitutionWithoutOfferingsIsExcluded() =>
        Assert.False((Eligible() with { Offerings = [] }).IsEligible(false, Today, 30));

    [Fact]
    public void UnconfirmedInstitutionIsExcluded() =>
        Assert.False((Eligible() with { Confirmation = ConfirmationStatus.Pending }).IsEligible(false, Today, 30));

    [Theory]
    [InlineData(-31, false)]
    [InlineData(-30, true)]
    [InlineData(1, false)]
    public void ConfirmationMustBeCurrent(int days, bool expected) =>
        Assert.Equal(expected, (Eligible() with { ConfirmedOn = Today.AddDays(days) }).IsEligible(false, Today, 30));

    [Fact]
    public void MissingConfirmationDateIsExcluded() =>
        Assert.False((Eligible() with { ConfirmedOn = null }).IsEligible(false, Today, 30));

    [Theory]
    [InlineData(-31)]
    [InlineData(1)]
    public void SourceDateMustBeCurrent(int days)
    {
        var institution = Eligible();
        institution = institution with { Source = institution.Source! with { ConsultedOn = Today.AddDays(days) } };
        Assert.False(institution.IsEligible(false, Today, 30));
    }

    [Fact]
    public void SyntheticAndPublicRecordsCannotCrossCatalogs()
    {
        Assert.False(Eligible(true).IsEligible(false, Today, 30));
        Assert.False(Eligible(false).IsEligible(true, Today, 30));
    }

    [Fact]
    public void PublicSourceMustUseHttps()
    {
        var institution = Eligible();
        institution = institution with { Source = institution.Source! with { Reference = "docs/catalogo-inicial.md" } };
        Assert.False(institution.IsEligible(false, Today, 30));
    }

    [Fact]
    public void PublicMapLocationRequiresPublicAddressAndValidCoordinates()
    {
        var location = new PublicLocation(-22.9, -43.17,
            new("Geocodificador municipal", "https://example.org/geocoder", Today, "CC BY 4.0"));
        var institution = Eligible() with { PublicAddress = "Endereço público", PublicLocation = location };

        Assert.True(institution.IsEligible(false, Today, 30));
        Assert.False((institution with { PublicAddress = null }).IsEligible(false, Today, 30));
        Assert.False((institution with { PublicLocation = location with { Latitude = 91 } })
            .IsEligible(false, Today, 30));
        Assert.False((Eligible(true) with { PublicAddress = "Endereço público", PublicLocation = location })
            .IsEligible(true, Today, 30));
    }

    [Fact]
    public void ReviewIntervalCanBeConfigured() =>
        Assert.False((Eligible() with { ConfirmedOn = Today.AddDays(-8) }).IsEligible(false, Today, 7));

    [Fact]
    public void SyntheticExamplesRemainAvailableWithoutClaimingRealWorldFreshness()
    {
        var institution = Eligible(true) with { ConfirmedOn = Today.AddDays(-60) };
        Assert.True(institution.IsEligible(true, Today, 30));
    }

    [Fact]
    public async Task MunicipalityAndCategoryMustMatchTheSameOffering()
    {
        var institution = Eligible() with
        {
            Offerings = [
                new("juridico", ["municipio-a"], ServiceModality.InPerson),
                new("qualificacao", ["municipio-b"], ServiceModality.Remote)]
        };
        var result = await Service(institution).InstitutionsAsync(false, "municipio-a", "qualificacao", default);
        Assert.Empty(result.Items);
    }

    [Fact]
    public async Task CoverageUsesServiceScopeInsteadOfInstitutionHeadquarters()
    {
        var institution = Eligible() with
        {
            Offerings = [new("juridico", ["municipio-b"], ServiceModality.Remote)]
        };
        var result = await Service(institution).InstitutionsAsync(false, "municipio-b", "juridico", default);
        Assert.Single(result.Items);
    }

    [Theory]
    [InlineData("unknown", null)]
    [InlineData(null, "unknown")]
    [InlineData("", null)]
    public async Task InvalidSelectionIsRejected(string? municipality, string? category) =>
        await Assert.ThrowsAsync<CatalogQueryException>(() =>
            Service(Eligible()).InstitutionsAsync(false, municipality, category, default));

    [Fact]
    public async Task DetailDoesNotRevealSuspendedInstitution() =>
        Assert.Null(await Service(Eligible() with { Status = PublicationStatus.Suspended })
            .InstitutionAsync(false, "institution-a", default));

    [Fact]
    public async Task ResultsAreStableAndSuspendedRecordsAreExcluded()
    {
        var institution = Eligible();
        var service = Service(institution with { Id = "b" }, institution with { Id = "a" },
            institution with { Id = "c", Status = PublicationStatus.Suspended });
        var result = await service.InstitutionsAsync(false, null, null, default);
        Assert.Equal(new[] { "a", "b" }, result.Items.Select(x => x.Id));
    }

    private static CatalogService Service(params Institution[] institutions) => new(
        new MemoryCatalogRepository(new(1, false,
            [new("municipio-a", "Município de teste A", "RJ"), new("municipio-b", "Município de teste B", "RJ")],
            [new("juridico", "Jurídico"), new("qualificacao", "Qualificação")], institutions)),
        new FixedTimeProvider());

    private sealed class MemoryCatalogRepository(CatalogSnapshot snapshot) : ICatalogRepository
    {
        public Task<CatalogSnapshot> ReadAsync(bool synthetic, CancellationToken cancellationToken) => Task.FromResult(snapshot);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 16, 12, 0, 0, TimeSpan.Zero);
    }
}
