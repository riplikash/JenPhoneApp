# Product vision

Jen is a personal AI ecosystem combining intelligent assistants, animated companions, immersive worlds and creative production. Character identity is independent of the model and visual renderer. The application should feel inhabited, not merely operated.

## Experiences
Main Hall is the root navigation hub. Experiences are peer destinations, and cross-experience Back follows the user's actual navigation history rather than a fixed hierarchy.

- [Library](modules/Library.md): root-level general reference experience over the shared knowledge collection; accessible from Main Hall and other experiences, with Back returning to the originating screen.
- Assistant: streaming chat, files, voice, projects, tools, artifacts, research, agents and eventually scheduled work. Aim for useful ChatGPT/Claude capabilities rather than exhaustive parity.
- Companions: expressive animated characters, idle presence, gestures, voice, relationships and optional initiative. Party members may be companions, agents or both. RPG-inspired HP/MP/stamina may represent real usage, premium inference and execution budgets; expose actual costs and avoid spending pressure.
- Succubus Manor: persistent immersive setting inspired by character roleplay platforms. Rooms, inhabitants, lore, scenarios, narration, world state, exploration and branching. Distinguish canon from hypothetical scenes and do not silently promote generated events to canon. Other worlds should be portable packages, not hardcoded.
- [Practitioner's Familiar](modules/PractitionersFamiliar.md) (discovery draft): reference-first magical study and practice experience with specialized tarot, ritual, sigil, journal and research references and a celestial/magical calendar. General document browsing belongs to the independent Library. Authoring remains in external assistants initially; integrated intelligence and document writes are deferred. Detailed reference views are discovery candidates.
- Creative Studio: image generation/editing, character design, style and reference libraries, sigils, sprite production, world art, branching revision history. Generation is a capability usable by any experience, not a dependency on Studio. Preserve approved visual references independently of providers; later support bounded review/retry workflows if useful.

## Shared concepts
Portable character identities, manifestations, appearance, voices, lore, scoped memories, relationships, projects and assets. Distinguish authored companions from representations of user personas/headmates. Multiple user personas and separate accounts; sharing a template does not share private memories. Character canon is distinct from learned memory and transient narrative state.

Provider-independent model and graphics adapters; hosted and local inference may be supported subject to capabilities, licensing, applicable rules and account permissions. Long-term product supports lawful adult-only creative experiences with enforced separation from minor accounts. Initial milestone is content-neutral. Do not assume ChatGPT/Claude subscriptions include API access or native project/memory access.

Android-first adaptive layouts for Galaxy Fold and Flip. Cover screens, widgets, overlays and ambient presence are later experiments. User-owned/exportable data and assets. Keep personal content outside the public source repository.
