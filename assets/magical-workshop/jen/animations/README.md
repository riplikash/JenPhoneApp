# Magical Workshop: Jen's animations

Start with [animation-map.json](animation-map.json). It names the tracks and poses, maps the atlas cells, and specifies per-frame timing in milliseconds. This is the close-up Workshop Jen, not Pocket Jen.

| Track or state | Asset | Playback |
| --- | --- | --- |
| `breathe` | [body-breathing.png](body-breathing.png), 6 columns × 3 rows | 18 frames, row-major, 2,200 ms total; hold body frame 0 for the remaining 7,800 ms of a 10,000 ms start-to-start period. The shoulders roll back as the chest opens, then both return to rest. The elbows stay planted. |
| `smile` | [face-expressions.png](face-expressions.png), 3 columns × 4 rows | Default face: warm, direct-looking smile. Other named cells are poses, not timed animations. |
| `blink` | Blink cells in the face atlas | Independent 200 ms one-shot. Partial 40 ms → near-closed 30 ms → closed 50 ms → near-closed 30 ms → partial 50 ms → smile. The mouth stays smiling; no blink cadence is specified. |

Both PNGs have transparent 192 × 208 cells. Draw the body cell first and the face cell over it at the same origin, 1:1. Scale the composite as one image. Sample the two track clocks independently: a blink can happen during a breath or between breaths and must not start, stop, or reset the body track.

To sample breathing, use elapsed body-clock time modulo 10,000 ms. For the first 2,200 ms, use the durations in the animation map; afterward show frame 0. The map is an asset handoff, not an implemented renderer contract. Wings and tail are not in this package.
