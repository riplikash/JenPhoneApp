using Jen.Animation.Domain;
using Jen.Animation.Sprites;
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
        return builder.Build();
    }
}
