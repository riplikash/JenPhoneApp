# Architecture

## Decisions
C# is the primary language because the owner can review it effectively. DDD and Ports & Adapters within independently maintainable bounded contexts. Modular monolith initially when a backend is needed; no microservices by default. Readability and localized change outrank speculative reuse.

## Boundaries
Host owns composition, lifecycle, navigation and device adaptation, not domain behavior. Experiences own their workflows and state; no direct experience-to-experience implementation references. Domain modules own authoritative characters, lore, memory, assets, projects, usage and other data when needed. Public contracts are distinct from internal entities. Capability providers implement small consumer-facing ports (animation, inference, graphics, speech, etc.). No universal shared domain model. Use queries/commands for explicit requests and events when decoupled notification actually helps. Avoid framework-building before concrete use.

When persistence is introduced, each module owns schema/migrations/repositories and transactional boundaries. Shared physical database is acceptable, shared application-wide DbContext is not. No cross-module queries or foreign keys by default. Compose read models via contracts. Introduce reliability mechanisms only when needed.

## Experience navigation

Owner decision: Main Hall is a root navigation destination, and Library is an independent root-level experience alongside Magical Study and other experiences. Entering Library from any experience leaves that experience's screen; Library is not a nested module or an embedded copy.

Navigation history represents the actual route taken, not a fixed module hierarchy. Back retraces the previous visited location: Main Hall -> Library -> Back returns to Main Hall; Magical Study -> Personal Study -> Library -> Back returns to Personal Study. Links into particular Library documents follow the same convention. Breadcrumbs, if displayed, represent that history and allow retracing it. A simple Back control is sufficient initially; full breadcrumb presentation is optional.

Host owns cross-experience navigation and history. Experiences request destinations using public navigation contracts or route identifiers, not references to each other's implementation. Preserve enough originating screen context to resume the previous activity (e.g., selected item, search or scroll position where practical). Proposed implementation: a conventional navigation stack, with each experience responsible for its own screen state; integrate Android Back with the same history rather than invent a second stack. Exact route/state representation, history persistence across app restarts and breadcrumb styling remain open. No navigation framework or new project is mandated.

## Shared knowledge access

Owner decision: all experiences retrieving the shared reference/knowledge collection use one narrowly scoped public read contract. The root-level [Library](modules/Library.md) is a consumer and general-purpose presentation of that collection, not its owner or an intermediary that other experiences depend on. Tarot, sigils, rituals, journals, Manor and other experiences may build specialized views over the same knowledge. Keep their domain behavior and private module state within their own boundaries. This is not a universal repository for every application entity.

Initially, synchronize the authorized Git-backed document and asset collection to local app-private storage and serve queries from that local copy. Git transport, repository/branch selection, authentication, synchronization, physical file paths and storage technology are implementation details of the knowledge capability. A future cloud-backed or alternative local provider can implement the same public contract; consuming experiences must not reference GitHub clients, storage implementations or other modules' repositories.

Candidate contract responsibilities (exact names, signatures and result types deferred to the first slice):
- Discover/list reference items and logical collections; search available knowledge.
- Read an item by a provider-independent logical identity, with content, relevant metadata and revision; resolve related document and asset references through the capability.
- Expose freshness/availability information and synchronization outcome via a small application-facing operation or status contract if needed by the host. Reading an item is not an implicit remote synchronization command.

Prefer one reusable local collection and synchronization pipeline per authorized knowledge source, not independent caches per experience. Preserve source identity and revisions; do not treat a partial or failed refresh as a successful current collection. Keep the last successfully available data usable offline, with freshness and errors visible. Scope data and access to the authorized account/collection. The knowledge capability owns its local replica and synchronization; the host composes the provider. The authoritative external collection remains distinct from its local replica.

The initial contract is read-only. Future authoring or agent control may use explicit commands behind the same capability boundary, but no write contract, universal content schema, database choice, generic repository, synchronization protocol or extra project structure is required before concrete use. Start with the actual document/asset needs and evolve from there.

## External document source
For the owner's personal knowledge collection, GitHub supersedes Google Drive as the authoritative document store. The private repository is identified in AGENTS.md. When document integration is introduced, keep GitHub access inside the shared knowledge capability's infrastructure adapter; repository, branch and credentials must be supplied through authorized configuration, not hardcoded in the app. Discover Markdown paths dynamically, track revisions, and preserve concurrent edits with conflict-aware writes. Do not silently overwrite or fall back to stale Drive copies. Keep private content and credentials out of public source, CI artifacts and logs. This decision does not add a dependency to the current animation milestone or mandate a particular GitHub client, caching strategy or branch workflow.

## Initial technology candidates
.NET 10 LTS, MAUI Blazor Hybrid for Android host and rich application UI, native .NET Android integrations where required, SkiaSharp or canvas sprite rendering. These mobile/rendering selections are provisional until tested on physical devices, including fold/unfold, layout, transparency, animation alongside UI, lifecycle and battery/performance. Kotlin only if a specific native integration warrants it. ASP.NET Core, SQLite/PostgreSQL and external provider adapters are future candidates, not initial dependencies.

## Initial slice
Three production projects are a starting point: Jen.App (host/UI), Jen.Animation.Domain (deterministic playback, definitions, ports), Jen.Animation.Sprites (asset loading and concrete rendering adapter). Jen.Animation.Tests for meaningful deterministic playback tests. If platform-specific rendering requires a different split, document it. No character identity domain, backend or AI required yet. Keep native rendering types out of domain. UI consumes playback/presentation contracts; host composes provider. Asset metadata controls available states and frames. A static portrait or fake provider should be possible without rewriting the experience. Do not create empty future modules.

## Engineering
Test first for deterministic business behavior. Lightweight dependency checks as boundaries emerge. System tests and testing infrastructure case by case. No automated LLM output evaluation yet. Manual visual/device testing is appropriate. Reference architecture style: owner’s prior C# work, using explicit service and infrastructure interfaces, constructor injection, AAA and behavioral test names. DapperAutoData is optional; check compatibility and module-scoped customization before adopting. Keep build/test commands documented once available.
