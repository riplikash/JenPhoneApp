# Android build

Install the .NET SDK version in `global.json`. From the repository root, the platform-independent tests need only that SDK.

```powershell
dotnet test tests/Jen.Animation.Tests/Jen.Animation.Tests.csproj --configuration Release
```

Install the MAUI Android workload set matching the SDK. The following command installs the Android SDK components and JDK into the paths you supply if needed. Review the Android SDK licenses before passing the acceptance option. Use absolute paths with no spaces when possible. [Microsoft .NET for Android installation guide](https://learn.microsoft.com/dotnet/android/getting-started/installation/dependencies)

```powershell
$androidSdk = 'C:/Android/sdk'
$javaSdk = 'C:/Android/jdk'
dotnet workload install maui-android --version (dotnet --version)
dotnet build src/Jen.App/Jen.App.csproj -t:InstallAndroidDependencies "-p:AndroidSdkDirectory=$androidSdk" "-p:JavaSdkDirectory=$javaSdk" -p:AcceptAndroidSDKLicenses=true
dotnet publish src/Jen.App/Jen.App.csproj --configuration Debug "-p:AndroidSdkDirectory=$androidSdk" "-p:JavaSdkDirectory=$javaSdk" -p:AndroidPackageFormats=apk -p:EmbedAssembliesIntoApk=true --output artifacts/android
```

Install the resulting `*-Signed.apk` on a USB-debugging-enabled phone with `adb install -r <path-to-signed-apk>`. GitHub Actions also uploads the signed APK as `pocket-jen-debug-apk`. Extract the downloaded archive before installing.

If Android packaging on Windows fails to open an AAR under a long path, build from a short local checkout and set `NUGET_PACKAGES` to a short local path.

On the Galaxy Fold and Flip, check the nine states, sixteen gaze directions, speed, loop and reset. Check folded and unfolded layout, backgrounding and resume, and whether the stage holds consistent sprite proportions and alignment.

## Workshop GitHub access

In **Magical Workshop**, open **Sigils** and tap **Connect GitHub**. Use **Copy code and open GitHub**, paste the short code, approve access, and return to The Manor. The app keeps waiting for the same approval if you leave or reopen the view. Cancel ends the current attempt. After approval, the app downloads the sigils and shows **Refresh from GitHub** for subsequent downloads. Android stores and renews the session. If GitHub access expires or is revoked, **Connect GitHub** appears again.

Sigils uses an app-private snapshot from the repository's main branch. Refresh downloads the index and both the original raster cards and explicitly declared optional SVGs, validates them, and replaces the snapshot atomically. A validated vector is preferred in both gallery and detail, and raster-only legacy collections still work. The last successful snapshot stays available offline. The gallery can migrate an older local grimoire archive if it has no saved collection yet. Sort by date or name, then open any card and swipe horizontally to browse in that order.

For a fresh deployment, register a private GitHub App with **Enable Device Flow**, expiring user tokens and **Contents** set to **Read-only**. Install it on TansStudy only. The public client ID in the Android project is configured for The Manor Sigil Sync. To use a different registration, override the MSBuild property SigilGitHubClientId. The build uses the device flow for sign-in and renewal. See [GitHub's app registration instructions](https://docs.github.com/en/apps/creating-github-apps/registering-a-github-app/registering-a-github-app).


## Restricted Linux test environment

The pinned .NET SDK can be installed to an isolated directory with Microsoft's official SDK archive for the version in `global.json`; set `DOTNET_ROOT` and prepend it to `PATH`. Install the matching workload as above. Use the environment's trusted CA bundle for a managed HTTPS proxy rather than disabling TLS validation. Where MSBuild cannot create its worker pipes, run tests serially:

```sh
for project in tests/Jen.{Animation,Workshop,Assistant}.Tests/*.csproj; do
  dotnet test "$project" -c Release -m:1 -p:UseSharedCompilation=false -nodeReuse:false || exit 1
done
node --test tests/Jen.Animation.Tests/workshop.test.mjs tests/Jen.Animation.Tests/sigil-layout.test.mjs
```

For Android use the existing GitHub Actions workflow (JDK 17 and Android SDK dependencies), which signs a debug APK and uploads the artifact. Physical in-place installation requires the same signing key as the currently installed app.
