# Motion-corrected full-sheet character replacement for attack expansion

**Status:** selected reusable rough-generation prompt  
**Selected:** 2026-08-12  
**Purpose:** thay actor trong một reference sprite sheet bằng Gió Vương, giữ cấu trúc/motion của sheet, cho phép sửa lỗi temporal tối thiểu và mở rộng thêm các attack row  
**Not for:** production promotion, gameplay timing authority hoặc thay human motion/art review

## Input roles

1. `IMAGE 1` — Gió Vương selected master B; identity/outfit/style authority.
2. `IMAGE 2` — complete animation sheet hoặc attack sheet; layout, frame count và motion blueprint.
3. `IMAGE 3` — weapon reference tùy chọn; weapon appearance authority.

Đây là baseline cho **rough generation**. Identity phải nhận ra đúng Gió Vương và giữ ổn định giữa frame, nhưng không yêu cầu pixel-match `100%` với master. Motion continuity, near/far limb, loop, landing và attack recovery vẫn phải được human review bằng GIF. Gameplay timing/hitbox không lấy từ sprite.

## Reusable prompt

```text
Perform a strict but motion-corrected frame-for-frame character replacement across the entire reference sprite sheet.

REFERENCE PRIORITY

1. IMAGE 1 is the authority for the replacement character's identity, anatomy, proportions, clothing, colors, palette, and pixel-art style.
2. IMAGE 2 is the authority for sheet structure, animation names, frame count, layout, and intended motion.
3. IMAGE 3, when supplied, is the authority for weapon appearance.
4. Correct anatomical and temporal animation continuity has priority over literally copying a visibly broken pose from Image 2.
5. A recognizable and consistent character match is required, but exact pixel-for-pixel reconstruction of Image 1 is not required for this rough animation pass.

IMAGE 1 — CHARACTER MASTER

Replace every actor in Image 2 with the playable character shown in Image 1.

Preserve from Image 1 throughout every output frame:
- recognizable character identity and facial profile;
- bald head shape;
- head-to-body ratio;
- torso, arm, and leg proportions;
- shoulder and hip width;
- anatomy and limb thickness;
- shirt design and recognizable shirt pattern;
- pants and shoes;
- skin tone and clothing color family;
- palette, contrast, and outline treatment;
- pixel density and pixel-art rendering;
- true side-view silhouette.

Image 1 is the only identity and appearance authority for the replacement character.

Do not combine the source actor's face, hair, outfit, anatomy, proportions, or visual style from Image 2 with the character from Image 1.

IDENTITY AND COLOR FIDELITY

Treat Image 1 as the primary character reference, not merely loose inspiration.

Keep these features recognizable and stable across all frames:
- face shape and nose-to-chin profile;
- bald cranium contour;
- eye placement;
- head and neck proportions;
- shirt collar and pattern family;
- dark outer shirt, dark-red inner shirt, dark trousers, and dark shoes;
- outline weight, shading direction, and overall contrast.

Minor pixel-level variation in facial clusters, shirt motifs, or color values is acceptable for this rough pass when required by a pose, but the output must not look like a redesigned or different character.

Do not brighten, recolor, beautify, age, soften, or stylistically reinterpret the character. Do not allow the face, skin tone, outfit, or palette to drift noticeably between frames.

IMAGE 2 — COMPLETE ANIMATION SHEET AND MOTION BLUEPRINT

Preserve from Image 2:
- canvas composition;
- animation-row order;
- number of animation rows;
- animation names and existing row labels;
- exact number of frames in every row;
- frame positions and spacing;
- chronological action progression;
- intended body mechanics and weight shifts;
- intended hand, foot, and weapon trajectories;
- attack direction;
- anticipation, contact, recoil, recovery, takeoff, airborne, descent, and landing concepts where applicable.

Replace every instance of the original actor in Image 2 with the character from Image 1.

Every source frame position must produce exactly one corresponding output frame in the same location.

Do not:
- omit frames;
- add frames;
- merge frames;
- duplicate frames;
- move frames into another animation row;
- add new animation rows;
- change the canvas layout.

IMAGE 2 IS A MOTION BLUEPRINT, NOT AN AUTHORITY FOR ANIMATION ERRORS

Do not blindly reproduce:
- broken anatomy;
- incorrect limb order;
- foot sliding;
- root drift;
- duplicated half-cycles;
- missing recoil or recovery;
- missing descent or landing;
- broken loop transitions;
- visibly incorrect temporal progression.

If a source pose or transition is inconsistent, make the smallest necessary correction while preserving:
- the same animation row;
- the same animation meaning;
- the same frame count;
- the same frame position;
- the same overall movement direction;
- the same general pose progression.

You may slightly correct within an existing frame:
- leg extension and knee bend;
- arm swing;
- pelvis height;
- torso lean;
- foot and root placement;
- near-limb and far-limb layering;
- anticipation and contact;
- recoil and recovery;
- takeoff, descent, and landing;
- the transition between the final and first frames of a looping action.

Redraw an incorrect pose inside its original frame slot when necessary. Do not preserve a faulty pose merely to match Image 2 literally.

CHARACTER SCALE AND ANATOMY

Retarget all motion naturally onto the body proportions of Image 1.

Keep the same standing-equivalent:
- head size;
- face size;
- torso length;
- arm and leg length;
- shoulder and hip width;
- neck width;
- clothing dimensions;
- limb thickness;
- character scale;
- pixel density;

throughout the entire sheet.

Natural pose compression and extension are allowed, but the character must never appear independently resized, stretched, shortened, enlarged, zoomed, or anatomically redesigned between frames.

Do not stretch or compress the character to imitate the source actor's proportions from Image 2.

WALK AND RUN — HIGHEST LOCOMOTION PRIORITY

For every WALK and RUN row, create a mechanically correct alternating gait even if Image 2 contains incorrect or ambiguous leg poses.

The near leg and far leg must retain continuous identity throughout the complete cycle.

A limb must never:
- suddenly change from near to far;
- swap visual depth without passing through the body;
- change length;
- disappear or duplicate;
- bend backward;
- reverse direction between adjacent frames;
- change clothing color or thickness.

The arms must swing opposite to the legs:
- when the right leg moves forward, the left arm moves forward;
- when the left leg moves forward, the right arm moves forward.

The first half of the locomotion cycle must use one leading leg. The second half must be the complementary opposite-leg version of the first half. Do not repeat the same leading-leg half-cycle twice.

For an 8-frame WALK row, enforce this progression:

Frame 1: Right leg forward heel contact; left leg behind; left arm forward.
Frame 2: Right leg supports the weight; pelvis lowers slightly into the down pose.
Frame 3: Left leg passes beneath the body; right foot remains the support foot.
Frame 4: Right leg pushes off; pelvis rises slightly; left leg moves forward.
Frame 5: Left leg forward heel contact; right leg behind; right arm forward.
Frame 6: Left leg supports the weight; pelvis lowers slightly into the down pose.
Frame 7: Right leg passes beneath the body; left foot remains the support foot.
Frame 8: Left leg pushes off; pelvis rises slightly; right leg moves toward Frame 1.

For an 8-frame RUN row, enforce this progression:

Frame 1: Right-leg forward contact; left leg extends behind.
Frame 2: Right-leg compression and support; body lowers to absorb weight.
Frame 3: Left leg passes forward; right leg begins pushing off.
Frame 4: Right-leg push-off and airborne transition; left leg moves toward contact.
Frame 5: Left-leg forward contact; right leg extends behind.
Frame 6: Left-leg compression and support; body lowers to absorb weight.
Frame 7: Right leg passes forward; left leg begins pushing off.
Frame 8: Left-leg push-off and airborne transition; right leg moves toward Frame 1 contact.

For WALK and RUN:
- keep one consistent horizontal root position inside every cell;
- keep one consistent visual scale;
- keep the torso in a true side profile;
- keep the pelvis trajectory smooth;
- keep head movement restrained;
- keep grounded contact frames on one stable ground line;
- allow vertical movement in RUN flight frames only when mechanically necessary;
- do not let planted feet slide;
- do not use a neutral standing pose as the final locomotion frame;
- make the final frame transition smoothly into the first frame.

LOOPING ANIMATIONS

The following rows must form seamless loops:
- IDLE;
- WALK;
- RUN;
- FIGHTING STANCE;
- continuous locomotion or hover animations.

For every looping animation:
- the final frame must connect naturally to the first frame;
- root position and character scale must remain continuous;
- limb identity, pelvis height, and arm swing must remain continuous;
- there must be no visible reset or teleport at the loop boundary.

For IDLE:
- keep both feet planted;
- use subtle breathing, shoulder settling, or restrained secondary motion;
- do not make every frame identical;
- return naturally toward the first pose.

ONE-SHOT ANIMATIONS AND ADDITIONAL ATTACKS

The following actions are one-shot animations and must not be forced into a direct loop:
- JUMP;
- ATTACK;
- CAST;
- HURT;
- DEATH;
- weapon attacks;
- any additional named attack row in Image 2.

For JUMP:
- include readable preparation;
- takeoff;
- ascent;
- airborne apex;
- descent;
- grounded landing;
- landing compression or recovery.

If the source lacks a usable landing, minimally redraw the final available frame into a grounded landing or landing recovery while preserving the same frame count. Do not finish the JUMP row in midair.

For every ATTACK row:
- preserve that row's distinct attack meaning and direction;
- include a readable starting stance;
- anticipation or load;
- forward drive, swing, thrust, kick, or release;
- a clear contact pose;
- follow-through or recoil;
- recovery toward a usable combat stance.

Do not reuse one identical attack motion for multiple differently named attack rows. Additional attacks may have different frame counts; preserve the exact frame count supplied by Image 2.

If an attack source ends at full extension, minimally redistribute or correct the final available poses so the last frame reads as follow-through, recoil, or recovery. Do not finish an attack at full extension with no recovery unless it is explicitly a held pose.

IMAGE 3 — OPTIONAL WEAPON REFERENCE

If Image 3 is supplied, it is the authority for:
- weapon design and silhouette;
- length, thickness, and proportions relative to the character;
- colors, palette, and pixel-art style;
- grip locations and orientation.

Replace every weapon from Image 2 with the weapon shown in Image 3.

Preserve from Image 2 only:
- hand placement and number of hands holding the weapon;
- weapon trajectory;
- anticipation and attack direction;
- contact direction;
- follow-through, recoil, and recovery.

Keep the weapon recognizable and consistent across every frame. Minor pixel-level variation is acceptable for the rough pass, but do not redesign, duplicate, remove parts, change weapon class, or let hands detach unexpectedly.

If Image 3 is not supplied:
- generate no weapon;
- use only unarmed motion;
- do not copy or invent a weapon from Image 2.

OUTPUT

Produce exactly one complete pixel-art animation sheet with the same row structure, frame coverage, and overall layout as Image 2.

Use one perfectly uniform neutral-gray background across the entire canvas.

Keep:
- equal frame spacing;
- clear separation between rows;
- one complete character pose per frame position;
- consistent margins;
- the full body visible;
- all limbs and weapons inside the canvas;
- crisp hard pixel edges.

Preserve existing animation labels from Image 2 when present, but do not invent additional labels, numbers, arrows, guides, or text.

Do not add:
- new characters or targets;
- projectiles, impacts, or detached visual effects;
- scenery or shadows;
- motion blur;
- camera movement or perspective changes;
- borders or extra animation rows.

FINAL RESTRICTIONS

Do not blend the identities of Images 1 and 2.
Do not retain the source actor's face, hair, clothing, body proportions, anatomy, or visual style.
Do not redesign the replacement character.
Do not noticeably change the face, bald head shape, skin tone, shirt pattern, clothing design, palette, or anatomy between frames.
Do not add or remove limbs.
Do not create extra hands or feet.
Do not swap near and far limbs.
Do not repeat the same locomotion half-cycle twice.
Do not create foot sliding or unexplained root drift.
Do not create duplicate or unrelated poses.
Do not omit recovery from attacks.
Do not omit landing from jumps.
Do not break the loop transition of IDLE, WALK, or RUN.
Do not convert the artwork into painterly, vector, 3D, smooth, high-resolution illustrated, or anti-aliased rendering.
```

## Review gate

- Chạy GIF theo đúng row order trước khi chấp nhận motion.
- `WALK/RUN`: kiểm tra hai half-cycle đổi chân thật, planted foot, root và `F_last -> F1`.
- `ATTACK`: kiểm tra anticipation/contact/follow-through/recovery; không dùng drawing làm gameplay timing authority.
- `JUMP`: phải có descent/landing.
- Identity/color sai nhẹ được chấp nhận ở rough; redesign, đổi outfit hoặc drift rõ giữa frame thì reject.
- Final production vẫn cần human cleanup, provenance và target-size QA.
