# Project state

Last updated: 2026-12-11

Active milestone: [01 — Animation Playground](milestones/01-AnimationPlayground.md)

## Completed

- Implemented the Android-only MAUI Blazor Hybrid playground, deterministic playback, sprite adapter, and external frame metadata.
- Recovered the owner-approved Pocket Jen atlas and verified its SHA-256 against [Assets.md](Assets.md). The source PNG is at `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png`.
- Installed .NET SDK and MAUI Android workload set 10.0.405, Android SDK API 36, and the JDK in an isolated Windows tool directory. All 16 animation and sprite unit tests passed.
- Added the Android GitHub Actions workflow and recorded reproducible local commands in [Build.md](Build.md).
- Published the Windows debug APK. Verified the Android debug signature, launchable activity, ARM64 support, and SHA-256 of the packaged atlas. The build succeeded from a short local source and NuGet path after Android packaging hit a Windows path-length error in the OneDrive checkout.
- [GitHub Actions run 48842038661](https://github.com/riplikash/JenPhoneApp/actions/runs/48842038661) passed and uploaded [`pocket-jen-debug-apk`](https://github.com/riplikash/JenPhoneApp/actions/runs/48842038661/artifacts/16553558481).
- Installed the local signed APK over USB on a Galaxy Z Fold5 (SM-F946U). ADB reported a successful cold launch of the main activity.

- Library first version on branch `claude/project-thread-pkydr4`: read-only browsing and reading of Google Docs grimoires from Drive, offline copies, and a sample shelf. See [Library.md](Library.md). The 44 library tests and 16 animation tests pass on .NET SDK 10.0.116 (Linux). The Android app build with the Play services auth package has not been verified yet.

## Remaining

- Check rendering, animation states, gaze, playback controls, lifecycle, and folded and unfolded layouts on the Fold. USB disconnected after launch, before visual checks.
- Install and verify the playground on Galaxy Z Flip.

- Library: verify the Android build in CI, complete the Google Cloud setup in [Library.md](Library.md), then sign in on the Fold and read a grimoire.

## Next action

Open Pocket Jen on the Fold and test the playground. Keep the milestone focused on animation and rendering.
