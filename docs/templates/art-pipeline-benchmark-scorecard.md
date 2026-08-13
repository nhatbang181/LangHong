# Art pipeline benchmark scorecard

**Brief ID:** `<artbrief...>`  
**Benchmark ID:** `<benchmark...>`  
**Operator/owner:** `<team-id>`  
**Date/tool versions:** `<UTC + exact version/plan>`  
**Source evidence:** `<restricted storage links/hashes>`

## 1. Fair-test declaration

- [ ] Mọi lane dùng cùng locked brief, mannequin, rights-approved reference set và output acceptance.
- [ ] Thời gian tính cả generation, chọn, sửa tay, layer, export và correction; không chỉ tính thời gian API.
- [ ] Chi phí tính trên **accepted asset**, gồm failed attempts và seat/API allocation.
- [ ] Native Unity và Spine dùng cùng layered source.
- [ ] Reviewer chấm blind ở gameplay-size preview trước khi biết tool lane.

## 2. Hard gates

Một lane fail bất kỳ mục nào dưới đây bị loại, không được cứu bằng điểm trung bình:

| Gate | Evidence | Pass/Fail | Ghi chú |
|---|---|---|---|
| Input/reference có rights record | | | |
| Tool/model/plan nằm trong allowlist tại ngày chạy | | | |
| Human paint-over + layered editable source | | | |
| Hai rig giữ cùng identity và semantic slots | | | |
| Ba costume, hai tóc, một accessory có fallback | | | |
| Idle/run/attack/hit/emote usable ở target camera | | | |
| Import round-trip không phá stable identity | | | |
| Provenance manifest complete, không placeholder approval/hash | | | |
| Raw prompt/generation không vào runtime build | | | |
| Android target profile nằm trong budget đã ghi | | | |

## 3. Đo định lượng

| Metric | Lane A | Lane B | Lane C | Đơn vị/cách đo |
|---|---:|---:|---:|---|
| First usable concept | | | | phút từ brief locked |
| Accepted layered source | | | | tổng phút người + máy |
| Một costume correction | | | | phút |
| Tỷ lệ part phải vẽ lại | | | | % semantic parts |
| Generation/API cost | | | | USD |
| Total accepted-asset cost | | | | USD gồm failed attempts |
| Source round-trip correction | | | | phút sau reimport |
| Visible vertices/character | | | | target device capture |
| Active bones/character | | | | count |
| Draw calls/material instances | | | | same scene/camera |
| Runtime memory cho character set | | | | MB |

## 4. Chấm chất lượng có trọng số

Chấm mỗi tiêu chí `1–5`, đính kèm preview/evidence. Điểm tổng = `score / 5 × weight`.

| Tiêu chí | Weight | Lane A | Lane B | Lane C |
|---|---:|---:|---:|---:|
| Style + chất Việt Nam ở gameplay size | 20 | | | |
| Identity/consistency giữa rig và variant | 20 | | | |
| Editability + source round-trip | 15 | | | |
| Animation/cosmetic compatibility | 15 | | | |
| Throughput + accepted-asset cost | 10 | | | |
| Runtime performance | 10 | | | |
| Provenance/rights/auditability | 10 | | | |
| **Tổng / 100** | **100** | | | |

## 5. Decision record

- **Baseline được đề xuất:** `<lane hoặc no-decision>`
- **Challenger giữ lại:** `<lane + trigger benchmark lại>`
- **Lane bị loại:** `<lý do/hard gate>`
- **Confidence:** `low | medium | high`
- **Điều kiện chốt ADR/tool register:** `<evidence còn thiếu>`
- **Next review trigger:** `<volume, cost, quality hoặc license change>`

Scorecard không tự chốt vendor. Quyết định material phải cập nhật canonical pipeline/tool allowlist và ADR nếu thêm runtime/vendor lock-in.
