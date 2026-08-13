# Realtime network benchmark scorecard

**Benchmark plan:** `<config/benchmarks/...json>`  
**Candidate/version/topology:** `<exact package + transport + license>`  
**Commit/build hash:** `<immutable evidence>`  
**Machine/device:** `<CPU/RAM/OS/Android model>`  
**Operator/date:** `<team + UTC>`

## 1. Preflight

- [ ] Benchmark plan status là `locked`; mọi threshold `mustLockBeforeExecution` đã có số và owner.
- [ ] Cùng simulation/contracts/ruleset/build quality cho mọi candidate.
- [ ] Không đổi gameplay để làm đẹp riêng một candidate.
- [ ] Linux DGS và Android artifact tương ứng đã được người dùng/CI build.
- [ ] Không dùng production credential hoặc provision paid service ngoài budget được duyệt.

## 2. Correctness hard gates

| Gate | Evidence | Pass/Fail |
|---|---|---|
| Server authority; client chỉ gửi `InputFrameV1` | | |
| Permanent desync = 0 | | |
| Duplicate/stale/future input bị xử lý theo spec | | |
| Reconcile không phát lặp authoritative event | | |
| Reconnect không nhân đôi session/result | | |
| Domain/Application không reference framework | | |
| 1.000 lifecycle không rò state/static handler | | |

Fail một hard gate nghĩa là candidate không được chọn cho ranked/economy reward.

## 3. Profile results

Một dòng cho mỗi tổ hợp RTT/jitter/loss và concurrency:

| RTT | Jitter | Loss | Players/process | Arena | Tick p99 ms | FPS p95 | Correction p95 | Desync | Up/Down kbps | CPU | RAM | Notes |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|
| | | | | | | | | | | | | |

## 4. Lifecycle, reconnect và cost

| Metric | Result | Budget | Pass/Fail | Evidence |
|---|---:|---:|---|---|
| Memory growth sau 1.000 match | | | | |
| 30/120/480 phút soak | | | | |
| Mobile background reconnect | | | | |
| Server drain | | | | |
| Engineering hours đến acceptance | | | | |
| Framework-specific LOC/assembly edges | | | | |
| Estimated cost / 1.000 match | | | | |

## 5. Qualitative control test

- Blind tester IDs/cohort:
- Same-profile capture links:
- 80 ms / 1%: correction có nhìn thấy thường xuyên không?
- 150 ms / 3%: còn điều khiển được không?
- Failure mode gây khó chịu nhất:

## 6. Decision input

- **Candidate result:** `pass | fail | incomplete`
- **Strongest evidence:**
- **Risk/debt introduced:**
- **Migration/rollback cost:**
- **Recommendation:**
- **ADR-0002 change required:**

Scorecard chỉ là evidence; ADR-0002 là nơi chốt baseline.
