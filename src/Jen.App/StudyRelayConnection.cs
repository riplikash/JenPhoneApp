using System.Net;
using System.Net.Sockets;
using System.Text;
using Jen.Assistant;

namespace Jen.App;

internal sealed class StudyRelayConnection(HttpClient http)
{
    private static readonly Uri Loopback = RelayAddress(IPAddress.Loopback);
    private Uri? previous;

    public async Task<Uri?> FindAsync()
    {
        if (previous is { } saved && await IsRelayAsync(saved, TimeSpan.FromSeconds(1)))
            return saved;

        previous = null;
        if (await IsRelayAsync(Loopback, TimeSpan.FromMilliseconds(700)))
            return previous = Loopback;

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
        var token = timeout.Token;
        try
        {
            using var broadcast = new UdpClient(AddressFamily.InterNetwork) { EnableBroadcast = true };
            var request = Encoding.ASCII.GetBytes(StudyRelayDiscovery.RequestPrefix + Guid.NewGuid().ToString("N"));
            await broadcast.SendAsync(request.AsMemory(),
                new IPEndPoint(IPAddress.Broadcast, StudyRelayDiscovery.DiscoveryPort), token);

            while (true)
            {
                var response = await broadcast.ReceiveAsync(token);
                if (response.RemoteEndPoint.Port != StudyRelayDiscovery.DiscoveryPort ||
                    !StudyRelayDiscovery.IsPrivateAddress(response.RemoteEndPoint.Address) ||
                    !response.Buffer.AsSpan().SequenceEqual(request))
                    continue;

                var address = RelayAddress(response.RemoteEndPoint.Address);
                if (await IsRelayAsync(address, TimeSpan.FromSeconds(1), token))
                    return previous = address;
            }
        }
        catch (Exception exception) when (exception is SocketException or OperationCanceledException)
        {
            return null;
        }
    }

    private async Task<bool> IsRelayAsync(Uri address, TimeSpan duration, CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(duration);
        try
        {
            using var response = await http.GetAsync(new Uri(address, "health"),
                HttpCompletionOption.ResponseHeadersRead, timeout.Token);
            return response.IsSuccessStatusCode && response.Content.Headers.ContentLength == StudyRelayDiscovery.HealthMarker.Length &&
                await response.Content.ReadAsStringAsync(timeout.Token) == StudyRelayDiscovery.HealthMarker;
        }
        catch (Exception exception) when (exception is HttpRequestException or OperationCanceledException)
        {
            return false;
        }
    }

    private static Uri RelayAddress(IPAddress address) =>
        new UriBuilder("http", address.ToString(), StudyRelayDiscovery.HttpPort, "study/").Uri;
}
