# Vua Gió — combat character kit

**Owner:** Combat Design + Character Art + VFX  
**Trạng thái:** Review v0.1 — complete design candidate, chưa production-approved  
**Phase:** Phase 1 combat marketing slice  
**Module:** Combat  
**Parent spec:** [Combat skill và VFX system](skill-and-vfx-system.md)  
**Canonical owner cho:** character fantasy, command map, moveset, skill timeline candidate, hitbox intent, cancel và VFX/animation asset plan của Vua Gió  
**Last reviewed:** 2026-08-10

**Current art/motion resolution:** exact combat master v004 is the only identity/proportion authority; selected local catalog rows are the choreography authority. Section [10.3.13](#10313-v009-reference-first-rough-package--generated-pending-human-review) supersedes older experimental attack directions and any instruction that said the attack concept was still closed to rough generation. V009 is generated for human review only and is not accepted art direction.

## 1. Mục tiêu thiết kế

Vua Gió là fighter `Zoner/Mobility`: kiểm soát lane bằng gió và quạt máy, đẩy đối thủ ra khỏi khoảng đánh thuận lợi, sau đó đổi vị trí trước khi bị áp sát. Nhân vật phải dễ hiểu trong 30 giây — “giữ nút để tăng nấc gió” — nhưng có chiều sâu từ charge timing, đặt quạt sàn và hướng lướt.

Kit này dùng các nguyên tắc đã học từ Flash/anime fighter: ít nút + hướng tạo nhiều command, mỗi skill có action gate rõ, projectile/attacker/effect là primitive tái dùng. Implementation vẫn clean-room, deterministic và server-authoritative theo parent spec.

### Design pillars

1. **Ba nấc, một nút:** Skill 1 giữ càng lâu thì gió càng mạnh nhưng startup/recovery càng dễ punish.
2. **Quạt là công cụ kiểm soát không gian:** body không vung một vật khổng lồ; quạt máy, rotor và luồng gió là prop/FX tách lớp.
3. **Đẩy để thắng vị trí, không spam damage:** nhiều đòn có push/space control cao hơn raw damage.
4. **Mobility có cam kết:** lướt gió nhanh nhưng tốn Thể Lực và có recovery; không teleport miễn phí.
5. **Đọc được trước khi trúng:** nấc gió, hướng thổi và ultimate capture phải có anticipation khác nhau bằng shape/timing.

## 2. Identity và visual contract

### 2.1 Character markers

- đầu trọc adult-size; không phình cranium để thay thể tích tóc;
- combat side dùng đúng silhouette của [`combat deform master v004`](../../../content-source/characters/phase0_villager/combat-master-v001/deform-master-v004/source-lock.json) mà người dùng đã khóa, khoảng `3.7` skeletal heads; không ép lại mannequin overworld `3.0` đầu, không kéo thân/chân và không đổi độ dày tay/chân giữa action;
- base outfit dùng identity master v001 đã có: áo sơ-mi tay ngắn sáng họa tiết thưa, quần đen, giày tối;
- remote, nếu action cần, là prop presentation riêng; không phải marker bắt buộc được vẽ sẵn trong mọi body frame;
- quạt sàn công nghiệp cách điệu là prop layer riêng, không gắn vào body sheet nhưng phải hiện rõ trong composite của skill dùng quạt;
- stance true-side hơi nghiêng về trước; hai tay giữ guard tự nhiên khi action không dùng prop;
- face/costume/skin markers phải derive từ accepted identity/combat master, không prompt lại độc lập cho từng skill.

Outfit này được quản lý như candidate `costume.vua_gio.pink_shop.v1`, không âm thầm thay `identity master v001` đang dùng áo sáng họa tiết. Ảnh screenshot mới chỉ là reference intake; trước khi dùng làm conditioning/source production phải xác nhận quyền ảnh/video và tạo rights-clean reference hoặc provenance record. Text/UI/comment trong screenshot tuyệt đối không đi vào asset.

### 2.2 Combat equipment decomposition

```text
Body complete-frame source
├─ bald head / face
├─ exact light patterned short-sleeve shirt
├─ black trousers / shoes
└─ empty hands by default

Separate presentation assets
├─ optional switch/remote prop when storyboard requires it
├─ fan rotor motif
├─ industrial floor fan prop
├─ wind ribbon / pressure ring
├─ slash / gust arcs
├─ projectile bodies
├─ hit / block / guard-break impacts
└─ ultimate tornado / abstract comment-card silhouettes
```

Không bake floor fan, wide wind arc hoặc tornado vào body frames. Đây là điều kiện giữ scale/identity ổn định qua mọi action. Tuy nhiên không được thay quạt bằng remote + luồng gió chung chung: mỗi normal/skill mang fantasy “đánh bằng quạt” phải có ít nhất một silhouette quạt/rotor vật lý đọc được trong composite anticipation hoặc release. Quạt, body, gust và impact vẫn là các asset/prefab layer độc lập.

## 3. Role, strengths và weaknesses

| Thuộc tính | Thiết kế |
|---|---|
| Archetype | Zoner / Mobility |
| Skill floor | Trung bình: tap/hold Skill 1 dễ hiểu |
| Skill ceiling | Charge release, fan placement, air reposition và punish spacing |
| Preferred range | khoảng giữa; đủ xa để đọc startup, đủ gần để gust/prop ép vị trí |
| Win condition | đẩy đối thủ về góc/rìa platform, bắt jump/dash bằng anti-air hoặc one-burst floor-fan skill |
| Weakness | close-range normals ngắn; charge/deploy bị punish; recovery lớn ở nấc cao |
| Defense | guard/dodge hệ thống chung; wind dash là escape có cost, không phải invincible reversal |
| Damage profile | thấp-trung bình; thắng bằng vị trí, confirm và Hào Quang |

## 4. Core mechanic — Gió Ba Nấc

Không thêm một meter riêng. `Skill1` dùng hold duration để chọn nấc:

- **Nấc 1 — Gió Mồi:** release nhanh, projectile nhỏ, recovery ngắn.
- **Nấc 2 — Gió Mạnh:** charge rõ, projectile rộng hơn, push/blockstun cao hơn.
- **Nấc 3 — Gió Công Nghiệp:** charge lâu và dễ punish; gust lớn, guard damage/space control mạnh, không unblockable.

UI hiển thị ba nấc bằng rotor/ring count và âm motor tăng pitch; không bắt người chơi đọc số. Release giữa threshold dùng nấc cao nhất đã đạt. Bị hit trong charge hủy skill và không tạo projectile. Charge không được giữ vô hạn; đạt nấc 3 chuyển sang bounded hold rồi auto-release hoặc cancel theo ruleset.

Hào Quang vẫn là resource ultimate toàn game. Spam cùng một gust nhận Hào Quang giảm dần theo GDD; không hard-code decay trong character controller.

## 5. Coordinate và collision convention

Các geometry dưới đây là **normalized balance candidate**, chưa phải absolute pixel/world contract:

- fighter root tại feet contact `(0, 0)`;
- facing forward là `+X`; mirror deterministic cho facing trái;
- `H = 1.0` là standing anatomical height của accepted Combat Mannequin;
- rectangle ghi dạng `xMin..xMax / yMin..yMax` theo `H`;
- implementation dùng fixed-point integer data; Unity Collider/Animator không làm authority;
- pixel/world conversion chỉ khóa sau accepted Combat Master + stage scale overlay.

### 5.1 Base hurtboxes

| Profile | X range | Y range | Ghi chú |
|---|---:|---:|---|
| `hurt.head.stand` | `-0.12..0.12` | `0.72..0.98` | cranium, không tính silhouette tóc vì nhân vật trọc |
| `hurt.torso.stand` | `-0.18..0.18` | `0.34..0.76` | torso/upper arms compact |
| `hurt.legs.stand` | `-0.14..0.14` | `0.04..0.40` | legs/feet |
| `hurt.crouch` | `-0.20..0.20` | `0.04..0.66` | dùng cho down intent/action hợp lệ |
| `hurt.air` | `-0.17..0.17` | motion-relative | giữ anatomy scale, root theo simulation |

Extended arm/leg hurtbox được thêm ở frame pose thật; remote, wind FX và non-solid floor-fan art không làm body hurtbox. Prop có collision riêng chỉ khi `Projectile/AttackerDefinition` quy định.

## 6. Input và moveset matrix

Direction là relative to facing; `P = Primary`, `S1`, `S2`, `D = Defense`, `U = Ultimate`.

| Command | Skill ID | Tên | Vai trò | Phase 1 |
|---|---|---|---|---|
| `P` | `vua_gio.basic_1` | Gạt Gió | jab/confirm gần | Must |
| `P,P` | `vua_gio.basic_2` | Đá Chân Quạt | low-mid chain | Must |
| `P,P,P` | `vua_gio.basic_3` | Đẩy Số Ba | push finisher | Must |
| `↑+P` | `vua_gio.anti_air` | Hất Luồng | anti-air launcher | Must |
| `↓+P` | `vua_gio.low_sweep` | Quét Dây Điện | low check/soft knockdown | Should |
| `Air+P` | `vua_gio.air_primary` | Ép Gió Xuống | air-to-ground poke | Should |
| `hold S1` | `vua_gio.gust_charge` | Gió Ba Nấc | main ranged tool | Must |
| `↓+S1` | `vua_gio.floor_fan` | Quạt Lắp Sàn | delayed lane control | Must |
| `↑+S1` | `vua_gio.updraft` | Quạt Hất Trần | dedicated anti-air gust | Should |
| `←/→+S2` | `vua_gio.wind_step` | Lướt Theo Gió | forward/back reposition | Must |
| `↓+S2` | `vua_gio.reverse_wind` | Đảo Chiều | projectile deflect/counter | Later |
| `Air+S2` | `vua_gio.air_step` | Tăng Áp | one air reposition | Should |
| `U` | `vua_gio.ultimate` | Bão Bình Luận | capture ultimate | Must |

Generic guard, dodge, throw/guard-break input theo parent combat rules; không duplicate thành character-specific implementation nếu không có exception.

## 7. Timeline và hitbox candidates

Tất cả tick ở 60 Hz. Đây là complete `v0.1 balance candidate`: đủ để greybox/schema, nhưng phải tune bằng replay/playtest trước Accepted.

### 7.1 Basic chain

| Skill | Startup | Active | Recovery | Hitbox X/Y | Damage budget | Hit reaction |
|---|---:|---:|---:|---|---:|---|
| `basic_1` | 6 | 3 | 10 | `0.10..0.42 / 0.38..0.70` | 2.5% standard HP | light hitstun, very low push |
| `basic_2` | 7 | 3 | 12 | `0.08..0.48 / 0.10..0.38` | 3.0% | light hitstun, low check |
| `basic_3` | 11 | 4 | 20 | `0.14..0.70 / 0.24..0.76` | 5.0% | strong horizontal push, soft wall bounce only if global rules allow |

Animation/VFX:

- `basic_1`: tay phụ rút chiếc quạt combo đang gấp ở hông, bật cage/rotor thành quick pressure jab; kết thúc đòn giữ prop bán mở gần gối thay vì trả ngay về idle. Body và quạt là hai layer.
- `basic_2`: từ đúng endpoint Basic 1, chân trước đá chân đế telescopic thấp về phía target; base chạm đất và khóa ở cuối active, dây điện retractable vẫn nối với character. Tiny floor dust, không thêm wide gust.
- `basic_3`: chỉ tồn tại sau `P,P`; bắt đầu từ endpoint Basic 2 với target còn low-buckle và quạt đã planted. Character rút remote, kích hoạt rotor, compact gust wedge đẩy target; recovery cuốn dây/fold prop trở lại hông. Character không bê/đẩy quạt vào người đối thủ và hit/block impact là layer riêng.

Quạt combo là gadget nhỏ có dây cuốn, sống đúng vòng đời `Basic 1 mở -> Basic 2 đặt/khóa -> Basic 3 kích hoạt/thu hồi`; nó không tạo persistent floor-fan entity. `vua_gio.floor_fan` dùng biến thể nặng hơn, deploy riêng và có lifetime riêng. Nếu chain bị ngắt trước Basic 3, prop phải có bounded abort/retract presentation; không được pop khỏi màn hình.

Chain buffer opens near recovery start. `basic_1 -> basic_2 -> basic_3` chỉ advance khi next input nằm trong bounded buffer; animation trigger count không làm combo authority.

### 7.2 Directional and air normals

| Skill | Startup | Active | Recovery/landing | Hitbox X/Y | Damage | Rule |
|---|---:|---:|---:|---|---:|---|
| `anti_air` | 9 | 4 | 18 | `-0.02..0.38 / 0.46..1.16` | 5.0% | launch airborne target; grounded hit has less advantage |
| `low_sweep` | 10 | 4 | 18 | `0.08..0.52 / 0.04..0.28` | 4.0% | low profile, soft knockdown only on counter-hit candidate |
| `air_primary` | 8 | 5 | 12 landing | `0.08..0.46 / -0.08..0.30` relative air root | 4.5% | downward push; one hit per airtime |

`anti_air` VFX là upward curved pressure streak, không phải projectile. `air_primary` dùng down-facing compact gust; player velocity vẫn do movement profile, không do sprite arc.

### 7.3 Gió Ba Nấc — `gust_charge`

| Nấc | Charge threshold | Release startup | Recovery | Projectile size W×H | Damage | Push/guard |
|---|---:|---:|---:|---:|---:|---|
| 1 | 0–15 | 5 | 15 | `0.42H × 0.36H` | 6% | medium push, low guard damage |
| 2 | 16–31 | 6 | 20 | `0.60H × 0.52H` | 9% | high push/blockstun |
| 3 | 32–48 | 8 | 28 | `0.84H × 0.72H` | 13% | very high push/guard damage; punishable |

Common rules:

- projectile spawn center candidate `x=0.30H, y=0.50H` relative fighter root;
- one hit per target; no multi-hit visual pretending to deal repeated damage;
- velocity/lifetime scale by nấc in `ProjectileDefinition`, không qua VFX animation speed;
- projectile clashes follow global priority table; Nấc 3 không tự xuyên ultimate/projectile class cao hơn;
- facing locks on release, không auto-track sau spawn;
- charge body hurtbox remains active; không armor/invulnerability.

VFX language:

- Nấc 1: one pressure ring, narrow cyan-white/character-accent core, short breakup tail.
- Nấc 2: two nested rotor rings, broader wedge, heavier edge breakup.
- Nấc 3: three-ring industrial rotor motif, dense core and wide pressure wall; no full-screen bloom.
- Charge thresholds read through rotor count, motor pitch and shirt/air follow-through; không dùng text `1/2/3` trong world VFX.

### 7.4 Quạt Lắp Sàn — `floor_fan`

Phase 1 dùng **one-burst skill-owned timeline**, không spawn persistent fan gameplay entity. Exact tick/damage/offset là versioned typed configuration và chỉ khóa sau greybox; animation/Animator event không sở hữu gameplay timing.

| Segment | Gameplay owner | Presentation |
|---|---|---|
| Startup | skill instance; fully punishable | body anticipation; fan materialization layer bắt đầu |
| Burst startup | skill instance; chưa có hitbox | fan stopped -> rotor spin-up |
| Burst active | một authoritative active window | một low gust burst từ hub; hit/block/whiff branch riêng |
| Burst recovery | skill instance; hitbox đã tắt | rotor decelerates, body recovery/cancel theo config |
| Shutdown/end | skill instance kết thúc | fan/airflow fade cùng timeline, không sống độc lập |

Rules:

- fan prop là non-targetable presentation; không có entity ID, HP, lifetime, periodic pulse, multi-instance state hoặc reconnect snapshot riêng;
- opponent có thể jump/air-step qua low burst envelope;
- active window chỉ hit mỗi target một lần; event/hit ID thuộc skill instance;
- whiff không sinh impact hoặc target reaction; block không dùng hit recoil;
- không suction, homing hoặc invisible persistent hurt area;
- body, fan prop, gust, impact và target reaction vẫn tách asset/action family để cleanup/composite, dù gameplay cùng một skill timeline.

Hitbox candidate giữ low horizontal lane quanh fan root và phải được tune bằng typed config. Visual fan/stand, rotor state, gust ribbon, dust baseline và impact là các cue riêng.

### 7.5 Quạt Hất Trần — `updraft`

- startup `11`, active `6`, recovery `24`;
- hitbox `-0.10..0.46 / 0.32..1.28`;
- damage candidate `8%`;
- grounded targets receive push/short hitstun; airborne targets launch higher with bounded juggle state;
- no invulnerability; this is prediction/space-control anti-air, not reversal;
- one upward fan cone + spiral breakup; contact uses anti-air impact family.

### 7.6 Lướt Theo Gió — `wind_step`

| Variant | Startup | Move | Recovery | Cost | Defense rule |
|---|---:|---:|---:|---|---|
| Forward | 4 | 12 | 13 | versioned Stamina | projectile-invulnerable candidate during middle segment; loses to melee/throw |
| Backward | 4 | 10 | 11 | versioned Stamina | no full invulnerability; spacing tool |
| Air | 3 | 10 | air recovery + landing | one air-action budget + Stamina | no invulnerability candidate |

No hitbox/damage. Body trail uses two or three afterimage silhouettes + narrow wind ribbon; root movement belongs to simulation. Cannot cancel into itself. Forward variant cannot cross through opponent unless global collision rule explicitly allows.

### 7.7 Đảo Chiều — `reverse_wind` (Later)

- stance startup `7`, reflect window `8`, recovery `25` on whiff;
- only reflects eligible projectile tags; melee/throw defeats it;
- reflected projectile becomes new authoritative owner/team with bounded velocity policy;
- on successful reflect, short ring/rotor reversal and sound cue; no cinematic freeze;
- omitted from Phase 1 Must list until projectile clash/ownership contract is proven.

### 7.8 Ultimate — Bão Bình Luận

Ultimate is a capture-type cinematic skill, not a full-screen guaranteed hit.

| Segment | Tick candidate | Rule |
|---|---:|---|
| Anticipation | 0–17 | remote raised, three rotor rings, facing locks; vulnerable |
| Capture active | 18–21 | tall forward pressure cone; server confirms hit/block/whiff |
| Whiff recovery | 22–57 | highly punishable; no tornado cinematic |
| Block branch | confirmed | guard damage + large push; short effect only |
| Hit sequence | bounded sequence | tornado multi-beat presentation, server-owned damage events |
| Finisher | final beat | horizontal launch/knockdown; no extra hit from lingering particles |

Capture hitbox candidate: `0.16..0.92 / 0.08..1.14`; damage budget total candidate `24% standard HP` before combo scaling. Multi-beat hit count/ticks are authored in ruleset, not inferred from tornado frames. Minimum scaling, invulnerability after capture and round-end behavior must use global ultimate policy.

VFX component bundle:

1. body anticipation/release animation;
2. three-ring fan rotor behind character;
3. capture pressure cone;
4. world tornado core/fringe/debris layers;
5. abstract rectangular/speech-card silhouettes with **no readable text**;
6. hit sequence impacts and final pressure burst;
7. short background desaturation/spot treatment;
8. optional portrait cut-in derived from accepted identity portrait;
9. camera push/shake and audio cue;
10. reduced-flash/reduced-motion variant.

On block/whiff, component 4–8 never start. This keeps combat readability and avoids lying about confirmed hit.

## 8. Cancel matrix

`✓` means candidate legal; condition in parentheses.

| From | Basic next | Anti-air | S1 Nấc 1 | Floor fan | Wind step | Ultimate |
|---|---|---|---|---|---|---|
| Basic 1 | ✓ hit/block | — | ✓ hit only | — | ✓ hit/block | — |
| Basic 2 | ✓ hit/block | ✓ hit only | ✓ hit only | — | ✓ hit/block | ✓ hit confirm candidate |
| Basic 3 | — | — | — | — | — | ✓ hit confirm candidate |
| Anti-air | — | — | — | — | air step/air P after launch branch | — |
| S1 Nấc 1 | — | — | — | — | — | — |
| S1 Nấc 2/3 | — | — | — | — | — | — |
| Floor fan body | — | — | — | — | only after character recovery | — |
| Wind step | Basic 1 after full recovery | — | — | — | no self-cancel | — |

Cancel windows are tick intervals in ruleset. Table specifies design intent; exact opening/closing tick is derived after greybox contact/recovery review. On-whiff special cancel is generally forbidden to preserve punish windows.

## 9. Hit, block và Hào Quang behavior

- Wind projectile/hazard hits use directional push; visual trail does not enlarge hitbox.
- Block spark uses flat deflect/pressure-wall shape; normal hit uses directional burst; guard break uses fractured ring.
- Basic diversity, anti-air punish, close dodge and fan placement earn normal/high Hào Quang according to global variety table.
- Repeating the same gust level yields diminishing Hào Quang, not negative damage.
- Floor-fan pulse hit after the owner has moved is attributed to owner + skill instance for combo/Hào Quang/telemetry.
- No chip KO/rule exception unless global mode policy allows.

## 10. Animation production plan

### 10.1 Body action inventory

| Action | Candidate frames/source | Generation unit | Priority |
|---|---:|---|---|
| Combat idle | 4–6 | accepted combat master -> one grid | Must |
| Run/turn/jump/fall/land | shared locomotion set | rig/shared + human cleanup | Must |
| Basic 1 | 6 | `2x3` body-only; prop layer đồng bộ | Must |
| Basic 2 | 7 | `2x4` body-only; frame thứ 8 được để padding/duplicate khi processor cần grid | Must |
| Basic 3 | 9 | `3x3` body-only; chain-in và retract là key pose riêng | Must |
| Anti-air | 6 | `2x3` body-only | Must |
| Low sweep | 4–6 | separate action | Should |
| Air primary | 4 | `2x2`, motion-relative | Should |
| S1 charge loop | 6 | `2x3`, grounded anchor | Must |
| S1 release | 4 | `2x2`, same scale profile | Must |
| Floor-fan deploy | 6–8 | `2x3`/`2x4`, production body tách prop sau motion block | Must |
| Updraft | 6 | `2x3` | Should |
| Wind step | 4 | `2x2`, root motion excluded | Must |
| Reverse wind | 6 | `2x3` | Later |
| Ultimate body | 8–12 | one coherent multi-row sequence | Must |
| Hit light-mid | 6 | reusable choreography, complete-frame identity variant mỗi fighter | Must |
| Hit low-buckle | 7 | nối được từ light-mid follow sang Basic 2 contact | Must |
| Strong grounded push | 10 | contact compression -> skid -> short lift -> land/stagger | Must |
| Block push | 8 | brace -> heel slide -> guard recover; không airborne | Must |
| Guard-break/knockdown/get-up | global reaction set + identity cleanup | separate action families | Must |

Same accepted Combat Master v004, raw grid geometry, anchor reference and scale profile must be reused for all grounded body actions theo [`combat style profile v0.4`](../../../config/art/style-profiles/lang-hong-combat-pixel-inspired.v0.4.json). Bald head, nose/chin profile, shirt hem/pattern, arm thickness, trouser width and shoes are cross-action identity checkpoints; remote hand is no longer a current requirement.

### 10.2 Animation feel gates

- anticipation pose reads without VFX;
- contact/release pose aligns with skill tick marker in composite preview;
- grounded root/feet do not slide unless movement profile moves them;
- shirt/remote follow-through trails body by one visual beat, not random flutter;
- no body-action output shrinks because of wide wind effect;
- animation timing may hold/repeat authored drawing, nhưng simulation remains 60 Hz;
- ultimate block/whiff branches have their own short presentation, not truncated hit cinematic.

### 10.3 Basic 3 motion-block correction

[Frame-step pack 001](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-itachi-EQLVj9Uf74Y-pack-001/README.md) tách `224` frame từ năm burst của combo reference. Evidence cho thấy combat feel phải review bằng quan hệ attacker–victim–contact/VFX, không phải body/fan/gust chạy ba loop cạnh nhau.

`combat-benchmark-v002` bị loại ở visual motion gate dù scale/root/alpha QC pass. Chỉ được giữ lại mannequin/skeleton/target-size evidence; body pose sequence, fan timing và gust timing không phải animation baseline.

Historical motion-block v003 requirement (đã supersede bởi v004 ở dưới):

| Beat | Body/fan read | Target proxy | FX proxy |
|---|---|---|---|
| Ready/hold | side guard, hai tay đọc được grip quạt; không xoay thân thành 45° | neutral/block-ready | none |
| Anticipation | hạ trọng tâm, pelvis lùi, vai counter-rotate, quạt kéo sau thân | chưa phản ứng | compact pressure gather tại cage/rotor |
| Release/smear | chân sau đẩy, torso/arm/quạt tạo một force line; quạt cắt qua silhouette | bắt đầu hurt/brace theo confirmed branch | thin fan arc, chưa dùng full gust |
| Contact | rim/rotor hướng thẳng contact; silhouette đạt extension cực đại | hit/block/whiff proxy tách branch | directional impact đúng contact point |
| Overshoot/recoil | quạt và shirt hem follow-through sau body một beat | hit: recoil/launch; block: brace/deflect | gust expand rồi taper; không float xa nguồn |
| Settle/cancel | thu quạt về guard; chân/root về profile | reaction tiếp tục theo simulation | debris/pressure clear nhanh |

[Basic-3 v003 motion block](../../../content-source/characters/vua_gio/combat-benchmark-v003/combat-benchmark-v003.candidate.json) đã chứng minh được cadence/composite review nhưng bị supersede khỏi art direction: nó dùng mannequin khoảng `3.0` đầu thay vì exact combat master v004 và cho character đẩy quạt như battering ram, trái với causal read “quạt bám đất + remote kích hoạt”. Raw v002 vẫn được giữ làm evidence kỹ thuật containment/grid/alpha, không làm pose/fan baseline.

Motion block v004 dùng tám drawing sau và đã sửa được nguồn gust, nhưng **chưa được duyệt production**: nó bắt đầu từ neutral dù Basic 3 chỉ đến sau `P,P`, gộp attacker/target vào cùng cadence, và target đổi pose chưa kế thừa low hit của Basic 2.

| Drawing | Body/remote | Fan/rotor | Target/FX proxy | Review duration candidate |
|---:|---|---|---|---:|
| 1 | side guard, trọng lượng trung tính, remote ở tay phải | quạt đứng yên và bám baseline phía trước | target neutral; không FX | 180 ms |
| 2 | hạ trọng tâm, chân sau nhận lực, mắt khóa lane | vẫn đứng yên | target chưa phản ứng | 150 ms |
| 3 | tay trái chỉ hướng, vai counter-rotate; không lao root | rotor bắt đầu nhận lệnh | target brace nhẹ | 80 ms |
| 4 | ngón bấm remote, torso release nhanh | motor hub/rotor spin-up | pressure origin xuất hiện tại cage | 50 ms |
| 5 | silhouette extension cực đại nhưng feet/root giữ profile | quạt vẫn planted | compact gust chạm đúng contact point | 90 ms |
| 6 | body recoil nhỏ; shirt hem/remote hand trễ một beat | rotor giữ peak | hit: target recoil; block/whiff là branch riêng | 110 ms |
| 7 | thu tay về, pelvis bắt đầu settle | rotor giảm một nấc | target launch theo simulation; gust taper | 150 ms |
| 8 | trở lại guard/cancel-ready | quạt còn loop độc lập nếu entity sống | pressure/debris clear | 220 ms |

Các duration trên chỉ để review animation feel; tick startup/active/recovery, hit-stop và cancel vẫn thuộc `SkillDefinitionV1`. V004 vẫn là composite candidate; sau approval mới gen/paint-over body, fan, gust/impact và reaction thành layer riêng.

#### 10.3.1 V005 full-chain paired storyboard — historical rejected direction

V005 từng dùng **một continuous `4x4/16` storyboard** để thử chứng minh logic toàn chuỗi, không phải delivery atlas và không phải final body sheet. Ngày 2026-08-09 người dùng xác nhận chuyển động và thiết kế combo này chưa hợp lý; vì vậy v005 là **historical rejected motion direction**, không phải accepted art direction và không được tiếp tục cleanup/regenerate dựa mù quáng vào choreography dưới đây. Bảng được giữ chỉ để giải thích lịch sử thử nghiệm và lỗi. Target proxy khi đó dùng intact complete-frame Skin B hoặc combat master thật của fighter thứ hai; không dùng joint mannequin.

| Beat | Attacker + combo fan | Target continuity | Contact/FX meaning |
|---:|---|---|---|
| 1 | combat guard, compact fan nhìn thấy ở hông | guard thật, cùng distance gameplay | establish |
| 2 | tay phụ chạm prop, vai/pelvis nén nhỏ | vẫn guard; không đoán trước đòn | Basic 1 startup |
| 3 | cage bật mở sát body, pressure jab bắt đầu | torso chưa recoil | pre-contact |
| 4 | jab đạt extension, feet/root attacker giữ | rib/torso compress tại contact, đầu và tay trễ | Basic 1 contact/short hit-stop |
| 5 | attacker rút tay nhưng giữ fan bán mở gần gối | ngực bật lại, far heel trượt rất ngắn; chưa về neutral | Basic 1 follow -> chain bridge |
| 6 | hạ trọng tâm, chân trước chuẩn bị đá base | target đang replant chân từ beat 5 | Basic 2 startup |
| 7 | chân đá telescopic stand đi thấp, dây bắt đầu nhả | target hạ guard theo chuyển động thật, chưa buckle | pre-contact/prop travel |
| 8 | base chạm shin/ground rồi khóa baseline | knee gần gập, pelvis rơi và vai nghiêng bù; root không teleport | Basic 2 low contact |
| 9 | chân attacker rút, tay remote rời hông; fan planted | target vẫn low-buckle, bắt đầu chống chân sau để đứng | exact Basic 2 -> Basic 3 chain-in |
| 10 | remote đưa gần ngực, tay kia chỉ lane; không punch | target nâng guard trong tư thế chân chưa vững | Basic 3 startup |
| 11 | ngón bấm; rotor spin-up, áo/dây attacker phản ứng nhẹ | vạt áo target và tay gần bị gió kéo trước, feet chưa dịch | pressure arrival cue |
| 12 | body attacker giữ planted command silhouette | ngực/guard compress tại một contact point; giữ drawing 1–2 simulation tick nếu hit confirmed | Basic 3 contact/hit-stop |
| 13 | attacker recoil nhỏ, rotor peak | front foot target skid, rear heel nhấc; torso/pelvis đi trước còn đầu/tay lag | grounded push begins |
| 14 | remote hand bắt đầu thu, dây căng | rear foot mất đất rồi short lift; nối đúng hướng từ skid, không đổi pose đột ngột | strong push/short launch |
| 15 | motor spin-down; reel kéo base về và cage bắt đầu fold | far foot đáp trước, tiếp tục slide ngắn, torso vẫn ngả | landing + attacker recovery |
| 16 | compact prop về hông, attacker guard/cancel-ready | target kết thúc ở strong stagger/hitstun, không snap về idle | causal settle |

Full-chain review cadence phải được derive từ ba timeline `19 + 22 + 35` tick và hit-stop branch; không dùng lại GIF v004 dài `1030 ms` như timing authority. Production export vẫn tách `Basic 1`, `Basic 2`, `Basic 3`, combo-fan, gust, impact và target reactions thành action/layer riêng.

#### 10.3.2 Target reaction transition contract

- `basic_1 hit`: `current grounded pose -> light_mid.contact -> light_mid.follow`; frame đầu giữ feet/root của pose trước và chỉ compress torso, không hard-cut sang neutral.
- `basic_2 confirmed chain`: `light_mid.follow -> low_buckle.contact -> low_buckle.replant`; knee/pelvis tiếp tục quỹ đạo đang có.
- `basic_3 confirmed chain`: `low_buckle.replant -> strong_push.contact -> skid -> short_lift -> land -> stagger`; velocity/landing do simulation, sprite chỉ biểu diễn reaction class.
- `block`: dùng `block_push` riêng; forearm/guard nhận lực, rear foot slide, không launch và không dùng hit recoil.
- `whiff`: target không phản ứng, không phát impact và không tự dịch chuyển; gust chỉ taper khỏi hub quạt.
- `wall bounce`: chỉ branch khi global rules xác nhận; không bake wall-bounce pose vào default Basic 3.

Reaction choreography/timing được dùng lại giữa các fighter, nhưng mỗi character phải có complete-frame reaction art derive từ exact combat master của chính họ. Không dùng một mannequin sprite chung làm target runtime.

[V005 full-chain motion candidate](../../../content-source/characters/vua_gio/combat-benchmark-v005/combat-benchmark-v005.candidate.json) đã được generate theo storyboard này. Whole-sheet raw v001 bị reject vì edge/clamp; v002 pass containment sau một shared preserve-scale nhưng mất attacker ở frame 8. Hai edit toàn sheet tiếp theo vẫn làm mất một subject bắt buộc, nên frame 8 được generate riêng từ endpoint 7/9 rồi ghép deterministically cho **motion review only**. Selected `16/16` frame không empty/chạm output edge, nhưng technical containment không đồng nghĩa motion/art approval. Candidate hiện bị reject làm choreography baseline; bridge density, fan reel/fold và paired target bake là failure evidence, không phải backlog để cleanup tiếp.

#### 10.3.3 Local native-FPS reference study 002

Nguồn duy nhất của lượt phân tích này là video local do người dùng cung cấp: `Combo king khủng của Kenshin và kĩ năng hồi máu[GAME Bleach VS Naruto].mp4`. Không search hoặc thay bằng video khác. [Reference metadata](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/reference-pack.json) khóa SHA-256, FPS, resolution, duration và zero-based frame convention; [exact key-frame CSV](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/frame-breakdown.csv) là evidence machine-readable.

Video stream là H.264 CFR `30 FPS`, `728x480`, `14378` decoded frame, duration video `479.266667 s` và container `479.399184 s`. Với frame zero-based `F`, timestamp chính xác là `F / 30`. Đây chỉ là capture cadence: gameplay simulation của Làng Hóng vẫn `60 Hz`; authored drawing có thể ở effective `8–15 FPS`; hit-stop được phép giữ/repeat một complete drawing thay vì tạo frame vô nghĩa.

| Ref | Exact span | Phase breakdown | Dùng làm reference | Review output |
|---|---|---|---|---|
| `R00 idle/guard` | `F2164–F2186`, `72.133333–72.866667 s` | grounded guard xuyên suốt; clean exit trước dash smoke ở `F2186` | feet/root ổn định, upper-body/cloth micro-delay | [sheet](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r00-idle-guard/contact-sheet-keyposes.png) · [0.5x GIF](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r00-idle-guard/slow-0.5x.gif) |
| `R01 grounded chain` | `F2394–F2453`, `79.800000–81.766667 s` | `2394–2395` startup/anticipation; `2396–2399` release/smear; `2400–2406` contact/hold; `2407–2417` follow/transition; `2418–2425` next anticipation; `2426–2430` contact; `2431–2435` follow; `2436–2441` long release/contact hold; `2442–2453` recovery/cancel | không reset neutral giữa các hit; forward pressure và contact holds | [sheet](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r01-ground-chain/contact-sheet-keyposes.png) · [0.5x GIF](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r01-ground-chain/slow-0.5x.gif) |
| `R02 rising launcher chain` | `F3007–F3100`, `100.233333–103.333333 s` | `3007` startup; `3008–3015` broad release với outcome chưa đủ rõ; `3016–3021` bridge; `3022–3025` anticipation; `3026–3033` confirmed contact/hold; `3034–3044` follow/cancel; `3045–3052` release/contact; `3053–3063` contact decay; `3064–3070` bridge; `3071–3075` launcher startup; `3076–3079` smear; `3080–3086` contact/launch; `3087–3094` follow; `3095–3100` recovery | low-to-high force path và chain bridge vào launcher | [sheet](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r02-rising-launcher/contact-sheet-keyposes.png) · [0.5x GIF](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r02-rising-launcher/slow-0.5x.gif) |
| `R03 blocked opener` | `F3604–F3617`, `120.133333–120.566667 s` | `3604–3607` startup; `3608–3611` release; `3612–3616` block contact/hold; `3617` branch exit | startup có thể chung nhưng block giữ guard, không dùng hit recoil/launch | [sheet](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r03-blocked-opener/contact-sheet-keyposes.png) · [0.5x GIF](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r03-blocked-opener/slow-0.5x.gif) |
| `R04 confirmed rush → launch` | `F3618–F3675`, `120.600000–122.500000 s` | `3618–3622` release/contact/hit-stop; `3623–3632` follow/skid; `3633–3645` recovery/cancel; `3646–3655` launcher anticipation; `3656–3659` smear; `3660–3664` contact hold; `3665–3670` follow/launch; `3671–3675` recovery | phân biệt hit-confirm với block và giữ momentum sang launcher | [sheet](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r04-confirmed-rush-launch/contact-sheet-keyposes.png) · [0.5x GIF](../../../references/art-ai/combat-motion-packs/bleach-vs-naruto-kenshin-local-pack-002/actions/r04-confirmed-rush-launch/slow-0.5x.gif) |

Không có Kenshin whiff đủ sạch và không mơ hồ trong các đoạn đã chọn, nên không bịa video evidence cho whiff. Contract production vẫn rõ: whiff dùng cùng attacker release/follow-through, bỏ contact hold/impact, target không phản ứng và recovery/cancel theo simulation data.

Motion observations dùng để thiết kế, không copy pose một-một:

- `R00`: head/shoulder dao động rất nhỏ trong khi pelvis, feet và root gần như khóa; trọng lượng cân bằng hơi thiên chân sau. Secondary cloth/arm có thể trễ một drawing, không cần nhiều frame.
- `R01`: rear foot đẩy, front foot nhận lực; pelvis và vai đi trước theo screen-right, đầu cùng trailing cloth/arm bắt kịp sau khoảng `1–2` source frame (`33–67 ms`). Smear rõ ở release `F2396` và long extension `F2436`; contact line được giữ quanh `F2400–F2406` và `F2436–F2441`. Root tiến ngắn qua chain, nhưng mỗi hit kết thúc bằng bridge pose chứ không snap về idle.
- `R02`: anticipation hạ pelvis rồi đường lực đổi từ low-left sang high-right; rear foot chịu tải và đẩy, front foot chốt hướng. Head trễ torso, shoulder/weapon arc dẫn, cloth/limb phụ trễ khoảng một visual beat. Smear tập trung ở `F3008`, release quanh `F3045` và cyclone `F3076`; các contact/effect persistence dài không chứng minh có thêm authored drawing. Launcher giữ attacker grounded trong lúc target đi up-right bởi lực từ dưới-trái.
- `R03`: attacker có forward root advance nhỏ nhưng target giữ guard/forearm line; guard-ring ở `F3612–F3616` cho thấy lực bị chặn, không có hit recoil hoặc launch. Đây là evidence branch, không phải target art để bake.
- `R04`: rush dùng root translation rõ hơn, head/shoulder/pelvis nghiêng cùng force line left-to-right; target skid cùng hướng vì contact đến từ trái. Launcher nối từ grounded bridge, rear foot đẩy và arc xoay đi lên; target tiếp tục up-right trong khi attacker follow-through thấp rồi recover. Hair/cloth/limb phụ trễ khoảng `1–2` source frame.

Target trong các sheet/GIF chỉ là observation overlay để đọc force direction. Production attacker sheet tuyệt đối không chứa target; `light hit`, `low hit`, `heavy push`, `block`, `launch`, `knockdown` là action family riêng, có choreography/timing contract dùng lại nhưng mỗi character phải redraw từ exact master của họ.

#### 10.3.4 Chosen attacker-only concept A — “Bạt Gió → Hạ Quạt → Bật Luồng”

Ngày 2026-08-09 người dùng giao agent chọn phương án phù hợp và tiếp tục rough motion block. Concept được chọn lấy **nguyên lý chuyển lực liên tục, low-to-high launcher và branch clarity** từ study 002, không copy choreography Kenshin và không kế thừa battering-ram/reel của v005. Body và fan được storyboard cùng nhau để kiểm causality nhưng production vẫn tách complete-frame body, fan/prop và FX.

1. `Basic 1 — Bạt Gió`: short open-palm/forearm check ở rib/chest lane; compact fan vẫn gấp ở rear hip và tuyệt đối không được dùng như battering ram.
2. `Basic 2 — Hạ Quạt`: nối thẳng follow-through của Basic 1, hạ pelvis, lấy compact fan và đặt base xuống ground baseline. Low-hit sau này đến từ compact pressure/spin-up cue tại hub đã planted, không phải fan đập vào target.
3. `Basic 3 — Bật Luồng`: remote command khi fan đã đứng yên trên base; body đi từ rear-loaded anticipation sang diagonal-up pointing extension. Confirmed hit dùng heavy push/short lift, block dừng ở guard push, whiff không tạo target/impact. Recovery để fan tồn tại như entity riêng, không reel/fold gấp.

Unique-drawing budget tối thiểu trước rough motion block:

| Action | Standalone drawings | New drawings trong full chain | Lý do |
|---|---:|---:|---|
| Idle/guard | `4` | `4` | neutral → inhale/load → apex → exhale/settle; root/feet giữ, hem/fan strap trễ một drawing |
| Basic 1 | `5` | `5` | guard, anticipation, fast palm release, contact hold, follow/reach-to-prop bridge |
| Basic 2 | `5` | `4` | reuse bridge trước; retrieve, lower, plant/open và release-to-remote bridge |
| Basic 3 | `7` | `6` | reuse planted bridge; deep anticipation, command startup, fast release, peak, follow/secondary và settle/cancel |

Full Basic 1→2→3 cần `15` unique attacker drawing vì end bridge của Basic 1 và Basic 2 được dùng lại làm chain-in của action sau; không phải sprite sheet đã generate. Hit-stop lặp contact drawing hiện có theo simulation/presentation cue; hit/block/whiff không ép thêm drawing nếu silhouette vẫn đọc, và chỉ thêm branch-specific attacker recoil sau review nếu block feel thật sự cần.

Idle/guard attacker-only storyboard:

| Drawing | Complete-frame body | Weight/root | Fan/secondary |
|---|---|---|---|
| `I01` | exact-master side guard, head trọc/profile/outfit/anatomy giữ nguyên | balanced, feet/root khóa | compact fan ở vị trí mang đã duyệt |
| `I02` | ribcage/shoulder nâng rất nhẹ, tay không đổi độ dày | rear-biased; pelvis gần cố định | fan strap/hem chưa chạy trước body |
| `I03` | apex breathing, head chỉ đổi tối thiểu để không bob như đồ chơi | feet/root khóa | hem/strap bắt kịp sau một drawing |
| `I04` | exhale về gần `I01`, không duplicate pixel-perfect nếu cần loop sống | pelvis settle, zero root travel | secondary settle; nối lại `I01` không pop |

Full-chain attacker-only storyboard; fan được mô tả để khóa contact origin nhưng phải xuất layer riêng, và chưa có target/impact art:

| Drawing | Action/phase | Complete-frame attacker pose | Weight/root contract | Fan/FX and branch meaning |
|---:|---|---|---|---|
| `D01` | B1 guard/chain-in | reuse `I01`; exact master silhouette nguyên vẹn | balanced, root fixed | compact fan visible, no FX |
| `D02` | B1 anticipation | pelvis hạ nhẹ, shoulders counter-rotate, elbow không kéo dài | rear foot nhận lực; front foot planted | compact fan gấp giữ ở rear hip, target chưa phản ứng |
| `D03` | B1 palm release | torso bắt đầu mở, lead forearm/open palm đi nhanh; head trễ torso | rear heel push, root gần giữ | fan không rời hip; palm smear nếu cần là FX nhỏ riêng |
| `D04` | B1 contact | rear heel → pelvis → shoulder → open palm thành một force line; extension cực đại | front foot nhận lực | hit có thể hold cùng drawing; block dùng guard feedback; whiff không impact |
| `D05` | B1 follow / B2 chain-in | palm rút, shoulders overshoot, head/hem trễ; rear hand tìm compact fan | trọng lượng forward nhưng feet không slide tự ý | fan còn ở hip; cancel-ready hoặc nối B2 |
| `D06` | B2 retrieve | pelvis xuống rõ, spine nghiêng vừa đủ, near knee flex nhưng không đổi tỷ lệ 3.7 đầu | front foot chịu tải, rear foot ổn định | hai tay giữ compact fan gần body |
| `D07` | B2 lower | attacker hạ fan thẳng xuống phía trước, không tạo low-sweep attack | root travel chỉ do simulation | fan còn gấp; không target/impact |
| `D08` | B2 plant/open | base chạm ground baseline, torso counterbalance, một tay giữ fan | front leg braced, rear heel giữ nền | cage bắt đầu mở; low pressure cue sau này có origin tại hub, không phải physical target contact |
| `D09` | B2 follow / B3 chain-in | attacker thả fan đã mở/planted và đưa remote khỏi hip | replant từ crouch, không snap idle | fan đứng yên như entity; target vẫn không nằm trong rough |
| `D10` | B3 deep anticipation | pelvis lùi/hạ, remote gần ngực, free hand chỉ lane | rear foot nhận phần lớn lực | fan planted, pressure gather chỉ ở hub/FX layer |
| `D11` | B3 command startup | ngón bấm remote, torso bắt đầu mở, head vẫn lag | root giữ profile | rotor spin-up nhưng fan không dịch chuyển |
| `D12` | B3 fast command release | pelvis dẫn, torso/free arm mở nhanh lên diagonal-up; complete-frame giữ limb thickness | front foot chuẩn bị chốt | fan planted; không target, không premature impact |
| `D13` | B3 peak command | pointing extension cực đại hướng chéo lên; remote hand giữ gần body | front foot chốt, attacker grounded | gust bắt đầu đúng hub/cage; hit hold một drawing, block/whiff branch theo event |
| `D14` | B3 overshoot/secondary | torso recoil nhỏ; head, far arm và hem đi tiếp một beat rồi mới trả | pelvis bắt đầu settle; feet không teleport | gust taper; target reaction vẫn là layer/action khác |
| `D15` | B3 recovery/cancel | spine/pelvis về profile, remote vẫn giữ, nối idle không pop | root outcome do simulation; cancel-ready | fan tiếp tục planted; không retrieve/reel/fold |

Các hold/duration chưa phải gameplay authority. Preview rough sample complete drawings ở effective `8–15 FPS` nhưng simulation vẫn `60 Hz`; contact drawing có thể repeat qua hit-stop. Fan/FX production, target reaction và composite vẫn là các gate sau.

Các lựa chọn agent đã chốt trong rough theo ủy quyền của người dùng:

1. Compact fan ở rear hip; B1 dùng empty hand, B2 deploy, B3 remote-command fan planted.
2. Root của rough giữ ổn định; B1/B2/B3 displacement thuộc simulation movement profile.
3. B3 dùng diagonal-up visual intent cho heavy push/short lift hit branch.
4. Smear ưu tiên palm/fan/FX riêng; body giữ exact-master anatomy và complete-frame redraw.
5. Target chưa được chọn hoặc generate; whiff vẫn không có target response.

#### 10.3.5 V006 attacker-plus-fan rough result

[V006 candidate record](../../../content-source/characters/vua_gio/combat-benchmark-v006/combat-benchmark-v006.candidate.json) lưu hai raw attempt. Raw v001 bị loại ở visual gate vì `D03–D04` vẫn dùng fan mở như battering ram. Raw v002 sửa thành `empty-hand B1 -> retrieve/place B2 -> planted remote B3` và được chọn làm **rough motion-review candidate**, chưa phải art approval hoặc production sheet.

- [Labeled D01–D15 contact sheet](../../../content-source/characters/vua_gio/combat-benchmark-v006/full-chain-attacker-rough/processed-v005-selected/contact-sheet-labeled.png)
- [Non-uniform rough preview](../../../content-source/characters/vua_gio/combat-benchmark-v006/full-chain-attacker-rough/processed-v005-selected/preview-nonuniform.gif)
- Selected processing: `15/15` non-empty, zero output-edge touch, zero paste clamp; một reviewed raw source-edge touch ở `D10` do pointing hand đầy đủ nhưng sát virtual cell boundary.
- `anchorYStd = 0.0486` trong gate `0.05`; `bodyScaleCv = 0.0988` vượt production gate `0.08`. Vì vậy candidate đủ để review causality/choreography nhưng **không runtime-eligible** và phải sửa scale/identity bằng generation correction + human cleanup sau motion approval.
- User review gate hiện tại: B1 palm read, B1→B2 bridge, B2 retrieve/place/open causality, B2→B3 không reset, B3 command silhouette và fan persistence. Chỉ sau pass mới tách body/fan, làm fan rotor states và gust/impact; target reaction/composite đến sau nữa.

User review sau đó xác nhận **art và tỷ lệ rough ổn**, nhưng yêu cầu revision về action meaning. V006 hiện chia row sai ngữ nghĩa: row 1 là B1 palm rồi mới chạm prop; row 2 chứa `D06–D09` deploy của B2 nhưng `D10` đã là anticipation B3; row 3 chỉ là phần còn lại của B3. Vì một row không còn tương ứng một action, sheet khó đọc và không được promote làm motion baseline. Candidate chuyển sang `revision_required_motion_semantics`; selected output chỉ giữ evidence cho art scale/style và lỗi staging.

#### 10.3.6 Historical one-row-per-attack storyboard — superseded before regeneration

Quy tắc mới: **một row = một complete attack**, mỗi row có `start -> draw/load -> release -> contact -> follow/bridge`. Target vẫn không bake; “contact” chỉ là attacker silhouette/contact origin để target reaction layer được ghép sau.

| Row/action | Cell | Attacker + fan meaning | Weight/root | Branch/contact meaning |
|---|---:|---|---|---|
| Row 1 — `Basic 1: Gạt Vành` | `A1-1` | combat guard, hai tay không cầm gì; compact fan được mang sau rear hip/lưng và không che silhouette | balanced, root fixed | establish; target chưa phản ứng |
| | `A1-2` | rear hand rút compact fan khỏi vị trí mang, lead hand mở guard | rear foot bắt đầu nhận lực | prop acquisition/anticipation, không xuất hiện từ hư không |
| | `A1-3` | fan đã nằm chắc trong tay, kéo sau torso; shoulders counter-rotate | rear-loaded, front foot planted | clear wind-up; target chưa phản ứng |
| | `A1-4` | short fan-rim strike đạt extension ở mid/rib lane; body không đẩy cả floor fan như battering ram | front foot nhận lực, root gần giữ | hit hold dùng drawing này; block/whiff branch theo event |
| | `A1-5` | fan đi qua contact rồi thu low-forward; head/hem trễ một beat, fan vẫn ở tay | weight forward, cancel-ready | follow-through và exact bridge sang A2-1 |
| Row 2 — `Basic 2: Quét Thấp` | `A2-1` | kế thừa trực tiếp A1-5, fan còn ở tay; pelvis bắt đầu hạ | front-biased, zero snap-to-idle | chain-in |
| | `A2-2` | deep low anticipation, fan kéo chéo sau hông, torso counterbalance | rear foot nạp lại, front knee flex | chuẩn bị đường quét shin/knee |
| | `A2-3` | fast low passing pose, fan rim đi ngang low lane; anatomy/giày giữ exact master | pelvis dẫn; root movement chỉ từ simulation | smear ưu tiên fan/FX riêng |
| | `A2-4` | low fan-rim contact silhouette ở shin/knee lane | front leg braced | hit: low reaction; block: low brace; whiff: không target/impact |
| | `A2-5` | fan tiếp tục xuống ground baseline và base được đặt/planted như follow-through tự nhiên | attacker replant, không teleport | vừa là B2 recovery vừa chuẩn bị causal state cho B3 |
| Row 3 — `Basic 3: Bật Luồng` | `A3-1` | fan đã planted từ A2-5; attacker thả grip và rút remote, chưa về neutral | low-forward chain-in | establish planted entity; target chưa phản ứng |
| | `A3-2` | remote gần ngực, free hand aim lane, pelvis lùi/hạ | rear-loaded | anticipation; rotor chưa/just bắt đầu spin |
| | `A3-3` | ngón bấm remote, pelvis dẫn torso, free arm release chéo lên | front foot chuẩn bị chốt | fast release; gust origin chỉ ở hub fan |
| | `A3-4` | peak command/contact silhouette, fan planted và rotor peak | grounded, front foot chốt | hit hold; heavy push/short lift, block push hoặc whiff riêng |
| | `A3-5` | small recoil/settle, remote vẫn giữ; fan tiếp tục tồn tại, không reel/fold | root outcome do simulation, cancel-ready | recovery; target reaction tiếp tục độc lập |

Action meaning của ba row:

- B1 là mid poke/interrupt: `tay trống -> rút quạt -> đánh bằng quạt`.
- B2 là low mix-up: giữ đúng prop continuity từ B1, quét thấp bằng quạt rồi kết thúc bằng plant.
- B3 là zoner finisher: fan đã planted từ row trước, remote tạo strong push/short lift từ đúng hub.

Unique drawing budget vẫn `15`; `A1-5 -> A2-1` và `A2-5 -> A3-1` phải là continuous pose/state transition dù nằm ở hai row khác nhau. Không regenerate trước khi user xác nhận row semantics này.

User feedback tiếp theo xác nhận ba row trên vẫn phụ thuộc lẫn nhau quá nhiều: row 2 vừa đánh vừa plant, còn row 3 chỉ là phần tiếp nối của planted-fan state. Storyboard này được giữ làm lịch sử lỗi choreography, không phải generation brief hiện hành.

#### 10.3.7 Local AutoSprite pose-reference analysis

Pack phân tích canonical: [auto-sprite-local-analysis-003](../../../references/art-ai/combat-motion-packs/auto-sprite-local-analysis-003/reference-pack.json). Ba sheet local `spryte-walk/idle/run.png` chỉ được dùng để học cách pose đọc rõ và secondary motion; không dùng làm identity, tỷ lệ, costume, rendering style hoặc timing authority cho Vua Gió.

Kết luận áp dụng:

- Mỗi pose đọc được phải có một line of action chính; tay/chân không đổi hướng nếu pelvis/shoulder không tạo nguyên nhân.
- Run reference cho thấy contact, compression, passing và airborne extreme rõ; tóc/vải theo sau pelvis/torso một visual beat.
- Thứ tự `5x5` của các sheet không phải timeline đáng tin: có pose trộn thứ tự, lặp và idle gần như duplicate. Vì vậy không copy row-major và không suy ra authored FPS từ số ô.
- Mỗi action mới dùng sheet riêng; prop không được đổi trạng thái nếu thiếu pose rút, đặt hoặc mở; duplicate chỉ dành cho intentional hold/shared endpoint.
- Exact character master v004 vẫn là art authority duy nhất. Các sheet AutoSprite không thay đổi đầu trọc, mặt nghiêng, outfit, tỷ lệ khoảng `3.7` đầu, độ dày tay/chân hoặc giày.

#### 10.3.8 Historical three standalone fan attacks — rejected after AutoSprite trial

Chọn **ba action riêng biệt**, không còn coi ba row là một combo bắt buộc. Lý do: physical melee, quick floor deploy và ranged wind release có gameplay purpose, silhouette, root behavior và prop lifecycle khác nhau. Drawing budget phải đi theo motion logic, không ép tất cả vào cùng grid trước: `Gạt Vành 7`, `Hạ Quạt Nhanh 6`, `Phóng Gió 7`. Sheet packing và combo bridge chỉ thiết kế sau khi từng action độc lập đã hợp lý.

##### Attack 1 — `Gạt Vành`: đòn quạt cận chiến

Gameplay purpose: fast close/mid poke hoặc interrupt. Dùng compact/half-open fan như vật thể đánh thật; root chỉ tiến một bước ngắn theo simulation.

| Drawing | Pose purpose | Attacker + fan | Weight/root | Timing/branch |
|---:|---|---|---|---|
| `GV-1` | ready | hai tay không cầm gì; quạt compact được mang rõ ở rear hip/lưng | balanced, root fixed | establish; không target reaction |
| `GV-2` | acquire | rear hand nắm và rút quạt; lead hand giữ guard | weight bắt đầu về rear foot | startup; prop không xuất hiện từ hư không |
| `GV-3` | anticipation | quạt đã chắc trong tay, kéo ra sau torso; shoulder/pelvis counter-rotate | rear foot chịu lực, front foot nhẹ | hold ngắn để người xem đọc wind-up |
| `GV-4` | fast release | rear foot đẩy, pelvis đi trước, shoulder và fan theo sau | bước ngắn về trước; không teleport root | một fast/passing drawing, không filler |
| `GV-5` | physical contact | vành quạt chạm mid/rib lane; force line đọc từ rear heel → pelvis → shoulder → fan | front leg brace | hit-stop hold chính drawing này; hit/block/whiff branch riêng |
| `GV-6` | follow-through | quạt đi qua contact một đoạn ngắn rồi thu low; đầu và vạt áo trễ một beat | weight forward rồi ổn định | cancel window; whiff không tạo target/impact |
| `GV-7` | fold/stow recovery | gập quạt và đưa về đúng rear hip/lưng; hai tay trở lại empty guard | weight trở về giữa, root fixed | hoàn tất standalone action; không snap từ held fan sang tay trống |

##### Attack 2 — `Hạ Quạt Nhanh`: đặt quạt xuống và bật

Gameplay purpose: local space-control burst. Đây là một action độc lập bắt đầu từ tay trống; không có cú quét thấp hay đánh target bằng thân quạt. “Nhanh” nghĩa là bỏ mọi ceremony reel/fold/retrieve dư thừa khỏi attack window.

| Drawing | Pose purpose | Attacker + fan | Weight/root | Timing/branch |
|---:|---|---|---|---|
| `HQ-1` | ready | hai tay không cầm gì; compact fan ở vị trí mang cố định | balanced, root fixed | establish |
| `HQ-2` | draw + compress | một tay rút quạt sát thân trong khi pelvis hạ; tay còn lại mở lane đặt | knees flex, weight giữa hai chân | startup gộp hợp lý để giữ action nhanh |
| `HQ-3` | lower/place | quạt được hạ thẳng về điểm trước chân, base hướng xuống; không sweep qua target | front foot brace, rear heel giữ lực | anticipation của spawn; chưa có gió |
| `HQ-4` | plant/open | base chạm đúng ground baseline, chân đế/cage bật mở; tay rút khỏi vùng rotor | low grounded | fan entity xuất hiện; không physical hit |
| `HQ-5` | activate | tay ấn trực tiếp công tắc nhìn thấy được trên housing/base rồi rút khỏi rotor; không chỉ tay, không remote xuất hiện tùy ý | low grounded, torso bắt đầu lùi | rotor spin-up chỉ sau contact với switch; pulse origin tại hub |
| `HQ-6` | burst/recovery | nhân vật giữ guard/cancel-ready khi một pulse ngắn bắt đầu; fan vẫn planted | root fixed | FX tách riêng; hit/block/whiff nhận từ pulse event |

##### Attack 3 — `Phóng Gió`: quạt tay bắn projectile

Gameplay purpose: ranged poke. Dùng fully-open handheld fan và broad sweep để phóng một khối gió tách rời; root gần như đứng yên/rear-loaded, khác rõ `Gạt Vành`.

| Drawing | Pose purpose | Attacker + fan | Weight/root | Timing/branch |
|---:|---|---|---|---|
| `PG-1` | ready | hai tay không cầm gì; quạt compact ở rear hip/lưng | balanced, root fixed | establish |
| `PG-2` | acquire/open | rút và mở quạt hoàn toàn ngang thân; free hand counterbalance | weight chuyển rear | startup; prop state đọc rõ |
| `PG-3` | anticipation | quạt kéo về sau shoulder/hip, torso xoắn ngược hướng phóng | rear foot chịu lực | hold chuẩn bị cho đường sweep |
| `PG-4` | fast sweep | pelvis mở trước, shoulder/fan quét rộng theo sau | root fixed, front foot chỉ pivot | một fast/passing drawing; smear ưu tiên ở fan/FX riêng |
| `PG-5` | release peak | mặt quạt hướng đúng lane; projectile spawn tại fan rim/hub, không từ bàn tay | stance mở nhưng grounded | release/hit-stop visual hold; projectile không bake vào body sheet |
| `PG-6` | follow-through | fan hạ xuống, torso recoil nhỏ; đầu/vạt áo trễ một beat | weight trở về giữa | cancel window; projectile/impact/target reaction là asset riêng |
| `PG-7` | fold/stow recovery | gập quạt rồi trả về đúng rear hip/lưng; hai tay trở lại empty guard | balanced, root fixed | hoàn tất standalone action; không biến mất prop giữa pose |

Unique drawing budget của trial là `7/6/7`: physical handheld actions cần thêm fold/stow recovery để trở lại idle tay trống; floor deploy kết thúc với hai tay trống và fan vẫn là entity nên chỉ cần `6`. Gameplay vẫn chạy `60 Hz`, nhưng drawing có thể phát hiệu dụng khoảng `8–15 fps`; contact/release drawing có thể hold qua hit-stop mà không tạo duplicate art.

User review sau AutoSprite trial xác nhận art tổng thể khá ổn nhưng fantasy dùng quạt để đánh trực tiếp không thuyết phục. Toàn bộ `Gạt Vành / Hạ Quạt Nhanh / Phóng Gió` ở section này chỉ còn là rejected choreography evidence, không được dùng làm current generation brief.

#### 10.3.9 User AutoSprite trial 004 — walk selected, attacks rejected

Canonical pack: [auto-sprite-user-trial-004](../../../references/art-ai/combat-motion-packs/auto-sprite-user-trial-004/reference-pack.json).

- Chỉ giữ [walk-selected-reference.png](../../../references/art-ai/combat-motion-packs/auto-sprite-user-trial-004/walk-selected-reference.png) làm motion reference: chuyển trọng lượng, arm/leg opposition, foot contact và passing pose side-view đọc tương đối ổn.
- Walk sheet chưa phải runtime art/timeline: `25` cell chưa được duyệt theo thứ tự phát, còn pose lặp và phải rút thành unique authored drawings sau motion analysis.
- Năm sheet còn lại bị reject khỏi combat direction: quạt giấy/quạt điện tử đổi identity và scale, prop biến mất hoặc đổi form, attacker/FX bake chung, nhiều pose lặp và không có force/contact causality rõ.
- Không dùng các attack trial làm visual conditioning hoặc baseline. Exact combat master v004 vẫn là identity/proportion authority; AutoSprite tool/model license vẫn phải qua allowlist trước bất kỳ release use nào.
- Current combat attack concept quay lại trạng thái mở. Không generate attack sheet mới trước khi user duyệt một cơ chế chiến đấu khác thuyết phục hơn việc cầm quạt đánh.

#### 10.3.10 Exact-master walk recreation — pending user storyboard approval

Recreate walk từ exact combat master v004, chỉ dùng trial 004 để tham khảo weight transfer/cadence. Raw generation là một action family riêng `2x4/8`, body-only, không quạt/prop/FX; mỗi cell là complete-frame drawing và giữ true side profile, body scale, feet baseline cùng root tại chỗ.

| Drawing | Walk phase | Body mechanics |
|---:|---|---|
| `W-1` | near-leg contact | near heel đặt trước, far toe còn sau; far arm đưa trước và near arm ra sau |
| `W-2` | near-leg compression | trọng lượng nhận lên near leg, pelvis hạ nhẹ, far heel rời đất |
| `W-3` | far-leg passing | far leg đi qua dưới pelvis; torso thẳng, hai tay đi qua vùng trung tính |
| `W-4` | far-leg up | far knee/foot tiến trước, near heel nâng; pelvis cao nhẹ nhưng đầu không bob quá mức |
| `W-5` | far-leg contact | far heel đặt trước, near toe còn sau; arm opposition đổi phía hoàn toàn |
| `W-6` | far-leg compression | trọng lượng nhận lên far leg, pelvis hạ nhẹ, near heel rời đất |
| `W-7` | near-leg passing | near leg đi qua dưới pelvis; tay lại qua vùng trung tính |
| `W-8` | near-leg up | near knee/foot tiến trước, far heel nâng; pose nối kín về `W-1` |

Authored drawings có thể phát hiệu dụng khoảng `10–12 fps` trên simulation `60 Hz`; exact tick duration chỉ khóa sau GIF review. Không duplicate pose để giả mượt. Không generate walk raw trước khi user duyệt storyboard `W-1..W-8`.

#### 10.3.11 Recreate package body benchmark v007 — revision required after user motion review

User đã duyệt recreate cả walk, quạt điện tử và attack vì AutoSprite không giữ prop/timing ổn định. Hướng hiện hành không dùng quạt như gậy/quạt giấy: Vua Gió có hai normal martial-arts body actions với wind FX tách riêng và một fan-device skill có physical deploy causality. Body benchmark [v007](../../../content-source/characters/vua_gio/combat-benchmark-v007/combat-benchmark-v007.candidate.json) đã generate/QC riêng từng action; target không bake và fan/FX chỉ composite sau khi attacker body motion được user duyệt.

##### Canonical electronic fan prop states

Một thiết kế cơ khí duy nhất, constant scale/material/palette qua mọi state:

| Prop state | Mechanical meaning |
|---:|---|
| `EF-1` | compact carry unit, blue/metal housing, rotor được che kín |
| `EF-2` | extracted compact unit; handle/base đọc rõ, chưa hoạt động |
| `EF-3` | base/stand mở và chạm ground baseline |
| `EF-4` | cage mở/khóa, rotor lộ ra nhưng chưa quay |
| `EF-5` | rotor active; cùng housing/scale, chỉ blade/indicator thay đổi |

Không có paper fan, không đổi từ handheld disc thành floor fan khác model và không bake attacker vào prop production sheet.

##### Attack 1 — `Chưởng Gió`: close palm strike

Body-only `2x2/4`; fast close poke, không cầm quạt. Generation trial cho thấy `6` drawing tạo filler/duplicate contact, nên budget được giảm còn bốn mechanical extremes và timing hold xử lý ở runtime/GIF.

| Drawing | Pose purpose |
|---:|---|
| `CG-1` | empty-hand side guard, balanced |
| `CG-2` | rear foot nhận lực; palm chamber gần ribs, pelvis/shoulder offset nhưng vẫn true side |
| `CG-3` | full extension/contact origin tại heel of palm; hold drawing này cho hit-stop |
| `CG-4` | elbow bent, palm thu nửa đường và torso unwind; whiff không impact/target reaction |

Wind pressure wedge là FX riêng, chỉ spawn từ palm contact origin ở `CG-3`; body sheet không có luồng gió lớn.

##### Attack 2 — `Quét Gió`: low turning kick

Body-only `2x4/8`; low mix-up có weight transfer rõ, không cầm quạt.

| Drawing | Pose purpose |
|---:|---|
| `QG-1` | empty-hand guard, balanced |
| `QG-2` | pelvis hạ, support leg flex, torso nghiêng ngược hướng kick |
| `QG-3` | kicking leg chamber sát body; arms counterbalance |
| `QG-4` | hip mở trước, lower leg bắt đầu release |
| `QG-5` | fast passing drawing ở shin lane; không hold |
| `QG-6` | ankle/shin contact silhouette; support foot/pelvis chịu phản lực |
| `QG-7` | leg đi qua contact rồi replant; shirt/head lag một beat |
| `QG-8` | trở lại guard; hit/block/whiff branch riêng |

Low wind ribbon là FX riêng theo ankle path; không kéo rộng/shrink body sheet.

##### Attack 3 — `Bật Quạt`: electronic fan deploy skill

Attacker body `2x4/8`, prop state `EF-1..5` tách riêng. Đây là skill space-control, không phải fan melee.

| Drawing | Pose purpose |
|---:|---|
| `BQ-1` | empty-hand guard; compact carry unit ở attachment point nhưng không bake vào body production layer |
| `BQ-2` | tay với đúng attachment point và nắm handle |
| `BQ-3` | rút unit sát torso đồng thời hạ pelvis |
| `BQ-4` | đưa base xuống đúng điểm đặt trước chân |
| `BQ-5` | base chạm ground, free hand giữ cơ thể tránh rotor lane |
| `BQ-6` | tay mở/khóa cage rồi ấn công tắc hữu hình trên housing |
| `BQ-7` | rotor spin-up; attacker lùi nửa nhịp và áo nhận luồng gió đầu tiên |
| `BQ-8` | attacker trở lại empty guard; fan presentation hoàn tất burst/shutdown trong cùng skill timeline |

Fan pulse/airflow, hit/block/whiff và target reactions đều là layer/action family riêng.

##### Historical V007 `Bật Quạt` persistent-entity contract — superseded for Phase 1

> Contract dưới đây chỉ giữ làm lịch sử quyết định V007. Phase 1 hiện dùng one-shot skill-owned timeline theo **Fan V008 — one-burst behavior contract**; không spawn gameplay entity có lifetime độc lập. Một floor-fan trap tồn tại lâu, nếu sau này cần, phải là skill riêng và được duyệt lại về mechanics, networking và presentation.

`BQ-1..BQ-8` chỉ sở hữu chuyển động cơ thể để lấy, đặt, bật và rời khỏi quạt. Sau authoritative spawn/activate tick, quạt là gameplay entity riêng; việc nhân vật đổi animation, di chuyển hoặc nối action khác không được làm quạt biến mất hay đổi hitbox ngoài state machine của entity.

| Fan entity state | Visual | Gameplay/hitbox |
|---|---|---|
| `Deploying` | base/cage đang mở | entity đã có origin nhưng chưa gây damage |
| `ActiveIdle` | rotor quay nền | tồn tại độc lập, không mặc định có hitbox damage liên tục |
| `PulseStartup` | rotor tăng tốc/airflow gom | telegraph; chưa active hitbox |
| `PulseActive` | luồng gió release | chỉ state/window này phát hitbox authoritative |
| `PulseRecovery` | airflow giảm, rotor còn quay | entity còn tồn tại nhưng hitbox tắt |
| `Expired/Destroyed` | shutdown/despawn riêng | hủy hitbox và entity theo ruleset |

Simulation combat chạy `60 Hz` và sở hữu spawn tick, lifetime, pulse windows, hit/block/whiff, cooldown và despawn; không lấy timing từ Animator event. Drawing quạt có thể chỉ chạy hiệu dụng `8–15 fps`, và một drawing được hold qua nhiều simulation tick. “Quạt đang tồn tại” không đồng nghĩa “hitbox luôn active”. Lifetime, pulse cadence và active duration phải là typed configuration, không hard-code trong clip.

Hit/block/whiff branch độc lập: whiff không tạo target reaction. Body deploy, fan deploy/idle/pulse/shutdown, wind FX và target reaction là các action family riêng; chỉ composite để review contact/causality.

V007 review result:

| Action | Selected/candidate output | Technical result | Motion review state |
|---|---|---|---|
| Walk `W1..W8` | `walk/processed/selected-v003` | `8/8`, zero edge/clamp, body-scale CV `0.0646` pass; raw anchor Y std `0.0641` fail `0.05` | **rejected**: W4/W8 không nối phase chân sạch về W1/W5, đọc như pose đứng nhấc gót; lỗi duyệt temporal order dù reference rõ |
| Chưởng `CG1..CG4` | `chưởng-gió/processed/selected-v005` | `4/4`, zero edge/clamp, body-scale CV `0.0730`, anchor Y std `0.0344`, pass | review four-pose force/readability |
| Kick `K1..K8` | `quét-gió/processed/candidate-v003` | `8/8`, zero edge/clamp, technical containment pass | **rejected**: K4–K6 chỉ nâng/giữ chân; thiếu hip drive, support-foot reaction, contact snap và recoil nên không đọc thành strike |
| Deploy body `BQ1..BQ8` | `bật-quạt-body/processed/selected-v001` | `8/8`, zero edge/clamp, technical containment pass | body chỉ deploy/activate; fan entity/lifetime/hitbox chạy độc lập theo contract ở trên, còn chờ chọn one-burst hay periodic-pulse |

Không generate electronic fan/FX/target ở gate này. Walk và kick phải quay lại storyboard: walk chọn rõ cell reference/leg phase trước khi regenerate; kick dùng `guard → load/compress → chamber → fast extension → contact → recoil/replant`, không thêm drawing filler. Sau user duyệt corrected body motion và fan behavior mới tạo `EF-1..5`, composite với `BQ` body, rồi mới tạo wind/impact/target reaction riêng.

#### 10.3.12 Corrected V008 motion storyboard — pending user approval before generation

Đây là replacement storyboard cho hai action bị reject ở V007. Chưa có V008 raw art. [F01–F25 contact sheet](../../../references/art-ai/combat-motion-packs/auto-sprite-user-trial-004/walk-analysis/contact-sheet-f01-f25.png) chỉ là pose dictionary: cell reference gợi silhouette/weight transfer, không cho phép copy row-major hoặc để model tự suy thứ tự chân.

Targeted [Vua Gió reference curation v1](../../../references/art-ai/motion-library/selections/vua-gio/README.md) đã chạy qua catalog no-blind-pick. [Visual review pack v1](../../../references/art-ai/motion-library/selections/vua-gio/review-pack-v1/README.md) cung cấp exact-pixel row crops, contact sheets và GIF 2 fps từ ref thật; không redraw, interpolate hay generate pose:

| Action | Query result | Production meaning |
|---|---|---|
| Walk | `REVIEW_REQUIRED` | AutoSprite trial 004 là primary pose dictionary; catalog refs chỉ hỗ trợ leg phase/weight transfer |
| Front thrust kick | exact `NO_MATCH`; support mechanics `REVIEW_REQUIRED` | chỉ dùng general-kick refs cho chamber/support/contact/recoil; không được coi high/roundhouse kick là choreography exact |
| Palm wind | `REVIEW_REQUIRED` | martial-artist ref cho body mechanics; wind ref chỉ cho release direction và body/FX separation |
| Fan deploy | `NO_MATCH` | không thay bằng staff/mace swing; cần side-view evidence của reach/squat/place/switch/withdraw trước generation |

Không selection nào auto-approved. Exact master và project anchor vẫn là identity/scale authority; catalog reference chỉ là motion evidence.

##### Walk V008 — body-only `2x4/8`

Quy ước: `near` là chân/tay gần camera và phải giữ cùng identity suốt cycle; `far` là phía xa. Root tiến bằng gameplay transform; authored body sheet là in-place. Đầu nhìn thẳng hướng di chuyển, true side profile; pelvis chỉ bob nhẹ giữa down/up.

| Drawing | Chân và trọng lượng | Tay/torso | Reference-shape role | Nối pose |
|---:|---|---|---|---|
| `W8-1` | near heel contact phía trước, far toe đẩy sau; trọng lượng chưa nhận hết | far arm trước, near arm sau | wide-stride family `F01/F21` | contact A |
| `W8-2` | trọng lượng rơi lên near foot, cả hai gối flex; far heel rời đất | vai/pelvis hạ nhẹ, không gập lưng | compressed family `F06/F12` | down A |
| `W8-3` | near leg thẳng dưới pelvis chịu lực; far foot đi ngang qua sát ground | hai tay qua vùng trung tính | passing family `F04/F11` | passing A |
| `W8-4` | far knee/foot đi trước thấp, near heel bắt đầu nhấc; không dựng pose đứng | pelvis lên nhẹ; far arm lùi, near arm tiến | single-support family `F05/F16` | up A → contact B |
| `W8-5` | far heel contact phía trước, near toe đẩy sau; mirror mechanical state của W8-1, không mirror artwork mù | near arm trước, far arm sau | wide-stride family `F08/F20` | contact B |
| `W8-6` | trọng lượng rơi lên far foot, cả hai gối flex; near heel rời đất | vai/pelvis hạ cùng biên độ W8-2 | compressed family `F18/F23` | down B |
| `W8-7` | far leg thẳng dưới pelvis chịu lực; near foot passing sát ground | hai tay qua trung tính nhưng near/far identity không đổi | passing family `F10/F22` | passing B |
| `W8-8` | near knee/foot đi trước thấp, far heel nhấc; silhouette dẫn trực tiếp về W8-1 | pelvis lên nhẹ; arm opposition dẫn về W8-1 | single-support family `F17/F22` | up B → contact A |

Reject nếu W8-4 hoặc W8-8 thành đứng thẳng nhấc một gót, nếu foot teleport qua support leg, nếu near/far leg đổi identity giữa cell, hoặc nếu arm swing cùng phía với chân tiến. Preview review dùng `100 ms/drawing` làm nhịp đọc ban đầu; simulation vẫn `60 Hz`, runtime timing cuối chỉ khóa sau visual review.

##### Kick V008 — front thrust kick body-only `2x3/6`

Thay ankle sweep khó đọc bằng một cú **đạp thúc thẳng tầm bụng thấp**. Đây là strike rõ hướng lực từ rear foot → pelvis → heel/sole; không có quạt và không có wind FX trong body sheet.

| Drawing | Pose purpose | Force/readability contract | Timing intent |
|---:|---|---|---|
| `K8-1` | side guard | hai chân bám ground, hands guard, không cầm prop | neutral/cancel origin |
| `K8-2` | load/compress | support foot nhận trọng lượng, pelvis lùi/hạ, torso hơi co; kicking heel kéo về sau | anticipation, readable hold |
| `K8-3` | chamber | knee đi trước nhưng heel còn thu sát dưới pelvis; support knee flex, arms counterbalance | rất ngắn, chưa phải attack |
| `K8-4` | fast extension | pelvis lao trước trước khi lower leg mở; heel đi ngang về target, torso counter-lean; không hold | smear/passing drawing |
| `K8-5` | contact | gần thẳng nhưng không khóa cứng gối; sole/heel tạo contact point, support leg braced và pelvis ở cực trước | active hitbox origin; drawing được hold cho hit-stop khi hit/block |
| `K8-6` | recoil/replant | heel rút nhanh về dưới pelvis, kicking foot đang hạ; torso unwind nhưng chưa thành neutral duplicate | recovery; sau đó về K8-1 hoặc cancel |

Reject nếu K8-3 được hold lâu như “giơ chân”, nếu K8-4/K8-5 chỉ xoay cẳng chân mà pelvis không tiến, nếu support foot trượt/nhấc vô cớ, hoặc nếu K8-6 thiếu rút chân. Hit/block/whiff dùng cùng attacker drawings nhưng timing/FX/target branch riêng; whiff không hit-stop và không target reaction.

##### Fan V008 — one-burst behavior contract

Giữ `BQ1..BQ8` làm body deploy review candidate, chưa regenerate. Sau khi `BQ-6` bật switch, cùng skill timeline chạy presentation `Deploying → BurstStartup → BurstActive → BurstRecovery → Shutdown`; chỉ `BurstActive` có authoritative skill hitbox. Player chưa trở lại control/cancel tự do cho tới khi active window kết thúc, và prop shutdown không muộn hơn skill end.

Phase 1 **không spawn fan gameplay entity có ID, lifetime, periodic pulse, multi-instance state hoặc reconnect snapshot riêng**. Body, fan prop, airflow, impact và target reaction vẫn là asset/action family riêng để generation, cleanup và composite review; tách presentation layer không đồng nghĩa tách gameplay entity. Nếu sau này cần một `floor_fan` tồn tại độc lập sau khi attacker đã rời action, đó là skill/trap khác và phải có contract riêng được duyệt trước khi code hoặc art production.

#### 10.3.13 V009 reference-first rough package — generated, pending human review

Ngày 2026-08-10 người dùng cho phép tiếp tục rough generation theo nguyên tắc mới: **exact master khóa identity; reference đã tuyển chọn khóa motion**. Điều này cho phép animation lạ nếu reference verified cho cơ học rõ, nhưng cấm blind-pick một family gần giống khi exact query trả `NO_MATCH`.

[V009 reference-first package](../../../content-source/characters/vua_gio/combat-benchmark-v009-reference-first/README.md) đã tách riêng từng family trên nền `#FF00FF`, process thành complete-frame transparent sheets/GIF và giữ target ngoài attacker:

| Family | Unique drawings | Reference role | Kết quả hiện tại |
|---|---:|---|---|
| Idle | `4` | exact-master micro-breathing | rough candidate, deliberately subtle |
| Walk | `8` | user-selected AutoSprite walk + catalog leg-phase support | **revision required**: human review thấy near/far arm-leg identity và shirt topology đổi giữa frame, khiến chu kỳ bị đọc như lật áo/chân dù mọi frame vẫn facing right |
| Attack 1 — close palm | `4` | selected palm mechanics | empty-hand `guard -> load -> contact -> recover` |
| Attack 2 — short side kick | `6` | selected kick support mechanics | `guard -> compress -> chamber -> extension -> contact -> grounded replant`; raw kết thúc high-knee bị reject |
| Attack 3 — two-hand wind release | `4` | selected wind-release row | body-only `gather -> compress -> release -> recover` |
| Wind projectile | `4` | cùng release direction | FX family riêng, không bake body/target |
| Electronic floor fan | `4` | project-owned v002 fan design | prop-only `materialize -> stopped -> spin-up -> one-burst` |

Selected outputs pass strict processor containment `34/34`: không empty frame, edge touch hoặc clamp. Technical QC không đồng nghĩa art approval. Walk đã fail human temporal/topology review và phải regenerate/rebuild từ leg-phase map khóa near/far identity; không sửa bằng cách chỉ đảo thứ tự frame. Human cleanup vẫn phải sửa shirt-pattern topology, hands/face pixels và target-size silhouette trước production.

Fan-body query `reach/squat/place/switch/withdraw` vẫn là exact `NO_MATCH`; vì vậy V009 không tự bịa một body-deploy sequence và không thay bằng staff/mace choreography. Phase 1 fan dùng presentation được summon trong one-burst skill timeline; prop/airflow/impact vẫn tách asset để composite, nhưng không có persistent gameplay entity ID/lifetime/pulse state. Nếu sau này cần fan trap tồn tại độc lập, phải mở skill contract mới trước code/art production.

Simulation vẫn `60 Hz`; các drawing authored có thể chỉ hiển thị hiệu dụng `8–15 fps`. Hit-stop giữ drawing contact hiện có. Hit/block/whiff dùng attacker drawing chung nhưng timing, impact và target reaction là branch riêng; whiff không làm target phản ứng.

Gate tiếp theo là human review theo thứ tự `attacker body -> prop/FX riêng -> composite không target -> target reaction family -> cleanup -> runtime complete-frame sheet`. Không import Unity ở gate này.

#### 10.3.14 V010 walk correction — generated, pending human temporal review

[V010 walk correction](../../../content-source/characters/vua_gio/combat-benchmark-v010-walk-correction/walk/processed/candidate-v001/sheet-transparent.png) thay riêng family Walk bị reject ở V009. Candidate giữ tám complete-frame drawings đều facing right, khóa lại near/far limb read và không còn lỗi lật áo/chân rõ như V009. Strict processor containment pass `8/8`, không empty frame, output-edge touch hoặc clamp.

Đây vẫn là rough candidate, không phải production approval: cần người dùng xem slow temporal loop để xác nhận `contact -> down -> passing -> up` nối đúng giữa hai nửa chu kỳ, không foot slide và không đổi identity/shirt topology khi phát liên tục. V010 không thay đổi các attack, fan, FX hoặc target family và chưa được import vào Unity.

### 10.4 Historical Quạt Lắp Sàn deployment motion block — rejected with fan-attack direction

Block tám drawing dưới đây chỉ được giữ làm lịch sử nghiên cứu prop causality. Nó không còn là generation brief hiện hành sau user review ở 10.3.9.

Quạt không được xuất hiện từ hư không. Phase 1 dùng một compact carried prop mở thành floor fan; việc prop được cất ở đâu trên costume phải được art owner khóa trước layered-source final. Tám drawing review:

| Drawing | Body action | Prop causality | Runtime meaning |
|---:|---|---|---|
| 1 | nhìn/đánh dấu điểm đặt, tay trái mở lane | compact fan còn ở sau hông/lưng | startup |
| 2 | crouch bằng hông/gối, spine vẫn giữ silhouette adult | tay phải với tới compact fan | startup |
| 3 | kéo compact fan ra gần body, không đổi camera scale | base/cage đang gấp | startup |
| 4 | đặt base chạm đúng ground baseline phía trước | entity origin được đọc rõ | spawn anticipation |
| 5 | mở chân đế bằng một động tác dứt khoát | base khóa, cage bắt đầu bung | spawn visual |
| 6 | lùi tay khỏi cage, lấy remote | rotor/cage mở hoàn chỉnh | entity exists, chưa pulse |
| 7 | bấm remote, torso/áo nhận luồng gió đầu tiên | rotor spin-up; pulse origin tại hub | first visual response |
| 8 | đứng dậy về guard trong khi quạt chạy độc lập | prop chuyển sang authored loop riêng | character recovery |

Production body sheet không bake quạt; prop deploy/loop/pulse là asset riêng. Motion block được phép composite body + prop để duyệt causality trước khi tách layer.

## 11. VFX asset plan

### 11.1 Shared Vua Gió families

| Family ID candidate | Used by | Shape language | Anchor |
|---|---|---|---|
| `vfx.vua_gio.pressure_small` | Basic 1/3 | compact crescent/wedge | hand/contact |
| `vfx.vua_gio.rotor_ring_1_3` | S1 charge/ultimate | one-to-three industrial rotor rings | actor root/back socket |
| `vfx.vua_gio.gust_1_3` | S1 levels | narrow → broad pressure wedge | projectile entity |
| `vfx.vua_gio.floor_pulse` | floor fan | low horizontal ribbon + dust | fan/ground baseline |
| `vfx.vua_gio.updraft` | anti-air/updraft | vertical curved cone | actor/world |
| `vfx.vua_gio.wind_step` | S2 | narrow ribbon + afterimage | actor root |
| `vfx.vua_gio.hit` | wind confirmed hit | directional burst | contact point |
| `vfx.vua_gio.block` | wind blocked | flattened deflect ring | block point |
| `vfx.vua_gio.guard_break` | guard break | fractured rotor ring | contact point |
| `vfx.vua_gio.tornado` | ultimate | stable core + layered fringe/debris | world capture center |

### 11.2 Palette/lighting intent

- pressure core: high-value cool neutral/cyan candidate;
- character accent may borrow restrained dusty-pink reflection to link outfit, không biến toàn effect thành hồng;
- deep edge uses colored blue-gray, not pure black wall;
- upper-left authored highlight remains consistent with combat style profile;
- Nấc 1/2/3 differ by ring count, width and cadence as well as intensity;
- floor dust inherits stage ground palette through authored variant/material, not baked tile;
- ultimate may desaturate background briefly but character skin/outfit remain readable.

Exact swatches remain candidate until combat style profile/benchmark is accepted.

### 11.3 Generation bundle order

Không gen tất cả cùng lúc. Order:

1. accepted Combat Master + neutral composite;
2. Basic 3 vertical benchmark: body release + compact gust + hit/block impact;
3. S1 Nấc 1 projectile and composite;
4. derive Nấc 2/3 from accepted family, không prompt lại style từ đầu;
5. floor-fan prop neutral + rotor loop + pulse;
6. wind-step trail/afterimage;
7. updraft;
8. ultimate components last, sau khi ordinary cue budget/readability pass.

Mỗi component theo [AI pipeline §13](../../engineering/ai-assisted-2d-art-pipeline.md#13-combat-skillvfx-generation-pipeline): raw candidate → deterministic processor → human cleanup/layered source → cue prefab → target-size/device QA.

## 12. Audio và camera cue intent

- rotor/motor ramp conveys S1 thresholds; accessibility không phụ thuộc audio alone;
- Nấc 1 light whoosh, Nấc 2 heavier pressure, Nấc 3 low motor/air thump;
- hit sound layered with global hit family; không tạo âm riêng cho mỗi spark frame;
- floor fan has start/spin-up/burst/stop bounded by the one-burst skill timeline;
- basic attacks use no camera shake except strong finisher candidate;
- Nấc 3/guard break use short low-amplitude shake;
- ultimate uses camera push + one major finisher shake, reduced-motion variant substitutes scale/contrast cue;
- all cue IDs are data; raw audio/video reference rights require separate provenance.

## 13. Matchup và counterplay

- Opponent can jump/air-step over the low floor-fan burst.
- Fast rushdown punishes S1 charge and floor-fan startup.
- Projectile clash/reflect can neutralize gust according to class; Nấc 3 is strong but not universal.
- Wind step loses to preemptive melee/throw; no free escape under pressure.
- Updraft covers air but whiffs/punishes poorly against grounded bait.
- Ultimate startup is visible and capture has finite reach; block/whiff does not trigger cinematic.
- Vua Gió has no meterless invincible reversal in v0.1.

## 14. Telemetry và balance questions

Track:

- S1 charge level selected, interrupted, hit/block/whiff;
- time spent charging and punish rate;
- floor-fan burst hit/block/whiff, jump-over rate and corner usage;
- wind-step direction, escape success and punish rate;
- anti-air attempt/hit rate;
- distance at skill start/contact;
- basic-chain completion/cancel path;
- ultimate hit/block/whiff and cinematic completion;
- duplicate VFX/audio prevented after resimulation;
- VFX concurrent count/overdraw/frame time by cue family.

Balance questions for first greybox:

1. Nấc 1 có đủ nhanh để dùng làm poke nhưng không thắng mọi approach?
2. Nấc 3 có đáng charge mà không tạo fullscreen denial?
3. Floor fan tạo quyết định vị trí hay chỉ gây visual clutter?
4. Wind step có cost/recovery đủ để rushdown punish?
5. Basic chain có confirm rõ nhưng damage thấp đúng archetype?

## 15. Failure, rollback và accessibility

- Predicted S1 charge/release có thể hiển thị rotor anticipation; projectile/impact confirmed theo parent event policy.
- Nếu release bị server reject, charge cue fade/cancel; không sinh gust giả.
- Floor-fan không có reconnect snapshot riêng; rollback/resimulation dedupe cue theo skill-instance event ID và không replay burst đã confirm.
- Ultimate tornado/cut-in chỉ commit sau capture confirmation; dedupe theo skill instance/event ID.
- Missing character-specific cue dùng global wind/hit fallback; gameplay không fail.
- Reduced flash, reduced shake, reduced motion và colorblind fallback áp dụng cho Nấc/impact/ultimate.
- Shape/ring count phải vẫn phân biệt Nấc khi grayscale hoặc hue khó phân biệt.

## 16. Design completeness và production gates

### Complete trong v0.1

- [x] fantasy, role, strengths/weaknesses;
- [x] input/moveset và Phase 1 scope;
- [x] skill phases/timing candidate;
- [x] normalized hurtbox/hitbox intent;
- [x] cancel matrix;
- [x] projectile/floor-fan/ultimate branches;
- [x] animation inventory;
- [x] VFX family/decomposition/palette intent;
- [x] counterplay, telemetry, rollback và accessibility;
- [x] generation order và approval boundaries.

### Chưa được gọi là production-complete

- [ ] Người dùng/Combat Design approve fantasy, names, outfit và move matrix.
- [ ] Rights/provenance của screenshot outfit/remote/fan được ghi nhận hoặc thay bằng project-owned recreation.
- [ ] Accepted Combat Master khóa absolute pixel/world scale và body hurtbox overlay.
- [ ] Greybox/replay tune exact tick/damage/knockback/cancel values.
- [ ] Machine-readable `SkillDefinitionV1`, `ProjectileDefinitionV1` và cue catalog được scaffold/validate.
- [x] Người dùng cho phép V009 rough generation theo `exact master identity + verified reference motion`; không reuse `GV/HQ/PG`, fan-as-melee, V006 hoặc v005 choreography làm baseline.
- [ ] V009 walk `W9-1..W9-8` fail human motion review; replacement V010 đã generate/process và strict containment pass `8/8`, nhưng vẫn chờ human temporal approval trước production.
- [ ] Lỗi semantic kick đã được cải thiện bằng `load -> chamber -> extension -> contact -> grounded replant`; V010 walk phải được xem slow loop để xác nhận phase chân/áo/limb ổn định. Technical QC không tự promote art.
- [x] Phase 1 chọn fan `one-burst`: hitbox thuộc cùng skill timeline, không có persistent fan gameplay entity. V009 fan prop được generate riêng khỏi attacker/FX/target; fan-deploy body vẫn `NO_MATCH` và không bị bịa pose.
- [ ] Body/VFX assets pass human cleanup, composite and target-size review.
- [ ] Unity prefab/import/profile, online resimulation và Android performance evidence — `PENDING USER-RUN`.

V009/V010 hiện dừng ở rough review. Không import thẳng walk trial 004 hoặc raw generation. Tiếp tục đúng chuỗi `attacker rough review -> prop/FX riêng -> composite không target -> target reaction family -> human cleanup -> runtime complete-frame sheets`; target không bao giờ bake vào attacker và whiff không tạo reaction.

## 17. Rollout

- First playable: basic 1/2/3, anti-air, S1 three levels, floor fan, wind step, ultimate.
- Feature flags: `combat.character.vua_gio`, `combat.vua_gio.floor_fan`, `combat.vua_gio.ultimate`.
- Should moves thêm sau first playable feel gate; `reverse_wind` giữ Later cho tới projectile ownership/clash proven.
- Ruleset/content version rollback atomically; client không chọn local damage/timing data.

## 18. Docs phải cập nhật khi kit được duyệt/implement

- [ ] GDD roster summary nếu fantasy/name/scope đổi.
- [ ] Parent skill/VFX spec nếu cần capability mới.
- [ ] Combat module README + typed schema/catalog.
- [ ] Character art brief/provenance/identity master.
- [ ] CURRENT/changelog/Google Docs mirror.
- [ ] Static validation; Unity/PlayMode/network/device test theo manual execution gate.
