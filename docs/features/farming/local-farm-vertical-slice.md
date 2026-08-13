# Local farm vertical slice — trồng, chăm, thu hoạch

**Owner:** Farming module  
**Trạng thái:** Accepted — bounded foundation/proof  
**Phase:** Phase 0 solo activity proof; production scope ở Phase 3  
**Module:** Farming  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** state machine và acceptance của farm local 4–8 plot/3 crop  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Chứng minh farm 2D điều khiển trực tiếp có nhịp “đi tới ô → thao tác → cây đổi rõ → mong chờ → thu hoạch đã tay” trước khi xây economy/backend/social. Người mới phải tự hoàn thành gieo–chăm–thu trong một phiên test mà không cần đọc bảng hướng dẫn dài; ít nhất hai tester nói muốn trồng thêm một lượt.

## 2. Non-goals

- Không làm full 12–36 plot, động vật, craft, Chợ Phiên, Hái Ké, realtime visit hoặc cloud economy.
- Không sinh farm bằng UI grid; map/prefab/tile/animation được author trong Editor.
- Không cho world day–night quyết định crop elapsed time.
- Không hard-code crop ID, duration, yield, quality threshold hoặc asset path trong code.

## 3. Player flow

Đi vào farm zone → chọn hạt trong tool belt → đứng gần plot trống và gieo → cây chuyển stage theo trusted elapsed time → tưới một lần mỗi care window để tăng chất lượng, không bắt buộc để cây sống → plot báo chín → dùng Bàn tay thu hoạch → item bay về kho local + XP/quest contribution giả lập → chọn trồng tiếp hoặc rời farm.

Proof lane dùng 4–8 plot và 3 crop data-driven. Test profile có thể rút ngắn thời gian nhưng phải là config riêng có nhãn, không đổi clock/tuning production.

### 3.1 Bốn lớp làm farm thú vị thay vì chỉ chờ timer

1. **Tác động đã tay:** đi tới plot, tool/cây/đất phản hồi rõ bằng pose, âm thanh, haptic và stage silhouette; interaction trong world là chính, UI chỉ hỗ trợ.
2. **Ba crop có bản sắc:** proof nên dùng ba content profile khác nhau thay vì ba skin cùng timer—candidate `nhanh/tái thu`, `care đổi quality`, `chậm nhưng harvest lớn`. Ví dụ art Việt có thể là rau muống, cà chua và dưa hấu sau cultural/art review; mọi rule nằm trong catalog.
3. **Quyết định nhẹ:** trồng gì cho đơn/NPC, chăm plot nào để quality, giữ/bán/đóng góp; cây không chết và không có lịch phạt người vắng.
4. **Dấu vết cá nhân:** biển tên, prop quest, crop discovery card, bố cục đường/ao/giàn và NPC/neighbor log làm farm kể câu chuyện của chủ.

### 3.2 Quest và micro-story grammar

Farm quest ưu tiên:

- `Học`: gieo/chăm/thu một crop, fail-soft và dialogue phản ứng theo cách chăm.
- `Thử`: cùng crop nhưng hai care/layout choice, payoff là hiểu rule—not “đáp án đúng”.
- `Giúp`: chuẩn bị một đơn nhỏ cho NPC/world project bằng allowlist/alternate path.
- `Khoe`: đặt prop, trưng một crop/animal variant hoặc mời NPC ghé; reward chủ yếu cosmetic/relationship.
- `Hàng xóm`: tưới/bắt sâu/thả reaction/hái ké có consent; snapshot/transaction bất đồng bộ trước realtime visit.

Không dùng quest “thu 20 món” nếu không có quyết định/reveal/world change. Dì Bảy/Chị Chốt phải có bark trước/đang/sau quest và ít nhất một prop/stall/biển thay đổi. Quest main không yêu cầu quality hoàn hảo hoặc online đúng giờ.

### 3.3 Nhịp session và MMO feel chi phí thấp

