# [Tên feature]

**Owner:**  
**Trạng thái:** Draft / Review / Accepted / Shipped  
**Phase:**  
**Module:**  
**ADR liên quan:**
**Canonical owner cho:**  
**Last reviewed:**

## 1. Vấn đề và kết quả mong muốn

Người chơi gặp vấn đề gì? Kết quả nào chứng minh feature đáng làm?

## 2. Non-goals

- Không giải quyết...

## 3. Player flow

Mô tả entry → action → feedback → success/fail → exit/retry.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| | | |

## 5. Authority và trust boundary

- Client gửi intent:
- Server xác minh:
- Server quyết định:
- Client được predict:
- Dữ liệu không bao giờ tin từ client:

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| | | | | |

Không đưa magic value vào code; chỉ rõ ScriptableObject/Remote Config/Localization/theme.

## 7. Module/API/event

- Application command/query:
- Domain event:
- External adapter:
- Dependency mới:

## 8. UI/UX

- Prefab/scene cần author trong Editor:
- Loading/empty/error/retry/offline/disabled state:
- Safe area, landscape, touch, accessibility:
- Không dựng UI hierarchy runtime.

## 9. Online, failure và reconnect

- Timeout/retry/idempotency:
- Disconnect/reconnect:
- Stale version/conflict:
- Rate limit/abuse/privacy:

## 10. Telemetry và chi phí

- Câu hỏi sản phẩm:
- Event/metric/log:
- Cost driver: CCU/MAU/request/compute/storage/egress:
- Alert/SLO:

## 11. Test và acceptance criteria

- [ ] Given/When/Then...
- [ ] Network profile...
- [ ] Device/performance...
- [ ] Migration/rollback...

## 12. Rollout

Feature flag, cohort, kill switch, migration, rollback và ngày review sau launch.

## 13. Docs phải cập nhật khi merge

- [ ] Module README
- [ ] Data dictionary/API contract
- [ ] ADR
- [ ] GDD/changelog/runbook
- [ ] CURRENT nếu phase/decision/gate/next step đổi
- [ ] Google Docs `SYNCED` hoặc CURRENT ghi `SYNC PENDING`
- [ ] `tools/validation/validate-docs.ps1` pass
