# Combat skill và VFX system

**Owner:** Combat + Technical Art  
**Trạng thái:** Review  
**Phase:** Phase 0B design contract → Phase 1 combat marketing slice  
**Module:** Combat.Domain / Combat.Application / Combat.Presentation  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0002](../../adr/ADR-0002-realtime-network-baseline.md), [ADR-0006](../../adr/ADR-0006-ai-assisted-2d-art-pipeline.md)  
**Canonical owner cho:** command resolution, skill timeline/data, combat event và runtime VFX behavior  
**Last reviewed:** 2026-08-09

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần combat side-view dễ bấm trên mobile nhưng đủ chiều sâu để luyện combo, punish và matchup. Mỗi skill phải đồng thời:

- chạy deterministic ở fixed 60 Hz và do server quyết định;
- có startup/active/recovery, cancel, resource và hit reaction rõ;
- phát animation/VFX/audio đúng thời điểm nhưng không biến presentation thành gameplay authority;
- chịu được prediction, reconciliation và resimulation mà không phát lặp hit spark, âm thanh hoặc camera shake;
- cho phép thêm nhân vật/skill bằng typed data thay vì thêm nhánh `if` hoặc copy controller;
- có production flow gen VFX nhất quán với body scale, art style và provenance của dự án.

Reference implementation đã đọc và giới hạn clean-room nằm tại [BleachVsNaruto review](../../../references/project-reviews/bleach-vs-naruto-combat-vfx-review.md).

## 2. Scope và non-goals

### Phase 1 scope

- movement, jump, air state, dash/dodge và guard;
- basic chain ba hit;
- hai skill riêng cho mỗi fighter;
- một ultimate dùng Hào Quang;
- hit, block, guard break, launch, knockdown và get-up;
- projectile deterministic cho character cần ranged identity;
- body animation, slash/trail, projectile, impact, dust/aura và camera cue tách lớp;
- local Training dùng cùng pure simulation với online 1v1.

### Non-goals

- Không làm assist/team/transform/full roster trong Phase 1.
- Không làm visual scripting cho phép presentation tạo damage.
- Không balance bằng frame rate, animation length hoặc magic number trong prefab.
- Không generate toàn bộ skill hoàn chỉnh thành một video/sprite sheet duy nhất.
- Không ship raw AI generation, anime/IP asset hoặc GPL source copy từ repo tham khảo.

## 3. Player flow và input vocabulary

1. Người chơi nhập hướng và action button.
2. Client ghi `InputFrameV1` cho simulation tick và predict local response.
3. `CommandResolver` đọc bounded input history, facing và combat state để tạo command candidate.
4. `SkillResolver` kiểm tra allowed state, resource, cooldown, cancel window và priority.
5. Skill được chọn phát `SkillStarted`; simulation advance timeline theo tick.
6. Active window tạo hitbox/projectile từ ruleset. Server xác nhận hit/block/whiff.
7. Presentation map combat event sang animation/VFX/audio/camera cue; event trùng bị dedupe.
8. Recovery kết thúc hoặc cancel hợp lệ chuyển sang state tiếp theo.

Input vocabulary mục tiêu giữ nhỏ cho landscape mobile:

| Input | Vai trò |
|---|---|
| `Move` | trái/phải, crouch/down intent, jump/up intent theo context |
| `Primary` | basic chain; hướng + Primary có thể map sang command khác |
| `Skill1` | công cụ chủ lực |
| `Skill2` | counter/mobility/situational tool |
| `Defense` | tap dodge, hold guard theo ruleset |
| `Ultimate` | chỉ resolve khi đủ Hào Quang và state hợp lệ |

Không hard-code tổ hợp trên vào Domain. `CommandSetId` của nhân vật map button/direction/history sang typed `SkillId`; accessibility preset chỉ đổi binding, không đổi command semantics.

## 4. Command resolution

### 4.1 Pipeline deterministic

```text
InputFrame history
  -> normalize direction relative to facing
  -> match CommandDefinition candidates
  -> sort priority + specificity
  -> validate SkillAvailability
  -> resolve one SkillId or typed RejectReason
```

`CommandDefinition` cần có:

- `CommandId`, `SkillId`, `CommandSetId`;
- required/forbidden button mask;
- relative direction pattern;
- maximum input age và buffer window theo tick;
- ground/air/context mask;
- priority và tie-break policy;
- hold/release/double-tap semantics nếu skill thật sự cần.

Các window là versioned ruleset data. Server và predicting client phải dùng cùng ruleset hash. Unknown command, stale ruleset hoặc input ngoài bounded history không được “best effort” thành chiêu khác.

### 4.2 Availability và reject reason

