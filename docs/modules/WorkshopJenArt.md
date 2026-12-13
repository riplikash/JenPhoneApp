# Workshop Jen: animation asset production

Status: owner-approved layered body and face asset handoff, 2026-12-13. Separate from the active Pocket Jen animation milestone. Runtime integration, wings, and tail are still pending.

## Current animation assets

See the [Jen animations folder](../../assets/magical-workshop/jen/animations/README.md) and its [machine-readable animation map](../../assets/magical-workshop/jen/animations/animation-map.json). The body and face use matching 192 × 208 cells. Use the direct-looking smile by default; sample the 10-second body cadence and the independent 200 ms blink on separate clocks. The files are approved for this public repository; the private reference portraits and mockups remain excluded.

## Art direction

Jen is the dedicated magical advisor of the Workshop. Use the owner's preferred primary portrait for mature, warm, detailed character design and cozy workshop atmosphere; use the second portrait for clearer, simpler and more expressive eye, brow and mouth construction. Preserve red skin, dark wavy hair, golden eyes, curved horns, pointed ears, wings, tail and cream knit clothing. Use a seated upper-body/close-up presentation. This is not Pocket Jen's chibi artwork.

The same layered character assets should serve folded portrait and unfolded wide layouts; the face, wings and tail must be independently animatable. Maintain consistent head geometry, scale, lighting and attachment points; adapt composition and crop rather than stretching the character. Keep scenery, desk and foreground props separate from the character. Exact pose and rendering style need visual approval.

## Visual references

The exact source portraits and UI concepts are saved in the owner's private ChatGPT file Library folder `Workshop Jen References` (not the app's Library module or the public repository). A previous new thread started from scratch despite this handoff. Before calling image generation, retrieve and visually inspect the actual source portraits, then ensure they are present as image references in the generation context. Reading this Markdown or finding filenames alone is not sufficient. If reference images cannot be loaded into the generation context, stop and identify the missing access rather than generating a new Jen from text. Do not assume prior-thread images are automatically available.

- `Workshop-Jen-primary-reference.png`: first user-supplied portrait (4455.png), primary visual identity and rendering/mood.
- `Workshop-Jen-face-style-reference.png`: second user-supplied portrait (4453.png), clearer face and expression style.
- `Workshop-Jen-Character-References.png`: both original portraits side by side (left primary, right face style), prepared as a single convenient attachment; verified retrievable. This is a reference image, not a sprite sheet.
- `Workshop-unfolded-concept-recovered.png`: exact copy of the wide Workshop UI concept, verified retrievable; use this copy if the original listing fails.
- `Workshop-folded-concept.png`: portrait Workshop UI concept.

UI concepts are visual references only; their invented energy meters, sample celestial data, labels and authoring actions are not requirements or validated data. Keep reference-first scope.

## V1 animation production (owner-directed scope)

The owner clarified that simple v1 means a limited number of animation sequences, not abandoning independent facial, wing and tail animation. Use four character components: body/head/hair, face, wings and tail. Background and desk/foreground props remain separate. One sheet per animation series, not an omnibus board. Defer elaborate head turns, lip sync, skeletal rigs and large expression libraries.

Proposed minimal production order:
1. Establish a clean seated base composition from the actual approved portraits. Define consistent frame bounds, attachment points and layer occlusion. Obtain separate base body/head/hair, wings and tail assets; the underlying facial area must support interchangeable expressions without double features or seams.
2. Face: neutral/attentive, warm smile, thoughtful, and a simple open/half-closed/closed blink cycle. Use a fixed head orientation and align facial features precisely.
3. Wings: one gentle flex or settling loop. Tail: one gentle sway loop. Keep attachment points fixed; additional gestures can follow later.
4. Body: gentle breathing/idle loop; reading and writing are candidate subsequent sequences after compositing is proven. A small greeting gesture is optional. Exact frame counts, timing and layer masks are not locked.
5. Preview all four layers together in both folded and unfolded layouts. Check that independent motion does not create seams, double features, drifting anchors or clipping. Reuse the existing playback capability where practical; no AI or full skeletal animation engine required.

Keep each sequence small (for example 3–6 unique frames initially). If generation cannot reliably isolate and align components, establish a single clean base first and derive separate component images using appropriate image editing. Do not mistake an illustrated reference board or flattened blink sequence for the layered runtime assets. No multilayer renderer has been implemented or tested.

## Deliverables and verification

Generate one plain sheet per asset family/sequence with equal cells, transparent background, no labels, borders, decorative layout or documentation embedded in the pixels. Keep a separate frame map/metadata. If the generator cannot produce a reliable sheet, generate and align individual images before packing. Use actual PNG pixel inspection, not a visual assertion of alpha or promised metadata. Confirm dimensions, cell count, empty margins, anchor alignment, consistent face, clipping, and clean compositing; preview loops and both screen layouts. Manually review artwork; no elaborate automated image evaluation framework required.

Three attempts at sprite sheets in the design conversation produced decorative presentation boards rather than clean atlases. Each actual file was 1536 x 1024 RGBA; alpha extrema were (21,252), (30,252), and (1,252), respectively, with no fully transparent pixels. They contain labels, backgrounds and incompatible layout regions; do not crop them blindly or treat depicted frame counts as actual assets. Do not use them as source art for the next generation. Start from the original portraits and consult the saved UI concepts for framing; do not use the failed boards as image references.

No assets from these failed attempts were committed. New runtime artwork remains subject to owner review and publication approval. The accepted body and face sheets are linked above. Wings and tail assets, then integration and device review, remain separate next steps. Do not switch the active development milestone as part of this art task.
