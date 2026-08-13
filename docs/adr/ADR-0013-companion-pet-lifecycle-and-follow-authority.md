# ADR-0013: Pet aggregate authoritative, follower cosmetic mô phỏng phía client

**Trạng thái:** Accepted  
**Ngày:** 2026-08-13  
**Owner:** Technical Lead / Product  
**Thay thế bởi:**

## Bối cảnh

Pet từ trứng phải là tài sản bền vững, nhìn thấy trong hub/home/farm và đi theo mượt. Nếu pet dùng networked physics/AI entity đầy đủ, mỗi người chơi thêm một actor realtime, tăng snapshot, interest, CPU và lỗi kẹt/va chạm. Nếu pet hoàn toàn local, người khác có thể thấy sai species/loadout và hatch/economy dễ bị client giả.

Feature không có gameplay power trong scope đầu. Ta cần tách authority của **pet identity/lifecycle/loadout** khỏi presentation **pet position/follow animation**.

## Decision drivers

- hatch/ownership/growth/loadout không thể client giả hoặc duplicate;
- zero hoặc gần zero per-frame pet network overhead;
- pet không phá collision/path/combat authority;
- follower mượt từ owner local lẫn remote interpolated movement;
- zone/device/crowd có thể giảm presentation mà không mất pet;
- solo developer thêm species bằng data/art content, không viết AI class riêng.

## Các phương án

### A — Pet là networked physics/AI actor

Đồng nhất vị trí giữa clients và dễ mở combat pet, nhưng tạo actor/tick/snapshot/collision/path cost cho mọi player. Trái scope cosmetic/social và làm server authority phức tạp sớm.

### B — Server authoritative aggregate/loadout, client cosmetic follower

Backend quyết định egg/hatch/pet/growth/active loadout. Session chỉ phát versioned loadout/presence event; từng client tự mô phỏng pet theo breadcrumb của owner rendered/interpolated path, không collision/gameplay truth. Shared interaction chỉ phát typed event/consent, không cần pet transform authority.

### C — Pet hoàn toàn local cosmetic

Rẻ nhất nhưng không đảm bảo ownership/variant/name, không hỗ trợ persistence/social view/economy transaction và dễ mất pet khi đổi thiết bị.

## Quyết định

Chọn **B**:

1. Tạo module `Companions` sở hữu egg incubation reference, pet aggregate, growth/memory, active companion loadout và interaction capability. InventoryEconomy vẫn sở hữu egg/item ledger; Housing chỉ sở hữu furniture placement.
2. MVP egg result deterministic và được preview trước incubation. Paid random/mystery egg không thuộc quyết định này.
3. Hatch là trusted idempotent transaction/outbox: consume/reserve exact egg instance và create exactly one pet. Cinematic không sở hữu grant timing.
4. Server/profile replicate only versioned active loadout/species/variant/accessory/name projection và zone visibility capability; không pet transform/velocity mỗi simulation tick.
5. Client follower dùng owner breadcrumb/rendered interpolation + species follow profile; pet không Rigidbody2D dynamic, gameplay collision, hitbox, loot hoặc authority.
6. Xa/kẹt/transition dùng authored catch-up cue rồi snap tới safe rear anchor. Sai khác cosmetic nhỏ giữa observers được chấp nhận.
7. Interest/LOD/device preference có thể hide remote pets hoặc giới hạn Friends/Party; active aggregate/loadout không đổi.
8. Ranked combat ẩn pet. Combat/PvE pet nếu có sau này là aggregate/simulation feature khác, cần ADR/spec riêng; không nâng cosmetic follower thành combat entity tiện tay.
9. Care/growth không có death/hunger/streak punishment và không power. Contribution có cap, trusted event và không emit per frame.
10. Pet interaction tác động avatar khác cần consent/privacy; block thắng mọi capability.

## Hệ quả

### Tích cực

- network/cpu scale theo player như cũ, không gấp đôi actor do pet;
- hatch/economy/persistence an toàn và đổi thiết bị được;
- movement pet mượt theo render path, không bị network correction riêng;
- device/crowd có thể giảm pet presentation độc lập;
- species mới chủ yếu là data, sprite/animation/audio và follow profile.

### Tiêu cực

- hai observer có thể thấy pet lệch vài pixel/idle khác nhau;
- pet không thể tương tác gameplay theo transform thật trong kiến trúc này;
- cần catch-up/occlusion/zone QA kỹ để tránh pet xuyên đồ gây xấu;
- shared photo/pose cần anchor/event riêng thay vì dùng pet position bất kỳ.

### Rủi ro và cách giảm

- **Pet teleport quá nhiều:** telemetry catch-up, tune breadcrumb/follow profile theo zone/species và safe-anchor validator.
- **Crowd quá rối:** remote visibility preference, interest cell, LOD và per-device visible-pet budget.
- **Consume egg nhưng không có pet:** transaction/outbox/idempotency + reconciliation/support query.
- **Asset thiếu/version drift:** loadout/content version pin, safe placeholder/hide và không xóa aggregate.
- **Future combat scope leak:** explicit new feature/ADR; cosmetic follower API không có stat/hit/loot fields.

## Cổng xác nhận

- hatch retry/crash/reconcile proves exactly-once pet outcome;
- network capture có zero pet-transform-per-tick message và loadout bytes trong budget;
- target-device crowd test đạt FPS/memory với configured remote-pet profile;
- follow/catch-up/zone-transition/reconnect không duplicate, kẹt dài hoặc cản gameplay;
- playtest xác nhận hatch/follow/social delight đủ để ưu tiên roster expansion.

Mọi runtime/backend/network/device gate hiện `PENDING USER-RUN/CI`.

## Migration/rollback

- Disable follower/remote visibility vẫn giữ pet aggregate/active loadout; không mất pet.
- Follow profile/content version có thể rollback qua release manifest.
- Nếu sau này một mode cần authoritative pet actor, mode đó tạo separate activity entity từ pet loadout snapshot; không migration global companion thành network actor.
- Mystery/breeding/combat pet mở bằng schema extension + ADR riêng; unknown fields/version fail closed.

## Nguồn

- [Egg/hatching/following pet feature spec](../features/companions/egg-hatching-and-following-pet.md)
- [ADR-0001](ADR-0001-modular-monolith-and-boundaries.md)
- [ADR-0009](ADR-0009-zone-scene-addressables-and-server-topology.md)
- [Housing spec](../features/housing/personal-home-and-interactive-furniture.md)

