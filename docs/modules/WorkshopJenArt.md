# Workshop Jen: animation asset production

Status: art discovery and asset-production handoff, 2026-12-13. Separate from the active Pocket Jen animation milestone. No production Workshop atlas exists yet.

## Art direction

Jen is the dedicated magical advisor of the Workshop. Use the owner's preferred primary portrait for mature, warm, detailed character design and cozy workshop atmosphere; use the second portrait for clearer, simpler and more expressive eye, brow and mouth construction. Preserve red skin, dark wavy hair, golden eyes, curved horns, pointed ears, wings, tail and cream knit clothing. Use a seated upper-body/close-up presentation. This is not Pocket Jen's chibi artwork.

The same facial assets should serve folded portrait and unfolded wide layouts. Maintain consistent head geometry, scale, lighting and attachment points; adapt composition and crop rather than stretching the character. Keep scenery, desk and foreground props separate from the character. Exact pose, rendering style, and layer breakdown need visual approval.

## Visual references

Four exact reference images were saved to the owner's private ChatGPT file Library folder `Workshop Jen References` (not the app's Library module and not the public repository). Retrieve these files in the next image-generation conversation; do not substitute descriptions for the images if accessible.

- `Workshop-Jen-primary-reference.png`: first user-supplied portrait (4455.png), primary visual identity and rendering/mood.
- `Workshop-Jen-face-style-reference.png`: second user-supplied portrait (4453.png), clearer face and expression style.
- `Workshop-unfolded-concept.png`: wide Workshop UI concept.
- `Workshop-folded-concept.png`: portrait Workshop UI concept.

UI concepts are visual references only; their invented energy meters, sample celestial data, labels and authoring actions are not requirements or validated data. Keep reference-first scope.

## First experiment (proposal)

1. Establish and review a clean base seated pose, at one fixed head orientation, with separable background and foreground.
2. Produce a separate face/head expression sheet, starting with neutral, attentive, warm smile, delighted, curious and thoughtful; include open, half-closed and closed blink states. Keep the head anchor and silhouette stable; do not vary angle or add hands/props to the head sheet.
3. Test swapping the face/head into the base pose at both layout sizes. Compare for seams, jumping landmarks, scale or lighting mismatch. Full-head replacement versus local face overlays is an open experiment, not a proven technique.
4. Test a gentle idle/breathing cycle. If successful, produce reading, writing, greeting and optional presenting/resting sequences separately. Directional gaze, wing/tail motion and more nuanced expressions may follow. No LLM integration required.
5. Avoid generating all combinations; independent layers are a candidate approach. Reuse existing playback contracts where practical. Canvas/CSS compositing or another presentation adapter can be evaluated in a later coding task; no multilayer renderer has been implemented or tested.

## Deliverables and verification

Generate one plain sheet per asset family/sequence with equal cells, transparent background, no labels, borders, decorative layout or documentation embedded in the pixels. Keep a separate frame map/metadata. If the generator cannot produce a reliable sheet, generate and align individual images before packing. Use actual PNG pixel inspection, not a visual assertion of alpha or promised metadata. Confirm dimensions, cell count, empty margins, anchor alignment, consistent face, clipping, and clean compositing; preview loops and both screen layouts. Manually review artwork; no elaborate automated image evaluation framework required.

Three attempts at sprite sheets in the design conversation produced decorative presentation boards rather than clean atlases. Each actual file was 1536 x 1024 RGBA; alpha extrema were (21,252), (30,252), and (1,252), respectively, with no fully transparent pixels. They contain labels, backgrounds and incompatible layout regions; do not crop them blindly or treat depicted frame counts as actual assets. Do not use them as source art for the next generation. Start fresh from the four saved references.

No assets from these failed attempts were committed. New runtime artwork remains subject to owner review and publication approval. The next conversation should focus on asset creation and visual review; technical packing, metadata and integration can follow in Codex. Do not switch the active development milestone as part of this art task.
