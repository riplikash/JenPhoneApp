# Library

Status: discovery draft, 2026-12-13. Root-level experience; not an activated implementation milestone.

## Purpose

A general-purpose reference experience for browsing, searching and reading the shared knowledge collection. Library is a peer of Magical Study (Practitioner's Familiar), Manor and other experiences, accessible directly from Main Hall. It does not own the knowledge collection or provide data access to other experiences.

## Navigation

- Opening Library from any experience navigates to the same independent Library destination, optionally to a particular document or logical collection. Do not embed separate Library implementations in callers.
- Back retraces actual navigation history. From Main Hall, Back returns to Main Hall. From Personal Study in Magical Study, Back returns to that study screen, preserving its prior context where practical. Navigating within Library adds ordinary history entries.
- Breadcrumbs may expose the visited path rather than a static parent hierarchy. Simple Back is sufficient initially. The host owns cross-experience navigation; Library owns its presentation state. See [Architecture](../Architecture.md#experience-navigation).

## Initial scope

Browse logical collections, search, render Markdown and supported assets, follow references and display freshness/availability through the shared knowledge read contract. The initial provider uses a synchronized local replica of the authorized Git collection; Library does not depend on Git, local storage or other experience implementations. No write, AI or agent runtime dependency. Authoring remains external initially.

Specialized practice views (tarot, ritual, sigils, calendar, etc.) consume the same knowledge contract independently. Personal Study is the representative entry point for consulting Library. Tarot uses its own specialized reference presentation through the shared knowledge contract; a Library link from Tarot is not a requirement.

## Candidate acceptance

- Library is reachable from Main Hall and from other implemented experiences without duplicate Library implementations.
- Back returns through the actual visited screens; returning to an originating activity restores enough state to continue it.
- Browse/search/read work against the shared contract and local synchronized data; failed refresh is visible and does not destroy the last usable collection.
- Deterministic navigation history and reference-resolution behavior have focused tests when implemented.

Exact UI, route representation, cross-launch history persistence and provider details remain open. The current animation milestone is unchanged.
