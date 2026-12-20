using System.Text.Json;
using Amparo.Application.Opportunities;

namespace Amparo.Infrastructure.Opportunities;

public sealed class JsonOpportunityRepository : IOpportunityRepository
{
    public async Task<IReadOnlyList<Opportunity>> ReadAsync(CancellationToken cancellationToken)
    {
        var assembly = typeof(JsonOpportunityRepository).Assembly;
        var resource = assembly.GetManifestResourceNames()
            .Single(name => name.EndsWith("Opportunities.Data.public.json", StringComparison.Ordinal));
        await using var stream = assembly.GetManifestResourceStream(resource)
            ?? throw new InvalidOperationException("Catálogo de oportunidades indisponível.");
        return await JsonSerializer.DeserializeAsync<List<Opportunity>>(stream,
            new JsonSerializerOptions(JsonSerializerDefaults.Web), cancellationToken)
            ?? throw new InvalidOperationException("Catálogo de oportunidades inválido.");
    }
}
