# Project state

Last updated: 2026-12-11

Active milestone: [01 — Animation Playground](milestones/01-AnimationPlayground.md)

## Completed

- Implemented the Android-only MAUI Blazor Hybrid playground, deterministic playback, sprite adapter, and external frame metadata.
- Recovered the owner-approved Pocket Jen atlas and verified its SHA-256 against [Assets.md](Assets.md). The source PNG is at `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png`.
- Installed .NET SDK and MAUI Android workload set 10.0.405, Android SDK API 36, and the JDK in an isolated Windows tool directory. All 16 animation and sprite unit tests passed.
- Added the Android GitHub Actions workflow and recorded reproducible local commands in [Build.md](Build.md).

## Remaining

- Finish local APK build and verify signing and atlas packaging.
- Verify a GitHub Actions run uploads the signed APK.
- Install on Galaxy Fold and Flip. Check the animation states, gaze, playback controls, lifecycle, and layout on both devices.

## Next action

Complete APK verification, then test the playground on a physical phone. Keep the milestone focused on animation and rendering.
