# Content source metadata

Folder này giữ brief, manifest, benchmark record và metadata nhỏ có thể review/version trong Git. Đây không phải Unity runtime tree.

Production queue hiện hành: [Phase 0 Vietnamization asset catalog](catalogs/phase0-vietnamization.asset-catalog.v1.json). Catalog giữ stable ID, set, batch order, semantic output, source/Unity root và delivery seam; nó không thay từng AssetBrief và toàn bộ entry mặc định `runtimeEligible=false`.

```text
content-source/<asset-class>/<asset-id>/
├─ brief/          # `*.brief.json`, canonical trước khi prompt/author
├─ benchmarks/     # scorecard/result đã điền
└─ provenance/     # `*.provenance.json` chỉ khi record thật và approval thật
```

- Raw prompt, generation, reference nhạy cảm và source binary nằm trong approved art storage; không commit chỉ vì cần “đủ hồ sơ”.
- PSD/PSB/KRA/Aseprite được duyệt để lưu Git phải qua LFS và giữ rights record.
- Không đặt API key, account email, PII hoặc reference chưa có quyền ở đây.
- Asset chưa canon phải ghi `canonStatus: benchmark_only` hoặc `candidate`.
- Trước khi lock brief, chạy `tools/content-pipeline/validate-art-records.ps1`; Unity import/build vẫn do người dùng chủ động.
- Tạo workspace/brief nháp từ catalog bằng `tools/content-pipeline/new-art-asset-workspace.ps1 -AssetId <stable-id>`; không đặt folder/file thủ công bằng tên `final`, `new` hoặc display name tiếng Việt.

Canonical workflow và naming: [AI-assisted 2D art pipeline §17–18](../docs/engineering/ai-assisted-2d-art-pipeline.md#17-stable-asset-naming-và-production-catalog).

## Narrative content

`content-source/narrative/<pack-id>/` giữ bản thoại/localization source, quest flow và review note có thể diff bằng Git; runtime graph machine-readable nằm ở `config/narrative/` và phải qua schema/static validator. Canonical premise/voice/NPC nằm ở [World & Narrative Bible](../docs/product/world-narrative-bible.md); không copy lại lore nền vào từng pack.

- Phase 0 proof: [phase0_prologue](narrative/phase0_prologue/README.md).
- Common creature lore/art/gameplay brief: [common_monsters](narrative/common_monsters/README.md).
- Không đặt reward amount, economy mutation, secret hoặc arbitrary executable script trong content pack.
