# Architecture

## Decisions
C# is the primary language because the owner can review it effectively. DDD and Ports & Adapters within independently maintainable bounded contexts. Modular monolith initially when a backend is needed; no microservices by default. Readability and localized change outrank speculative reuse.

## Boundaries
Host owns composition, lifecycle, navigation and device adaptation, not domain behavior. Experiences own their workflows and state; no direct experience-to-experience implementation references. Domain modules own authoritative characters, lore, memory, assets, projects, usage and other data when needed. Public contracts are distinct from internal entities. Capability providers implement small consumer-facing ports (animation, inference, graphics, speech, etc.). No universal shared domain model. Use queries/commands for explicit requests and events when decoupled notification actually helps. Avoid framework-building before concrete use.

When persistence is introduced, each module owns schema/migrations/repositories and transactional boundaries. Shared physical database is acceptable, shared application-wide DbContext is not. No cross-module queries or foreign keys by default. Compose read models via contracts. Introduce reliability mechanisms only when needed.

## Initial technology candidates
.NET 10 LTS, MAUI Blazor Hybrid for Android host and rich application UI, native .NET Android integrations where required, SkiaSharp or canvas sprite rendering. These mobile/rendering selections are provisional until tested on physical devices, including fold/unfold, layout, transparency, animation alongside UI, lifecycle and battery/performance. Kotlin only if a specific native integration warrants it. ASP.NET Core, SQLite/PostgreSQL and external provider adapters are future candidates, not initial dependencies.

## Initial slice
Three production projects are a starting point: Jen.App (host/UI), Jen.Animation.Domain (deterministic playback, definitions, ports), Jen.Animation.Sprites (asset loading and concrete rendering adapter). Jen.Animation.Tests for meaningful deterministic playback tests. If platform-specific rendering requires a different split, document it. No character identity domain, backend or AI required yet. Keep native rendering types out of domain. UI consumes playback/presentation contracts; host composes provider. Asset metadata controls available states and frames. A static portrait or fake provider should be possible without rewriting the experience. Do not create empty future modules.

## Engineering
Test first for deterministic business behavior. Lightweight dependency checks as boundaries emerge. System tests and testing infrastructure case by case. No automated LLM output evaluation yet. Manual visual/device testing is appropriate. Reference architecture style: owner’s prior C# work, using explicit service and infrastructure interfaces, constructor injection, AAA and behavioral test names. DapperAutoData is optional; check compatibility and module-scoped customization before adopting. Keep build/test commands documented once available.
