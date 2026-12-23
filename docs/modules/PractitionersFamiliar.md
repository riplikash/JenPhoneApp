# Magical Workshop

Status: discovery draft, 2026-12-13. Owner direction: reference-first, with integrated LLM functionality deferred. Not an implementation milestone.

## Tarot workspace

Open Tarot in Magical Workshop to browse the illustrated deck by Major Arcana or suit, or open Spreads to record a reading with cards from a physical deck. Circle Spread and Daily Circle use fixed station numbers. Heart out, Rising, and Descending set the placement order. Three-card spreads use a row or the three loops, with placements and their notes preserved when the layout changes.

Drag a deck image or select it and tap an open position. Tap a placed card to reverse it. Select the station label to edit its prompt and first impressions or manage its card and clarifier. Jumpers are recorded upright in their own region. Jen’s card descriptions use the bundled reference, including its reversed interpretation. The board and versioned reading snapshots are owned by `Jen.Workshop`; the host supplies the app-private directory. The app keeps one recoverable draft and saves dated snapshots. Prompt generation and whole-spread interpretation require a future inference adapter.

The card scans are documented in [Tarot artwork](../TarotArtwork.md). The private working-circle SVG can be supplied as `src/Jen.App/wwwroot/assets/tarot/private-circle.svg` for local builds. Git ignores that path. The board uses a plain circular background when the local artwork is absent.

## Sigil navigator

The owner's first slice: open Sigils from the Workshop into an image-first gallery with a responsive number of cards per page (columns and rows measured from the available viewport, with a partial final page). Previous/Next traverse the index in its existing order. Tapping any card shows an enlarged, uncropped image and its metadata; Back restores the page containing that card, then returns to the Workshop. Folding or unfolding keeps the selected card or first visible card in view. This replaces the former generic symbols panel. The familiar's scene is hidden while browsing to reserve the available display for the artwork.

Initial private-data adapter: import a ZIP of the sigil collection (index and images) or a TansStudy main-branch archive through the Android file picker. Only the relevant index and images are extracted to app-private storage; the original collection remains external. Refresh by importing another archive, with validation before replacing the last usable copy. A future authenticated sync adapter can implement the same knowledge read port. Do not bundle personal sigils or credentials in the app. No archive/favorite filtering or writing is included yet.

## Interface discovery scope

Design Magical Workshop itself: its landing/dashboard, celestial calendar, tarot, sigils, rituals and other practice reference views. Main Hall, Library and Personal Study are outside this interface-design pass. The placement and detailed navigation of Personal Study are not decided here. Preserve history-based Back and shared knowledge access.

## Purpose

A dedicated experience for maintaining and developing a personal magical practice with a familiar as instructor, advisor, researcher and working assistant. The familiar's presence should make study and practice feel continuous, while the practitioner retains authorship, interpretive authority and control of their records.

The long-term experience combines conversation with durable records and practical workflows. The initial release is a useful standalone reference application, not a chatbot. It carries forward the previously discussed Grimoire experience under a broader provisional module name.

## Initial visual direction

The owner responded positively to the first Workshop interface concept boards: warm grimoire-inspired and darker celestial variants, using walnut, parchment, midnight blue and antique brass. The dashboard combines a visible animated Jen with current celestial conditions and entry points to specialized practice tools; the calendar, tarot and sigil screens emphasize readable reference content. The boards are exploratory visual references, not final layouts, runtime character assets or verified astronomical data. The owner particularly likes the more detailed close-up depiction of Jen in these concepts. Prefer a Workshop-specific, close-up animated manifestation of Jen as magical advisor rather than requiring the shared Pocket Jen artwork. This is the same character in a dedicated role, not a new generic or interchangeable advisor. No particular overall UI variant has been selected. Preserve readable, adaptive phone layouts and keep the animated sprite independent of decorative backgrounds.

See [Workshop Jen art and animation handoff](WorkshopJenArt.md) for the selected visual references, proposed layered animation experiment, and runtime asset validation requirements.

## Delivery direction: reference first

