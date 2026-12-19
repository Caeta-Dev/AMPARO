using Amparo.Domain.Catalog;

namespace Amparo.Application.Catalog;

public interface ICatalogRepository
{
    Task<CatalogSnapshot> ReadAsync(bool synthetic, CancellationToken cancellationToken);
}

public sealed class CatalogQueryException : Exception
{
    public CatalogQueryException() : base("Selecione município e categoria válidos do catálogo.") { }
}

public sealed record InstitutionDto(
    string Id, string Name, string MunicipalityId, bool IsSynthetic, string? DemonstrationLabel,
    string Status, string Confirmation, SourceReferenceDto Source,
    IReadOnlyList<OfferingDto> Offerings, string AvailabilityNotice, string? PublicAddress,
    PublicLocationDto? PublicLocation);
public sealed record PublicLocationDto(double Latitude, double Longitude, SourceReferenceDto Source);
public sealed record SourceReferenceDto(string Title, string Reference, DateOnly ConsultedOn, string License);
public sealed record MunicipalityDto(string Id, string Name, string State);
public sealed record ServiceCategoryDto(string Id, string Label);
public sealed record OfferingDto(string CategoryId, IReadOnlyList<string> MunicipalityIds, string Modality);
public sealed record CatalogResponse<T>(bool IsSynthetic, string? DemonstrationLabel, IReadOnlyList<T> Items);

public sealed class CatalogService(ICatalogRepository repository, TimeProvider timeProvider, int reviewIntervalDays = 30)
{
    public const string DemoLabel = "Dado fictício — demonstração";
    public const string AvailabilityNotice = "Horários, disponibilidade e condições devem ser confirmados no canal oficial. A cobertura do catálogo não garante atendimento.";

    public async Task<CatalogResponse<MunicipalityDto>> MunicipalitiesAsync(bool synthetic, CancellationToken ct)
    {
        var catalog = await repository.ReadAsync(synthetic, ct);
        return Response<MunicipalityDto>(synthetic, catalog.Municipalities.OrderBy(x => x.Id, StringComparer.Ordinal)
            .Select(x => new MunicipalityDto(x.Id, x.Name, x.State)).ToArray());
    }

    public async Task<CatalogResponse<ServiceCategoryDto>> CategoriesAsync(bool synthetic, CancellationToken ct)
    {
        var catalog = await repository.ReadAsync(synthetic, ct);
        return Response<ServiceCategoryDto>(synthetic, catalog.Categories.OrderBy(x => x.Id, StringComparer.Ordinal)
            .Select(x => new ServiceCategoryDto(x.Id, x.Label)).ToArray());
    }

    public async Task<CatalogResponse<InstitutionDto>> InstitutionsAsync(
        bool synthetic, string? municipalityId, string? categoryId, CancellationToken ct)
    {
        var catalog = await repository.ReadAsync(synthetic, ct);
        if ((municipalityId is not null && !catalog.Municipalities.Any(x => x.Id == municipalityId)) ||
            (categoryId is not null && !catalog.Categories.Any(x => x.Id == categoryId)))
            throw new CatalogQueryException();

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var items = catalog.Institutions
            .Where(x => x.IsEligible(synthetic, today, reviewIntervalDays))
            .Where(x => x.Offerings.Any(o =>
                (municipalityId is null || o.MunicipalityIds.Contains(municipalityId)) &&
                (categoryId is null || o.CategoryId == categoryId)))
            .OrderBy(x => x.Id, StringComparer.Ordinal)
            .Select(ToDto).ToArray();
        return Response<InstitutionDto>(synthetic, items);
    }

    public async Task<InstitutionDto?> InstitutionAsync(bool synthetic, string id, CancellationToken ct)
    {
        var result = await InstitutionsAsync(synthetic, null, null, ct);
        return result.Items.SingleOrDefault(x => x.Id == id);
    }

    private static CatalogResponse<T> Response<T>(bool synthetic, IReadOnlyList<T> items) =>
        new(synthetic, synthetic ? DemoLabel : null, items);

    internal static InstitutionDto ToDto(Institution institution) => new(
        institution.Id, institution.Name, institution.MunicipalityId, institution.IsSynthetic,
        institution.IsSynthetic ? DemoLabel : null, institution.Status.ToString(), institution.Confirmation.ToString(),
        new(institution.Source!.Title, institution.Source.Reference, institution.Source.ConsultedOn, institution.Source.License),
        institution.Offerings.Select(x => new OfferingDto(x.CategoryId, x.MunicipalityIds.ToArray(), x.Modality.ToString())).ToArray(),
        institution.IsSynthetic ? "Demonstração fictícia, sem atendimento ou contato real." : AvailabilityNotice,
        institution.IsSynthetic ? null : institution.PublicAddress,
        institution.IsSynthetic || institution.PublicLocation is null ? null : new(
            institution.PublicLocation.Latitude, institution.PublicLocation.Longitude,
            new(institution.PublicLocation.Source.Title, institution.PublicLocation.Source.Reference,
                institution.PublicLocation.Source.ConsultedOn, institution.PublicLocation.Source.License)));
}
