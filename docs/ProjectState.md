# Project state

Last updated: 2026-12-28

## Integrated 0.0.25 (2026-12-28)

- Started from current GitHub main (`f8422f5`) and integrated the 0.0.24 synchronized Sigils branch (`ef97fab`, PR #5). Reused the static SVG validation and preference from PR #6 without its retired ZIP-import/carousel UI. The single gallery keeps the secure device authorization, refresh, revision pinning, offline snapshot, migration, caching, sorting and detail swipe behavior. A declared SVG and original raster are both downloaded and validated before switching snapshots; missing/unsafe vectors preserve the last good snapshot. Older raster-only snapshots can still display their original image. A single native SVG data URL is reused across thumbnails and detail, without bitmap conversion.
- Private TansStudy PR #1 merged at `045845bf`. Reconciled the current 63 records by stable ID (61 prior vectors plus two existing newer vectors); every original image blob and all non-vector index metadata remained unchanged. All 63 declared SVG and raster references were verified, all 63 vectors parsed and rendered locally, and the prior 61 vector files matched their known Git blob hashes. No private artwork or index is in this public repo.
- Entry Hall and Workshop backgrounds had missing files in every app branch checked. The exact originals were not found in the available reference archive; bundled new generic, character-free WebP backdrops instead, with a packaging regression test. Original CSS crop/fades remain. Jen's touch highlight and image selection/drag are disabled; keyboard focus and reaction animation remain. Physical visual acceptance is outstanding.
- Version now 0.0.25 (26); no higher patch version surfaced on published main/current development refs. Prior owner device report is 0.0.24, not independently rechecked this session.
- Local reproducible verification: .NET SDK 10.0.405 and matching MAUI Android workload installed. SDK restore/build and all **54 Workshop, 20 Animation, 17 Assistant and 6 JS tests passed** (91 C# + 6 JS). In this restricted Linux environment, MSBuild required single-process mode and disabled shared compilation (see Build.md). Android SDK installation failed at the Xamarin manifest TLS/Java discovery step; no local Android APK was produced. Existing GitHub Actions signed-publish workflow succeeded: [PR #8 Android run 52380953520](https://github.com/riplikash/JenPhoneApp/actions/runs/52380953520) completed all five test steps, Android SDK setup, signed publish and artifact upload at tested code commit `beb47a1`. [Signed 0.0.25 APK artifact](https://github.com/riplikash/JenPhoneApp/actions/runs/52380953520/artifacts/18085039582). The only subsequent change on the integration branch is this documentation checkpoint.

**Next concrete action:** Use the 0.0.25 signed APK from the verified integration commit or main CI, only if compatible with the device's existing signing key. Verify the Fold can upgrade and refresh, SVG thumbnails/details at both sizes, sort/swipe/offline reopen, Entry Hall and Workshop backgrounds, and Jen tap behavior on cover/unfolded screens. The physical phone and desktop working tree are not accessible in this session. Inscription animation remains a later feature; stroke guide order/direction are inferred.

The 0.0.20 (21) integration combines the local Tarot gesture and direct OpenAI changes with the public responsive Sigil Navigator. It also carries forward the local Sigil Grimoire carousel and its existing private archive storage. The two Workshop entries retain their respective saved collections. Next, verify an in-place upgrade and both views on the Fold, then exercise direct OpenAI using the on-device key.


Tarot 0.0.12 (13) adds an offline reading workspace with an illustrated deck, the Circle and Daily presets, three-card layouts, physical-card placement, and local draft and saved readings. All 14 Workshop tests and both Workshop animation tests passed. The signed dual-ABI local APK passed signature and alignment checks. The emulator reported 0.0.12 (13) and rendered Entry Hall and Magical Workshop. Physical Fold and Flip touch checks remain open. The private working-circle graphic stays local. Next, verify the reading workflow on the Fold cover and unfolded displays.


## Integration checkpoint (2026-12-23)

- [PR #2](https://github.com/riplikash/JenPhoneApp/pull/2) merged the Tarot workspace branch into main (merge commit `ca1b875`), including the Manor entry/navigation, Workshop, Tarot readings, lunar calendar, layered Jen renderer and Study chat/relay.
- Expanded Android CI to include the Animation, Workshop/Tarot, Assistant and JavaScript Workshop track tests. All four test steps and the Android publish/upload completed successfully in [run 51362639840](https://github.com/riplikash/JenPhoneApp/actions/runs/51362639840). Signed debug APK artifact: [pocket-jen-debug-apk](https://github.com/riplikash/JenPhoneApp/actions/runs/51362639840/artifacts/17673819611). Verified remote CI; no fresh local build or device test in this session.
- [PR #1](https://github.com/riplikash/JenPhoneApp/pull/1), the older Google Drive grimoire reader, was not merged. Prefer a clean shared-knowledge-backed Library implementation rather than carrying the obsolete Drive integration forward; preserve the earlier PR as reference.
- Sigil navigator discovery: Workshop currently routes Sigils & Symbols to generic static reference entries. An existing structured sigil index in the authorized private knowledge repository can drive a specialized image-first navigator. The current index was verified on that repository's `main` branch, not its current default branch. Resolve and check the source revision again before implementing. Keep private records and images out of the public app repository; use the shared knowledge read contract and app-private storage. No navigator or Library implementation changes were made.
- Study relay remains experimental; private-network IP filtering is not owner authentication. Do not expose a live keyed relay to an untrusted network. Physical Fold/Flip acceptance remains outstanding.

## Sigil navigator (2026-12-23)

- Owner requested paginated image cards and a large view on tap, then clarified page capacity should be dynamic rather than fixed at nine. Implemented an independent Workshop subview with viewport-responsive pagination, detail/back preserving the current card or page anchor through resizing, and an app-private read-only collection import adapter. The user selects a ZIP of the private source; automatic Git sync/authentication is deferred. The app contains no personal sigils.
- Platform-independent tests cover responsive layout, paging, resizing, selection, archive import and preservation of a prior snapshot when validation fails. All three JavaScript layout tests passed locally using Node 24 with ESM enabled. [PR #3](https://github.com/riplikash/JenPhoneApp/pull/3) merged after [Android run 51365830245](https://github.com/riplikash/JenPhoneApp/actions/runs/51365830245) passed all five test steps, Android dependencies, signed publish and artifact upload. [APK 0.0.13 (14)](https://github.com/riplikash/JenPhoneApp/actions/runs/51365830245/artifacts/17676024350). Native thumbnail/detail rendering and import of the actual private archive have not been tested on a device. No local .NET SDK in this session.

Active milestone: [01 — Animation Playground](milestones/01-AnimationPlayground.md)

## Completed

- Implemented the Android-only MAUI Blazor Hybrid playground, deterministic playback, sprite adapter, and external frame metadata.
- Recovered the owner-approved Pocket Jen atlas and verified its SHA-256 against [Assets.md](Assets.md). The source PNG is at `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png`.
- Installed .NET SDK and MAUI Android workload set 10.0.405, Android SDK API 36, and the JDK in an isolated Windows tool directory. All 16 animation and sprite unit tests passed.
- Added the Android GitHub Actions workflow and recorded reproducible local commands in [Build.md](Build.md).
- Published the Windows debug APK. Verified the Android debug signature, launchable activity, ARM64 support, and SHA-256 of the packaged atlas. The build succeeded from a short local source and NuGet path after Android packaging hit a Windows path-length error in the OneDrive checkout.
- [GitHub Actions run 48842038661](https://github.com/riplikash/JenPhoneApp/actions/runs/48842038661) passed and uploaded [`pocket-jen-debug-apk`](https://github.com/riplikash/JenPhoneApp/actions/runs/48842038661/artifacts/16553558481).
- Installed the local signed APK over USB on a Galaxy Z Fold5 (SM-F946U). ADB reported a successful cold launch of the main activity.

## Document source decision (2026-12-13)

- The owner designated the private GitHub repository listed in AGENTS.md as the authoritative personal document source, replacing Google Drive for that collection. Verified repository discovery and root directory read access through the GitHub connection; write permissions are reported but no private-repository write was attempted.
- Recorded the source convention and future adapter boundaries in AGENTS.md and Architecture.md. No application code, dependencies, credentials or private documents were changed or added. Build and tests were not rerun for this documentation-only change; the preceding verification remains historical.

## Feature discovery (2026-12-13)

- Started [Practitioner's Familiar](modules/PractitionersFamiliar.md) as a discovery draft, carrying forward prior Grimoire workflows and marking proposed feature areas and unresolved decisions separately. Linked it from ProductVision.md. The active milestone and next device-testing action are unchanged.
- Verified the app documentation and the configured private document repository's default-branch directory listing. No private record content was copied, no implementation was changed, and builds/tests were not rerun for this documentation-only work.

- Added the owner-requested celestial and magical calendar to the module draft and product vision, with proposed lunar/planetary events, portal dates, observances and practice links. Provider choice and UI scope remain open; documentation only, no new builds or tests.

- Recorded the owner's concern about hosted-assistant quality and likely grimoire read/write needs. Added a proposed tool-enabled assistant approach and a small manual comparison spike to the module draft; no provider selected, no private records accessed, no implementation or new build/test verification.

- Owner direction supersedes the initial agent-assisted slice: build a reference-first Practitioner's Familiar and keep writing in existing Claude/ChatGPT assistants. Updated module, vision and roadmap to prioritize read-only document access and standalone reference features before integrated LLM control. Proposed first slice is browse/search/read/refresh; no new milestone activated, no provider selected, no private records accessed, no code/build/test changes.

- Recorded the owner's shared knowledge-access boundary: all reference consumers use one public read contract; initial Git synchronization and local storage are implementation details. The library is a thin consumer, not the knowledge owner. Updated architecture, module draft and roadmap; precise contract shape, storage and synchronization policies remain open. Documentation only; no implementation or build/test changes.

- Clarified owner navigation direction: Library is a peer root-level experience, not part of Magical Study. Main Hall and cross-experience links enter the same Library; Back retraces actual visit history to the originating screen. Added Library discovery document and updated architecture, vision, Magical Study draft and roadmap. Conventional navigation stack/state restoration are proposals; no implementation or build/test changes.

- Refined the Library navigation example to Personal Study instead of Tarot; Tarot retains its specialized reference view over shared knowledge. Documentation only; no code or build/test changes.

- Owner named the current magical-practice experience Magical Workshop. Interface discovery is scoped to that experience, not Main Hall, Personal Study or Library; their detailed layouts and Personal Study's placement are not decided here. Documentation only; no code or test changes.

- First Magical Workshop visual concepts received positive initial feedback. Recorded explicit owner requirement for runtime-animated Jen using existing sprite assets and playback capability; static mockups are not runtime art. Palette and layout remain proposals; no implementation or new build/test verification.

- Refined Workshop character art direction: owner prefers the detailed close-up Jen from the concepts and identifies magical advisor as Jen's specific role. Runtime animation remains required; shared Pocket Jen artwork is no longer mandated, while shared playback remains preferred. Dedicated assets are not yet produced or approved for publication. Documentation only; active milestone unchanged, no new build/test verification.

- Prepared [Workshop Jen art handoff](modules/WorkshopJenArt.md) for a separate image-generation conversation. Saved four exact reference images in the owner's private ChatGPT Library folder `Workshop Jen References`. Three generated sprite-board attempts were visually unsuitable for runtime and binary inspection found no fully transparent pixels. No production Workshop atlas, code or new build/test results; the next art action is to create and review a clean base pose and separate face sheet. Active Pocket Jen milestone unchanged.

- Corrected the Workshop art handoff after the owner reported a new conversation generated from scratch. Reopened and visually verified both saved source portraits; recovered and re-uploaded the original unfolded mockup after its previous Library entry failed retrieval. Saved and verified retrieval of a combined character-reference attachment. Updated art spec and agent instructions to require actual image references before generation and to supersede the layered experiment with simple v1 full-frame sheets, starting with idle. Cross-thread image-generator access is not verified; do not proceed without visible references. No usable sprites, code or build/test changes.

- Workshop idle art session: retrieved and visually inspected both original portraits, the combined reference, and folded/unfolded concepts from the private ChatGPT Library. Image-generation request with source file IDs did not start; the generator explicitly reported it could not see tool-retrieved results. Stopped rather than generate from text alone. Actual visual references need to be attached directly in the image-generation conversation before retrying. No sprite generated or published; no code/build/test changes.

- Owner clarified that basic v1 still requires independent face, wing and tail animation. Superseded the full-frame-only direction in the art specification and agent instructions. A flattened six-frame idle/blink image was generated in the original design conversation, but is not an accepted layered runtime asset. Next art action: establish a clean layered base and verify simple compositing. No code/build/test changes.

- Added the owner-approved [Workshop Jen animation pack](../assets/magical-workshop/jen/animations/README.md): transparent 18-frame body sheet, native-resolution face atlas, and independent timing map (10-second breath cadence, 200 ms blink). Verified cell dimensions, populated cells and asset byte hashes. No renderer integration, build, or on-device testing was performed; the Pocket Jen milestone is unchanged.

## Remaining

- Check rendering, animation states, gaze, playback controls, lifecycle, and folded and unfolded layouts on the Fold. USB disconnected after launch, before visual checks.
- Install and verify the playground on Galaxy Z Flip.

## Next action

Install the merged Tarot APK on the Fold and verify reading creation, card placement/orientation, draft and saved readings, navigation and folded/unfolded rendering; finish Flip/animation acceptance. Install the Sigil Navigator APK, import the private source's main-branch ZIP, verify the gallery adapts on the Fold cover and unfolded display, opens an enlarged card, returns to its page, and survives restart. Candidate subsequent slice: authenticated read-only sync and a clean general Library using the shared knowledge capability. Keep the private collection external; do not merge the obsolete Google Drive PR.