- **3–5 phút:** kiểm crop ready, chăm 1–3 plot, thu/gieo lại và xem một reaction.
- **10–15 phút:** hoàn đơn nhỏ, sửa bố cục, chăm animal/crop và ghé một farm snapshot.
- **Nhiều phiên:** mở crop/prop/animal story, world project và farm identity; không dùng decay để ép quay lại.
- Cảm giác đông vui đến từ Bản Tin, NPC visit authored, neighbor log, async snapshot và occasional shared hub—not từ sync realtime mọi cây/con cho mọi người.

### 3.4 Vietnam crop content boundary

Pool cây/nông sản toàn quốc nằm tại [Vietnam content atlas §17](../../../references/culture/vietnam-material-culture-and-asset-system.md#17-cây-nông-sản-và-sản-phẩm-trồng-trọt-candidate). Proof vẫn chỉ có ba crop archetype; không đưa mọi “đặc sản Việt Nam” vào launch farm.

Mỗi production crop cần:

- `CropDefinitionId` ổn định + taxon/variety record; localized/display name không làm ID;
- `RegionKitId`, soil/water/sun/season, EraBand và household/production scale;
- silhouette cho seedling/growth/ready/harvested, edible/used part và harvest motion đúng loại;
- `MeasureWordKey` (`cây/củ/trái/quả/bắp/nải/buồng/bó/mớ...`) cùng inspect/quest text theo [Vietnamese Localization & Voice Guide](../../product/vietnamese-localization-and-voice-guide.md);
- ít nhất hai connection: recipe/order/NPC/story/world project/craft/animal feed/companion ecology, không chỉ sell price;
- source/cultural/agronomy review trước khi biến local variety/GI/đặc sản thật thành item/brand.

Ba proof crop được chọn theo mechanic `nhanh hoặc tái thu / care đổi quality / chậm nhưng harvest lớn`, rồi mới map sang species phù hợp launch ecology. Không ép một crop thật có behavior sai chỉ để lấp archetype; nếu loài cần mương, giàn, cây lâu năm hoặc khí hậu khác, tạo plot/biome feature riêng thay vì skin-swap ô đất.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Gieo vào plot có cây | reject, không trừ hạt | rung nhẹ/prompt “ô đang được dùng” |
| Tưới lặp cùng care window | idempotent, không cộng quality lần hai | đất vẫn ướt; không spam reward |
| Quên tưới/thoát game | cây vẫn chín; chỉ mất bonus quality đã cấu hình | không có cây chết/FOMO |
| Clock lùi trước `plantedAt` | reject transition và log clock regression | state cũ giữ nguyên |
| Definition version không khớp | không tự tính bằng config mới | loading/error state + migration cần thiết |
| Thu hoạch chưa chín | reject, state không đổi | cue stage/thời gian còn lại |
| Thu hoạch thành công nhưng persist fail | transaction không grant item nửa vời | retry có idempotency key |
| Kho đầy ở production | không clear plot trước khi reserve/grant thành công | modal kho đầy/Bán/Để sau |

State chính: `Empty → Growing(stage 0..N-1) → Ready → Harvest transaction → Empty`. `Water` là transition phụ tăng care credit tối đa một lần mỗi care window. Presentation stage là read model, không tự thay state authority bằng Animator.

## 5. Authority và trust boundary

- Client gửi intent: actor, plot, action, crop definition/version, idempotency key và expected plot version.
- Server xác minh: ownership, inventory, definition/ruleset, trusted UTC, plot version, rate limit và transaction.
- Server quyết định: plant timestamp, stage hiện tại, care credit, quality/yield, item/XP/quest event.
- Client được predict: animation, wet visual và optimistic feedback; phải rollback khi conflict.
- Không tin từ client: `now`, ready flag, quantity, quality, price, inventory grant hoặc plot version mới.
- Local proof: in-process host + local clock/save versioned, reward không đi vào economy online.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| `CropDefinitionId`, definition version | Farming | crop catalog/ruleset | alias + explicit migration | ID không remote rename |
| taxon/variety/region/ecology/measure word | Farming content + Cultural review | crop catalog + evidence record | content version | content deploy |
| visual stage start offsets, maturity | Farming Domain | validated ruleset; SO mirror phía client | pinned definition version | có |
| base yield, expected care, quality thresholds | Farming/Economy | server ruleset | economy version | có |
| `PlotId`, crop/timestamps/care/version | Farming persistence | save v1/backend | schema migration | không live |
| sprite/animation/prefab | Farming Presentation | Addressables catalog | content manifest | build-time |
| prompt/text | Localization | string table | localization version | có |

Pure Domain hiện dùng Unix seconds và integer/permille; không dùng device time, float hoặc Unity type.

## 7. Module/API/event

- Domain: `CropGrowthDefinition`, `CropPlotState`, `CropGrowthEngine`, `CropHarvestTransition`.
- Application dự kiến: `PlantCrop`, `WaterCrop`, `InspectFarm`, `HarvestCrop`; repository/clock/inventory ports.
- Typed events dự kiến: `CropPlantedV1`, `CropCaredForV1`, `CropHarvestedV1`.
- ADR-0010 adapter map `CropHarvestedV1` sang objective contribution; Farming không reference LiveOpsProgression.
- World chỉ cung cấp movement/zone/interact target; không sở hữu crop state.

## 8. UI/UX

- Author trong Editor: farm zone, plot prefab/stage visuals, interaction reticle, tool belt item prefab, inventory/seed panel và harvest feedback.
- HUD không mở dashboard toàn màn hình cho từng action; dùng prompt theo object gần nhất.
- Có empty seed, plot busy, not-ready, full inventory, save fail và retry state.
- Touch target/safe area theo GDD; màu ướt/chín phải có shape/icon/cue bổ sung.

## 9. Online, failure và reconnect

- Mutation có expected version + idempotency key; retry bounded chỉ sau timeout/unknown result.
- Reconnect tải snapshot server và reconcile optimistic visual.
- Stale definition giữ pinned version; migration không diễn ra trong getter/UI.
- Rate limit theo actor/plot/action; chống spam, clock edit, replay harvest và double grant.
- Local save corruption phải giữ backup/version và cho reset proof data, không ảnh hưởng account production.

## 10. Telemetry và chi phí

- Câu hỏi: người chơi có hiểu interaction; chăm có vui hay thành việc; có muốn trồng vòng nữa?
- Event: `farm_plot_planted`, `farm_plot_cared`, `farm_harvest_attempted/succeeded/failed`, time-to-first-harvest, repeat-plant rate.
- Cost production: mutation request, player plot storage, catalog size và transaction ledger; không có dedicated process/plot.
- Alert/SLO khóa ở Phase 3; proof local không gọi dịch vụ tính phí.

## 11. Test và acceptance criteria

- [x] Pure test source cho plant, stage progression, care idempotency, ready/harvest và clock regression.
- [ ] 4–8 authored plot + 3 crop chạy bằng data, không sửa code khi đổi duration/yield.
- [ ] Người mới hoàn thành vòng đầu không cần mở screen help dài.
- [ ] Ba crop proof tạo ba quyết định/nhịp khác nhau; không chỉ khác sprite/timer.
- [ ] Một NPC quest thay bark/prop/stall sau harvest và vẫn pass nếu care không hoàn hảo.
- [ ] Tắt/mở game giữ save v1 và tính stage đúng bằng local trusted adapter.
- [ ] Harvest online atomic với inventory/ledger, duplicate key không grant hai lần.
- [ ] Frame time/GC và Android touch/readability đạt budget.
- [ ] Absence test chứng minh cây không chết và không gây mất progress chính.

Code/asmdef hiện chỉ là pure Domain foundation. Unity compile/EditMode/PlayMode/prefab/device/backend evidence là `PENDING USER-RUN/CI`.

## 12. Rollout

`farm.local_proof`: dev-only → internal tester → marketing capture nếu feel gate pass. Phase 3 dùng definition/save migration mới và backend flag riêng; không biến local save thành economy account bằng cách upload mù.

## 13. Docs phải cập nhật khi merge

- [x] GDD, module README, ADR-0010, feature/index/CURRENT/changelog
- [x] Pure Domain + unit-test source
- [ ] Application/persistence/presentation contract khi implement
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set
