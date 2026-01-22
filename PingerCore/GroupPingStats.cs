using System.Net.NetworkInformation;

namespace PingerCore;

public class GroupPingStats
{
    private readonly Dictionary<string, TargetTimes> _times = new();

    public void Update(string name, long time, IPStatus status, long max)
    {
        if (!_times.TryGetValue(name, out var existing))
        {
            existing = new TargetTimes();
            _times[name] = existing;
        }
        existing.Update(time, status, max);
        Averages = _times.Select(x => x.Value.Average()).ToArray();
        Times = _times.Select(x => x.Value.Last).ToArray();
        InError = _times.Select(x => x.Value.InError).ToArray();
    }

    public long[] Averages { get; private set; } = [];

    public long[] Times { get; private set; } = [];

    public bool[] InError { get; private set; } = [];
}