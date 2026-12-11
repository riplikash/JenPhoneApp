# Project State

Last updated: 2026-12-11
Active milestone: [01 — Animation Playground](milestones/01-AnimationPlayground.md)
Phase: initial implementation committed, build and binary upload pending.

## Completed
- Product vision, architecture and lightweight development approach recorded.
- Owner-supplied Pocket Jen atlas structurally verified: 1536 x 2288 RGBA, 73 populated cells, expected row counts. Publication approved.
- Initial Android-only .NET 10 solution authored: Jen.App, Jen.Animation.Domain, Jen.Animation.Sprites and Jen.Animation.Tests.
- Deterministic playback, presentation port, external sprite manifest, cell resolution and focused xUnit cases authored.
- MAUI Blazor Hybrid playground authored with clipped SVG atlas rendering, metadata-driven controls, timer disposal and provisional adaptive layout. See Build.md.

## Next concrete action
Commit the original atlas to src/Jen.App/wwwroot/assets/pocket-jen/atlas.png (owner upload 9773.png; checksum in Assets.md). Then on a .NET 10 / Android SDK development environment execute the test and build commands in Build.md, fix any issues, deploy to Fold.

## Remaining
- [ ] Commit PNG binary (approved; connector accepts base64 but no container-to-connector binary transfer established).
- [ ] Verify SDK/workload, run focused tests, build and deploy.
- [ ] Verify actual rendering, all controls, lifecycle, Fold and Flip layout.
- [ ] Record visual feedback and next feature.

## Provisional / blockers
No dotnet executable on PATH; ANDROID_HOME unset; direct GitHub network access failed DNS in execution container. Source authored through GitHub connector, not compiled. Tests authored but not executed; red/green unverified. No APK or device deployment. MAUI Blazor Hybrid with SVG rendering chosen for initial spike to minimize dependencies; not a final renderer decision. Asset provenance/revision and visual playback not independently verified. No backend, AI provider, database or auth needed.

## Handoff
Read AGENTS.md, milestone and relevant docs. Verify actual repo tree and build results. Keep the project small and exploratory.
