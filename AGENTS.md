# Instructions for coding agents

## Session continuity
Read this file, docs/ProjectState.md and the active milestone before starting. Verify actual repository state; do not assume conversation memory or a previous agent's claims are accurate. Read relevant architecture and module documentation. Update ProjectState.md at meaningful checkpoints and before stopping, including completed work, blockers, verification actually performed and the next concrete action. Keep it concise; move durable design decisions into the appropriate docs. Never claim work or tests were completed without evidence.

## Workshop art handoff
For requests to generate Magical Workshop Jen artwork or sprites, read [docs/modules/WorkshopJenArt.md](docs/modules/WorkshopJenArt.md) and retrieve/visually inspect the saved source portraits before generating. Verify that the image-generation context includes the actual visual references, not merely filenames or descriptive text. If unavailable, stop and report the reference-access blocker instead of starting from scratch. Respect the simple layered v1 scope: separate body, face, wing and tail assets, one sheet per animation sequence. Establish a clean aligned base and prove basic compositing first; do not flatten the layers or generate omnibus design boards. Do not change the active coding milestone for art work.

## Architecture
- Modularity and readability are primary constraints. Use C#, Domain-Driven Design and Ports & Adapters, organized by bounded context.
- Experiences (Assistant, Manor, Companions, Creative Studio, future modules) must not depend directly on each other's implementation. Share authoritative data through small public contracts.
- Dependencies point inward. Consumers depend on ports, not concrete animation, model, speech or graphics providers. Compose implementations at the host boundary.
- Modules own their state and persistence. No cross-module repository, DbContext, internal entity or table access. Avoid cycles and a catch-all shared domain/kernel.
- Prefer straightforward domain services, constructor injection, explicit names and ordinary C#. No compulsory mediator, generic repository, universal framework or speculative abstraction.
- Introduce boundaries and lightweight architecture checks as needed. Do not weaken existing checks or silently expand the dependency graph. Document proposed architectural changes before broad rewrites.
- Keep changes local to the feature; do not refactor unrelated modules for convenience. Optional experiences should be removable; providers should be replaceable. Data-driven extension first, runtime executable plugins deferred.

## Development
This is a solo, AI-assisted exploratory project. Favor small working vertical slices, feel, learning and manual experimentation over process overhead. Use test-first development for meaningful deterministic behavior: establish expected behavior, demonstrate failure where practical, implement, then run relevant tests. Use AAA and Method_Condition_ExpectedResult naming; anonymous test data when useful, explicit values for behavior-driving inputs. Prefer simple xUnit tests; evaluate DapperAutoData only if useful. Add system/integration tests and reusable test infrastructure case by case. No mandatory coverage target, LLM output tests, image evaluation suites or elaborate multi-agent review. Visual work is judged by actual experience. Never fabricate test results or weaken assertions to pass. Technical spikes can be exploratory; document their outcomes. Keep CI simple.

### Trunk-first development

- Treat GitHub `main` as the shared source of truth. Fetch at the start of each session and before opening or merging a PR. Start each short-lived branch from current `origin/main`. If the working tree already contains local changes, preserve them and use a separate worktree from `origin/main` to reconcile them.
- Commit and push all publishable work in small checkpoints throughout the session and before every handoff. Open a draft PR for work in progress so another session can resume from GitHub. Include the source, tests, docs, and approved assets needed to reproduce each change. Keep private inputs outside the tracked tree and use public fixtures for verification.
- Land small, verified changes on `main` promptly through PRs. After merge, fetch and update local `main` and confirm it matches `origin/main`. Retire merged branches. If a push or merge is blocked, record the blocker and the branch, commit, or PR that contains the work.
- Build shared releases from a known GitHub commit on `main`. For a live work-in-progress build, push the source first and report the branch, commit, and app version. Verify the remote ref at handoff so other sessions can find the exact source.

Before delivering a new app build, increment the patch in `ApplicationDisplayVersion` and Android's `ApplicationVersion` in `src/Jen.App/Jen.App.csproj`. The version sequence starts at `0.0.1`. Only change the major or minor version when the owner asks. When delivering a build to the connected test phone, install it and verify the installed version and version code before reporting delivery. See [build versions](docs/Build.md#build-versions).

## Agent autonomy
The owner prefers fire-and-forget development with Git history and CI as safeguards. Within the agreed milestone and authorized workspace, proceed without routine conversational approvals for implementation choices, ordinary dependency setup, edits, builds, tests, fixes, commits, pushes and CI troubleshooting. Verify outcomes and document decisions at handoff. Consult the owner for material product or architectural changes, irreversible destructive operations, sensitive permissions, costs or genuine blockers that cannot be resolved independently. Respect platform-enforced approval and sandbox requirements; do not bypass them.

## External knowledge source
The owner's private GitHub repository `riplikash/TansStudy` is the authoritative source for the personal document collection previously maintained in Google Drive. Discover relevant Markdown documents from the current repository state and resolve its default branch at the start of each task. Read the current revision before editing; preserve concurrent changes, use Git diffs and commits, and reconcile conflicts without blind overwrites or force pushes. Do not treat Google Drive copies or conversation memory as authoritative for this collection. Keep private document content, credentials and retrieved data out of this public repository. This is a source-of-truth decision, not authorization to implement the integration ahead of its milestone.

## Privacy
Public repository: no secrets, private conversation history, personal lore or private assets without explicit approval. Keep adult-only content and minor accounts isolated in future features; no shared private memory or credentials. Do not implement deferred features simply because they appear in the vision.
