# Vua Gió combat benchmark v009 — reference-first rough review

Status: **ROUGH REVIEW CANDIDATE — NOT ART-DIRECTION ACCEPTED, NOT PRODUCTION**.

This package combines two independent authorities:

- identity/proportion authority: [`combat_master-1.png`](../../phase0_villager/combat-master-v001/deform-master-v004/processed-exact-side/combat_master-1.png);
- motion authority: selected, visually reviewed rows from the local reference catalog. A `NO_MATCH` result is preserved as a gap instead of being replaced by an unrelated staff/mace pose.

The exact master locks the bald head, side profile, light patterned shirt, black trousers, shoes, limb thickness and approximately `3.7-head` body. The references determine weight transfer, leg phase, anticipation, extension, contact and recovery. Every exported body drawing is a complete-frame swap; no cut joints, mesh deformation, target or baked prop/FX is used.

## Selected review outputs

| Family | Selected output | Drawings | Motion evidence | Review result |
|---|---|---:|---|---|
| Idle | [`idle/processed/candidate-v001/animation.gif`](idle/processed/candidate-v001/animation.gif) | 4 | exact-master restrained breathing | clean containment; deliberately subtle |
| Walk | [`walk/processed/candidate-v001/animation.gif`](walk/processed/candidate-v001/animation.gif) | 8 | user-approved AutoSprite walk plus catalog leg-phase support | contact/down/pass/up alternates correctly; no reversed leg/torso frame |
| Attack 1 — palm | [`attack-1-palm/processed/candidate-v001/animation.gif`](attack-1-palm/processed/candidate-v001/animation.gif) | 4 | selected palm mechanics | empty-hand force line; no fan |
| Attack 2 — kick | [`attack-2-kick/processed/candidate-v002-selected/animation.gif`](attack-2-kick/processed/candidate-v002-selected/animation.gif) | 6 | `kick-schoolgirl-support/source-row-exact.png` for chamber/support/contact mechanics | selected v002 ends grounded; v001 is retained as rejected high-knee-ending evidence |
| Attack 3 — wind release body | [`attack-3-wind-release/processed/candidate-v001/animation.gif`](attack-3-wind-release/processed/candidate-v001/animation.gif) | 4 | `palm/wind-release-support/source-row-exact.png` | gather/compress/release/recover; body only |
| Wind projectile FX | [`fx-wind-projectile/processed/candidate-v001/animation.gif`](fx-wind-projectile/processed/candidate-v001/animation.gif) | 4 | release direction from the same selected wind row | separate FX family; no attacker/target |
| Summoned floor-fan prop | [`fan-prop/processed/candidate-v002-selected/animation.gif`](fan-prop/processed/candidate-v002-selected/animation.gif) | 4 | project-owned v002 fan design | materialize/stopped/spin-up/burst; separate presentation layer |

The uniform GIF duration stored by the processor is for visual review only. Combat simulation remains fixed at `60 Hz`; authored drawings may effectively display at `8–15 fps`, and hit-stop holds an existing contact drawing instead of adding meaningless filler.

## Attacker-only storyboard and timing intent

Runtime values remain typed configuration and are not inferred from these GIFs. The tick counts below are a first review contract, not accepted balance data.

### Attack 1 — close palm (`4` unique body drawings)

| Drawing | Pose | Weight/root | Review ticks |
|---|---|---|---:|
| `A1-1` | empty-hand guard | balanced, root fixed | 4 |
| `A1-2` | shoulders/pelvis compress and load rear leg | rear foot receives weight | 3 |
| `A1-3` | palm releases on one heel-to-hand force line | front leg braces; optional hit-stop holds this drawing | 2 |
| `A1-4` | arm retracts and torso settles to guard | weight recenters; cancel/recovery | 7 |

Four drawings are enough because the gameplay hold belongs on the contact drawing. More generated in-betweens previously produced duplicate/filler poses.

### Attack 2 — short side kick (`6` unique body drawings)

| Drawing | Pose | Weight/root | Review ticks |
|---|---|---|---:|
| `K9-1` | empty-hand side guard | both feet planted | 3 |
| `K9-2` | hips lower and torso loads | support leg receives weight | 4 |
| `K9-3` | knee chambers under pelvis | support knee flexes; not an attack hold | 2 |
| `K9-4` | leg snaps outward | pelvis drives before lower leg; fast drawing | 1 |
| `K9-5` | heel/sole reaches contact line | support leg braces; optional hit-stop holds this drawing | 2 |
| `K9-6` | kicking foot replants and guard returns | grounded recovery/cancel | 6 |

Six drawings are the minimum that preserves load, chamber, fast extension, contact and a visible grounded recovery. The rejected v001 proves why ending on a raised knee is not acceptable.

### Attack 3 — two-hand wind release (`4` unique body drawings)

| Drawing | Pose | Weight/root | Review ticks |
|---|---|---|---:|
| `WBR9-1` | palms gather near chest | balanced root | 4 |
| `WBR9-2` | pelvis and knees compress | weight drops between feet | 5 |
| `WBR9-3` | both palms release forward | rear foot drives, front leg braces; projectile spawns separately | 2 |
| `WBR9-4` | elbows soften and body settles | root returns; cancel/recovery | 7 |

Four body drawings are sufficient because the projectile owns its own four-drawing ignition/travel family. It never needs to be painted into the attacker sheet.

### One-burst fan presentation (`4` unique prop drawings)

`FAN9-1` materialization, `FAN9-2` stopped, `FAN9-3` spin-up, `FAN9-4` active burst. These are presentation assets in the same skill timeline. Phase 1 does **not** create a persistent gameplay entity ID, independent lifetime, periodic multi-pulse state or reconnect snapshot for this fan. Only the configured one-burst active window owns a hitbox.

## QC summary

All selected processor outputs use strict chroma/containment QC.

| Family | Valid | Empty | Edge touch | Clamp | Body-scale CV | Anchor-Y std |
|---|---:|---:|---:|---:|---:|---:|
| idle | 4/4 | 0 | 0 | 0 | 0.0029 | 0.0000 |
| walk | 8/8 | 0 | 0 | 0 | 0.0471 | 0.0442 |
| attack-1-palm | 4/4 | 0 | 0 | 0 | 0.0227 | 0.0283 |
| attack-2-kick | 6/6 | 0 | 0 | 0 | 0.0282 | 0.0333 |
| attack-3-wind-release | 4/4 | 0 | 0 | 0 | 0.0156 | 0.0061 |
| fx-wind-projectile | 4/4 | 0 | 0 | 0 | 0.3082* | 0.0507* |
| fan-prop | 4/4 | 0 | 0 | 0 | 0.0386 | 0.0376 |

`*` FX changes silhouette by design; body-scale/feet metrics do not gate an FX family. Containment still passes.

## Explicit gaps and next approval gates

- No target is baked or generated in this package. Hit/block/whiff and target reactions remain separate action families; whiff produces no target response.
- Exact side-view reference for a human `reach/squat/place/switch/withdraw` floor-fan body sequence remains `NO_MATCH`. Therefore no new fan-deploy body was invented for v009. The fan can currently appear as a summoned presentation layer in the one-burst skill.
- Human cleanup is still required for exact shirt-pattern topology, hands, facial pixels and target-size silhouette before production export.
- Required review order: attacker body GIFs -> separate fan/FX -> optional attacker+FX composite -> target reaction families -> human cleanup -> runtime complete-frame sheets.
- Unity import, compile and tests were intentionally not run.

