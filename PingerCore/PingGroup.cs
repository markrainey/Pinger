using System.Net.NetworkInformation;
using System.Text;

namespace PingerCore;

public class PingGroup
{
    private static readonly byte[] Buffer = Encoding.ASCII.GetBytes(new string('a', 32));
    private const int IpTimeout = 500;
    
    private readonly List<PingTarget> _targets = [];
    private readonly GroupPingStats _stats = new();
    private readonly Ping _pingSender = new();
    private readonly PingOptions _options = new() { DontFragment = true };


    public PingGroup(PingConfig config)
    {
        foreach (var entry in config.Entries) 
            _targets.Add(new PingTarget(entry.Address, entry.Timeout));
    }
    
    public GroupPingStats Ping()
    {
        foreach (var target in _targets)
        {
            try
            {
                var reply = _pingSender.Send(target.Address, IpTimeout, Buffer, _options);
                _stats.Update(target.Address, reply.RoundtripTime, reply.Status, target.MaxTimeout);
            }
            catch (PingException e)
            {
                _stats.Update(target.Address, IpTimeout, IPStatus.TimedOut, target.MaxTimeout);
                Console.WriteLine($"Timed out {e?.InnerException?.Message}");
            }
            
        }
        return _stats;
    }

    public PingTarget[] Targets => _targets.ToArray();
}