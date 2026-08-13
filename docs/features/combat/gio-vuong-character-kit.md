# Gió Vương — combat character kit

**Owner:** Combat Design + Character Art + VFX  
**Trạng thái:** Draft v0.8 — reusable full-sheet rough prompt selected; extra attacks open for rough generation  
**Phase:** Phase 1 combat marketing slice  
**Module:** Combat  
**Parent spec:** [Combat skill và VFX system](skill-and-vfx-system.md)  
**Canonical owner cho:** character fantasy, identity gate, basic-chain contract, reference-selection contract và animation/FX decomposition của Gió Vương  
**Last reviewed:** 2026-08-12

## 1. Mục tiêu

Gió Vương là một nhân vật hư cấu hóa từ nguồn ảnh người dùng xác nhận có quyền sử dụng: tự tin quá mức, thích “phán” và tạo sóng trên mạng, nhưng được trình bày như một fighter hài có năng lực điều khiển áp lực gió. Asset không được khẳng định hoặc minh họa cáo buộc đời thật về người trong ảnh.

Kit phải đứng cùng thế giới hình ảnh với Vua Gió nhưng không phải palette swap: cùng true-side camera, tỷ lệ compact khoảng `3.7` skeletal heads, độ dày tay/chân/giày và complete-frame swap; khác ở gương mặt, cheek mark, bảng màu đen–đỏ–vàng và động tác mang tính áp đảo trực diện.

## 2. Non-goals

- Không promote V002 thành production/runtime sheet trước human motion/art review và cleanup. Người dùng đã cho phép generate rough trước để có hình trực quan mà duyệt.
- Không dùng mannequin, cut-joint, weighted mesh hoặc SpriteSkin làm production art.
- Không bake target, impact hoặc wide wind FX vào body sheet.
- Không blind-pick một reference chỉ vì có cùng nhãn `attack`; query có thể kết thúc bằng `REVIEW_REQUIRED` hoặc `NO_MATCH`.
- Không biến normal chain thành một clip tự chạy trọn ba hit sau một lần bấm.

## 3. Identity và master gate

### 3.1 Authority

- Exact Vua Gió master chỉ làm authority cho camera, body scale, head/body ratio, limb thickness, shoe weight và pixel-cluster grammar; không làm identity/outfit của Gió Vương.
- Ảnh người dùng cung cấp làm identity/outfit reference có quyền sử dụng; text, UI, background và ngữ cảnh ảnh không đi vào asset.
- Một Gió Vương combat master được duyệt sẽ trở thành identity authority duy nhất cho mọi action sau đó.

### 3.2 Selected master v001

| Candidate | Hướng trang phục | Đánh giá hiện tại |
|---|---|---|
| A — black jacket | áo khoác đen ngắn, áo đỏ sẫm, quần/giày tối, vàng tiết chế | rejected khỏi exact-master slot; giữ historical evidence |
| **B — patterned shirt** | sơ-mi ngắn tay họa tiết tối, áo trong đỏ sẫm, quần/giày tối, vàng tiết chế | **user-selected exact master** vì góc nghiêng khớp camera; human pixel cleanup/release approval vẫn pending |

Selection record và hash nằm tại [`content-source/characters/gio_vuong/combat-master-v001`](../../../content-source/characters/gio_vuong/combat-master-v001/README.md). B khóa identity/outfit/proportion/camera cho rough generation nhưng chưa runtime-eligible.

### 3.3 Reusable rough-generation prompt

Người dùng chốt [motion-corrected full-sheet character replacement prompt](../../../content-source/characters/gio_vuong/prompts/motion-corrected-full-sheet-character-replacement-for-attack-expansion.md) làm baseline để tạo thêm animation/attack rough. Lane này chấp nhận sai khác pixel/màu/mặt nhỏ nếu nhân vật vẫn nhận ra đúng và ổn định giữa frame; không yêu cầu pixel-match `100%`. Motion continuity, near/far limb, loop, landing và attack recovery vẫn phải review bằng GIF. Prompt không trở thành gameplay timing/hitbox authority và không nới human cleanup/provenance/target-size release gate.