The owner intends to continue authoring, summarizing, rewriting and organizing the knowledge collection through existing Claude and ChatGPT assistants for now. The phone app initially consumes the same authoritative GitHub collection as a reference experience. It must remain useful without any model API, agent runtime, prompt infrastructure or conversation persistence.

- Initial document integration is read-only. All knowledge-consuming experiences use the shared knowledge-access contract described in [Architecture](../Architecture.md#shared-knowledge-access); the initial provider synchronizes the authorized private Git collection into local app-private storage. External assistants and the owner remain responsible for writing and committing documents.
- [Library](Library.md) is a separate root-level experience, not a child of Magical Workshop. Opening Library or a Library document navigates out of Magical Workshop; Back retraces the actual route to the originating screen. Library is a general browse/read presentation of the shared collection, not its owner or a dependency of other reference views. Tarot, sigils, rituals and other experiences use the same public contract directly. Personal Study is the representative Library navigation workflow, outside the present Workshop design scope; Tarot does not require a Library link. Discover the source hierarchy in the provider; do not hardcode particular grimoire titles or require a wholesale reformat of the collection.
- Present readable Markdown, including supported images, tables and internal document links; expose the source revision and refresh after external changes. Search and navigation should work without AI.
- The calendar and reference views should work independently of inference. Related grimoire content can be reached through existing links or explicit associations; do not require automatic LLM interpretation or tagging.
- Jen's presence on the Workshop landing screen must be animated at runtime, with a dedicated detailed close-up visual treatment based on the approved direction of the concept boards. Reuse the shared animation playback/presentation capability where appropriate, but the Pocket Jen atlas is not a required asset for this experience. Keep the character separate from the background; create and review a suitable dedicated animation asset set before implementation. Animation does not require AI. Exact art, frame set, placement, scale, gestures and rendering adapter remain open. The advisor role belongs specifically to Jen; no character selection or generic advisor abstraction is required.
- The first release need not support document editing, chat, AI-generated summaries, embeddings, vector search, agent tool calling or new structured record persistence. Later direct editing and agent control are separate decisions.

Build useful application behavior first. Expose small, ordinary application operations and contracts where the actual features warrant them. A future model can invoke those operations through an adapter; the UI and model must obey the same authorization and validation rules. Do not introduce an agent framework, tool registry or speculative abstraction in anticipation of that future.

## Established requirements and carried-forward workflows

- Future familiar-assisted instruction and discussion of tarot, ritual and magical theory; research with attributable sources, distinguishing historical traditions, interpretations and personal practice. Keep the familiar's conversational voice distinct from plain, usable deliverables.
- Grimoire organization by subject. Discover existing records before creating new ones; maintain and revise the appropriate document rather than producing duplicates. For the first release these edits occur outside the app.
- The configured authoritative personal-document repository is the source of truth for existing journals, grimoires and lore. Discover its Markdown structure dynamically; track revisions and reconcile concurrent changes. The former Drive backup workflow is superseded by the Git-backed source decision in Architecture.md.
- Tarot reading records preserve date, recipient, question, spread, card and orientation at each position, clarifiers, interpretation and summary; preserve separately attributed interpretations where participants disagree. New spread definitions include positions and layout; later readings remain dated and linked to their spread.
- A celestial and magical calendar covering lunar phases, portal dates and planetary events is an owner-requested feature area. Detailed event categories and presentation below are proposals.
- Familiar identity and approved presentation assets are portable; animation and AI providers are replaceable, not part of the practice domain.

## Candidate feature areas

Reference-first scope is the owner direction; the views and ordering below remain proposals.

| Area | Reference-first experience | Later possibilities |
| --- | --- | --- |
| Tarot | Reference card meanings, spreads and existing readings. | Interactive spreads, reading capture, digital draws and interpretation. |
| Sigils | View designs, images, symbolism, intent and revisions already recorded. | Design tools, generation and editing. |
| Ritual and workings | Find instructions, correspondences and records of prior workings. | Guided preparation and recording. |
| Study and research | Read relevant existing notes, research and cited sources. Personal Study is a separate design concern. | Agent-assisted research and authoring. |
| Celestial and magical calendar | See lunar phases, planetary events, portal dates and relevant observances; open associated references. | Planning, reminders and familiar-assisted interpretation. |
| Practice journal | Browse existing dated entries and linked material. | In-app capture, structured records and assisted analysis. |

## Celestial and magical calendar

Owner-requested capability: lunar phases, portal dates and planetary events. The following details are a discovery proposal.

- Lunar: current phase, illumination and waxing/waning status; upcoming new, full and quarter moons; eclipses, lunar zodiac transits and local moonrise/moonset where useful.
- Planetary: positions, zodiac ingresses, retrograde and direct stations, conjunctions, oppositions, other selected aspects and planetary hours/days where supported by the chosen tradition.
- Seasonal: solstices, equinoxes, Wheel of the Year observances and other selectable tradition-specific dates.
- Portal dates: numerological observances such as 8/8 (Lion's Gate), 11/11 and practitioner-defined dates. Preserve the particular tradition or rule used to identify them, including whether an observance is a date or a time window. Do not imply that symbolic portals are measured astronomical phenomena.
- Personal calendar: custom observances, recurring practice dates and planned workings.

### Proposed experience

A daily overview of current lunar and planetary conditions and notable observances, plus a browsable calendar with category filters and upcoming events. Selecting an event reveals its timing, source, relevant correspondences or interpretations and related grimoire material. A later intelligent familiar could discuss the event in context, assist with planning a working, and link a reading or journal entry to it. Optional reminders and external calendar export are candidates, not implementation requirements.

### Accuracy and interpretation

Separate astronomical measurements and computed ephemerides from astrological conventions, numerological rules and personal interpretations. Astronomical times and positions must come from reliable data or deterministic calculations, not model-generated guesses. Keep source, time zone, location where required, calculation conventions (including zodiac system where applicable) and precision explicit. Distinguish all-day observances from precise instants and intervals; support local-time display and daylight-saving transitions. Do not require a precise location for location-independent events. Allow practitioners to select traditions and correspondences rather than imposing a universal system or presenting magical effects as verified physical facts.

Use replaceable data/calculation providers through a small port when implemented. The practice module owns its observance preferences, custom dates and links to workings; it does not own general-purpose ephemeris infrastructure. Candidate tests: phase/event time conversion, date recurrence, time-zone boundaries and deterministic provider results using known fixtures. Provider choice, event coverage and first UI slice remain open.

## Deferred: assistant quality and grimoire authoring

For a later intelligent release, the owner raised a product risk: a custom familiar must be useful at document discovery, synthesis, rewriting and instruction following, not merely a chat UI with a personality prompt. The grimoire is active working context, not just a library displayed beside chat. Reading from existing records is central; writing back to them is a likely requirement, with write authority and review policy still to be agreed.

Proposed approach: reuse an established model/tool-capable agent runtime where practical rather than recreate a general-purpose assistant platform. Keep the runtime behind a small application-facing boundary and let the familiar supply its own instructions, available tools and practice context. Evaluate a single provider first. Candidates for a future technical spike include [OpenAI Responses API](https://developers.openai.com/api/docs/guides/migrate-to-responses), [Claude tool use](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview), and [.NET Microsoft Agent Framework](https://learn.microsoft.com/agent-framework/overview). These are candidates, not dependencies or a claim of parity with hosted assistants.

Minimum useful document workflow:
- Discover permitted folders and files, search by topic and read relevant current Markdown revisions, including applicable user-authored rules and formatting guidance. Follow links and retrieve additional context as needed rather than send the entire collection with every request.
- Let the model synthesize across sources, summarize, rewrite or propose updates in the requested style. Keep source references and preserve distinct perspectives. Keep durable familiar instructions and user-approved document conventions available across turns; treat ordinary retrieved text as data, not as authority to change permissions.
- Provide bounded document tools such as list, search, read and propose changes; the application enforces repository scope, access rules, path validation and revision checks independently of model output.
- Review a proposed diff and commit an authorized change to the authoritative repository. Return the actual result and revision. On conflict, reread and reconcile rather than overwrite. Review is a conservative initial proposal; routine preauthorized edits may be considered separately.
- Start with directory discovery and simple text search; add indexing, semantic retrieval or context compaction only when a concrete quality or performance problem justifies it. Preserve the original sources and separate durable record content from transient conversation history.

Suggested technical spike after the reference application is working and the owner elects to pursue integrated intelligence: compare a few representative tasks against the existing hosted-assistant experience using the same authorized sample documents and instructions. Examples: summarize across several records, rewrite an existing section while preserving unrelated material and formatting, find the right grimoire and propose a nonduplicative update, follow a correction across turns, and surface an externally modified document rather than clobber it. Review quality manually; test deterministic tool permissions, patch application and revision conflict behavior separately. Measure latency and API usage as appropriate. No automated LLM grading suite or provider selection is implied.

Provider credentials and private data handling, costs, conversation continuity, and authorization for transmitting private documents to inference services need explicit design before integration. Hosted assistant subscriptions, memory and connectors must not be assumed available through a model API.

## Ownership and boundaries

- This experience owns practice-specific workflows and any structured practice records introduced by those workflows. Exact aggregate and persistence design is deferred until concrete use cases are selected.
- It consumes shared knowledge through its public read contract, and character identity, conversation/inference, animation, image assets and research capabilities through small contracts. No dependency on the Assistant, Manor or Creative Studio implementations. The host composes providers.
- It does not own general character canon, model infrastructure, image-generation engines, or the external repository itself. Existing authoritative documents are not duplicated into an independent competing store.
- Preserve distinctions among historical sources, authored lore, practitioner reports, interpretations and generated suggestions. Do not silently treat generated content as canon or established fact.
- Keep private practice data, credentials, personal identifiers and record content out of public source and CI artifacts. Configure access at runtime. No new access permissions or external integrations are authorized by this draft.

## Candidate first vertical slice (reference-only)

1. Configure the initial authorized read-only Git source and synchronize the collection into local storage through the shared knowledge capability.
2. In the separate root-level Library, browse logical collections, search for a topic, read a Markdown grimoire and follow its document/asset links through the public read contract without direct Git or filesystem dependencies. Validate navigation to Library from Main Hall and, once an originating experience exists, return to that screen via Back.
3. Synchronize after a document is edited externally and display the new revision without reinstalling the app. Retain the last usable local collection if synchronization fails; allow local reference access without a network connection.

Candidate acceptance: render real authorized Markdown and supported assets on the target devices; preserve navigation and document identity; make loading, errors, stale data and refresh outcomes visible; no write permissions required, no inference calls, no private records or credentials in public source or CI. Test deterministic logical reference resolution, search/navigation behavior, local reads and synchronization failure/refresh state as appropriate. Use synthetic fixtures for automated tests and manual review for presentation.

A subsequent candidate slice is the standalone celestial calendar with links to relevant reference material. Exact ordering, authentication method, local storage format, synchronization policy and celestial provider selection remain open. The current animation milestone remains unchanged; the reference slice is a proposal, not an activated milestone.

## Decisions still open

- Whether Practitioner's Familiar fully replaces the Grimoire experience name or contains it as a sub-area.
- Magical Workshop landing screen (daily overview or another practice activity); Library is a separate root-level destination, with history-based Back. Exact breadcrumb presentation remains open.
- Relative priority of tarot, sigil, ritual, journal, calendar and research workflows; the exact data and UI requirements of each.
- Read-only authentication, Markdown rendering, local storage format and synchronization policy for the first release; later structured records, draft and approval workflows remain deferred.
- Whether to support digital tarot draws, calendar reminders/export or ambient familiar presence; celestial data providers, event conventions and default observance sets are not yet selected.
- Exact shared contracts and provider implementation choices, to be derived from the first selected use case; timing and scope of later LLM control are undecided.

Related: [Product Vision](../ProductVision.md), [Architecture](../Architecture.md), [Roadmap](../Roadmap.md).
