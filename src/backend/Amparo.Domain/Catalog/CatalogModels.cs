namespace Amparo.Domain.Catalog;

public enum PublicationStatus { Draft, Published, Suspended }
public enum ConfirmationStatus { Pending, Confirmed }
public enum ServiceModality { InPerson, Remote, Hybrid }

public sealed record Municipality(string Id, string Name, string State);
public sealed record ServiceCategory(string Id, string Label);
public sealed record SourceReference(
    string Title, string Reference, DateOnly ConsultedOn, string License);
public sealed record ServiceOffering(
    string CategoryId, IReadOnlyList<string> MunicipalityIds, ServiceModality Modality);

public sealed record Institution(
    string Id,
    string Name,
    string MunicipalityId,
    bool IsSynthetic,
    PublicationStatus Status,
    ConfirmationStatus Confirmation,
    DateOnly? ConfirmedOn,
    SourceReference? Source,
    IReadOnlyList<ServiceOffering> Offerings)
{
    public string? PublicAddress { get; init; }

    public bool IsEligible(bool synthetic, DateOnly today, int reviewIntervalDays)
    {
        if (IsSynthetic != synthetic || Status != PublicationStatus.Published ||
            Confirmation != ConfirmationStatus.Confirmed || Source is null ||
            string.IsNullOrWhiteSpace(Source.Title) || string.IsNullOrWhiteSpace(Source.Reference) ||
            string.IsNullOrWhiteSpace(Source.License) || Offerings.Count == 0 ||
            ConfirmedOn is not { } confirmedOn || confirmedOn > today ||
            Source.ConsultedOn > today || Source.ConsultedOn == default)
            return false;

        if (!synthetic && (!Uri.TryCreate(Source.Reference, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps))
            return false;

        // Synthetic records exercise the journey without asserting real-world verification.
        return synthetic || (today.DayNumber - confirmedOn.DayNumber <= reviewIntervalDays &&
            today.DayNumber - Source.ConsultedOn.DayNumber <= reviewIntervalDays);
    }
}

public sealed record CatalogSnapshot(
    int SchemaVersion,
    bool IsSynthetic,
    IReadOnlyList<Municipality> Municipalities,
    IReadOnlyList<ServiceCategory> Categories,
    IReadOnlyList<Institution> Institutions);
