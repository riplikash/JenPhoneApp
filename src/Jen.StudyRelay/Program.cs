using System.Net;
using System.Text.Json;
using Jen.Assistant;
using Jen.StudyRelay;

var demo = args.Contains("--demo", StringComparer.Ordinal);
var lan = args.Contains("--lan", StringComparer.Ordinal);
var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
if (!demo && string.IsNullOrWhiteSpace(apiKey))
{
    apiKey = ApiKeyPrompt.Read();
    if (string.IsNullOrWhiteSpace(apiKey))
    {
        Console.Error.WriteLine("The relay needs an OpenAI API key. Start it in a local terminal to enter the key privately.");
        return;
    }
}

var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
var builder = WebApplication.CreateBuilder();
builder.WebHost.ConfigureKestrel(options =>
{
    if (lan)
        options.ListenAnyIP(StudyRelayDiscovery.HttpPort);
    else
        options.ListenLocalhost(StudyRelayDiscovery.HttpPort);
    options.Limits.MaxRequestBodySize = 1_100_000;
});
if (lan)
    builder.Services.AddHostedService<LanDiscoveryResponder>();
if (demo)
    builder.Services.AddSingleton<IStudyReplyStream, DemoReplyStream>();
else
    builder.Services.AddSingleton<IStudyReplyStream>(_ => new OpenAiReplyStream(new HttpClient(), apiKey!,
        Environment.GetEnvironmentVariable("MANOR_OPENAI_MODEL") ?? "gpt-5.4-mini"));

var app = builder.Build();
app.Use(async (context, next) =>
{
    var address = context.Connection.RemoteIpAddress;
    if (address is null || (!IPAddress.IsLoopback(address) && !StudyRelayDiscovery.IsPrivateAddress(address)))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }
    await next(context);
});

app.MapGet("/study/health", (HttpContext context) =>
{
    context.Response.Headers.CacheControl = "no-store";
    return Results.Text(StudyRelayDiscovery.HealthMarker);
});

app.MapPost("/study/reply", async (HttpContext context, IStudyReplyStream provider) =>
{
    var cancellation = context.RequestAborted;
    StudyReplyRequest? request;
    try
    {
        var body = await context.Request.ReadFromJsonAsync<JsonElement>(json, cancellation);
        request = body.ValueKind == JsonValueKind.Array
            ? new(body.Deserialize<StudyMessage[]>(json) ?? [], CompanionPersonality.Default, CompanionRoom.Study)
            : body.Deserialize<StudyReplyRequest>(json);
    }
    catch (JsonException)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    if (request is not { History: { } history, Personality: { } personality }
        || !Enum.IsDefined(request.Room) || !StudyReplyRequest.IsValidModel(request.Model)
        || string.IsNullOrWhiteSpace(personality.Name) || personality.Name.Length > 80
        || string.IsNullOrWhiteSpace(personality.Description) || personality.Description.Length > StudyReplyRequest.PersonalityLimit
        || history.Count < 1 || history.Count > StudyConversation.ContextTurns * 2 + 1
        || history.Count % 2 == 0 || history.Where((message, index) =>
            message is null || message.Role != (index % 2 == 0 ? "user" : "assistant")
            || string.IsNullOrWhiteSpace(message.Text) || message.Text.Length > StudyConversation.MessageLimit).Any())
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    var response = context.Response;
    response.ContentType = "application/x-ndjson";
    response.Headers.CacheControl = "no-store";
    try
    {
        await foreach (var chunk in provider.ReplyAsync(request, cancellation))
            await WriteEventAsync(new(Delta: chunk));
        await WriteEventAsync(new(Done: true));
    }
    catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
    catch (StudyReplyException exception)
    {
        if (!cancellation.IsCancellationRequested)
            await WriteEventAsync(new(Error: exception.Message));
    }
    catch (Exception exception) when (exception is HttpRequestException or IOException or JsonException
        or OperationCanceledException)
    {
        if (!cancellation.IsCancellationRequested)
            await WriteEventAsync(new(Error: "The OpenAI connection was interrupted. Try again."));
    }

    async Task WriteEventAsync(StudyReplyEvent replyEvent)
    {
        await response.WriteAsync(JsonSerializer.Serialize(replyEvent, json) + "\n", cancellation);
        await response.Body.FlushAsync(cancellation);
    }
});

Console.WriteLine($"Study relay{(demo ? " (demo)" : "")} ready for {(lan ? "home network discovery" : "the ADB tunnel")}.");
await app.RunAsync();