Một skill chỉ bắt đầu khi tất cả gate pass:

- current state nằm trong `AllowedStateMask`;
- resource/cooldown/charge hợp lệ;
- cancel source và cancel window cho phép;
- target/range prerequisite chỉ dùng nếu skill design yêu cầu;
- không bị stun, dead hoặc lock bởi match state;
- air action budget chưa hết nếu là air skill.

Reject reason phải typed để debug/telemetry: `StateBlocked`, `InsufficientResource`, `CooldownActive`, `OutsideCancelWindow`, `AirBudgetExhausted`, `InvalidTarget`, `RulesetMismatch`.

## 5. Combat state machine

Baseline state family:

```text
Grounded: Idle | Move | Dash | Guard | Attack | Skill | Recovery
Airborne: JumpStart | Rise | Fall | AirAction | AirHit | Landing
Reaction: Blockstun | Hitstun | Launch | Knockdown | GetUp | GuardBreak
Match: Intro | RoundActive | RoundEnd | Dead
```

Mọi action có phase `Startup -> Active -> Recovery`. Một skill có thể có nhiều active segment hoặc branch nhưng không được dùng animation frame label làm phase authority.

Transition chỉ xảy ra do:

- tick timeline đạt boundary;
- validated cancel;
- confirmed hit/block/armor interaction;
- deterministic ground/wall contact;
- round/match command authoritative.

## 6. Skill data contract

`SkillDefinitionV1` là immutable versioned ruleset data. Tên field dưới đây là contract thiết kế; schema/C# chỉ scaffold khi implementation bắt đầu.

| Nhóm | Field bắt buộc |
|---|---|
| Identity | `SkillId`, `CharacterId`, `Category`, `Version` |
| Input | `CommandId`, `Priority`, `AllowedStateMask` |
| Timeline | `StartupTicks`, `ActiveSegments`, `RecoveryTicks`, `TotalTicks` |
| Movement | `MovementProfileId`, facing lock/turn policy, gravity/air policy |
| Collision | `HitboxProfileId`, `HurtboxProfileId`, per-target hit policy |
| Hit | `HitDefinitionId`, damage, hitstun, blockstun, knockback/launch, hitstop |
| Defense | invulnerability/armor windows, guard interaction, throw/guard-break tag |
| Combo | cancel windows, allowed cancel targets, on-hit/on-block/on-whiff branch |
| Economy | resource cost/gain, cooldown ticks, charge count/recovery |
| Spawn | projectile/summon definition và spawn timeline nếu có |
| Presentation | `AnimationId`, `VfxCueSetId`, `AudioCueSetId`, `CameraCueSetId` |
| Ops | feature flag, telemetry tag, content/provenance version |

`TotalTicks` phải validate bằng timeline segments; overlapping hitbox/cancel/invulnerability windows phải được schema/static validator phát hiện. Product values không nằm trong source code hoặc prefab.

### 6.1 Hit definition

Một hit cần mô tả độc lập với skill body animation:

- damage và chip policy;
- hitstun/blockstun;
- knockback/launch vector profile;
- hitstop cho attacker/defender;
- hit reaction class;
- guard damage/guard break;
- rehit interval và maximum hits per target;
- hit priority/clash policy;
- Hào Quang/resource gain rule;
- presentation cue ID cho hit/block/guard break.

Damage, result và resource luôn do server quyết định. Client không gửi “đã hit target”.

### 6.2 Cancel và combo

Cancel window dùng tick interval và condition mask:

- `OnWhiff`, `OnHit`, `OnBlock`, `Always`;
- source phase/tick range;
- target skill tag/ID;
- resource modifier nếu có;
- priority so với movement/dodge/ultimate cancel.

Basic chain ba hit là ba `SkillId` hoặc ba phase definition có branch rõ; không dựa vào Animator trigger count. Combo counter là derived presentation/state, không là nguồn damage.

### 6.3 Projectile

`ProjectileDefinitionV1` cần:

- spawn tick/socket/offset theo facing;
- deterministic position/velocity/acceleration/lifetime;
- collision profile và team/owner policy;
- hit definition, rehit/hit count/pierce policy;
- wall/floor/projectile clash behavior;
- despawn reason;
- presentation IDs cho spawn/travel/impact/expire.

Projectile Presentation có thể interpolate nhưng không tự đổi authoritative path hoặc hit result.

## 7. Combat event contract

Domain/Application phát event đủ để Presentation tái tạo feedback mà không đọc internal state hoặc Animator:

