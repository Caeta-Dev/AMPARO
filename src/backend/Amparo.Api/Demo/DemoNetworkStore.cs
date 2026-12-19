using System.Collections.Concurrent;

namespace Amparo.Api.Demo;

public sealed record DemoNetworkRecord(string Id, string TemplateId, string Label, string SupportType, string Status);

public sealed class DemoNetworkStore
{
    private static readonly IReadOnlyDictionary<string, (string Label, string Support)> Templates =
        new Dictionary<string, (string, string)>(StringComparer.Ordinal)
        {
            ["apoio-comunitario"] = ("Apoio comunitário fictício", "Acolhimento comunitário"),
            ["orientacao-direitos"] = ("Orientação sobre direitos fictícia", "Orientação sobre direitos"),
            ["rede-autonomia"] = ("Rede de autonomia fictícia", "Apoio à autonomia")
        };

    private readonly ConcurrentDictionary<string, List<DemoNetworkRecord>> _sessions = new(StringComparer.Ordinal);

    public IReadOnlyList<DemoNetworkRecord> TemplatesView => Templates
        .Select(item => new DemoNetworkRecord(item.Key, item.Key, item.Value.Label, item.Value.Support, "Template"))
        .ToArray();

    public IReadOnlyList<DemoNetworkRecord> List(string sessionId) =>
        _sessions.TryGetValue(sessionId, out var records) ? records.ToArray() : [];

    public DemoNetworkRecord? Submit(string sessionId, string templateId)
    {
        if (!Templates.TryGetValue(templateId, out var template)) return null;
        var records = _sessions.GetOrAdd(sessionId, _ => []);
        lock (records)
        {
            if (records.Count >= 3) return null;
            var record = new DemoNetworkRecord(Guid.NewGuid().ToString("N"), templateId,
                template.Label, template.Support, "Pending");
            records.Add(record);
            return record;
        }
    }

    public bool Decide(string sessionId, string id, string decision)
    {
        if (decision is not ("Approved" or "Rejected" or "Suspended")) return false;
        if (!_sessions.TryGetValue(sessionId, out var records)) return false;
        lock (records)
        {
            var index = records.FindIndex(record => record.Id == id && record.Status == "Pending");
            if (index < 0) return false;
            records[index] = records[index] with { Status = decision };
            return true;
        }
    }
}
