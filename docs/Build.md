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

In **Magical Workshop**, open **Sigils** or **Sigil Grimoire** and tap **Refresh from GitHub**. On first use, enter a fine-grained personal access token with access to the TansStudy repository and **Contents** set to **Read-only**. After the first successful refresh, Android stores the token in SecureStorage. If the token expires, the refresh error offers **GitHub access** to replace it.

Both views use the same app-private snapshot from the repository's main branch. Refresh downloads only the index and its referenced images. The last successful snapshot stays available offline. The carousel can still open its pre-existing on-device collection until the first GitHub refresh.

See [GitHub's token setup instructions](https://docs.github.com/en/authentication/keeping-your-account-and-data-secure/managing-your-personal-access-tokens#creating-a-fine-grained-personal-access-token).
