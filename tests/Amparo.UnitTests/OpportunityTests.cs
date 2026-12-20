using Amparo.Application.Opportunities;

namespace Amparo.UnitTests;

public sealed class OpportunityTests
{
    private static readonly DateOnly Today = new(2026, 12, 20);

    [Fact]
    public async Task ListIncludesDeadlineOnReferenceDateAndExcludesExpiredDeadline()
    {
        var repository = new MemoryOpportunityRepository(
            CreateOpportunity("today", deadline: Today),
            CreateOpportunity("expired", deadline: Today.AddDays(-1)));
        var service = CreateService(repository);

        var response = await service.ListAsync(default);

        Assert.Equal(Today, response.ReferenceDate);
        Assert.Equal("today", Assert.Single(response.OpenEnrollments).Id);
        Assert.Empty(response.CatalogsToConsult);
    }

    [Fact]
    public async Task ListIncludesReviewAtCutoffAndExcludesStaleOrFutureReview()
    {
        var cutoff = Today.AddDays(-30);
        var repository = new MemoryOpportunityRepository(
            CreateOpportunity("cutoff", reviewedOn: cutoff),
            CreateOpportunity("stale", reviewedOn: cutoff.AddDays(-1)),
            CreateOpportunity("future", reviewedOn: Today.AddDays(1)));
        var service = CreateService(repository);

        var response = await service.ListAsync(default);

        Assert.Equal("cutoff", Assert.Single(response.CatalogsToConsult).Id);
        Assert.Empty(response.OpenEnrollments);
    }

    [Fact]
    public async Task ListSeparatesProgramsWithoutDeadlineFromDatedEnrollments()
    {
        var repository = new MemoryOpportunityRepository(
            CreateOpportunity("next-class", deadline: null),
            CreateOpportunity("enrollment", deadline: Today.AddDays(5)));
        var service = CreateService(repository);

        var response = await service.ListAsync(default);

        Assert.Equal("enrollment", Assert.Single(response.OpenEnrollments).Id);
        Assert.Equal("next-class", Assert.Single(response.CatalogsToConsult).Id);
    }

    [Fact]
    public async Task ListRejectsNonHttpsAndInvalidOfficialUrls()
    {
        var repository = new MemoryOpportunityRepository(
            CreateOpportunity("https", deadline: Today.AddDays(1),
                officialUrl: "https://example.org/program"),
            CreateOpportunity("http", officialUrl: "http://example.org/program"),
            CreateOpportunity("relative", officialUrl: "/program"));
        var service = CreateService(repository);

        var response = await service.ListAsync(default);

        Assert.Equal("https", Assert.Single(response.OpenEnrollments).Id);
        Assert.Empty(response.CatalogsToConsult);
    }

    [Fact]
    public async Task ListOrdersByDeadlineThenTitle()
    {
        var repository = new MemoryOpportunityRepository(
            CreateOpportunity("later", title: "A", deadline: Today.AddDays(2)),
            CreateOpportunity("same-day-z", title: "Z", deadline: Today.AddDays(1)),
            CreateOpportunity("same-day-a", title: "A", deadline: Today.AddDays(1)));
        var service = CreateService(repository);

        var response = await service.ListAsync(default);

        Assert.Equal(new[] { "same-day-a", "same-day-z", "later" },
            response.OpenEnrollments.Select(item => item.Id));
    }

    private static OpportunityService CreateService(IOpportunityRepository repository) =>
        new(repository, new FixedTimeProvider());

    private static Opportunity CreateOpportunity(
        string id,
        string? title = null,
        DateOnly? deadline = null,
        DateOnly? reviewedOn = null,
        string officialUrl = "https://example.org/program") =>
        new(id, title ?? id, "Instituição pública", "Descrição informativa", "Remota",
            "Público definido no edital", "Requisitos definidos no edital",
            deadline is null ? "Consulte próximas turmas" : "Inscrições abertas",
            deadline, reviewedOn ?? Today, officialUrl, "Rio de Janeiro");

    private sealed class MemoryOpportunityRepository(params Opportunity[] opportunities)
        : IOpportunityRepository
    {
        public Task<IReadOnlyList<Opportunity>> ReadAsync(CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Opportunity>>(opportunities);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() =>
            new(2026, 12, 20, 12, 0, 0, TimeSpan.Zero);
    }
}
