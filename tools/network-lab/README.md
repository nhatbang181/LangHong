# Network lab

Phase 0 network lab dùng một workload/versioned plan cho FishNet/Tugboat và Photon Fusion Server Mode:

- Plan: `config/benchmarks/realtime-1v1-phase0.json`
- Feature behavior: `docs/features/combat/realtime-1v1-vertical-slice.md`
- Scorecard: `docs/templates/realtime-network-benchmark-scorecard.md`

Hiện chỉ có static plan validator:

```powershell
.\tools\network-lab\validate-network-benchmark-plan.ps1
```

Script không cài package, mở Unity, provision service hoặc chạy network test. Emulator/harness chỉ được thêm sau khi plan chuyển từ `proposed` sang `locked`, package/license/threshold được điền và người dùng cho phép thực thi.
