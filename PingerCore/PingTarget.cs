namespace PingerCore;

public class PingTarget
{
    public string Address { get; }
    public long MaxTimeout { get; }

    public PingTarget(string address, long maxTimeout)
    {
        Address = address;
        MaxTimeout = maxTimeout;
    }
}