| Event | Payload tối thiểu |
|---|---|
| `SkillStarted` | event ID, tick, actor, skill, facing, predicted/confirmed |
| `SkillPhaseChanged` | skill instance, phase, local skill tick |
| `ProjectileSpawned` | projectile ID, definition, owner, position, facing |
| `HitConfirmed` | attacker, defender, skill/hit ID, contact point, reaction class |
| `Blocked` | attacker, defender, hit ID, block point, guard state |
| `GuardBroken` | defender, source, contact point |
| `Launched/KnockedDown` | target, reaction profile |
| `SkillCancelled/Ended` | instance, reason, end tick |
| `ProjectileImpacted/Expired` | projectile ID, point, normal/reason |

`CombatEventId` phải ổn định qua replay/resimulation và đủ khác nhau cho multi-hit. Presentation giữ bounded dedupe ledger theo tick/event ID. Khi prediction bị sửa:

- cosmetic anticipation có thể fade/replace;
- confirmed hit/audio/camera cue không phát hai lần;
- effect dài có `Stop/Correct/Continue` policy theo cue;
- không rewind global screen flash hoặc âm thanh đã commit nếu correction policy không cho phép.

## 8. VFX runtime architecture

### 8.1 Tách gameplay cue và visual asset

```text
CombatEvent
  -> VfxCueResolver
  -> VfxCueDefinition
  -> pooled authored prefab / sprite animation / particle / light / camera cue
```

`VfxCueDefinitionV1` chứa:

- typed `VfxCueId` và version;
- trigger event/reaction class;
- attachment: world, actor root, named semantic socket, contact point hoặc screen;
- local offset/rotation/scale và facing mirror policy;
- sorting band/layer và render-under/render-over policy;
- lifetime, loop/stop/fade policy;
- pool class/prewarm/budget class;
- predicted/confirmed policy và dedupe policy;
- sprite/particle/light/material reference qua catalog;
- color/palette family, intensity tier và accessibility fallback;
- optional audio/camera cue link, không chứa gameplay damage.

### 8.2 Effect taxonomy

| Family | Anchor | Ví dụ | Default asset policy |
|---|---|---|---|
| Anticipation | body socket/root | charge, glow, warning | body-follow prefab; không bake vào mọi frame |
| Action | weapon/socket/world | slash arc, wind ribbon | FX sheet riêng khỏi body |
| Projectile | simulation entity | orb, gust, thrown prop | travel loop + separate impact |
| Contact | confirmed contact point | hit spark, block spark | short pooled impact sheet |
| Ground | fixed ground baseline | dash dust, landing ring | authored baseline; không bake ground tile |
| Aftermath | world/contact | smoke, debris, lingering aura | bounded lifetime, low priority |
| Screen/camera | screen/camera | flash, shake, ultimate cut-in | accessibility/intensity setting bắt buộc |

VFX không được che hurtbox/contact point quá lâu, làm mất silhouette đối thủ hoặc dùng màu giống telegraph nguy hiểm cho feedback vô hại.

### 8.3 Runtime budget policy

Exact budget khóa sau device benchmark. Trước đó mọi cue phải có:

- `BudgetClass`: Essential / Standard / Decorative;
- maximum concurrent instances theo class trong typed profile;
- pooling, không instantiate/destroy liên tục trong combat hot path;
- overdraw/texture/particle count được capture trên Android mid-range;
- deterministic degradation order: decorative debris → secondary trail → aura density; không bỏ hit confirm/guard break telegraph.

## 9. Gen skill và VFX — production flow

