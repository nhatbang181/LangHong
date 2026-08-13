# Documentation Governance

**Trạng thái:** Accepted workflow rule  
**Owner:** Technical Lead / Product Owner theo domain  
**Review:** cuối mỗi phase

## 1. Mục tiêu

- Agent tìm được context đúng nhanh.
- Một quyết định không tồn tại thành nhiều bản khác nhau.
- Code, config, schema, GDD và Google Docs không âm thầm lệch.
- Người mới biết file nào là truth, file nào chỉ là summary/reference.

## 2. One fact, one owner

Mỗi fact/rule có đúng một canonical owner:

- Product intent/scope: GDD.
- Architecture decision: ADR Accepted.
- Feature behavior/acceptance: feature spec.
- Module API/ownership: module README.
- Current status/next gate: CURRENT.
- Historical record: CHANGELOG.
- Evidence: references.

File khác dùng relative link và summary tối đa 3–5 dòng. Nếu cần lặp nguyên bảng/rule để người đọc hiểu, ghi rõ `Summary — canonical source: <link>` và không tự sửa summary độc lập.

## 3. Không tạo phân mảnh

Cấm:

- `notes.md`, `notes-final.md`, `new-architecture.md`, `todo-latest.md` không owner/lifecycle;
- copy decision table sang nhiều nơi rồi cập nhật một bản;
- dùng chat/commit message làm nguồn duy nhất của requirement;
- thêm file mới chỉ để tránh sửa file canonical;
- để code nói một rule, GDD nói rule khác mà không có migration/ADR;
- lưu “current status” trong CHANGELOG hoặc roadmap lịch sử.

Nếu tài liệu mới không thuộc source-of-truth map, cập nhật map trước hoặc đặt vào `references/` với nhãn research.

## 4. Metadata tối thiểu

Tài liệu long-lived mới phải có ở đầu:

```text
Status/Trạng thái: Draft | Proposed | Accepted | Superseded | Archived
Owner:
Last reviewed hoặc Review trigger:
Canonical for:
```

README/index/template có thể bỏ metadata nếu vai trò hiển nhiên. ADR dùng metadata riêng trong template.

## 5. Update matrix

| Thay đổi | Bắt buộc cập nhật |
|---|---|
| Gameplay rule/scope | feature spec + GDD nếu ảnh hưởng product promise |
| Module public API/dependency | module README + contract + ADR nếu boundary đổi |
| Vendor/framework/protocol/DB | ADR + architecture doc + CURRENT |
| Save/API/event/packet schema | schema/contract + migration/compatibility + spec |
| Phase/gate/blocker/next focus | CURRENT; roadmap nếu kế hoạch dài hạn đổi |
| Cost/quota/SLO | cost doc + options paper + CURRENT nếu ảnh hưởng quyết định |
| UI flow/state | feature spec + prefab/UX reference; GDD chỉ khi flow trụ cột đổi |
| Security/authority | backend authority + feature spec + ADR nếu trust boundary đổi |
| Thêm/xóa/move `.md` | docs index + link + validation |
| GDD/product/architecture material | Google Docs mirror hoặc `SYNC PENDING` |

## 6. Task workflow

### Pre-flight

1. Đọc AGENTS → START_HERE → CURRENT.
2. Xác định canonical owner và docs impact.
3. Nếu requirement mới xung đột tài liệu, sửa/đề xuất canonical trước code.
4. Nếu quyết định khó đảo ngược, tạo ADR Proposed; không lén chốt trong implementation.

### Trong task

- Sửa doc cùng lúc khi rule/contract thay đổi.
- Dùng link, không copy.
- Ghi migration/compatibility ngay khi schema/protocol đổi.
- Không để TODO docs vô chủ; ghi owner/trigger hoặc issue.

### Closeout

1. Update canonical docs.
2. Update CURRENT nếu current truth đổi.
3. Append CHANGELOG nếu material.
4. Update index khi file graph đổi.
5. Chạy validation.
6. Sync Google Docs hoặc đánh dấu pending.
7. Final handoff dùng [task-completion-template.md](templates/task-completion-template.md).

## 7. CURRENT không được phình to

`status/CURRENT.md` là context packet, mục tiêu dưới khoảng 200 dòng:

- phase/focus;
- repo/runtime state;
- Accepted/Proposed decisions dạng link;
- open choices/blockers;
- next gates;
- Google Docs sync status;
- last material update.

Chi tiết phải nằm ở canonical source. Khi một mục không còn current, xóa khỏi CURRENT và để lịch sử trong CHANGELOG/ADR/Git.

## 8. CHANGELOG

- Append-only theo ngày, mới nhất ở trên.
- Chỉ ghi material change: product/architecture/schema/process/milestone.
- Mỗi entry: Added/Changed/Decision/Validation/Sync và link canonical.
- Không thay release notes player-facing; không chứa kế hoạch tương lai chi tiết.

## 9. Google Docs mirror

Repo Markdown hiện là canonical cho agent/engineering; Google Docs là mirror đọc/review.

Trạng thái hợp lệ trong CURRENT:

- `SYNCED — <timestamp/date> — <scope>`;
- `SYNC PENDING — <scope> — <reason> — <owner/next action>`;
- `NOT APPLICABLE — internal-only change`.

Không báo task hoàn tất với mirror material bị lệch mà CURRENT vẫn ghi SYNCED.

## 10. Conflict repair

Khi phát hiện hai file mâu thuẫn:

1. Dừng mở rộng implementation liên quan.
2. Xác định precedence/source owner.
3. Sửa canonical truth.
4. Chuyển file còn lại thành link/summary hoặc mark Superseded.
5. Ghi CHANGELOG nếu behavior/decision đổi.
6. Chạy validation và sync mirror.