Từ rough đến runtime và khi user reject trong game, mọi action đi theo [flow chung rough sprite → runtime → in-game iteration](../../engineering/ai-assisted-2d-art-pipeline.md#15-flow-chung-rough-sprite--runtime--in-game-iteration). Feedback chỉ quay lại stage nhỏ nhất sở hữu lỗi; không regenerate toàn bộ bundle khi một attack, pivot, cadence hoặc prefab fail.

## 4. Basic attack — ba clip, một chuỗi JJJ

### 4.1 Command graph

```text
Neutral --J--> attack_1
attack_1 --J trong buffer/cancel window--> attack_2
attack_2 --J trong buffer/cancel window--> attack_3

Nếu không có next input: action hiện tại tự recovery sạch về neutral.
```

Mỗi stage là một `SkillDefinition`/action clip riêng, có startup/active/recovery và hit/block/whiff branch riêng. Simulation 60 Hz sở hữu input buffer, cancel và hit event; drawing/Animator event không làm authority. Một lần bấm `J` không tự phát toàn chuỗi.

### 4.2 Current choreography — Cây Phóng Gió

V001 tay-không (`open palm / two-hand push / front kick`) bị người dùng reject vì quá cơ bản và không tận dụng kho reference. Current replacement dùng một **phóng lợn hư cấu** xuyên suốt combat, tên Cây Phóng Gió: cán thép tối, mũi nêm xám, băng quấn đỏ. Weapon nằm trong complete-frame body drawing để grip và foreshortening khớp, không tự xuất hiện chỉ ở contact.

| Stage | Working name | Ý nghĩa động tác | Root/weight | Drawing budget trước review |
|---|---|---|---|---:|
| `attack_1` | Quét Mạng | hip-led polearm sweep low→mid, follow-through giữ cán ngang để nối J2 | gần tại chỗ; chân sau pivot | 6 body + 4 wind crescent |
| `attack_2` | Xiên Bão | rút mũi sát vai → bước ngắn → đâm thẳng tip-first → recoil | root tiến ngắn; rear-foot drive, chân trước brace | 6 body + 4 pressure wedge |
| `attack_3` | Lốc Phóng | deep compression → advancing lunge → fast frame → long contact → replant | root drive do gameplay timeline sở hữu; heavy finisher | 8 body + 6 wind helix |

Body + weapon nằm cùng complete-frame source. Wind trail/pressure cone/helix và impact là family riêng để hit/block/whiff branch đúng, nhưng composite review được phép hiển thị chúng cùng body cho đòn đánh sinh động. Whiff có swing wind nhưng không có target impact/reaction; block và hit dùng impact khác nhau. Một speed smear nhỏ bám chặt thân vũ khí có thể bake nếu giống nhau ở mọi branch.

Exact query đã tìm được verified rows riêng cho weapon locomotion, sweep, thrust và advancing lunge; không dùng fallback. [Combat rough V002](../../../content-source/characters/gio_vuong/combat-rough-v002-polearm-reference-first/README.md) đã generate riêng `Idle 4 / Walk 8 / Run 8 / J1 6 / J2 6 / J3 8` cùng FX `4 / 4 / 6` và attacker-only composite; toàn bộ vẫn chờ user review, không phải accepted art direction.

## 5. Reference-first selection

Mỗi action query Motion Reference Library theo thứ tự:

1. lọc bắt buộc: side-view, humanoid, grounded/airborne đúng yêu cầu, weapon/empty-hand đúng loại, action family và force direction;
2. xếp hạng semantic: anticipation, weight transfer, contact geometry, recovery/cancel compatibility;
3. chỉ sau đó mới xét visual similarity;
4. nếu không có exact match, khai báo rõ fallback constraint nào được nới và chỉ trả candidate để human review;
5. không exact/fallback hợp lệ thì trả `NO_MATCH`, không chọn đại.

Reference row là motion authority; accepted Gió Vương master là identity authority. Không trace silhouette nhân vật ref thành final art. Có thể dùng ref như pose/timing scaffold rồi redraw complete frame theo master.

V003 đã thử contract này nhưng collapse contact/passing pose và bị reject; evidence nằm tại [combat rough V003](../../../content-source/characters/gio_vuong/combat-rough-v003-reference-retarget/README.md). V004 sau đó chạy hai nhánh có kiểm soát. ComfyUI + SD 1.5 + ControlNet Canny local chạy được nhưng fail human read: giữ latent master thì pose đứng lấn guide, tăng Canny thì phá silhouette/identity. Nhánh không đạt bị dừng sau một pose đối chứng, không blind-generate tám frame. Nhánh two-reference conditioned edit nạp đúng exact master B + riêng verified WALK row đã tạo [candidate V004](../../../content-source/characters/gio_vuong/combat-rough-v004-controlnet-retarget-spike/README.md) đủ tám complete frames và pass static QC, nhưng user review xác nhận GIF vẫn thiếu chuyển trọng lượng vì hai nửa chu kỳ gần như lặp cùng một chân. V004 bị supersede cho Walk review.

[Candidate V005](../../../content-source/characters/gio_vuong/combat-rough-v005-walk-cycle-correction/README.md) tiếp tục bị user reject vì GIF vẫn không giống verified Walk đủ sát. [Candidate V006](../../../content-source/characters/gio_vuong/combat-rough-v006-exact-walk-retarget/README.md) bỏ bước để model tự diễn giải một hàng ref: tám pose authority được dàn cơ học vào đúng plate `2x4`, plate trở thành edit target bất biến, model chỉ thay exact-master identity/costume và Cây Phóng Gió. Candidate-v001–v003 bị reject nội bộ vì phase drift; candidate-v004 giữ mapping cell-for-cell và pass static QC `8/8`, zero edge/clamp, `body_scale_cv 0.01648`, `anchor_y_std 0.00474`. V006 vẫn là rough chờ user motion/art review và human cleanup, chưa production-promote.

## 6. Asset decomposition

```text
Body complete-frame actions
├─ idle / walk / run
├─ attack_1 / attack_2 / attack_3
└─ hurt / block / launch / knockdown

Separate presentation families
├─ pressure wedge / wind trails
├─ hit / block impacts
├─ optional phone/live emote props for taunt only
└─ target reactions by target identity master
```

Không bake target vào attacker. Phone/live-stream motif, nếu dùng, thuộc taunt/special presentation; normal J chain giữ tay trống để contact logic rõ và không đổi prop vô cớ.

## 7. Acceptance gate kế tiếp

- [x] Người dùng chọn B làm exact master vì góc nghiêng khớp.
- [x] Query/reference-selection exact riêng cho weapon locomotion, J1, J2, J3; không blind-pick.
- [x] Người dùng cho phép generate rough trước để review bằng hình thật.
- [x] V004 Walk bị reject vì GIF lặp gần cùng một nửa chu kỳ dù static QC pass.
- [x] Người dùng reject V005 Walk vì chưa target đủ sát verified reference.
- [x] Người dùng chốt reusable full-sheet rough prompt; chấp nhận identity không cần pixel-match `100%` để thử thêm attack.
- [ ] Người dùng duyệt/reject V006 candidate-v004 bằng paired comparison + GIF theo pose mapping, loop, planted foot và exact-master identity.
- [ ] Người dùng duyệt Cây Phóng Gió và V002 attacker-only từng drawing/GIF.
- [ ] Selected rough giữ đúng true side, khoảng `3.7` heads, limb/shoe thickness, exactly two arms/two legs và weapon topology liên tục.
- [ ] Rough motion block body-only được duyệt trước FX/target.
- [ ] Human cleanup, provenance/art/rights approval trước runtime sheets.
- [ ] Unity/import/compile/test chỉ khi có explicit permission trong session.

## 8. Trạng thái validation

Processor containment của hai master candidate pass `1/1`; B đã được chọn làm exact identity authority. V001 tay-không bị reject về concept. V002 polearm rough đã generate và postprocess: mọi selected family non-empty; Idle và J3 pass strict scale/anchor/containment, J2 pass scale/anchor sau mechanical repack nhưng còn một clamp, Walk/Run/J1 có pose/anchor warning cần temporal/human review; FX scale variance phản ánh build/dissipate nên không được diễn giải như body-scale pass. V003 Walk bị reject với `5/8` source-edge-touch, `body_scale_cv 0.1830 > 0.08` và pose collapse. V004 bị user reject vì half-cycle repetition; V005 bị user reject vì chưa giống ref đủ sát. V006 candidate-v004 pass static containment/scale/anchor (`8/8`, zero edge/clamp, CV `0.01648`, anchor Y std `0.00474`) sau exact motion-plate retarget; static QC và paired layout không tự chứng minh temporal/art approval. Chưa human cleanup, target reaction, hit/block impact hoặc production approval. Unity/runtime/build/test không chạy: `PENDING USER-RUN`.
