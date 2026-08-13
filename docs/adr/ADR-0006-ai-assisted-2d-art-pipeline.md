# ADR-0006 — AI-assisted 2D art và animation pipeline

**Status:** Accepted  
**Date:** 2026-08-08  
**Decision owners:** Art Director, Technical Artist, Technical Lead  
**Related:** [GDD](../../GAME_DESIGN_DOCUMENT.md), [engineering pipeline](../engineering/ai-assisted-2d-art-pipeline.md), [research](../../references/art-ai/ai-sprite-animation-tools-review.md)

## Context

Làng Hóng cần nhiều character/costume/crop/animal/content với hai visual rig: combat side-view pixel-inspired HD và overworld 3/4 top-down painterly. AI image tools có thể tăng tốc ideation/variant nhưng output độc lập thường drift anatomy, silhouette, temporal consistency và quyền/licensing. Tạo mọi animation frame bằng prompt cũng làm costume multiplication, pivot và gameplay timing không kiểm soát được.

Team cần một baseline bắt đầu được với chi phí thấp, round-trip trong Unity, không khóa vào một generation vendor và đủ provenance để submit store/publisher review.

## Decision

1. Dùng AI ở upstream cho brief exploration, concept, reference-guided edit và variation; final asset phải human-selected, human-edited và QA.
2. Baseline HD character là layered PSB/PSD, Unity PSD Importer, Unity 2D Animation/Skinning và Sprite Library/Resolver.
3. Aseprite/Unity Aseprite Importer là approved branch cho pixel art thật, tile, icon, VFX và short frame animation.
4. Gameplay animation timing/hitbox nằm trong deterministic simulation/ruleset; Animator event không authoritative.
5. Mỗi AI-assisted asset ship phải có versioned provenance manifest và dùng tool/model/license nằm trong allowlist.
6. Không ship raw AI generation hoặc final frame-by-frame set được generate độc lập.
7. GPT Image 2 là primary generation/edit candidate cho Phase 0 spike; Firefly/Scenario là challengers; PixelLab là narrow pixel candidate; ComfyUI chỉ R&D với model/license allowlist.
8. Spine là animation challenger, không baseline. Chỉ đổi nếu same-source benchmark chứng minh throughput/quality/performance tốt hơn đủ bù seat/license/vendor cost.

## Why

- Unity native path bám engine/toolchain đang chọn, giảm runtime vendor và cho skin swap trên shared skeleton.
- Layered source + semantic slots giúp costume/tóc/phụ kiện tái sử dụng motion.
- Human final pass bảo vệ cultural quality, gameplay readability và sửa lỗi anatomy/occlusion.
- Provenance/allowlist tách quyền của input, tool code, model weight và output terms.
- Vendor-neutral source và manifest cho phép đổi generation service mà không đổi runtime architecture.

## Consequences

### Positive

- Pipeline có thể bắt đầu nhỏ và scale content team dần.
- Không nhân animation theo từng costume.
- Source asset sửa lại được bởi artist khác.
- Store AI disclosure và publisher due diligence có report thay vì phụ thuộc trí nhớ.
- Dedicated server không kéo art/runtime presentation.

### Negative

- Cần Technical Art setup, naming discipline và validation tooling.
- PSB/PSD và source binary tạo LFS/storage/merge cost.
- Human paint-over/rig/QA vẫn là workload đáng kể; AI không xóa bottleneck art direction.
- Unity native rig có thể kém Spine ở advanced deformation/mixing; cần spike thật.

## Rejected alternatives

### Prompt-to-final sprite sheet

Rejected vì temporal/pose/pivot drift, khó sửa, khó đổi costume và không kiểm soát gameplay contact frame.

### Video diffusion làm final animation

Rejected vì flicker, frame extraction/looping không deterministic và model/license chain phức tạp. Cho phép dùng như motion ideation reference.

### Spine ngay từ đầu

Rejected làm baseline vì tăng license/vendor/tooling trước khi native Unity được chứng minh là thiếu. Vẫn giữ challenger gate.

### Một custom local model cho mọi art

Rejected ở Phase 0 vì cần dataset rights, GPU/MLOps, model evaluation và license governance trước khi tạo giá trị production.

## Validation

Phase 0 art spike phải chứng minh:

- one character/two rigs;
- three costumes/two hairs/one accessory;
- idle/run/attack/hit/emote;
- import round-trip không mất reference;
- target Android performance/readability;
- provenance/disclosure report complete;
- cost/time/rework per accepted asset;
- native Unity vs Spine comparison trên cùng source.

## Rollback / change path

- Generation provider có thể đổi bằng allowlist revision; runtime/source contract không đổi.
- Nếu Spine thắng benchmark, tạo ADR superseding phần animation runtime, giữ provenance/brief/layer contracts.
- Nếu visual direction chuyển sang pure pixel, Aseprite branch có thể thành baseline qua ADR mới; không silently repurpose current HD source.
