# Pipeline AI-assisted 2D art và animation

**Trạng thái:** Accepted baseline theo [ADR-0006](../adr/ADR-0006-ai-assisted-2d-art-pipeline.md)  
**Owner:** Art Director + Technical Artist  
**Last reviewed:** 2026-08-13  
**Áp dụng:** character, crop, animal, item, icon, tile, background, VFX và marketing art ship trong build  
**Visual rules:** [Visual Style Bible](../product/visual-style-bible.md)  
**Research:** [tool review](../../references/art-ai/ai-sprite-animation-tools-review.md)

## 1. Mục tiêu

Pipeline phải đồng thời đạt năm việc:

1. Art đẹp và nhận ra chất Việt Nam ở gameplay size, không chỉ ở ảnh concept.
2. Hai visual rig của cùng nhân vật giữ chung identity/costume ID.
3. Thêm costume/tóc/phụ kiện không nhân toàn bộ animation workload.
4. Source asset round-trip được, tự động validate được và không phụ thuộc lịch sử chat của một người.
5. Mỗi asset ship được truy tới input, tool/model/license, human changes và người phê duyệt.

## 2. Nguyên tắc bắt buộc

- AI là công cụ hỗ trợ concept/variation/cleanup, không là authority của style, anatomy, gameplay readability hoặc animation timing.
- Không ship raw generation. Asset ship phải có human owner, QA và provenance complete.
- Không tạo final animation frame-by-frame độc lập bằng text prompt.
- Gameplay hitbox, hurtbox, contact frame và movement không đọc từ sprite/Animator event; simulation data là source of truth.
- Không dùng input/reference/training data nếu không chứng minh được quyền sử dụng.
- Không dùng model/checkpoint/LoRA chưa nằm trong allowlist; license của code và model weight được kiểm tra riêng.
- Prompt, seed, workflow và raw generation không nằm trong Unity runtime build.
- Source binary lớn dùng Git LFS hoặc approved art storage; game-ready export, metadata và `.meta` phải version cùng build.

## 3. Hai rig, một identity

### 3.1 CharacterDefinition

Mỗi nhân vật có stable `CharacterId` và hai rig profile:

```text
CharacterDefinition
├─ Identity
│  ├─ CharacterId
│  ├─ DisplayNameLocalizationKey
│  └─ BodyArchetypeId
├─ CombatRigProfile
│  ├─ SkeletonProfileId
│  ├─ SpriteLibraryId
│  └─ AnimationSetId
├─ OverworldRigProfile
│  ├─ SkeletonProfileId
│  ├─ SpriteLibraryId
│  └─ AnimationSetId
└─ CosmeticCompatibility
   ├─ CostumeSlotIds
   ├─ HairSlotIds
   └─ AccessorySlotIds
```

Hai rig không dùng chung mesh/skeleton bằng mọi giá. Chúng dùng chung semantic slot và cosmetic ID; mapping được validate ở build time.

### 3.2 Semantic part contract

Baseline part names:

```text
body/head
body/torso
body/arm_upper_l
body/arm_lower_l
body/hand_l
body/arm_upper_r
body/arm_lower_r
body/hand_r
body/leg_upper_l
body/leg_lower_l
body/foot_l
body/leg_upper_r
body/leg_lower_r
body/foot_r
face/eyes
face/mouth
hair/back
hair/front
costume/upper
costume/lower
accessory/back
accessory/front
```

Một rig có thể không render mọi slot, nhưng không tự tạo alias bằng filename. Mapping khác chuẩn nằm trong versioned rig profile.

## 4. Asset lifecycle

```mermaid
flowchart LR
  B["Brief + style bible"] --> R["Reference/IP review"]
  R --> G["AI ideation / variants"]
  G --> H["Human select + paint-over"]
  H --> S["Layered source"]
  S --> I["Unity import + rig/slice"]
  I --> Q["Automated + visual QA"]
  Q --> A["Approved game-ready asset"]
  A --> P["Addressables/build manifest"]
  Q -->|reject| H
```

### Stage A — Brief

Mỗi asset bắt đầu bằng `AssetBrief`:

- stable asset ID và owner;
- purpose/camera/gameplay size;
- visual rig/style profile;
- silhouette/readability target;
- palette/material/lighting constraints;
- reference asset IDs và quyền dùng;
- animation/cosmetic slots nếu có;
- output resolution, pivot, PPU và compression class;
- acceptance screenshots cần có.

Machine-readable contract: [character-art-brief.schema.json](../../config/schemas/character-art-brief.schema.json). Brief benchmark đầu tiên, có nhãn không-canon: [Phase 0 villager brief](../../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json).

Không prompt trước rồi mới viết brief để hợp thức hóa output.

### Stage B — Generation/ideation

Approved lanes:

- GPT Image 2: primary candidate cho concept/edit/variant có reference.
- Agent Sprite Forge `generate2dsprite`: approved internal workflow spike tại revision đã pin trong allowlist; chỉ orchestration/postprocess/QC quanh image generator được duyệt riêng, không thay layered source, human paint-over hoặc Unity rig.
- Adobe Firefly: alternative khi cần posture pháp lý bảo thủ hơn.
- Scenario: challenger cho custom style/batch; chỉ dùng sau data/terms review.
- ComfyUI: local R&D; chỉ workflow/model/LoRA trong allowlist.
- PixelLab: pixel/VFX/icon/tile/rotation spike; không tự động trở thành HD character lane.

Raw output lưu ngoài runtime asset tree tại art source storage:

```text
ArtSource/<AssetId>/
├─ brief/
├─ references/
├─ generations/
├─ selected/
├─ layered-source/
├─ exports/
└─ provenance/
```

### Stage C — Human production

- Chọn silhouette và proportion; sửa tay anatomy, hand/face, costume construction và cultural detail.
- Đưa về mannequin, camera angle và layer contract đã khóa.
- Xóa accidental text/logo/watermark và chi tiết không giải thích được.
- Tách occlusion layer; fill phần cơ thể sau khớp để deformation không lộ lỗ.
- So gameplay-size preview cạnh asset cùng scene, không duyệt trên canvas phóng to בלבד.

### Stage D — Import và rig

#### Painterly/HD character baseline

`PSB/PSD -> Unity PSD Importer -> Skinning Editor -> Sprite Library/Resolver -> prefab`

- Mosaic/layer import giữ stable sprite identity khi có thể.
- Shared skeleton chỉ dùng trong cùng `SkeletonProfileId`.
- Costume/hair/accessory qua Sprite Library category/label, không duplicate Animator Controller.
- Animation clip tham chiếu transform/bone/semantic slot, không filename tùy ý.
- Mesh weights không được vượt qua part boundary gây kéo texture lạ.
- Nếu source chỉ còn một bitmap flatten, không gắn whole-sprite `SpriteSkin`: mesh không biết anatomy/occlusion thật và có thể xé texture thành tam giác khi bone xoay. Dùng một `SpriteRenderer` nguyên khối cho neutral/fallback và complete-frame swap cho từng action family; source SHA, feet pivot và skin alpha silhouette vẫn phải được validate.
- Chỉ dùng skeletal mesh khi có layered source, hidden-joint fill và weight được art review ở mọi key pose. Khi không đạt gate đó, không chữa bằng tăng bone/weight hoặc chia lại khớp; chuyển sang complete-frame authoring.

#### Pixel/frame branch

`Aseprite source -> Unity 2D Aseprite Importer` hoặc `Aseprite CLI -> PNG sheet + JSON`

- Tag bắt buộc trùng animation semantic ID.
- Slice/pivot/grid được template hóa.
- CLI export dùng trong validation/repro, không ghi đè source.

#### Spine challenger

Chỉ dùng sau spike khi chứng minh:

- artist iteration nhanh hơn đủ lớn so với native Unity;
- runtime CPU/memory/draw call đạt budget;
- skin/costume workflow không tạo license/seat bottleneck;
- source export, backup và rollback rõ;
- build/server separation không kéo editor/runtime ngoài nhu cầu.

### Stage E — QA và publish

Asset đi qua các gate:

