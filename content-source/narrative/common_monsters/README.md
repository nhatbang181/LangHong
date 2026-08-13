# Common monster field guide — Nhiễu ven làng v0.1

**Trạng thái:** Accepted cho lore/art/gameplay brief; runtime asset chưa implement  
**Owner:** Narrative + Combat Design + Technical Art  
**Canonical gameplay spec:** [Solo PvE common-monster zone](../../../docs/features/combat/solo-pve-common-monster-zone.md)  
**Lore rule:** [World & Narrative Bible](../../../docs/product/world-narrative-bible.md)

## 1. Creature promise

Quái thường của Làng Hóng không phải đội quân ác hay sinh vật để grind vô hạn. Chúng là **Nhiễu bám vào vật liệu, âm thanh và thói quen bị lặp quá lâu**, thành những creature nhỏ gây rối ở nơi hẻo lánh. Khi bị đánh tan, phần Nhiễu tản đi còn rơm/bùn/phấn sáng trở lại bình thường. NPC gọi hành động là `dẹp`, `gỡ` hoặc `tản Nhiễu`, không mô tả máu/gore.

Chúng tạo nhịp khám phá/combat và kể hậu quả của Đêm Mất Sóng, nhưng không đại diện cho người thật, cảm xúc tiêu cực, bệnh lý hoặc nhóm xã hội.

## 2. Ba archetype production đầu

### Cục Nhiễu

- **Hình:** khối tròn mềm như bùn/gel, bên trong có các vạch sáng lệch nhịp; silhouette thấp và rộng.
- **Hành vi lore:** bắt chước tiếng bước chân gần trạm cũ rồi nhảy theo nhịp trễ một beat.
- **Combat:** nén → nháy hai lần → hop commit → recover dài. Một primary action.
- **Personality bark/card:** “Nó không đuổi theo bạn. Nó đuổi theo tiếng bạn vừa để lại.”
- **Material candidate:** `material.noise_residue` cho bait/decoration test; quantity do Economy quyết định.

### Bóng Rơm Lạc Nhịp

- **Hình:** bó rơm/đầu cọc gãy được Nhiễu kéo thành dáng chạy; không giống hình người treo cổ hoặc scarecrow kinh dị.
- **Hành vi lore:** sinh ra khi loa cũ lặp tiếng máy tuốt; cứ thấy chuyển động là lao theo đường thẳng.
- **Combat:** lean/wind-up → charge có lane → va chướng ngại tự stagger → recover.
- **Personality bark/card:** “Nó rất quyết tâm. Chỉ tiếc là quyết tâm theo đúng một đường.”
- **Material candidate:** `material.tangled_straw` cho bù nhìn/farm cosmetic; không bắt buộc farm progression.

### Đom Đóm Rè

- **Hình:** cụm 3–5 đốm sáng quanh lõi tối nhỏ; luôn đọc như một enemy unit, không spawn hàng chục particle authority.
- **Hành vi lore:** tụ quanh dây điện cũ và phát lại ánh sáng lệch pha.
- **Combat:** giữ khoảng cách → tụ vòng sáng → pulse zone rõ → đổi anchor; HP/unit chung cho cụm.
- **Personality bark/card:** “Đèn nào cũng muốn được nhìn thấy. Cụm này chỉ chưa học cách chờ lượt.”
- **Material candidate:** `material.firefly_dust` cho lamp/fishing-float cosmetic; không premium power.

## 3. Quest seeds

### Trạm Rè Sau Bờ Kênh

- Quest ID candidate: `quest.pve.old_relay_noise.v1`.
- Giver: Vua Gió, Cô Mây hoặc Chú Tư tùy prologue path.
- Flow: nghe ba lời mô tả khác nhau → kiểm trạm → tản ba archetype → chọn báo “lỗi dây / lỗi nhịp / ai cũng nói chồng” → relay light ổn định.
- Main objective đếm `PveEncounterClearedV1`; không yêu cầu giết số lượng lớn/last-hit.
- Payoff: hint fishing spot hoạt động, Bản Tin có field note và Vua Gió bớt tự nhận sửa một mình.

### Rơm Biết Chạy

- Dì Bảy không nhờ “giết quái”; dì cần lấy lại lối ra kho bị Bóng Rơm chặn.
- Player có thể combat hoặc dùng arena hazard làm nó tự stagger; quest dạy counterplay.
- Payoff: một bó rơm méo được giữ làm farm decoration/story prop, không reward power.

## 4. Art/animation budget

Mỗi archetype proof chỉ author:

- 1 idle/locomotion loop;
- 1 telegraph;
- 1 committed action;
- 1 hurt/stagger;
- 1 disperse;
- optional shadow/contact/impact VFX tách layer.

Gameplay timing/hitbox lấy từ simulation timeline; sprite/Animator chỉ bind state/cue. AI-assisted asset phải đi qua provenance/human cleanup/target-size QA; source/reference chưa rõ quyền không được conditioning/runtime.

## 5. Scope guard

- Không boss/miniboss trong pack v0.1.
- Không elemental weakness chart, breeding/capture, codex hàng chục loài hoặc rare recolor có stat.
- Không spawn trên farm/hub. Chỉ authored PvE activity zone.
- Không marketing co-op trước solo proof; không hứa material/drop cụ thể trước Economy ruleset.
