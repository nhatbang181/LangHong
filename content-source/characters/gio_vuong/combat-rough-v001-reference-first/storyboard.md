# Gió Vương combat rough v001 — attacker-only storyboard

Identity authority: `combat-master-v001/processed-exact-side/combat_master-1.png` (candidate B selected by the user).  
Motion authority: `motionref.user-batch-005.action-sheets-018-orange-haired-martial-artist-action-sheet`.  
The reference supplies pose order and mechanics only. Every output drawing must be a complete redraw of Gió Vương with exactly two arms and two legs, facing screen-right.

Review implementation status is tracked in `README.md`. This storyboard is the intended motion contract; generated roughs remain replaceable until the user approves each family.

Gameplay simulation remains 60 Hz. The drawing cadence below targets roughly 10–12 authored drawings per second; contact hit-stop holds a contact drawing instead of inventing filler drawings.

## Locomotion

### Walk — 8 unique drawings, looping

| Drawing | Pose | Weight/root | Timing intent |
|---:|---|---|---|
| W1 | near foot forward contact, far heel lifting; opposite arm forward | weight begins on near heel; root level | 2 ticks |
| W2 | near foot flat/down, far toe leaves ground | weight settles near leg; pelvis lowest | 2 ticks |
| W3 | far leg passes under pelvis, knee bent | single support near leg; root rising | 2 ticks |
| W4 | far foot reaches forward, near heel lifts | weight transfers toward far heel | 2 ticks |
| W5 | far foot forward contact, exact opposite of W1 | weight begins on far heel | 2 ticks |
| W6 | far foot flat/down, near toe leaves ground | weight settles far leg; pelvis lowest | 2 ticks |
| W7 | near leg passes under pelvis | single support far leg; root rising | 2 ticks |
| W8 | near foot reaches forward, far heel lifts | prepares seamless W1 | 2 ticks |

Near/far limb topology and shirt opening/pattern must never swap or mirror between drawings.

### Run — 8 unique drawings, looping

R1 forward contact; R2 compression; R3 drive; R4 flight; R5 opposite contact; R6 compression; R7 drive; R8 flight. Torso leans forward consistently, head has a shallow vertical arc, arms oppose legs, and the root advances in gameplay rather than being baked into sprite displacement.

## Basic JJJ chain

Each stage is a separate action clip. The next `J` accepted inside the authored buffer/cancel window advances one stage. No next input means clean recovery to neutral. Hit, block, and whiff are separate branches; target and impact are never baked into attacker drawings.

### J1 — Tạt Mạng: short open-palm straight, 6 drawings

| Drawing | Phase | Attacker-only pose | Suggested hold |
|---:|---|---|---:|
| A1 | ready | compact side guard, hands empty, rear heel grounded | 2 ticks |
| A2 | anticipation | striking shoulder and elbow pull back; weight loads rear leg | 2 ticks |
| A3 | startup | front foot plants, pelvis begins forward rotation | 1 tick |
| A4 | release/contact | open palm reaches chest/face line; rear hand guards jaw; front knee braced | 1 tick + hit-stop on hit |
| A5 | recoil/cancel | striking elbow retracts halfway; torso remains ready to flow into J2 | 1 tick |
| A6 | recovery | weight recenters into guard; can return to neutral | 2 ticks |

Force travels rear foot → pelvis → shoulder → palm, horizontally screen-right. Root shift is short and controlled.

### J2 — Đẩy Sóng: two-hand shove, 6 drawings

| Drawing | Phase | Attacker-only pose | Suggested hold |
|---:|---|---|---:|
| B1 | chain pickup | begins from A5 with both hands gathering near ribs | 1 tick |
| B2 | anticipation | elbows fold, chest pulls back, weight on rear leg | 2 ticks |
| B3 | startup | short step/slide forward; pelvis and shoulders square toward force | 1 tick |
| B4 | release/contact | both palms extend together at sternum line; back leg drives, front leg braces | 1 tick + hit-stop on hit |
| B5 | follow-through/cancel | elbows soften but hands stay forward; prepares knee chamber for J3 | 1 tick |
| B6 | recovery | hands withdraw, stance regains balance | 2 ticks |

The shove is a body normal, not a projectile and not a persistent entity.

### J3 — Đạp Bay: front thrust kick finisher, 6 drawings

| Drawing | Phase | Attacker-only pose | Suggested hold |
|---:|---|---|---:|
| C1 | chain pickup | hands guard; weight fully settles on rear/support leg | 1 tick |
| C2 | anticipation/chamber | front knee lifts clearly toward chest; toes pulled back | 2 ticks |
| C3 | startup | pelvis drives forward while support knee and ankle brace | 1 tick |
| C4 | release/contact | heel thrusts horizontally screen-right; leg is extended, not merely raised; torso leans slightly back | 1 tick + stronger hit-stop on hit |
| C5 | recoil | knee returns to chamber before foot drops; hands still guard | 1 tick |
| C6 | recovery | kicking foot returns to ground and stance settles | 3 ticks |

The finisher has the clearest knockback direction. It has no wind FX in the basic chain; a later named wind special can use a separate body/FX family after this attacker motion is approved.

## Why six drawings per attack

Six gives every action a readable guard/load/release/contact/recoil/recovery structure, fits a stable 2x3 generation layout, and avoids fake in-betweens. Runtime timing comes from holding these drawings at 60 Hz. This is more useful than a larger sheet containing repeated or anatomically unstable filler.
