# Assets

Pocket Jen version 2 assets were located in the owner's ChatGPT Library (retrieved and inspected on 2026-12-11):
- Pocket Jen - all frames.png
- Pocket Jen - look directions.png
- pet_request.json (select the one with pet_id pocket-jen; other characters have identically named metadata files)

Declared atlas: 1536 x 2288 pixels, 8 columns x 11 rows, cells 192 x 208. 73 populated positions out of 88. Zero-based rows:

| State | Row | Frames |
|---|---:|---:|
| idle | 0 | 6 |
| running-right | 1 | 8 |
| running-left | 2 | 8 |
| waving | 3 | 4 |
| jumping | 4 | 5 |
| failed | 5 | 8 |
| waiting | 6 | 6 |
| running (working) | 7 | 6 |
| review | 8 | 6 |
| look-row-9 | 9 | 8 |
| look-row-10 | 10 | 8 |

Gaze directions clockwise from up in 22.5-degree increments: row 9 covers 0–157.5; row 10 covers 180–337.5. Forward/neutral may use idle pose. Metadata specifies cyan chroma key for generation; do not assume final exports still use it. The named sheets may be labeled previews rather than the runtime atlas; inspect before slicing. Preserve source files and derive runtime assets separately if needed. Do not invent missing frames or redraw the character.

Future packages (Aytee, Pixie, Dancer) should use the same presentation contract, with independent frame metadata and assets. No private asset binaries or library credentials are committed here. Obtain owner-approved runtime assets for distribution; public repository visibility matters.

## Binary inspection (2026-12-11)
The all-frames PNG is 1000 x 1727 RGB, with baked checkerboard, labels, grid lines and frame indices. It visibly contains all 11 rows. The look-directions PNG is 1536 x 1170 RGB, with neutral, 16 full-body directions and 16 close-ups on baked backgrounds. Neither has alpha. These are previews, not the declared runtime atlas. Library title searches for atlas/spritesheet/package did not locate the Pocket Jen runtime atlas. Prefer obtaining the original transparent atlas from the pet-generation workspace; preview extraction is a fallback with quality loss. No binaries published.
