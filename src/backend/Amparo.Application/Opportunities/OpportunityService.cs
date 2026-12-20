namespace Amparo.Application.Opportunities;

public sealed record Opportunity(
    string Id,
    string Title,
    string Provider,
    string Description,
    string Modality,
    string Audience,
    string Requirements,
    string EnrollmentStatus,
    DateOnly? EnrollmentDeadline,
    DateOnly ReviewedOn,
    string OfficialUrl,
    string Municipality);

public sealed record OpportunityCatalogResponse(
    IReadOnlyList<Opportunity> OpenEnrollments,
    IReadOnlyList<Opportunity> CatalogsToConsult,
    DateOnly ReferenceDate);

public interface IOpportunityRepository
{
    Task<IReadOnlyList<Opportunity>> ReadAsync(CancellationToken cancellationToken);
}

public sealed class OpportunityService(
    IOpportunityRepository repository, TimeProvider timeProvider, int reviewIntervalDays = 30)
{
    public async Task<OpportunityCatalogResponse> ListAsync(CancellationToken cancellationToken)
    {
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var opportunities = await repository.ReadAsync(cancellationToken);
        var reviewCutoff = today.AddDays(-reviewIntervalDays);
        var reviewed = opportunities.Where(item => item.ReviewedOn >= reviewCutoff && item.ReviewedOn <= today &&
            (item.EnrollmentDeadline is null || item.EnrollmentDeadline >= today) &&
            Uri.TryCreate(item.OfficialUrl, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps)
            .OrderBy(item => item.EnrollmentDeadline ?? DateOnly.MaxValue)
            .ThenBy(item => item.Title, StringComparer.Ordinal)
            .ToArray();

        return new(
            reviewed.Where(item => item.EnrollmentDeadline is not null).ToArray(),
            reviewed.Where(item => item.EnrollmentDeadline is null).ToArray(),
            today);
    }
}
