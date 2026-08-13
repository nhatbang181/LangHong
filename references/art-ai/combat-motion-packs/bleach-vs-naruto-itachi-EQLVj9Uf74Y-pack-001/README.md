# Combat motion reference pack 001 — Itachi combo frame-step

**Source:** [Bleach Vs Naruto 3.5 - Perfect Combo Itachi](https://www.youtube.com/watch?v=EQLVj9Uf74Y)  
**Captured:** 2026-08-09  
**Purpose:** motion/timing study for original Làng Hóng combat; not a style-copy, training or runtime asset source  
**Rights status:** external reference, analysis-only; screenshots and derived contact sheets must not enter `game/`, Addressables, model conditioning or a release build

## Capture method

- Opened the user-supplied YouTube URL in the in-app browser.
- Confirmed a `23.241 s` source duration and paused playback after initializing the decoder.
- Used YouTube frame-step (`.`) at approximately `30 fps`.
- Captured ten coarse points across the clip, then every encoded video frame in five purposeful windows.
- Retained full browser screenshots for traceability; contact sheets/GIFs crop to the visible gameplay area.

| Window | Encoded frames | Time range | Review purpose |
|---|---:|---:|---|
| `w01-ground-entry` | 76 | `0.000–2.500 s` | neutral hold, spacing and rapid reposition |
| `w02-close-impact` | 30 | `6.670–7.637 s` | compression, cross-through, contact flash and follow-up |
| `w03-crow-chain` | 36 | `11.217–12.383 s` | attacker/airborne-victim relationship and two-hit cadence |
| `w04-air-vortex` | 40 | `15.763–17.063 s` | dense aerial hit chain, motif layering and transition |
| `w05-finisher` | 42 | `17.987–19.353 s` | large-effect expansion/collapse and victim aftermath |

Total native-step evidence: **224 frames**. This pack intentionally uses purposeful bursts rather than duplicating the full video.

## What the frames demonstrate

1. Combat readability comes from a three-part composite: attacker key pose, victim reaction/trajectory and contact VFX. Reviewing a body-only pose sheet cannot prove combat feel.
2. Spacing is highly non-uniform. Neutral/setup may hold for many video frames, while cross-through, contact and redirection happen within a few frames.
3. The close-impact window moves from close stance at `6.670 s` to a low cross-through by roughly `6.803–6.870 s`, then exposes the contact effect around `6.970–7.137 s` before the next beat. The held contact presentation is not evidence that gameplay authority comes from art.
4. The crow-chain window presents clear contact beats around `11.550 s` and `12.083 s`; between them, the attacker settles/re-aims while the victim remains on an authored airborne path.
5. A signature motif is emitted from the action/contact line and supports the silhouette. It does not float as an unrelated prop far from the hands.
6. Large VFX changes scale and value over time, then clears the screen while victim aftermath continues. A peak flash alone is not a complete attack.

## Implication for Vua Gió Basic 3

`combat-benchmark-v002` passes processor scale/root checks but fails the visual motion gate. Its body, physical fan and gust are three nearby sequences rather than one causal attack. The next motion block must:

- retain the shared approximately three-head side-profile skeleton;
- show a real hand/fan grip and keep the fan in anticipation, release and contact silhouettes;
- use non-uniform authored frame durations;
- include an opponent proxy with hurt/launch/recoil states in the review composite;
- place the gust/impact at the fan force line and confirmed contact point;
- show anticipation → release/smear → contact → overshoot/recoil → settle/cancel, not six evenly spaced posture variants;
- remain presentation-only until the deterministic skill timeline supplies ticks, hitbox and reaction data.

## Derived files

- `frames/`: native-step evidence and per-window pixel-delta CSVs.
- `contact-sheets/`: review sheets plus short 30 fps GIF reconstructions.
- `coarse/`: ten decoded whole-clip checkpoints.
- `build_contact_sheets.py`: reproducible crop/contact-sheet/GIF builder.
- `build_comparison_board.py`: V002-versus-motion-evidence review board builder.
