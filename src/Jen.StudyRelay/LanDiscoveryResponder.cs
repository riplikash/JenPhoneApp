using System.Net;
using System.Net.Sockets;
using System.Text;
using Jen.Assistant;

namespace Jen.StudyRelay;

internal sealed class LanDiscoveryResponder(ILogger<LanDiscoveryResponder> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            using var listener = new UdpClient(StudyRelayDiscovery.DiscoveryPort);
            while (!stoppingToken.IsCancellationRequested)
            {
                var query = await listener.ReceiveAsync(stoppingToken);
                if (!StudyRelayDiscovery.IsPrivateAddress(query.RemoteEndPoint.Address) ||
                    query.Buffer.Length != StudyRelayDiscovery.RequestPrefix.Length + 32)
                    continue;

                var message = Encoding.ASCII.GetString(query.Buffer);
                if (message.StartsWith(StudyRelayDiscovery.RequestPrefix, StringComparison.Ordinal) &&
                    Guid.TryParseExact(message[StudyRelayDiscovery.RequestPrefix.Length..], "N", out _))
                    await listener.SendAsync(query.Buffer.AsMemory(), query.RemoteEndPoint, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
        catch (SocketException exception)
        {
            logger.LogWarning(exception, "Study relay discovery is unavailable on UDP port {Port}.",
                StudyRelayDiscovery.DiscoveryPort);
        }
    }
}