Canonical art-production chi tiết nằm tại [AI-assisted pipeline §13](../../engineering/ai-assisted-2d-art-pipeline.md#13-combat-skillvfx-generation-pipeline). Feature side khóa thứ tự:

1. Skill designer author gameplay intent và timing bằng data/greybox.
2. Combat review khóa key beats: anticipation, release, contact và recovery.
3. Technical artist tạo `SkillVisualBrief` và phân rã body/FX/projectile/impact/ground/screen.
4. Chỉ gen từng coherent asset/action family; không gen một “full skill sheet” trộn tất cả.
5. Human cleanup, layered source, target-size review và provenance.
6. Author prefab/pool/cue catalog trong Unity Editor.
7. Bind bằng typed presentation IDs; simulation không reference asset.
8. Review offline/online resimulation, lighting, accessibility và mobile budget trước approval.

“Gen skill” không được tự nghĩ balance. Agent/tool có thể tạo brief, storyboard, prompt, candidate asset và config skeleton; designer phải approve gameplay timing/rule, artist approve visual, technical artist approve import/performance, rights owner approve provenance.

## 10. UI/UX và accessibility

- Skill button cooldown/resource/disabled state là authored prefab + presenter state.
- Người chơi phải phân biệt hit, block, guard break và ultimate startup bằng silhouette + timing + shape, không chỉ bằng hue.
- Screen shake, flash, bloom và ultimate overlay có intensity/reduced-motion setting.
- Colorblind fallback dùng shape/core/outline khác nhau cho team/element/telegraph.
- Training HUD có thể hiện command input, state, skill tick, hitbox/hurtbox và frame advantage; debug view không ship mặc định trong public match.

## 11. Online, failure và reconnect

| Tình huống | Rule | Presentation |
|---|---|---|
| Duplicate event sau resimulation | dedupe theo `CombatEventId` | không lặp audio/hit spark/shake |
| Predicted skill bị reject | rollback state; typed reject | anticipation fade/cancel ngắn, không fake hit |
| Ruleset/content mismatch | reject trước spawn/match | update-required/error prefab |
| Missing VFX asset | gameplay vẫn chạy | typed fallback cue + error metric |
| Pool exhausted | degrade theo BudgetClass | giữ essential hit/guard feedback |
| Reconnect giữa skill | snapshot + event baseline | không replay toàn bộ lịch sử effect |
| Late confirmed hit | commit cue tại corrected point | không thay đổi damage để khớp hình cũ |

## 12. Telemetry và chi phí

Metrics tối thiểu:

- command accepted/rejected theo reason;
- skill use/hit/block/whiff/cancel và matchup;
- input-to-predicted-response và input-to-confirmed-hit latency;
- correction rate trong active/cancel windows;
- duplicate event prevented;
- VFX pool miss, concurrent count, overdraw proxy, frame time và memory;
- accessibility setting usage;
- asset production time: brief → accepted candidate → human cleanup → runtime approval.

Không log raw input ngoài bounded replay/debug policy hoặc PII. VFX generation cost ghi theo accepted asset, bao gồm số lần regenerate và human hours, không chỉ API cost của ảnh cuối.

## 13. Test và acceptance criteria

### Static/Domain/Application

- [ ] Cùng state + input history + ruleset cho cùng command, skill timeline, hit result và checksum.
- [ ] Invalid/overlap timeline, missing typed ID và cancel cycle bị validator reject.
- [ ] Resource/cooldown/air budget không thể bypass bằng duplicate input.
- [ ] Projectile lifecycle deterministic và không phụ thuộc Unity physics/Animator.
- [ ] Presentation assembly không được server/domain reference.

### Feel/gameplay — PENDING USER-RUN

- [ ] Basic chain, guard, dodge và hai skill đọc được ở 100% gameplay size.
- [ ] Blind test phân biệt startup/active/recovery và hit/block/guard break.
- [ ] Input buffer/cancel candidates được tune bằng ruleset + replay evidence, không bằng animation kéo dài.
- [ ] 20/80/150 ms RTT, jitter và 1–3% loss không tạo permanent desync hoặc duplicate feedback.

### Art/VFX — PENDING USER-RUN

- [ ] Body scale không đổi vì slash/projectile/impact bbox.
- [ ] Mỗi VFX family pass light/mid/dark background và stage lighting states.
- [ ] Essential cue đọc được khi reduced motion/flash và colorblind fallback bật.
- [ ] Android mid-range giữ frame budget với worst-case approved simultaneous cue set.
- [ ] Raw generation không vào build; layered source, provenance và human approvals complete.

## 14. Phase 1 content slice

Mỗi trong hai fighter chỉ cần:

- locomotion + dash/dodge + guard;
- basic 1/2/3;
- một anti-air/air action nếu matchup cần;
- Skill 1, Skill 2 và Ultimate;
- hit light/heavy, block, guard break, launch/knockdown/get-up;
- một reusable neutral hit family, một guard family và character-specific signature VFX family.

Không sản xuất full moveset trước khi một skill bundle đi hết `data -> simulation -> event -> VFX prefab -> target-device QA`.

## 15. Rollout

- Flags tách: `combat.skill_system`, `combat.vfx_signature`, `combat.ultimate`, `combat.projectile`.
- Thứ tự: deterministic local Training → internal offline match → private authoritative 1v1 → creator cohort.
- Rollback content giữ ruleset/content version cũ tương thích; server không nhận client-selected skill data.
- Review lại spec sau first playable skill bundle và network correction evidence.

## 16. Docs phải cập nhật khi merge

- [ ] Combat module README và typed contract/schema.
- [ ] Realtime 1v1 spec nếu packet/event workload thay đổi.
- [ ] Visual Style Bible và AI-assisted pipeline nếu art/generation policy đổi.
- [ ] ADR nếu chọn framework/VFX runtime/vendor làm đổi boundary hoặc license/cost.
- [ ] CURRENT, changelog và Google Docs mirror.
- [ ] Static docs/repo validation; Unity/import/compile/test/build theo manual execution gate.
