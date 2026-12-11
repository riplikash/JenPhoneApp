using Jen.Animation.Domain;
using Jen.Animation.Sprites;
using Jen.App.Library;
using Jen.Library;
using Jen.Library.GoogleDrive;
using Jen.Library.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Jen.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<IAnimationPresentation>(_ => SpritePresentation.LoadPocketJen());
        builder.Services.AddSingleton<PlaybackLifecycle>();
        AddLibrary(builder.Services);
        return builder.Build();
    }

    private static void AddLibrary(IServiceCollection services)
    {
        services.AddSingleton<LibrarySettings>();
        services.AddSingleton<IGoogleAccessTokenProvider, AndroidGoogleAuthorization>();
        services.AddSingleton(provider => new DriveGrimoireSource(
            new HttpClient { Timeout = TimeSpan.FromSeconds(90) },
            provider.GetRequiredService<IGoogleAccessTokenProvider>()));
        services.AddSingleton<ILibraryConnection, DriveLibraryConnection>();
        services.AddSingleton<SampleGrimoireSource>();
        services.AddSingleton<IGrimoireSource, HostGrimoireSource>();
        services.AddSingleton<IGrimoireCache>(_ =>
            new FileGrimoireCache(Path.Combine(FileSystem.AppDataDirectory, "library")));
        services.AddSingleton<LibraryShelves>();
    }
}
