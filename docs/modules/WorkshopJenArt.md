# Workshop Jen: animation asset production

Status: art discovery and asset-production handoff, 2026-12-13. Separate from the active Pocket Jen animation milestone. No production Workshop atlas exists yet.

## Art direction

Jen is the dedicated magical advisor of the Workshop. Use the owner's preferred primary portrait for mature, warm, detailed character design and cozy workshop atmosphere; use the second portrait for clearer, simpler and more expressive eye, brow and mouth construction. Preserve red skin, dark wavy hair, golden eyes, curved horns, pointed ears, wings, tail and cream knit clothing. Use a seated upper-body/close-up presentation. This is not Pocket Jen's chibi artwork.

The same upper-body character frames should serve folded portrait and unfolded wide layouts; independent facial layers are deferred. Maintain consistent head geometry, scale, lighting and attachment points; adapt composition and crop rather than stretching the character. Keep scenery, desk and foreground props separate from the character. Exact pose and rendering style need visual approval.

## Visual references

The exact source portraits and UI concepts are saved in the owner's private ChatGPT file Library folder `Workshop Jen References` (not the app's Library module or the public repository). A previous new thread started from scratch despite this handoff. Before calling image generation, retrieve and visually inspect the actual source portraits, then ensure they are present as image references in the generation context. Reading this Markdown or finding filenames alone is not sufficient. If reference images cannot be loaded into the generation context, stop and identify the missing access rather than generating a new Jen from text. Do not assume prior-thread images are automatically available.

- `Workshop-Jen-primary-reference.png`: first user-supplied portrait (4455.png), primary visual identity and rendering/mood.
- `Workshop-Jen-face-style-reference.png`: second user-supplied portrait (4453.png), clearer face and expression style.
- `Workshop-Jen-Character-References.png`: both original portraits side by side (left primary, right face style), prepared as a single convenient attachment; verified retrievable. This is a reference image, not a sprite sheet.
- `Workshop-unfolded-concept-recovered.png`: exact copy of the wide Workshop UI concept, verified retrievable; use this copy if the original listing fails.
- `Workshop-folded-concept.png`: portrait Workshop UI concept.

UI concepts are visual references only; their invented energy meters, sample celestial data, labels and authoring actions are not requirements or validated data. Keep reference-first scope.

## V1 animation production (owner-directed scope)

Keep the initial set small, attractive and usable. One separate sprite sheet per animation sequence, full upper-body frames with facial expression included. Do not start with a separate face sheet, independently animated wings/tail, head-turn system, mouth phonemes, layered rigs or combinatorial compositing. Those ideas are deferred until the basic set is working.

1. Start with the visually verified reference portraits and a clean seated, close-up base pose with the face readability of the second portrait. Produce the first actual idle/breathing sequence (suggested 6–8 frames, loop; blink may be included). Review identity, pose, framing and motion before moving to other sequences.
2. Candidate subsequent sheets: reading (6–8 frames, loop), writing (6–8, loop), greeting (6–8, one-shot), resting/attentive (4–6, loop). Frame counts and precise motion are provisional. Generate and review individually, not as a combined artboard.
3. All sequences use consistent character design, framing, camera angle, scale, lighting, anchor and frame dimensions. Same frames may be cropped/scaled for both folded and unfolded layouts. Keep decorative scenery separate. Use the existing playback capability when practical; no LLM required.

For a fresh image-generation thread, the first task is the actual idle animation art, not a planning board or elaborate asset system. If clean sheet generation fails, produce individual consistent frames and pack them later. Do not invent or silently change approved visual identity.

## Deliverables and verification

Generate one plain sheet per asset family/sequence with equal cells, transparent background, no labels, borders, decorative layout or documentation embedded in the pixels. Keep a separate frame map/metadata. If the generator cannot produce a reliable sheet, generate and align individual images before packing. Use actual PNG pixel inspection, not a visual assertion of alpha or promised metadata. Confirm dimensions, cell count, empty margins, anchor alignment, consistent face, clipping, and clean compositing; preview loops and both screen layouts. Manually review artwork; no elaborate automated image evaluation framework required.

Three attempts at sprite sheets in the design conversation produced decorative presentation boards rather than clean atlases. Each actual file was 1536 x 1024 RGBA; alpha extrema were (21,252), (30,252), and (1,252), respectively, with no fully transparent pixels. They contain labels, backgrounds and incompatible layout regions; do not crop them blindly or treat depicted frame counts as actual assets. Do not use them as source art for the next generation. Start from the original portraits and consult the saved UI concepts for framing; do not use the failed boards as image references.

No assets from these failed attempts were committed. New runtime artwork remains subject to owner review and publication approval. The next conversation should focus on the first simple idle sheet and visual review; technical packing, metadata and integration can follow in Codex. Do not switch the active development milestone as part of this art task.
