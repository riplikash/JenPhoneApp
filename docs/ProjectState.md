# Project State

Last updated: 2026-12-11
Active milestone: [01 — Animation Playground](milestones/01-AnimationPlayground.md)
Phase: initial implementation committed; development environment, atlas upload and CI pending.

## Completed
- Product vision, architecture and lightweight development approach recorded.
- Owner-supplied Pocket Jen atlas structurally verified: 1536 x 2288 RGBA, 73 populated cells, expected row counts. Publication approved.
- Initial Android-only .NET 10 solution authored: Jen.App, Jen.Animation.Domain, Jen.Animation.Sprites and Jen.Animation.Tests.
- Deterministic playback, presentation port, external sprite manifest, cell resolution and focused xUnit cases authored.
- MAUI Blazor Hybrid playground authored with clipped SVG atlas rendering, metadata-driven controls, timer disposal and provisional adaptive layout. See Build.md.

## Next concrete action
Start in a real Codex/local or cloud coding workspace with a checkout of main and a terminal. Verify tooling and network access rather than assuming a UI mode change has provisioned a new workspace. Configure a reproducible .NET 10 SDK, MAUI Android workload, compatible JDK and Android SDK. Restore dependencies, execute focused tests, compile the existing app and fix failures without weakening assertions. Commit the original atlas to `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png` (owner upload `9773.png`, also prepared as `atlas.png`; checksum in Assets.md). Establish lightweight GitHub Actions CI that tests, builds and publishes an installable debug-signed APK artifact for manual phone testing. Do not commit compiled APKs. Record actual results and commit work. No additional feature development until this slice can be built and tested.

## Remaining
- [ ] Commit PNG binary (approved; connector accepts base64 but no container-to-connector binary transfer established).
- [ ] Establish reproducible SDK/workload and verify restore, focused tests and build; resolve failures.
- [ ] Add GitHub Actions CI and verify successful run with downloadable installable debug APK.
- [ ] Install APK on Galaxy Fold and manually test.
- [ ] Verify actual rendering, all controls, lifecycle, Fold and Flip layout.
- [ ] Record visual feedback and next feature.

## Provisional / blockers
Prior Project chat environment was reported to lack dotnet and Android tooling, have no checkout and fail direct GitHub DNS; GitHub connector read/write worked. Switching desktop Codex settings did not establish a verified new coding workspace in that conversation. These are previous environment limitations, not assumptions about the next agent's environment. Source authored through GitHub connector, not compiled. Tests authored but not executed; red/green unverified. No APK or device deployment. MAUI Blazor Hybrid with SVG rendering chosen for initial spike to minimize dependencies; not a final renderer decision. Asset provenance/revision and visual playback not independently verified. No backend, AI provider, database or auth needed.

## Handoff
Read AGENTS.md, this document, active milestone, Architecture.md, Assets.md and Build.md. Repo tree rechecked on 2026-12-11: solution, source, tests and manifest present on main; atlas PNG and CI workflow absent. No new app code was added during the environment troubleshooting. Verify actual repo tree and build results. Keep the project small and exploratory. Use GitHub as authoritative handoff; no prior chat history is required except to retrieve the missing owner-supplied asset if it has not been uploaded. Asset publication is explicitly approved.
