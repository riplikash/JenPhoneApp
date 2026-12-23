using System.Reflection;
using Jen.Animation.Sprites;
using Jen.Assistant;
using Jen.Workshop;
using Jen.Knowledge;
using Microsoft.Extensions.DependencyInjection;

namespace Jen.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<IReadOnlyList<CompanionOption>>(_ => LoadCompanions());
        builder.Services.AddSingleton<PlaybackLifecycle>();
        builder.Services.AddSingleton<CompanionPersonalitySettings>();
        builder.Services.AddSingleton<IStudyChatStore>(_ =>
            new JsonStudyChatStore(Path.Combine(FileSystem.AppDataDirectory, "study-chats.json")));
        builder.Services.AddSingleton<StudyChats>();
        builder.Services.AddSingleton<OpenAiCredentials>();
        builder.Services.AddSingleton<IStudyReplyStream, PhoneOpenAiReplyStream>();
        builder.Services.AddSingleton<ITarotInterpreter, TarotInterpreter>();
        builder.Services.AddSingleton(_ => new SigilGrimoireArchive(Path.Combine(FileSystem.AppDataDirectory, "sigils", "grimoire.zip")));
        builder.Services.AddSingleton(_ => new LocalKnowledgeCollection(Path.Combine(FileSystem.AppDataDirectory, "knowledge", "sigils")));
        builder.Services.AddSingleton<IKnowledgeReader>(services => services.GetRequiredService<LocalKnowledgeCollection>());
        builder.Services.AddSingleton<SigilCatalog>();
        builder.Services.AddSingleton(services => new GitHubSigilCollection(services.GetRequiredService<HttpClient>(),
            services.GetRequiredService<LocalKnowledgeCollection>(), FileSystem.CacheDirectory));
        builder.Services.AddSingleton(services => new GitHubDeviceFlow(services.GetRequiredService<HttpClient>(),
            typeof(MauiProgram).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(item => item.Key == "SigilGitHubClientId")?.Value ?? ""));
        builder.Services.AddSingleton<SigilGitHubSync>();
        builder.Services.AddSingleton(_ => new TarotReadingFiles(Path.Combine(FileSystem.AppDataDirectory, "tarot")));
        builder.Services.AddSingleton(_ => new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false
        }) { Timeout = Timeout.InfiniteTimeSpan });
        return builder.Build();
    }

    private static IReadOnlyList<CompanionOption> LoadCompanions() => typeof(MauiProgram).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .Where(attribute => attribute.Key == "CompanionAtlas")
        .Select(attribute => attribute.Value!)
        .Select(fileName => new CompanionOption(
            Path.GetFileNameWithoutExtension(fileName).Replace('-', ' '),
            SpritePresentation.LoadStandardAtlas($"assets/companions/{Uri.EscapeDataString(fileName)}")))
        .OrderBy(companion => companion.Name != "Jen")
        .ThenBy(companion => companion.Name, StringComparer.Ordinal)
        .ToArray();
}
