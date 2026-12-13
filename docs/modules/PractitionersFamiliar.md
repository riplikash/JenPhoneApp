# Practitioner's Familiar

Status: discovery draft, 2026-12-13. Not an implementation milestone.

## Purpose

A dedicated experience for maintaining and developing a personal magical practice with a familiar as instructor, advisor, researcher and working assistant. The familiar's presence should make study and practice feel continuous, while the practitioner retains authorship, interpretive authority and control of their records.

This is more than a general chat persona: the experience combines conversation with durable, structured records and practical workflows. It carries forward the previously discussed Grimoire experience under a broader provisional module name.

## Established requirements and carried-forward workflows

- Familiar-assisted instruction and discussion of tarot, ritual and magical theory; research with attributable sources, distinguishing historical traditions, interpretations and personal practice. Keep the familiar's conversational voice distinct from plain, usable deliverables.
- Grimoire organization by subject. Discover existing records before creating new ones; maintain and revise the appropriate document rather than producing duplicates.
- The configured authoritative personal-document repository is the source of truth for existing journals, grimoires and lore. Discover its Markdown structure dynamically; track revisions and reconcile concurrent changes. The former Drive backup workflow is superseded by the Git-backed source decision in Architecture.md.
- Tarot reading records preserve date, recipient, question, spread, card and orientation at each position, clarifiers, interpretation and summary; preserve separately attributed interpretations where participants disagree. New spread definitions include positions and layout; later readings remain dated and linked to their spread.
- Familiar identity and approved presentation assets are portable; animation and AI providers are replaceable, not part of the practice domain.

## Candidate feature areas (proposed, not approved scope)

| Area | Proposed experience |
| --- | --- |
| Practice library | Browse and search grimoires, journals and relevant lore; open existing records and follow related entries. |
| Tarot | Choose or define a spread, record physical or manually selected cards, discuss interpretations, review and save a reading. Digital draws, deck artwork and randomness rules remain separate design decisions. |
| Sigils | Maintain designs, intent, symbolism, revisions and associated notes; use shared image capabilities when useful. |
| Ritual and workings | Prepare a working, reference relevant material, record what was done and journal observations afterward. |
| Study and research | Ask questions, compare traditions, attach citations, and turn research into a proposed grimoire update. |
| Practice journal | Capture observations, experiences and reflections; connect entries to workings, readings and references without silently changing their meaning. |

## Ownership and boundaries

- This experience owns practice-specific workflows and any structured practice records introduced by those workflows. Exact aggregate and persistence design is deferred until concrete use cases are selected.
- It consumes character identity, conversation/inference, animation, image assets, research and document capabilities through small contracts. No dependency on the Assistant, Manor or Creative Studio implementations. The host composes providers.
- It does not own general character canon, model infrastructure, image-generation engines, or the external repository itself. Existing authoritative documents are not duplicated into an independent competing store.
- Preserve distinctions among historical sources, authored lore, practitioner reports, interpretations and generated suggestions. Do not silently treat generated content as canon or established fact.
- Keep private practice data, credentials, personal identifiers and record content out of public source and CI artifacts. Configure access at runtime. No new access permissions or external integrations are authorized by this draft.

## Candidate first vertical slice (proposal)

1. Open the familiar experience and locate an existing grimoire or reading record.
2. Read its current revision and use it as context in a practice conversation.
3. Prepare a clearly attributable proposed addition or revision.
4. Review the proposed changes and save to the authoritative source, with explicit conflict handling and a retrievable revision.

Candidate acceptance: existing content is not duplicated or overwritten blindly; the user can distinguish source material from generated suggestions; record changes are attributable and recoverable; no direct dependency on another experience; deterministic record validation and revision handling have focused tests when implemented. Manual experience review is sufficient for conversational behavior.

The current animation milestone remains unchanged. The first practice slice and its timing are not yet selected.

## Decisions still open

- Whether Practitioner's Familiar fully replaces the Grimoire experience name or contains it as a sub-area.
- Primary navigation and whether practice begins with conversation, a library, or a particular activity.
- Relative priority of tarot, sigil, ritual, journal and research workflows; the exact data and UI requirements of each.
- How structured practice records map to existing Markdown, how drafts and approvals work, and whether any local/offline state is needed.
- Whether to support digital tarot draws, reminders, calendar-based practice or ambient familiar presence.
- Exact shared contracts and provider implementation choices, to be derived from the first selected use case.

Related: [Product Vision](../ProductVision.md), [Architecture](../Architecture.md), [Roadmap](../Roadmap.md).