1. **Technical import:** không missing sprite, duplicate stable ID, null material, import warning.
2. **Naming/schema:** path, layer, slot, animation tag, asset ID đúng contract.
3. **Visual:** silhouette, anatomy, flicker, seam, color, Vietnamese cultural review.
4. **Gameplay:** target resolution, camera zoom, background contrast, hit readability.
5. **Performance:** texture size, atlas, overdraw, bones/vertices, draw call, memory.
6. **Compatibility:** all required rigs/cosmetic combinations, fallback label.
7. **Rights:** provenance complete, input owned/approved, tool/model license valid at generation date.
8. **Release:** approved asset version xuất hiện trong `ContentManifest`; raw source không vào build.

## 5. Asset provenance

Mỗi asset AI-assisted có một manifest machine-readable cạnh source metadata. Dùng JSON Schema trong `/config/schemas` khi scaffold hoàn tất.

```json
{
  "schemaVersion": 1,
  "assetId": "character.ba_tam.combat.base.v1",
  "assetVersion": "1.0.0",
  "owner": "art/character",
  "aiAssisted": true,
  "purpose": "combat_character_source",
  "inputs": [
    {
      "assetId": "reference.man_nequin.combat.v2",
      "rightsBasis": "project_owned"
    }
  ],
  "generation": {
    "provider": "approved-provider-id",
    "model": "approved-model-id",
    "modelVersion": "recorded-at-run",
    "planOrLicense": "commercial-plan-id",
    "generatedAtUtc": "2026-08-08T00:00:00Z",
    "promptHash": "sha256:...",
    "workflowHash": "sha256:...",
    "seed": "optional-provider-value"
  },
  "humanWork": {
    "selectedBy": "artist-id",
    "paintOver": true,
    "layeredBy": "artist-id"
  },
  "approval": {
    "art": "approved",
    "technical": "approved",
    "rights": "approved",
    "approvedAtUtc": "2026-08-08T00:00:00Z"
  },
  "sourceHashes": ["sha256:..."],
  "exportHashes": ["sha256:..."]
}
```

Không lưu secret, API key, account email hoặc prompt plaintext có dữ liệu nhạy cảm trong manifest. Prompt/workflow đầy đủ nằm trong restricted art source storage; repo/runtime chỉ cần hash và audit link.

### 5.1 Reference-retarget gate

Retarget animation dùng hai authority độc lập: accepted exact master khóa identity/costume/proportion; một verified reference row khóa pose order, weight transfer và prop path. Tool phải nhận cả hai nguồn hoặc artist phải redraw trên scaffold. Không được tăng prompt mù quáng khi output không giữ được một authority.

Mỗi tooling spike chạy một pose đại diện trước. Nếu pose guide, identity hoặc anatomy fail thì dừng nhánh đó, giữ rejected evidence và thử fallback đã khai báo; chỉ sinh đủ action sau khi đối chứng đạt. Gió Vương V004 xác nhận Canny-only local không đủ để đồng thời giữ exact identity và walk pose trên baseline SD 1.5: latent master lấn pose hoặc ControlNet mạnh phá silhouette. Nhánh two-reference edit cho candidate tĩnh tốt hơn nhưng vẫn cần human temporal/art review và complete-frame cleanup; static QC không tự biến raw generation thành production art.

Với locomotion tuần hoàn, gate phải kiểm tra cả **hai contact đối chân** và đường chuyển tiếp theo thời gian; một sheet có tám hình khác nhau vẫn fail nếu hai nửa chỉ lặp gần cùng một chân. Nếu full-sheet generation collapse một nửa, có thể tạo tiếp đúng opposite-leg half như cùng action family rồi ghép cơ học để review, nhưng không được gọi tám prompt độc lập. Scale/baseline normalization chỉ phục vụ preview và không được che giấu lỗi identity, planted-foot slide hoặc missing weight transfer.

Khi reference row đã được verified nhưng model đổi pha lúc chuyển từ row sang output grid, tooling phải dàn cơ học chính các pose ref vào **đúng layout/cell đích** và dùng plate đó làm edit target bất biến. Generation chỉ được thay identity/costume/weapon appearance; paired comparison phải hiển thị authority và retarget cùng thứ tự. Static QC pass vẫn phải reject nếu bất kỳ cell nào bị pose substitution, phase drift hoặc limb reversal. Gió Vương V006 dùng gate này sau khi các nhánh hiểu row bằng prompt tiếp tục lệch F4/F6–F7.

## 6. License allowlist

Allowlist là dữ liệu versioned, không là câu “team hay dùng tool X”. Mỗi entry gồm:

- provider/tool/model exact ID và version/family;
- license/terms URL + snapshot date;
- plan/seat áp dụng;
- commercial output rights;
- input retention/training policy;
- attribution/disclosure requirement;
- permitted asset classes;
- prohibited data/reference classes;
- owner và next review date.

Triggers bắt buộc re-review:

- provider đổi terms/model;
- chuyển free sang paid hoặc ngược lại;
- doanh thu vượt threshold của model license;
- dùng custom training/LoRA;
- upload IP chưa công bố;
- chuẩn bị store submission hoặc publisher due diligence.

## 7. Animation architecture

### 7.1 Shared semantic clips

Animation ID là data, ví dụ:

```text
locomotion.idle
locomotion.run
locomotion.jump
combat.basic_1
combat.basic_2
combat.skill_1
combat.hit_light
combat.knockdown
social.emote_wave
```

Animator/clip mapping nằm trong `AnimationSet`, không hard-code string trong gameplay logic.

### 7.2 Gameplay timing contract

Simulation ruleset sở hữu:

- startup/active/recovery ticks;
- movement curve/sample;
- hitbox/hurtbox state;
- cancel window, invulnerability, hit-stop;
- resource/cooldown effect.

Presentation nhận state/tick và phát clip/VFX/audio tương ứng. Animation event chỉ được dùng cho cosmetic event không authoritative.

### 7.3 Hybrid policy

- Skeletal: locomotion, idle, emote, outfit-heavy motions, animal loops.
- Frame swap/hand-drawn: smear, impact, face/mouth, short signature beats, pixel VFX.
- Complete-frame swap: baseline cho combat pixel source flatten; neutral, locomotion và combat frame giữ chung identity/scale/feet pivot, được author theo một action family thay vì prompt độc lập từng frame.
- VFX separate: slash, hit spark, dust, water, weather; không bake vào mọi costume frame.
- Crops: 5–7 authored growth stages, stable pivot; AI chỉ concept sheet rồi human cleanup.
- Animals: one species rig + controlled variants; behavior timing ở simulation/config.

### 7.4 Free scalable motion lane cho indie production

Baseline Phase 0 cho source pixel flatten là **complete-frame action family + shared Animator semantics + Sprite Library/Resolver skins**. Skin palette/costume tương thích dùng cùng frame topology/pivot và shared controller; mỗi frame vẫn là silhouette nguyên khối, không phải một weighted puppet. Sprite Forge/generate2dsprite chỉ chroma-key, crop, align và QC source atlas; tool này không phải motion generator.

Rigid-cutout schema v2 đã bị user art review loại vì lộ mannequin rời khớp. Schema v3 whole-sprite weighted mesh cũng bị loại từ user visual evidence: ở `Attack`, các tam giác kéo áo/chân xuyên và làm bitmap vỡ dù source neutral đúng. Schema v4 bỏ toàn bộ `SpriteSkin`, bone và mesh để tạo safe fallback. Schema v5 hiện đã có generated complete-frame candidate từ exact master + repeated anchor: `Idle 4`, `Run 6`, `Attack 6`; Run khóa shared scale profile, Attack chỉ được chọn sau hai attempt fail drift và attempt v003 đạt `5.74%` so với gate `8%`. SkinB được deterministic reference-palette transfer, giữ alpha từng frame. Animator chỉ drive `actionIndex/frameIndex` trên complete-frame presenter, không biến dạng pixel và không sở hữu hit timing. Processor QC đã pass nhưng identity/motion/human cleanup vẫn chờ art review; Unity import/compile/screenshot/EditMode của schema v5 là `PENDING USER-RUN`.

