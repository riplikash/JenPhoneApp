# Milestone 01: Animation Playground

## Goal
Get a large, attractive animated Pocket Jen onto a real Android phone. Validate modular playback and rendering through a usable vertical slice, without AI, database, backend or authentication.

## Experience
- Upper half of available content area is an uninterrupted character stage; Jen should occupy roughly 75–85% of its height, with room for motion. Preserve aspect ratio, transparent background and consistent alignment. Subtle atmospheric background; visual theme provisional.
- Lower half contains large touch-friendly buttons for all nine animation states, directional gaze controls (16 directions), playback speed and loop/reset controls. Controls are driven by asset metadata rather than Jen-specific hardcoding.
- Idle on launch. Selecting a state starts playback. Suggested default 8 FPS, adjustable 1–24; idle/run/wait/work/review loop, wave/jump/failure play once then return to idle by default. These timings and defaults are provisional. Gaze selects a static directional frame, not an animation sequence.
- Folded Fold and open Flip use upper/lower arrangement; optionally experiment with side-by-side stage and controls on unfolded Fold, preserving state during resizing. Cover-screen support deferred.

## Implementation
Read docs/Assets.md; retrieve original binaries and inspect actual dimensions, alpha, labels, alignment and frame mapping before assuming preview sheets are runtime atlases. Prepare a portable asset package as needed without regenerating character art. Keep importer/renderer separate from playback logic. A small animation port and concrete sprite adapter are sufficient. Dispose timers/rendering resources with lifecycle; avoid unnecessary redraws. Use existing assets, not mockup art.

## Acceptance
- [ ] Original Pocket Jen package loaded and actual frames rendered.
- [ ] Idle plays on launch; every available state can be triggered.
- [ ] Frame counts and directional mapping correct; no blank cells or labels drawn.
- [ ] Playback speed, loop and reset work; one-shot completion returns to idle.
- [ ] Stage is visually prominent, no distortion or clipping.
- [ ] Renderer replaceable without changing playback domain; character-specific data external.
- [ ] Focused tests for frame advancement, looping, one-shot completion, switching, atlas coordinates and gaze selection.
- [ ] Build and deploy on Galaxy Fold; verify Flip compatibility and adaptive layout on target devices.

Manual visual review is sufficient; no rendering test framework. Record actual build/test/device outcomes in ProjectState.md.
