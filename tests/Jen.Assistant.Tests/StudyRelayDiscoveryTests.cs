using System.Net;
using Xunit;

namespace Jen.Assistant.Tests;

public sealed class StudyRelayDiscoveryTests
{
    [Theory]
    [InlineData("10.0.0.1", true)]
    [InlineData("172.31.0.1", true)]
    [InlineData("172.32.0.1", false)]
    [InlineData("192.168.0.1", true)]
    [InlineData("::ffff:192.168.0.1", true)]
    [InlineData("127.0.0.1", false)]
    [InlineData("2001:db8::1", false)]
    public void IsPrivateAddress_ForDiscovery_RecognizesPrivateIPv4Only(string address, bool expected)
    {
        Assert.Equal(expected, StudyRelayDiscovery.IsPrivateAddress(IPAddress.Parse(address)));
    }
}
