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

## Owner-supplied runtime atlas (2026-12-11)
The owner supplied `9773.png` in the Phone App project conversation. Binary inspection confirms 1536 x 2288 RGBA, actual transparency, 8 x 11 cells of 192 x 208, and exactly 73 nonempty and 15 fully transparent cells in the documented row counts. Visual inspection shows unlabeled sprites in the expected order. SHA-256: `d83e32b3cd5a284f0ee31cdec15ce6a25664588a1f0daae76fb863b58ae9da93`. Use this file directly; no preview extraction required. Exact provenance/revision and playback appearance have not been independently verified. Keep the binary local or private until public distribution is explicitly approved. Retrieve the owner upload from project conversation/Library on resume if available.

## Publication decision
The owner approved committing Jen's generated character artwork and sprite atlases to the public repository on 2026-12-11. The approved runtime PNG is at `src/Jen.App/wwwroot/assets/pocket-jen/atlas.png`. Version runtime assets and sanitized animation metadata alongside code for reproducible builds. Private lore, conversations, credentials and unrelated private assets remain excluded. This supersedes earlier publication restrictions for these approved assets.

## Room backgrounds (2026-12-28)
The Entry Hall and Magical Workshop styles referenced `wwwroot/assets/manor-atrium.png` and `workbench.png`, neither of which was tracked on any available app branch. The original exact assets were unavailable in this checkout and the saved reference archive. Added newly generated, generic character-free room backgrounds as optimized WebP assets at the corresponding stylesheet paths (1280 pixels wide); these are replacement development assets, not recovered originals or private Manor lore artwork. A JS check verifies the expected files are packaged with the source. Retain the original CSS crop/gradient and replace these assets with the originals if recovered and authorized for publication.