Nguồn motion miễn phí được intake theo hai lane:

1. **Deterministic production lane:** lấy motion humanoid có quyền sử dụng, đi qua Blender, sample thành neutral motion JSON có hash/license, rồi retarget và sửa pose/silhouette vào rig 2D. Mixamo hiện miễn phí với Adobe ID và Adobe FAQ cho phép dùng character/animation royalty-free trong game; người dùng vẫn phải tự đăng nhập, tải FBX và ghi terms tại thời điểm acquisition. Script intake là `tools/content-pipeline/blender/export-mixamo-motion.py`; output luôn `runtimeEligible=false` cho tới khi projection 2D, art review và rights review pass. [Adobe Mixamo FAQ](https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html)
2. **AI motion-reference lane:** One-to-All Animation 1.3B có thể chạy miễn phí trên Kaggle T4 16 GB theo hướng dẫn của project; README công bố khoảng 11 phút cho video 10 giây 832×480. Với RTX 3050 Laptop 4 GB của máy hiện tại, đây không phải local production target. Output video chỉ dùng để chọn key pose/cadence; không ship frame extraction trực tiếp và không thay layered source/shared rig. [One-to-All Animation repository](https://github.com/ssj9596/One-to-All-Animation)

Không upload character IP chưa được phép lên Mixamo/Kaggle. Không đưa FBX tải về, raw video diffusion hoặc model weights vào runtime `Assets`. Mọi normal attack clip từ lane này vẫn chỉ là presentation: startup/active/recovery và hitbox do simulation ruleset sở hữu, không dùng AnimationEvent làm hit authority.

## 8. Performance budgets ban đầu

Đây là budget scaffold, phải cập nhật bằng target-device profile:

| Hạng mục | Budget ban đầu | Gate |
|---|---:|---|
| Character source texture | tối đa 2048² mỗi rig sheet trước atlas review | import validation |
| Active bones/character | target ≤ 40, hard warning > 60 | prefab validation |
| Skinned sprite vertices/character | target ≤ 2,000 visible | profiler capture |
| Material variants | shared material; warning nếu character tạo material instance | runtime validation |
| Combat animation memory | load theo character set, không load toàn roster | memory profile |
| Overworld crowd | LOD/update throttling theo camera; không animate full-rate ngoài màn hình | 30/60 NPC test |

Không coi con số này là vĩnh viễn. Owner cập nhật sau Android low/mid target profiling.

## 9. Folder trong Unity

```text
Assets/_Project/Content/
├─ Characters/
│  └─ <CharacterId>/
│     ├─ Definitions/
│     ├─ CombatRig/
│     ├─ OverworldRig/
│     ├─ SpriteLibraries/
│     ├─ AnimationSets/
│     └─ Prefabs/
├─ Crops/
├─ Animals/
├─ Fish/
├─ Items/
├─ Environments/
├─ VFX/
└─ Provenance/Generated/
```

`Provenance/Generated` chỉ chứa sanitized manifest cần để audit build; raw prompt/reference/source nằm ngoài `Assets` để không bị import vào Library/build.

## 10. Automated validation

Static metadata gate đã có tại `tools/content-pipeline/validate-art-records.ps1`; lệnh này không mở Unity hoặc gọi dịch vụ AI. Unity import, visual QA và target-device profile vẫn là user-run theo manual execution gate.

- JSON Schema check cho provenance/allowlist/brief export.
- Duplicate/missing stable asset ID.
- Layer/slot/tag name validation.
- CharacterDefinition có cả CombatRig và OverworldRig hoặc explicit exemption.
- Cosmetic có fallback cho mỗi required rig.
- Texture/import settings theo asset class.
- Server assembly không reference content presentation.
- Addressables group không chứa raw generation/source PSB ngoài approved lane.
- Store disclosure report liệt kê mọi `aiAssisted=true` asset có trong release manifest.

```powershell
.\tools\content-pipeline\validate-art-records.ps1
```

Benchmark phải dùng [scorecard template](../templates/art-pipeline-benchmark-scorecard.md) để so tool bằng cùng brief và cost trên accepted asset.

## 11. Phase 0 art spike exit criteria

Pipeline được coi là đã chứng minh khi:

1. Một character đi từ brief tới hai rig usable.
2. Ba costume và hai tóc swap mà không duplicate locomotion clips.
3. Idle/run/attack/hit/emote chạy đúng target camera.
4. Một artist khác mở source và sửa được không cần lịch sử chat.
5. Import lại không phá stable identity/prefab references.
6. Provenance/disclosure report tự sinh và complete.
7. Android target profile đạt budget; artifact list có owner/correction time.
8. Native Unity vs Spine và service generation candidates có bảng chi phí trên **accepted asset**.

## 12. Store/release checklist

- Steam Content Survey mô tả pre-generated AI content thực tế trong build.
- Nếu sau này có live-generated AI, phải có ADR riêng, abuse guardrail, moderation, privacy và cost controls; pipeline này không cấp phép ngầm.
- Marketing/publisher due diligence dùng provenance report, không dùng tuyên bố chung “AI chỉ hỗ trợ”.
- Credits/attribution và third-party notices được sinh từ allowlist/license metadata.

## 13. Combat skill/VFX generation pipeline

Phần này sở hữu **cách sản xuất và gen asset** cho skill/VFX. Gameplay behavior, authority, event và runtime cue contract thuộc [Combat skill và VFX system](../features/combat/skill-and-vfx-system.md). Visual shape/palette/readability thuộc [Visual Style Bible §10.5](../product/visual-style-bible.md#105-combat-vfx-language).

### 13.1 Source-of-truth order

Không bắt đầu một skill bằng câu “gen cho tôi một chiêu đẹp”. Thứ tự bắt buộc:

```text
Skill gameplay intent
  -> deterministic timeline + hit/reaction data
  -> four-beat visual storyboard
  -> attacker/target/contact motion block
  -> SkillVisualBrief
  -> component asset plan
  -> generation candidates
  -> human cleanup/layered source
  -> Unity cue prefab + target-device QA
```

Nếu startup/active/contact/recovery chưa khóa ở mức greybox/data, VFX chỉ được làm mood/concept candidate; không sản xuất animation sheet final vì art sẽ vô tình quyết định timing gameplay.

Motion block là preview thô có attacker, target proxy, contact marker và effect origin trên cùng timeline. Nó bắt buộc trước body/VFX generation để kiểm tra spacing, facing, grip/socket, launch/recoil và screen occupancy. Target proxy không được bake vào body/VFX asset và không biến presentation thành gameplay authority.

### 13.2 SkillVisualBrief

Mỗi skill có một brief versioned, trỏ tới `SkillId` thay vì copy balance table. Tối thiểu gồm:

| Nhóm | Nội dung |
|---|---|
| Identity | asset/skill ID, version, character, owner, status |
| Gameplay beats | anticipation, release, active/contact, recovery tick ranges từ canonical ruleset |
| Readability | range/threat direction, low/high/air/ground read, block/hit/guard-break distinction |
| Art family | style profile, character motif, shape language, palette family, material/element |
| Component plan | body, attached FX, slash/trail, projectile, impact, ground, aftermath, screen/camera |
| Geometry | view, logical size, camera, anchor/socket/contact baseline, mirror policy, safe envelope |
| Runtime | cue IDs, sorting bands, loop/stop policy, pooling/budget class, reduced-motion fallback |
| Delivery | source format, grid/frame target, pivot, PPU/import profile, atlas group |
| Rights | input/reference IDs, allowed generator/model/version, owner và approvals |
| Acceptance | target-size captures, background/lighting states, performance and provenance gates |

Một brief không được ghi “giống hệt skill X của anime/game Y”. Reference chỉ mô tả thuộc tính như anticipation rõ, arc mảnh/rộng, impact nhanh, color hierarchy hoặc camera cadence; output phải dùng motif nguyên bản của Làng Hóng.

### 13.3 Phân rã skill thành asset độc lập

Mặc định một skill bundle được tách như sau:

| Component | Có gameplay authority? | Raw generation mặc định | Anchor |
|---|---|---|---|
| Body action | Không; phản ánh state | một action/grid riêng, `2x2` cho 4 frame hoặc `2x3` cho 6 frame | feet/root hoặc motion-relative |
| Attached charge/aura | Không | sheet/prefab riêng; không làm body bbox rộng | semantic socket/root |
| Slash/trail | Không | một coherent arc sequence, thường `2x2`/`2x3` | weapon socket hoặc authored world origin |
| Projectile travel | Không | loop riêng, ưu tiên `2x2`; strip chỉ là delivery sau QC | center/root của simulation entity |
| Hit/block impact | Không | `2x2`: contact → expand → peak → collapse | confirmed contact point |
| Ground dust/ring | Không | `2x2`/`2x3`, fixed ignition baseline | ground contact baseline |
| Aftermath | Không | loop/one-shot riêng với bounded lifetime | world/contact point |
| Cut-in/screen overlay | Không | representation riêng; không trộn vào gameplay sheet | screen/camera frame |

Body sheet không chứa wide slash arc, projectile, muzzle flash, impact burst, detached dust hoặc full-screen glow. Nếu FX làm body nhỏ hơn accepted idle/run/combat master, raw output bị reject; không sửa bằng cách upscale riêng action đó.

### 13.4 Body action generation

Body action của fighter là `combat_animation`, nhưng phải kế thừa cùng locked mannequin, `SkeletonProfileId`, landmark ratios và standing-equivalent anatomy của identity/overworld master. Combat có thể dùng source canvas hoặc part separation riêng; không được tạo một body proportion mới.

1. `CombatMaster` phải được derive từ accepted mannequin + identity side master, giữ nguyên skeletal head/body ratio, joint landmarks, limb thickness và feet/root; không prompt lại anatomy độc lập.
2. Tạo anchor sheet lặp master ở cùng camera distance, standing-equivalent scale, root/feet line và safe padding.
3. Mỗi raw sheet chỉ chứa một action family: basic-1, skill-1-body, hurt-heavy hoặc ultimate-body.
4. 4 frame dùng `2x2`; 6 frame dùng `2x3`; action dài dùng compact multi-row grid. Không raw `1xN` body strip và không trộn idle/run/attack/hurt trong một generation.
5. Prompt khóa head/body/limb/costume/weapon scale; chỉ pose và deformation do action được thay đổi.
6. Grounded action dùng shared scale profile và feet/root alignment. Jump, launch hoặc knockback dùng motion-relative anchor; không ép feet line giả.
7. Human artist sửa anatomy, silhouette, hand/weapon contact, cloth follow-through và transition/hold timing trước approval.
8. Body candidate chỉ được promote khi composite motion block chứng minh quan hệ `grip/socket -> release arc -> contact -> target reaction`. Review body-only không thể pass combat motion gate.

Frame count là số authored drawing, không phải cadence đều. Mỗi drawing cần duration candidate riêng; release/contact có thể ngắn hơn anticipation/recovery, và cùng một drawing có thể hold qua nhiều render frame. Exact tick/cancel/hit-stop vẫn do deterministic skill data quyết định.

Processor chỉ chroma-key, split, align, giữ shared scale và xuất QC. Nó không được per-frame normalize để che generation drift. Với grounded high-value humanoid, `body_scale_cv > 0.08`, normalized `anchor_y_std > 0.05`, edge touch hoặc paste clamp là regeneration signal; pose airborne/knockback dùng gate phù hợp riêng.

### 13.5 FX generation theo family

#### Slash và weapon trail

- Prompt mô tả một arc có start/core/taper rõ và hướng travel cố định.
- Giữ effect trong một shared envelope; không đổi camera/zoom giữa frame.
- Core sáng nhất ở hướng truyền lực, fringe/pixel breakup giảm dần ra ngoài.
- Không bake character, weapon, target hoặc background vào sheet.
- Mirror chỉ khi shape/motif không có chữ hoặc bất đối xứng có nghĩa.

#### Projectile

- Travel loop giữ cùng silhouette/diameter; chỉ internal energy, rim và short trail pulse thay đổi.
- Không gen projectile bay xuyên cả cell; movement do simulation/runtime thực hiện.
- Spawn, travel, impact và expire là asset/cue riêng nếu hình thái khác nhau.
- Homing, acceleration, pierce và hit count là gameplay data, không suy ra từ art.

#### Impact

- Storyboard bốn beat: contact ignition → expansion → peak → collapse.
- Hit, block và guard break phải khác shape/core/rhythm, không chỉ đổi hue.
- Không vẽ sẵn nhân vật/weapon; contact point ở một origin ổn định.
- Multi-hit dùng family có cadence nhẹ; finisher/heavy impact dùng accent tier cao hơn nhưng vẫn giữ silhouette đối thủ đọc được.

#### Ground-contact FX

- Ghi một ignition/baseline cố định trong mọi cell; tip/debris được biến dạng phía trên.
- Cấm baked floor tile, lava plate, perspective ground patch hoặc cast shadow không thuộc effect.
- Detached ember/debris là layer phụ; không để chúng làm processor xác định sai anchor.

#### Aura/charge và ultimate

- Tách body-follow aura khỏi body frames để costume/skin dùng lại animation.
- Anticipation phải đọc trước peak; không bắt đầu ngay bằng full-screen white/bloom.
- Ultimate có thể phối body action, foreground FX, background treatment, cut-in và camera cue nhưng mỗi component vẫn có source/prefab riêng.
- Reduced-motion/reduced-flash variant phải có trong brief trước khi effect được duyệt.

### 13.6 Prompt contract cho Agent Sprite Forge lane

Khi dùng `generate2dsprite`, raw raster phải đi qua approved built-in image generator và solid `#FF00FF` background để processor tách alpha. Prompt do agent/artist viết từ brief, không do script tự sáng tác, và phải ghi:

1. asset family + exact multi-row grid;
2. style profile/version và reference role;
3. shape/material/palette/lighting construction rules;
4. frame-by-frame visual beats;
5. exact origin/anchor, shared scale và containment envelope;
6. negative constraints: no text/UI/border/background/character/target/baked floor theo component;
7. background `#FF00FF`, không gradient và không edge crossing.

Template khái niệm:

```text
Create one <impact/slash/projectile/ground FX> animation family in an exact <2x2/2x3> grid.
Use project style profile <id/version>; match its connected color clusters, selective outline,
upper-left authored light and pixel-breakup rules. Frames read left-to-right: <beats>.
Keep one fixed <contact center/baseline/loop center>, identical camera distance and scale.
No character, weapon, target, text, UI, border or baked environment. Every effect fits fully
inside its cell with magenta margin. Background is exactly solid #FF00FF.
```

Prompt không chứa balance, damage, hitbox hoặc câu “frame 3 gây hit”. Visual beat có thể trùng contact tick, nhưng canonical hit timing vẫn là ruleset.

### 13.7 Postprocess và QC

Với body action:

- `component_mode=largest`;
- `scale_strategy=preserve` + `align=feet` cho grounded attack có weapon/pose rộng;
- cùng scale profile với accepted combat idle/run/master;
- nearest-neighbor khi output pixel-inspired cần resize crisp.

Với slash/projectile/impact/aura:

- `component_mode=all` khi detached fragments có chủ đích;
- `align=center` cho projectile/impact, authored baseline cho ground FX;
- `fit` phù hợp cho compact FX nhưng không per-frame bóp méo aspect ratio;
- review alpha fringe, cell edge, loop pop, origin drift và palette contamination.

Automated QC phải ghi ít nhất:

- empty/edge-touch/paste-clamped frames;
- bbox/center/anchor statistics;
- frame count/grid và output dimensions;
- palette/alpha mode theo style profile;
- source/profile/prompt/workflow hash;
- processor settings và generated outputs.

Visual review bắt buộc:

- preview tại 100% gameplay size trên light/mid/dark background;
- overlay origin/contact/weapon socket qua mọi frame;
- composite với accepted body mà không đổi body scale;
- hit/block/guard-break differentiation ở grayscale và colorblind simulation;
- noon/night/rain hoặc combat-stage lighting states liên quan;
- worst-case simultaneous cue set trên target device.

### 13.8 Human production và Unity authoring

Generation candidate phải được human-clean trước khi vào prefab:

- sửa shape rhythm, cluster, taper, alpha edge, palette và loop;
- tách core/fringe/debris/light mask thành layer nếu runtime cần tune;
- lưu layered source; không chỉ giữ transparent PNG cuối;
- author prefab/pool/sorting/socket trong Unity Editor, không dựng hierarchy product VFX bằng code;
- bind asset bằng typed `VfxCueId`; prefab/Animator/Particle System không chứa damage hoặc hitbox truth;
- tạo reduced-motion/reduced-flash variant và deterministic degradation tier.

Unity import, prefab validation, PlayMode/profile và device capture vẫn `PENDING USER-RUN` nếu người dùng/CI chưa cung cấp evidence.

### 13.9 Skill generator boundary

Một agent/tool “gen skill” được phép tạo:

- draft gameplay intent và câu hỏi balance cho designer review;
- `SkillVisualBrief` skeleton;
- event/VFX component storyboard;
- asset plan, prompts, raw candidates, processed frames/GIF và QC metadata;
- presentation cue/catalog skeleton không chứa business values;
- provenance manifest draft.

Nó không được tự approve:

- damage, cooldown, resource, hitbox, cancel hoặc invulnerability;
- final character anatomy/identity;
- final animation timing bằng cách nhìn sprite;
- license/rights;
- production/import/performance acceptance.

Approval matrix:

| Gate | Owner |
|---|---|
| Gameplay intent/timeline/balance | Combat designer |
| Character pose/animation/readability | Art/Animation owner |
| VFX style/component layering | VFX/Technical artist |
| Import/pool/performance | Technical artist/Client engineer |
| Authority/determinism/network | Combat/Network engineer |
| Rights/provenance/release | Rights owner/Producer |

### 13.10 Delivery bundle

```text
ArtSource/<SkillAssetId>/
├─ brief/
│  └─ skill-visual-brief.json
├─ references/
├─ storyboard/
├─ body-action/
│  ├─ raw/
│  ├─ processed/
│  └─ layered-source/
├─ fx/
│  ├─ slash-or-attached/
│  ├─ projectile/
│  ├─ impact-hit/
│  ├─ impact-block/
│  ├─ ground/
│  └─ aftermath/
├─ exports/
├─ qc/
└─ provenance/
```

Runtime chỉ nhận approved exports, authored prefabs/catalog và sanitized provenance manifest. References, prompts, raw generation, layout/anchor guides và source không được vô tình import vào `Assets` hoặc server build.

## 14. Motion Reference Library và no-blind-pick contract

Kho motion reference lớn phải được truy vấn qua catalog metadata; không feed hàng loạt raw sheet cho generator và không chọn ảnh gần nhất chỉ vì exact query không có kết quả. Canonical local implementation nằm tại [motion-library catalog](../../references/art-ai/motion-library/catalog/README.md); raw `user-batch-*` giữ bất biến ngoài Unity `Assets`.

Mỗi query tách:

- `hardConstraints`: điều kiện bắt buộc như subject, side view, action family, grounded/airborne hoặc review state;
- `softPreferences`: điểm ưu tiên như hip drive, contact, recovery hoặc prop;
- `fallbackSteps`: từng bước phải khai báo rõ hard fields nào vẫn bắt buộc. Không được có fallback bỏ toàn bộ hard constraints.

Search contract:

1. thử exact match;
2. nếu không có, chỉ thử các fallback đã khai báo theo thứ tự;
3. candidate đạt điều kiện trả `REVIEW_REQUIRED`, không auto-select;
4. không có candidate đạt điều kiện trả `NO_MATCH`;
5. discovery result chỉ giúp xác định source cần review/tag hoặc khoảng trống cần quay/tìm thêm, không được dùng làm production selection.

Metadata review theo progressive disclosure: build tự ghi path/hash/kích thước/duplicate; action/view/mechanics/useful-for/limitations chỉ enrich khi một production action cần. Một action dùng tối đa một primary và hai secondary refs có role rõ ràng. Raw external ref chỉ là motion evidence, luôn có `identityAuthority=false`, `styleAuthority=false`, `runtimeEligible=false`; final generation ưu tiên exact master, project anchor sheet và storyboard đã được duyệt.

## 15. Flow chung rough sprite → runtime → in-game iteration

Đây là flow mặc định cho character body animation, weapon action và các attack mới. Nó áp dụng cả khi rough được tạo bằng full-sheet replacement prompt, per-action generation hoặc human redraw. Một full mixed-action sheet chỉ là review/intake artifact; production phải tách và duyệt từng action family trước khi ghép delivery atlas hoặc import runtime.

```text
Accepted/selected character master
  + reviewed motion reference/pose plan
  + optional weapon authority
    -> generate or redraw one rough action family
    -> split frames and review GIF/contact sheet
    -> human motion decision
       -> reject: revise pose plan/reference/prompt and regenerate/redraw that action only
       -> accept direction: human identity/anatomy/palette cleanup
    -> transparent export + shared scale/root/pivot postprocess
    -> automated geometry/alpha/palette/provenance validation
    -> author semantic tag, frame durations, loop/one-shot and sockets
    -> Unity complete-frame SpriteRenderer import and authored prefab binding
    -> gameplay-size scene/device review
       -> accept: mark approved runtime export
       -> reject: classify the failure and return to the smallest owning stage
```

### 15.1 Stage contract

| Stage | Required output | Gate để đi tiếp | Khi fail quay lại |
|---|---|---|---|
| 1. Intake/brief | accepted master ID, action semantic ID, reference role/rights, frame budget, loop hay one-shot, optional weapon ID | action meaning và authority không mơ hồ | sửa brief/reference selection |
| 2. Rough action | một action family trên một multi-row grid; body/weapon phù hợp, detached FX tách riêng | đủ frame, đúng action, không trộn representation | sửa prompt/pose plan hoặc redraw action đó |
| 3. Temporal review | GIF đúng chronological order + numbered contact sheet | human đọc được weight, near/far limbs, planted foot, contact, recovery và loop/landing | sửa/reorder/redraw pose; static QC không override human reject |
| 4. Human cleanup | layered/editable source và cleaned complete frames | identity nhận ra đúng, anatomy/topology/palette liên tục ở gameplay size | cleanup frame/cluster; nếu pose gốc sai quay lại Stage 2–3 |
| 5. Export/postprocess | transparent per-frame PNG, processed sheet, shared scale profile, feet/root pivot và QC metadata | zero empty/output-edge/clamp; alpha/palette/profile gate pass | sửa export/processor; không dùng per-frame scale để che anatomy drift |
| 6. Animation authoring | semantic tag, authored per-frame duration, loop/one-shot, socket/origin metadata | loop endpoint hoặc recovery/landing hợp lệ; timing không dựa vào uniform default | sửa cadence/tag/socket hoặc quay Stage 3 nếu drawing thiếu |
| 7. Unity integration | một `SpriteRenderer` complete-frame swap, authored prefab/catalog binding, Point/Uncompressed/no mipmap | import/prefab/static dependency validation; no `SpriteSkin` trên flattened source | sửa importer/prefab/catalog; không regenerate art nếu chỉ là integration bug |
| 8. In-game validation | gameplay-size capture/video trên scene và target device liên quan | readability, root, cadence, sorting, socket, memory/performance và branch presentation đạt | phân loại theo §15.3 rồi quay đúng stage |
| 9. Promotion | approved exports, provenance, human owner/approvals và content manifest entry | art/technical/rights approval complete | giữ candidate non-runtime; không ship raw/source/ref |

### 15.2 Action-specific human gate

- `IDLE`: feet/root cố định; frame không trùng hoàn toàn; breathing/secondary motion kín loop.
- `WALK/RUN`: hai half-cycle đổi chân thật; near/far limb không swap; planted foot không slide; pelvis/root/scale liên tục; `last -> first` không pop.
- `JUMP`: preparation → takeoff → ascent → apex → descent → landing/recovery; không kết thúc giữa không trung.
- `ATTACK/CAST`: anticipation/load → release/contact → follow-through/recoil → recovery; mỗi attack row giữ meaning riêng, không kết thúc ở full extension nếu không phải held pose.
- `WEAPON`: thiết kế/grip/socket/topology liên tục; weapon body drawing được phép đi cùng body khi cần grip, còn wide trail/projectile/impact tách family.
- Gameplay startup/active/recovery, movement, hitbox và damage vẫn do simulation/ruleset sở hữu; authored drawing duration là presentation cadence, không là authority.

### 15.3 In-game feedback routing

Khi người dùng thấy animation không ổn trong game, giữ evidence bằng video/screenshot + action/frame ID, rồi sửa ở phạm vi nhỏ nhất:

| Triệu chứng trong game | Owner/stage quay lại |
|---|---|
| sai động tác, đảo chân, thiếu weight/contact/recovery/landing, loop pop | Stage 2–3: pose plan/rough/temporal review |
| mặt, outfit, màu, anatomy, limb hoặc weapon topology drift | Stage 4: human cleanup; Stage 2 nếu drift nằm trong toàn rough |
| chân/root lệch, sprite nhảy vị trí, scale khác action, bị crop/alpha viền | Stage 5: export/postprocess/pivot/scale profile |
| animation quá nhanh/chậm, hold/contact/recovery không đọc được | Stage 6: authored frame duration/cadence; Stage 3 nếu thiếu drawing cần thiết |
| weapon/VFX lệch tay/contact hoặc sorting sai | Stage 6–7: socket/origin/prefab/sorting; sửa art chỉ khi source trajectory sai |
| hit xảy ra sai thời điểm, movement/reconciliation sai | gameplay simulation/ruleset/network owner; không sửa sprite để chữa authority bug |
| chỉ xấu ở camera/PPU/filter/compression/lighting/device | Stage 7–8: importer/render/camera/device profile |
| performance/memory/overdraw/draw call fail | Stage 7–8: atlas/pool/texture/prefab/degradation; không giảm frame mù quáng |

Một in-game reject không tự động vô hiệu toàn bộ bundle. Chỉ invalid action/variant/branch bị quay lại. Approved source/version trước đó được giữ làm rollback; không overwrite hoặc promote candidate mới cho tới khi cùng gate được review lại.

### 15.4 Trạng thái và bằng chứng

- `rough_candidate`: đã có sheet/GIF, chưa qua human motion/art gate.
- `motion_direction_approved`: choreography/temporal direction được duyệt; vẫn cần cleanup/export/runtime evidence.
- `technical_export_pass`: processor/import metadata pass; không đồng nghĩa art approval.
- `PENDING USER-RUN`: Unity import/scene/device/build chưa được người dùng hoặc CI chạy.
- `runtime_candidate`: đã tích hợp và có in-game evidence nhưng chưa đủ art/technical/rights release approval.
- `approved_runtime_export`: tất cả gate liên quan pass; chỉ approved export và sanitized manifest vào runtime.

Flow này là baseline sống. Nếu nhiều asset cùng lặp một failure pattern, cập nhật §15 và changelog trước khi áp dụng quy tắc mới cho batch sau. Nếu chỉ một action fail, sửa record/spec/provenance của action đó, không thay flow chung.

## 16. Vietnamization lane cho toàn bộ world, costume và prop

Phần này sở hữu **cách chuyển bằng chứng reference thành asset Việt Nam mới** cho terrain/water, building, vegetation/food, costume, household, trade/occupation, vehicle, signage và ambient layer. Cultural/art acceptance thuộc [Visual Style Bible §2.1, §7.4 và §8.5](../product/visual-style-bible.md#21-cultural-lock-cho-phase-0); taxonomy/evidence đầu vào nằm tại [Vietnam material-culture and asset system](../../references/culture/vietnam-material-culture-and-asset-system.md); asset behavior/state thuộc feature spec/module tương ứng.

### 16.1 “Convert” nghĩa là semantic redesign, không phải style transfer

Với reference `rights pending` hoặc `analysis_only`, pipeline bắt buộc:

```text
Reference pack có catalog/quyền rõ
  -> phân tích taxonomy, state, footprint, material và composition principle
  -> bỏ hình gốc khỏi generation context
  -> viết Vietnamization AssetBrief bằng thuộc tính độc lập
  -> dùng style profile + project-owned guide/master làm conditioning duy nhất
  -> generate/redraw candidate mới
  -> human cultural/art cleanup
  -> layered source + pivot/occlusion/collision/state exports
  -> provenance + target-size QA
```

Cấm upload reference `analysis_only` vào generator, trace silhouette/layout, crop/repaint, style-transfer hoặc chỉ recolor rồi ship. Reference chỉ được ghi trong provenance với role `analysis_only`; identity/style authority luôn là profile/guide do project sở hữu.

### 16.2 Vietnamization AssetBrief

Mỗi brief world/costume/prop tối thiểu có:

| Nhóm | Bắt buộc |
|---|---|
| Identity | stable asset ID/version, owner, asset family, status |
| Cultural anchor | `RegionKitId`, ecology, `EraBand`, `SpaceId`, user/profession/age, function/story |
| Material history | construction/material, wealth tier, new/worn/repaired state, local availability và repair logic |
| Visual | style profile/version, projection, primary/secondary silhouette, material construction, palette family, authored light |
| State | gameplay state cần tách: growth/fruit, empty/full, dry/wet, open/closed, intact/broken, day/night overlay |
| Geometry | logical size, grid, pivot/sort point, footprint, collision class, occlusion/canopy mask, shadow policy |
| Modularity | base, overlay, interchangeable slots, damage/harvest/felled state, repeated/unique parts |
| Reference | evidence grade, pack/entry/source ID, allowed role, rights status, thuộc tính được rút ra và điều cấm copy |
| Sensitivity | `none` hoặc community/religion/heritage review owner + approval state |
| Delivery | raw representation, source format, export class, atlas/Addressables group, acceptance captures |

Brief phải mô tả vật thật bằng construction logic. Ví dụ không ghi `Asian market stall`; ghi `quầy gỗ thấp ghép trước hiên, bạt xanh căng bằng cọc, rổ nhựa rau, cân đĩa, bảng giá là localized layer`. Không prompt bằng tên game/artist hoặc “giống hệt reference”.

### 16.3 Phân loại generation theo footprint

| Family | Cách tạo mặc định | Lý do |
|---|---|---|
| Compact prop cùng material/scale | pack nhỏ, mỗi object có khoảng trống magenta và semantic slot riêng | so sánh family nhanh, dễ tách cell |
| Cây lớn, nhà, cầu/bến, landmark, ruin, object collision-critical | **một object mỗi raw image** | cần silhouette, footprint, pivot, occlusion và collision chính xác |
| Terrain/water transition | authored tile topology + transition matrix trước, concept image chỉ làm visual target | không suy walkability/flood/collision từ bitmap |
| Tree state/variant | khóa một accepted tree master; derive fruit/wet/night/damage/felled tuần tự | tránh mỗi state thành loài/camera/scale khác |
| Crop growth | một coherent multi-row family từ accepted species master; stage theo thứ tự | giữ pivot, species identity và progression |
| Shelf/market stock | base rack/quầy riêng + stock module/overlay riêng | inventory state đổi mà không bake mọi tổ hợp |
| Building kit | landmark concept một lần, production re-author thành foundation/wall/door/window/roof/sign/occluder modules | tránh bitmap khổng lồ và seam/collision mơ hồ |
| Costume family | accepted body/mannequin + construction sheet + role/era variants, không prompt lại anatomy | giữ identity, rig compatibility và era logic |
| Vehicle/large appliance | một object mỗi raw image + direction/state sheet từ accepted master | cần footprint, interaction, occlusion và model-era consistency |

Không tạo nhiều cây lớn/nhà/cầu trong một square showcase rồi dùng trực tiếp làm atlas. Showcase chỉ là mood/taxonomy candidate; production quay lại từng object/kit.

### 16.4 Tree conversion contract

Các pack cây hiện có chỉ cho taxonomy `loài/size/season/stump/log`; chúng không sở hữu style, shadow, spacing hoặc runtime scale. Launch ecology là `xóm kênh nước ngọt + miệt vườn phù sa`, không phải “tropical” chung chung. Core gồm xoài, chuối, dừa, dừa nước, mít, ổi/mận, me, tre/trúc, foliage bờ kênh và sen/súng; dừa thân cao và dừa nước là hai family khác nhau. Chôm chôm, nhãn, vú sữa, măng cụt, sầu riêng, bưởi/cam/quýt, khóm và đu đủ là expansion orchard có season/ecology riêng. Tràm đồng lũ, đước/mắm nước lợ và snow/conifer/sakura/pink-fantasy không thuộc launch kit.

Một cây production gồm các semantic output cần thiết:

- `trunk/base` với feet-sort/ground pivot;
- `canopy` và foreground/occlusion mask tách được khi che actor;
- contact shadow riêng hoặc profile-driven, không bake oval shadow từ reference;
- fruit/flower/wet/night overlay nếu feature thật sự dùng;
- stump/log/debris chỉ khi chopping/repair loop có spec;
- collision footprint và interaction point là data, không suy từ alpha sprite.

Variant derive từ accepted master theo chuỗi, không prompt độc lập nhiều size/state. Mỗi variant phải giữ projection, trunk origin, canopy family, light direction và pixel density; size khác cần authored silhouette chứ không resize lẻ.

### 16.5 Farm, household, market và đời sống conversion contract

Các storage/market sheet hiện có hữu ích cho `empty/full shelf` và compact cluster, nhưng thùng gỗ/barrel/pottery generic không là cultural baseline. Launch module candidate:

- khung kệ/quầy gỗ–kim loại;
- rổ rá, thúng/mẹt, bao tải, sọt nhựa;
- lu/chum, chai/lọ, khay/chậu men;
- cân đĩa/cân treo, túi giấy/dây buộc;
- rau, trái cây, cá/đồ khô thành stock overlay riêng;
- ghế nhựa, bạt, bảng giá/localized sign layer.

Coverage không dừng ở “đồ chợ”. Mỗi benchmark/world kit phải audit thêm:

- nhà/bếp: bếp, xoong nồi, thau/chậu, chạn/tủ, ly–ấm, quạt, radio/tivi, ổ điện/dây điện theo `EraBand`;
- sinh kế: dụng cụ vườn–ruộng, rổ/sọt vận chuyển, đồ câu/lưới/chài, cân, sổ nợ, dụng cụ sửa máy/xe;
- học đường/tuổi thơ: cặp, vở, bảng/phấn, xe đạp, bi/dây thun/cầu lông hoặc đồ chơi đúng bối cảnh;
- giao thông: xe đạp, xe máy, xe ba gác, ghe/xuồng với footprint/direction/state riêng; helmet cue phải theo era;
- ẩm thực và signage: food layer, bảng giá, bảng lớp/biển sơn là data/localization layer; không để AI bake chữ;
- ambient: vật nuôi, côn trùng/chim, tiếng rao/radio/loa, mưa–nước–bùn và dấu chân/vệt bánh xe thuộc audio/weather/decal brief riêng.

Cluster chỉ được assemble sau khi từng semantic prop có footprint/pivot. Không bake chữ, logo, giá, nền sàn hoặc shadow sai hướng vào art. Một prop chỉ tồn tại để “trông Việt” mà không có function, story hoặc set-dressing role phải bị cắt khỏi benchmark.

### 16.6 Generation và postprocess

Khi brief, profile và project-owned guide đã đủ:

1. một raw image chỉ chứa một representation/family;
2. background raw đúng solid `#FF00FF`, có margin và không edge crossing;
3. prompt khóa projection, logical size family, material construction, upper-left light, palette/cluster và negative cultural list;
4. processor chỉ chroma cleanup, split, nearest-neighbor, palette/binary-alpha và alignment; không “Việt hóa” bằng script;
5. human artist sửa silhouette, material join, cultural detail, cluster/noise, source layer và state continuity;
6. preview ở gameplay size cạnh actor/door/tile và ở noon/night/rain trước khi approve.

Raw generation không được ship. AI text/logo, faux dithering, baked floor/shadow, mixed camera, generic East-Asian motif, soft blur hoặc output chỉ đẹp khi zoom đều là reject.

### 16.7 Benchmark batch nhỏ nhất

Không bulk-convert toàn kho. Batch đầu chỉ gồm:

1. một terrain micro-kit nước ngọt–phù sa: đường đất/gạch/bê tông nhỏ, bờ bùn–cỏ, mép kênh và transition matrix;
2. một cây xoài hoặc mít lớn: neutral + fruit overlay + canopy mask + contact shadow;
3. một cụm chuối và một dừa nước ven bờ, collision/pivot rõ và không lẫn dừa thân cao;
4. một façade nhà/quầy: foundation + mái/tường/cửa + bạt + ba stock overlays + localized sign slot;
5. một household/occupation cluster: ghế nhựa + rổ + chậu men + một đồ điện + một dụng cụ sinh kế, có `new/worn/repaired` variation;
6. một góc bến/cầu ven kênh collision-critical author one-by-one;
7. một costume matrix `12` NPC theo tuổi/nghề/wealth và ít nhất hai `EraBand`; traditional dress chỉ xuất hiện đúng context.

Đặt cả batch cạnh mannequin 48 px, door module và terrain 32 px; review silhouette, projection, Việt Nam recognition, repetition, sorting/occlusion, noon/night/rain và editability. Chỉ sau khi batch pass human art/cultural/technical/rights gate mới cho phép mở rộng pack. Unity import/Addressables/scene/device vẫn `PENDING USER-RUN` nếu chưa được người dùng hoặc CI chạy.

### 16.8 Full-coverage gate trước bulk conversion

Một asset family không được vào bulk queue nếu brief dùng `generic_vietnam`, `generic_asia`, `tropical`, `old_time` hoặc `rural` thay cho region/ecology/era cụ thể. Queue manifest phải chứng minh coverage cho:

1. land–water–weather;
2. architecture/interior/infrastructure;
3. vegetation/crop/fruit/food;
4. character/costume/accessory;
5. household/kitchen/electronics;
6. farming/fishing/craft/market/school tools;
7. vehicle/boat/signage;
8. animal/insect/audio/decal/social-use layer.

Không yêu cầu sản xuất toàn bộ tám nhóm ngay trong Phase 0; gate này yêu cầu mọi object được sản xuất có owner và ngữ cảnh, đồng thời backlog biết rõ nhóm nào chưa được đại diện. Full catalog quốc gia chỉ là research pool; release kit vẫn theo scope/phase và benchmark nhỏ.

### 16.9 Regional, temporal và sensitivity review

- Launch reviewer kiểm tra asset có thuộc `vn_south.delta_freshwater_orchard_1998_2010` hay đang rò cue từ floodplain/mangrove/coastal/region khác.
- Era reviewer đối chiếu thiết bị, phương tiện, quần áo, helmet/signage và wealth/repair variation với `EraBand` đã chọn.
- Cultural reviewer kiểm tra object phổ thông không bị folk-motif hóa và trang phục truyền thống không trở thành đồng phục toàn dân.
- Community/religion/heritage asset không được AI tự suy diễn; cần nguồn phù hợp, human owner và sensitivity approval trước production.
- Khi evidence chỉ là memory board hoặc secondary overview, record phải giữ grade thấp và đưa vào photo/oral-history audit; không nâng thành “fact” vì đã xuất hiện trong prompt.

## 17. Stable asset naming và production catalog

Danh sách tên production canonical nằm tại [Phase 0 Vietnamization asset catalog](../../content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json), contract máy đọc tại [art-asset-production-catalog.schema.json](../../config/schemas/art-asset-production-catalog.schema.json). Catalog v1 hiện giữ `10` set và `47` asset family có thứ tự batch, footprint, semantic slot, source/Unity root, atlas, Addressables group/label và gate tiếp theo. Đây là **queue thiết kế**, không phải runtime catalog: mọi entry hiện `runtimeEligible=false`; từng asset vẫn cần [art-asset-brief.schema.json](../../config/schemas/art-asset-brief.schema.json), human review, provenance và Unity evidence.

### 17.1 Ba tên khác nhau, ba trách nhiệm

| Tên | Contract | Ví dụ |
|---|---|---|
| Stable `assetId` | lowercase ASCII, dấu `.` phân taxonomy, kết thúc `vNNN`; không đổi vì rename tiếng Việt hoặc chuyển folder | `env.delta_fw.vegetation.tree_mango.v001` |
| Source `fileStem` | chính `assetId` đổi `.` thành `_`; source, sheet và manifest cùng stem | `env_delta_fw_vegetation_tree_mango_v001` |
| Runtime address | `art/` + token của stable ID thành path; không dùng filename vật lý làm API | `art/env/delta_fw/vegetation/tree_mango/v001` |

Display name là Localization key `asset.<assetId>.name`; text tiếng Việt có dấu không nằm trong ID/file/address. Không đưa provider, màu, atlas, độ phân giải, folder, `final`, `new`, `copy`, ngày tạo hoặc generation attempt vào stable ID. Những thứ đó thay đổi mà không đổi identity asset.

Versioning tách rõ:

- `.v001` trong `assetId`: tăng khi semantic identity hoặc compatibility contract bị phá;
- `assetVersion: 1.0.0`: version content/release của cùng identity;
- `gNNN`: generation attempt upstream, không phải asset version;
- `rNNN`: deterministic export revision từ accepted source;
- semantic slot dùng suffix `__<slot>` khi xuất file, ví dụ `..._v001__overlay_fruit.png`; không dùng `final2`.

### 17.2 Set, atlas và Addressables

- Set gom asset có cùng scale/material/load locality để brief/review theo batch; không tự động có nghĩa là một raw generation sheet.
- Atlas gom theo scene/load cohort và update cadence: terrain/water, vegetation, market, props, NPC costume, activity crop/fish và shared UI tách nhau. Không tạo atlas khổng lồ toàn game.
- Addressables group theo nơi cùng load/unload và release cadence; address là stable API. Label chỉ giữ `phase`, `zone/activity`, `content class`, `load cohort`, tối đa bốn label/set.
- Không dùng mỗi asset một group/bundle. Unity Addressables có thể pack theo tổ hợp label; label tăng tùy tiện sẽ nhân số bundle. [Addressables 2.9.1 labels](https://docs.unity3d.com/Packages/com.unity.addressables@2.9/manual/Labels.html)
- Sprite Atlas V2 là baseline khi author Unity artifact; atlas/build/device evidence vẫn thuộc manual gate. [Unity Sprite Atlas V2](https://docs.unity3d.com/6000.0/Documentation/Manual/sprite/atlas/v2/sprite-atlas-v2.html)

### 17.3 Batch order khóa cho solo production

1. terrain/water micro-kit;
2. vegetation master;
3. market façade + household/occupation props;
4. waterfront collision-critical objects;
5. costume matrix sau khi mannequin được accepted;
6. `3 crop + 3 fish` sau taxonomy/habitat review;
7. vehicle/shared UI chỉ mở khi vertical slice có consumer thật.

Không chạy song song cả `47` asset. Mỗi batch chỉ mở batch kế khi accepted asset đầu tiên chứng minh projection, scale, material, editability, target-size và Unity import. Catalog giữ tên/boundary sẵn để mở rộng nhanh nhưng không biến backlog thành production scope.

## 18. Pipeline chọn cho solo production

Baseline tốt nhất hiện tại là **catalog-driven hybrid**, không phải prompt-to-final và không phải local model farm:

```text
Cataloged asset ID
  -> scaffold workspace + draft non-character/costume AssetBrief
  -> lock function/culture/geometry/state/reference rights
  -> generate ít candidate theo đúng representation
  -> deterministic split/chroma/scale/alignment QC
  -> human select + redraw/paint-over trong Aseprite/Krita/PSB
  -> canonical layered/frame source
  -> deterministic PNG + JSON + hash export
  -> Unity staging import
  -> Sprite Atlas V2 + Addressables theo load cohort
  -> gameplay-size/scene/device + art/cultural/technical/rights approval
  -> sanitized provenance + ContentManifest
```

### 18.1 Tool role

| Stage | Baseline | Lý do |
|---|---|---|
| Queue/naming | JSON catalog + schema + static validator | diff được, chống trùng ID/path/address và không phụ thuộc Unity |
| Candidate | tool/model đang approved trong allowlist; `generate2dsprite` chỉ orchestration/postprocess/QC | đổi provider không đổi source/runtime contract; raw luôn là candidate |
| Pixel cleanup/source | Aseprite; KRA/PSB/PSD vẫn là lane hợp lệ khi asset cần layer phù hợp hơn | giữ layer/frame/palette/tag/slice và sửa tay được |
| Export | Aseprite CLI PNG + JSON + hash manifest | reproducible, headless, không overwrite source; CLI hỗ trợ sheet, JSON, tag, slice, padding và extrude. [Aseprite CLI](https://www.aseprite.org/docs/cli/) |
| Unity convenience | 2D Aseprite Importer `5.0.3` đã pin với Unity `6.5` | có thể import `.ase/.aseprite`; generated Animator Controller là read-only nên không là gameplay authority. [Unity Aseprite Importer 5.0.3](https://docs.unity3d.com/Packages/com.unity.2d.aseprite@5.0/manual/index.html) |
| Runtime delivery | authored prefab/tile/presentation + Sprite Atlas V2 + Addressables `2.9.1` | address tách khỏi file/AssetBundle location; load/release/dependency do Addressables quản lý. [Addressables 2.9.1](https://docs.unity3d.com/Packages/com.unity.addressables@2.9/manual/index.html) |

Production preference:

- Static prop/tile/UI và complete-frame character action: canonical source ở `content-source`/approved art storage; dùng CLI export có hash vào Unity staging. Cách này dễ diff manifest và tránh generated Animator trở thành source of truth.
- Direct Aseprite Importer chỉ là lane authoring tiện lợi cho short cosmetic animation/tile spike; gameplay timing, collision, reward, hit và state vẫn từ data/domain.
- AI generation chỉ mở sau brief lock; tạo một family/representation mỗi raw image, giới hạn attempt theo benchmark budget, dừng khi failure lặp và sửa brief/master thay vì spam prompt.
- Không cần server, cloud, ComfyUI farm hoặc GPU mới để vận hành pipeline này. Chi phí biến đổi chỉ xuất hiện khi gọi generation provider; batch nhỏ + reuse accepted master giữ chi phí thấp nhất cho solo.

### 18.2 Lệnh chuẩn bị và export

Tạo workspace/brief nháp từ stable asset ID mà không mở Unity:

```powershell
.\tools\content-pipeline\new-art-asset-workspace.ps1 `
  -AssetId 'env.delta_fw.vegetation.tree_mango.v001'
```

Script tạo `brief/references/generations/selected/layered-source/exports/provenance`, không ghi đè brief nếu thiếu `-Force`. Brief draft phải thay toàn bộ trường `DRAFT:` và rights phải approved trước khi chuyển `status=locked`.

Export source Aseprite đã cleanup thành PNG/JSON/hash manifest:

```powershell
.\tools\content-pipeline\export-aseprite-source.ps1 `
  -AsepritePath 'C:\path\to\aseprite.exe' `
  -SourcePath 'D:\path\to\env_delta_fw_vegetation_tree_mango_v001.aseprite' `
  -OutputDirectory 'D:\path\to\exports' `
  -ExportRevision r001
```

Sau đó chạy một lượt `validate-art-records.ps1`. Export manifest vẫn `runtimeEligible=false`; Unity import/atlas/Addressables/scene/device, art/cultural/rights approval và final provenance là `PENDING USER-RUN/review` cho tới khi có evidence thật.
