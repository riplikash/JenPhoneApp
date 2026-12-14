using System.Net;
using System.Net.Sockets;

namespace Jen.Assistant;

public static class StudyRelayDiscovery
{
    public const int HttpPort = 5187;
    public const int DiscoveryPort = 5188;
    public const string HealthMarker = "the-manor-study-relay-v1";
    public const string RequestPrefix = "the-manor-discover-v1:";

    public static bool IsPrivateAddress(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
            address = address.MapToIPv4();
        if (address.AddressFamily != AddressFamily.InterNetwork)
            return false;

        var bytes = address.GetAddressBytes();
        return bytes[0] == 10 || (bytes[0] == 172 && bytes[1] is >= 16 and <= 31)
            || (bytes[0] == 192 && bytes[1] == 168);
    }
}
