# Configuration

`config/` chứa schema và giá trị public/dev-safe; không chứa secret.

- `schemas/`: JSON Schema cho contract/config/provenance/release metadata; art có character brief, non-character/costume brief và production catalog contract.
- `art/`: AI art tool allowlist/version review; không chứa API key hay raw prompt.
- `environments/`: tên environment và endpoint/flag public placeholder.
- `defaults/`: chỉ tạo khi có một consumer thật và schema tương ứng.
- `narrative/`: dialogue graph/content pack versioned; schema tại `schemas/narrative-dialogue-graph.schema.json`, text nguồn ở `content-source/narrative/`.

Ruleset authoritative, Economy/Remote Config deployment và generated Unity catalog sẽ có pipeline riêng khi module đầu tiên cần chúng. Không copy secret hoặc production dump vào đây.

Art brief/catalog nằm trong [content-source](../content-source/README.md); static gate nằm trong [tools/content-pipeline](../tools/content-pipeline/README.md). Production catalog canonical dùng [art-asset-production-catalog.schema.json](schemas/art-asset-production-catalog.schema.json); brief world/prop/crop/fish/vehicle/UI/costume dùng [art-asset-brief.schema.json](schemas/art-asset-brief.schema.json).
Narrative pack chạy `tools/content-pipeline/validate-narrative-content.ps1`; validator kiểm ID/reference/localization/outcome allowlist/reachability/cycle nhưng không thay human writing review.
