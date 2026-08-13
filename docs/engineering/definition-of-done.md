# Definition of Done

Một feature chỉ `Done` khi đạt tất cả mục áp dụng dưới đây.

## Thiết kế và tài liệu

- [ ] Có feature spec với mục tiêu, non-goal, flow, dữ liệu, authority và acceptance criteria.
- [ ] Module README/data dictionary/sequence diagram được cập nhật nếu contract đổi.
- [ ] Quyết định khó đảo ngược có ADR; trade-off và phương án rollback rõ.
- [ ] Không còn giá trị hardcode đáng lẽ thuộc catalog/config/localization/theme.

## Code và kiến trúc

- [ ] Dependency đúng layer, không circular, public API tối thiểu.
- [ ] Client chỉ gửi intent; server xác minh state transition quan trọng.
- [ ] Retry không nhân đôi reward/transaction; concurrency conflict được xử lý.
- [ ] Save/event/packet có version khi tồn tại qua release.
- [ ] UI dùng prefab/scene author trong Editor, không dựng hierarchy runtime.

## Test

- [ ] Unit test Domain/Application cho happy path, boundary và invalid command.
- [ ] Integration test adapter/backend/network contract quan trọng.
- [ ] Test disconnect/reconnect/timeout/retry nếu feature online.
- [ ] Dedicated server headless smoke test vẫn pass.
- [ ] Android thiết bị mục tiêu kiểm tra FPS, memory, touch và safe area nếu có UI/gameplay.

## Online và hiệu năng

- [ ] Test ít nhất 20/80/150 ms RTT, jitter và packet loss theo profile Phase 0.
- [ ] Không có desync im lặng; correction/reject có telemetry.
- [ ] Server tick p95 nằm trong budget; allocation và GC không tạo spike vượt SLO.
- [ ] Bandwidth/request/cost driver được đo hoặc ước tính có giả định.

## Vận hành và an toàn

- [ ] Log/metric/correlation đủ chẩn đoán nhưng không rò secret/PII.
- [ ] Rate limit, permission, privacy, block/report được xét khi liên quan.
- [ ] Rollout/feature flag/migration/rollback được mô tả.
- [ ] Dashboard/alert cập nhật trước khi bật public.

## Sản phẩm

- [ ] UX có loading, empty, error, retry, offline và disabled state.
- [ ] Localization không thiếu key; text không tràn ở landscape mobile.
- [ ] Analytics chỉ đo câu hỏi sản phẩm đã ghi trong spec.
- [ ] Acceptance criteria được product/design ký hoặc có playtest evidence.

## Art/content nếu feature có asset ship

- [ ] Asset brief, stable ID, rig/style profile và gameplay-size acceptance rõ.
- [ ] Source layered/frame file round-trip được; import lại không phá prefab/reference.
- [ ] AI-assisted asset có provenance complete, tool/model nằm trong allowlist và rights approval.
- [ ] Không có raw generation/prompt/reference/source ngoài approved path trong runtime build.
- [ ] Texture/atlas/bone/vertex/draw-call/memory budget được validate trên target.
- [ ] Content/AI disclosure report của release được cập nhật.
