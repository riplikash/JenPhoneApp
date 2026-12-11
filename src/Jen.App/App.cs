using Microsoft.AspNetCore.Components.WebView.Maui;

namespace Jen.App;

public sealed class PlaybackLifecycle
{
    public bool IsActive { get; set; } = true;
}

public sealed class App(PlaybackLifecycle lifecycle) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        var view = new BlazorWebView { HostPage = "wwwroot/index.html" };
        view.RootComponents.Add(new RootComponent
        {
            Selector = "#app",
            ComponentType = typeof(Playground)
        });
        var window = new Window(new ContentPage { Content = view });
        window.Activated += (_, _) => lifecycle.IsActive = true;
        window.Resumed += (_, _) => lifecycle.IsActive = true;
        window.Deactivated += (_, _) => lifecycle.IsActive = false;
        window.Stopped += (_, _) => lifecycle.IsActive = false;
        window.Destroying += (_, _) => lifecycle.IsActive = false;
        return window;
    }
}
