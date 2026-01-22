using System.Net.NetworkInformation;

namespace PingerCore;

public class TargetTimes
{
    private readonly List<long> _times = new(10);

    public void Update(long time, IPStatus status, long max)
    {
        if (_times.Count == 10)
            _times.RemoveAt(0);
        _times.Add(time);
        Status = status;
        InError = status != IPStatus.Success || time > max;
    }

    public bool InError { get; private set; }

    public IPStatus Status { get; private set; }

    public long Average()
    {
        return (long)_times.Average();
    }

    public long Last => _times.Last();
}