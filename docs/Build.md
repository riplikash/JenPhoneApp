# Initial Android build
Requires .NET 10 SDK and the MAUI Android workload, compatible Android SDK/JDK and a USB-debugging-enabled Android device. From repository root:
```powershell
dotnet workload install maui-android
dotnet test tests/Jen.Animation.Tests/Jen.Animation.Tests.csproj
dotnet build src/Jen.App/Jen.App.csproj -f net10.0-android
dotnet build src/Jen.App/Jen.App.csproj -t:Run -f net10.0-android
```
Before running, ensure `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png` is present. The owner supplied it and approved publication; the initial source commit could not transfer the binary through the available connector. See asset README for checksum.
Commands are intended, not verified in the current execution environment. Test the nine states, gaze, speed, loop and reset on a physical Fold; test resize, background/resume and Flip. The host uses MAUI Blazor Hybrid with a clipped SVG viewBox over the atlas instead of SkiaSharp for the initial experiment. Renderer choice remains provisional. Test-first red/green execution was blocked by missing SDK. No APK or device verification yet.
