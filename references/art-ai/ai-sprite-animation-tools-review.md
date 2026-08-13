# Research — AI sprite, 2D character và animation toolchain

**Loại tài liệu:** research/reference, không phải source of truth  
**Ngày kiểm tra:** 2026-08-08  
**Phạm vi:** công cụ tạo/biên tập sprite 2D bằng AI, animation, round-trip vào Unity và rủi ro license/provenance  
**Canonical decision:** [ADR-0006](../../docs/adr/ADR-0006-ai-assisted-2d-art-pipeline.md)  
**Canonical workflow:** [AI-assisted 2D art pipeline](../../docs/engineering/ai-assisted-2d-art-pipeline.md)

## 1. Câu hỏi nghiên cứu

1. Công cụ nào giúp tạo character sheet/sprite nhất quán thay vì chỉ tạo một ảnh đẹp?
2. Công cụ nào phù hợp cho hai visual rig của Làng Hóng: combat side-view và overworld 3/4 top-down?
3. Animation nên là frame-by-frame, skeletal hay hybrid?
4. Làm sao giữ khả năng đổi trang phục/tóc/phụ kiện mà không nhân số animation theo cấp số nhân?
5. Làm sao ship asset có AI assistance mà vẫn truy được nguồn, điều khoản và người phê duyệt?

## 2. Kết luận ngắn

- Không có công cụ AI nào hiện tại thay thế được pipeline production trọn vẹn từ prompt đến bộ animation chiến đấu nhất quán.
- AI hữu ích nhất ở concept, silhouette, material, trang phục, expression và biến thể có reference; final geometry/layer/pivot/rig cần người kiểm tra.
- Baseline phù hợp nhất cho Làng Hóng là `layered PSB/PSD -> Unity PSD Importer -> Unity 2D Animation -> Sprite Library/Resolver`.
- Aseprite là nhánh tốt cho sprite pixel thật, icon, VFX, tile và animation frame ngắn; không nên ép visual HD painterly thành pixel chỉ vì tool thuận tiện.
- PixelLab đáng spike cho pixel asset, rotations/outfit transfer và prototype; không phải baseline cho toàn bộ character art.
- Spine là challenger mạnh khi Unity native rig không đạt về mesh deformation, mixing hoặc tooling artist; chi phí seat/runtime license và vendor lock-in phải được đo trước.
- Video diffusion/AnimateDiff không phải nguồn final sprite: consistency, flicker, frame timing và quyền của model checkpoint không đủ an toàn cho pipeline chính.
- Mọi output AI phải có `AssetProvenance` manifest. Tên dịch vụ không đủ; cần model/version, loại license, input ownership, prompt/workflow hash và human approval.

## 3. Ma trận công cụ

| Công cụ | Vai trò hợp lý | Điểm mạnh | Giới hạn/rủi ro | Kết luận cho Làng Hóng |
|---|---|---|---|---|
| OpenAI GPT Image 2 | concept, edit có nhiều reference, outfit/expression variants | image input fidelity, edit, nền trong suốt, API | output vẫn phải QA; không tự tạo rig/animation production | **Primary candidate** cho concept/variant có kiểm soát |
| Agent Sprite Forge `generate2dsprite` | orchestration và hậu xử lý sprite sheet quanh image generator | action-per-sheet, anchor template, shared scale profile, chroma cleanup, frame extraction và QC metadata; MIT code | không tạo layered PSB/semantic slots; license code không cấp quyền cho output model; QC hình học không sửa anatomy/identity drift | **First internal workflow spike**, dùng trước human paint-over/layering và Unity rig, không phải production baseline |
| Adobe Firefly | concept/texture/variant với posture pháp lý thận trọng | Adobe công bố model production được train trên licensed/public-domain content; non-beta output dùng thương mại | vẫn không bảo đảm độc quyền; workflow/team cost | **Approved alternative** cho asset cần risk posture bảo thủ |
| Scenario | custom style model, batch/API, game asset workflow | custom models, team workflow, API, batch, commercial use ở paid plan | self-serve terms có thể cho phép dùng content cải thiện service; không bảo đảm uniqueness/non-infringement | **Challenger** khi volume tăng; cần legal/data review trước upload IP nhạy cảm |
| ComfyUI | pipeline local, reproducible node graph | offline, workflow JSON, ControlNet/IP-Adapter/LoRA, seed reproducibility | license của code khác license của model/LoRA; vận hành GPU/MLOps; checkpoint cộng đồng rủi ro | **R&D only** đến khi có allowlist model/license và provenance automation |
| Stable Diffusion 3.5 | model local/API cho concept/variation | Community License cho tổ chức dưới ngưỡng doanh thu công bố; ControlNet ecosystem | phải theo dõi điều kiện doanh thu và derivative model; cần QA/style training | **Allowlist candidate**, không mặc định cho final art |
| FLUX | image generation/editing local/API | repo inference tốt, API thương mại; một số model nhanh Apache-2.0 | nhiều `[dev]` weight là non-commercial nếu chưa mua license; code Apache không làm weight thành commercial | **Chỉ dùng model/API có license ghi rõ** |
| PixelLab | pixel character/item/tile/VFX prototype | transparent background, palette, skeleton animation, rotations, outfit transfer, API | thiên về pixel art; per-call cost; visual HD painterly có thể lệch style | **Narrow spike** cho icon/VFX/pixel branch |
| Aseprite | author/cleanup/export pixel animation | timeline/tag/layer, CLI xuất sheet+JSON, Unity importer | không phải AI; tối ưu cho pixel, không cho painterly mesh rig | **Approved** cho pixel/tile/VFX và frame-by-frame ngắn |
| Krita | paint/cleanup/frame animation miễn phí | layered source, onion skin/timeline, Python, PNG sequence; open-source | frame animation dài tốn RAM; PSB round-trip cần test | **Approved DCC** cho paint/cleanup và frame sequence |
| Photoshop/PSB | layered production source | PSB/PSD ecosystem, Unity PSD Importer path tốt | subscription; binary merge conflict | **Approved DCC** nếu artist đã dùng |
| Unity PSD Importer + 2D Animation | import, rig, deformation, skin swap | native Unity, Sprite Library/Resolver, shared skeleton, no extra runtime vendor | cần discipline layer/naming/weights; advanced mesh mixing kém Spine ở vài case | **Production baseline** |
| Unity 2D Aseprite Importer | round-trip `.aseprite`/`.ase` | tạo sprite/clip/tilemap từ source và cập nhật lại | package/version compatibility phải pin; phù hợp pixel hơn painterly | **Approved branch** cho Aseprite source |
| Spine | skeletal animation challenger | mature runtime, mixing/deformation/tooling chuyên dụng | editor/runtime license; source format/vendor dependency; mỗi người dùng editor cần license phù hợp | **Challenger**, chỉ chọn sau benchmark |
| AnimateDiff/video diffusion | mood clip, motion ideation | tạo motion concept nhanh | repo tự nêu flicker/style alignment limit; output khó cắt thành deterministic sprite | **Không dùng cho final gameplay sprite** |

## 4. Nguồn chính chủ và bằng chứng

### 4.1 Unity production path

- Unity PSD Importer nhập PSD/PSB và duy trì sprite rect/rig workflow: <https://docs.unity3d.com/ja/Packages/com.unity.2d.psdimporter%4012.0/index.html>
- Unity 2D Animation mô tả cách chuẩn bị layered artwork, skinning và import từ PSD: <https://docs.unity3d.com/ja/Packages/com.unity.2d.animation%4013.0/manual/ex-psd-importer.html>
- Sprite Library hỗ trợ đổi part/full skin/runtime override trên cùng animation/skeleton: <https://docs.unity3d.com/kr/Packages/com.unity.2d.animation%4013.0/manual/ex-runtime-swap.html>
- Unity 6.3 2D art e-book liệt kê 2D Animation, Aseprite Importer và PSD Importer trong Universal 2D workflow: <https://cdn.bfldr.com/S5BC9Y64/at/w3gts7mvwqptm8wfssrhbnp/2D_game_art_animation_lighting_Unity_63LTS_final.pdf>

### 4.2 Generation/editing services

- GPT Image 2 official model page: <https://developers.openai.com/api/docs/models/gpt-image-2>
- Adobe Firefly FAQ về commercial use và nguồn training của model production: <https://helpx.adobe.com/in/firefly/web/get-started/learn-the-basics/adobe-firefly-faq.html>
- Scenario terms: ownership/commercial rights, user responsibility, no uniqueness guarantee và data-use conditions: <https://www.scenario.com/terms-and-conditions>
- Scenario pricing: commercial license nằm ở paid plans: <https://www.scenario.com/pricing>
- PixelLab API: generation, palette, animation, rotations, outfit transfer và call cost: <https://api.pixellab.ai/v2/docs>

### 4.3 Local/open workflow

- Agent Sprite Forge official repository, pinned internal-spike revision `64fd0b57d3f2ae117ef0a95e4c2decc25b4c9dd2`: <https://github.com/0x0funky/agent-sprite-forge/tree/64fd0b57d3f2ae117ef0a95e4c2decc25b4c9dd2>
- ComfyUI official repository: workflow graph/JSON, offline, ControlNet/LoRA/inpainting: <https://github.com/comfy-org/comfyui>
- ControlNet official implementation: <https://github.com/lllyasviel/controlnet>
- IP-Adapter official implementation: <https://github.com/tencent-ailab/IP-Adapter>
- Stability AI current licensing: Community License conditions and revenue threshold: <https://stability.ai/license>
- FLUX official repository distinguishes Apache `[schnell]` from non-commercial `[dev]` weights: <https://github.com/black-forest-labs/flux>
- AnimateDiff official repository and limitations: <https://github.com/guoyww/AnimateDiff>

### 4.4 Authoring/animation tools

- Aseprite CLI can batch-export layers/tags/sheets and JSON metadata: <https://www.aseprite.org/docs/cli/>
- Aseprite source file preserves layers, frames, palette, tags và slices: <https://www.aseprite.org/docs/files/>
- Krita frame-by-frame animation workflow: <https://docs.krita.org/en/user_manual/animation.html>
- Krita exports image sequences before video encoding: <https://docs.krita.org/en/reference_manual/render_animation.html>
- Spine Unity runtime và license requirement: <https://us.esotericsoftware.com/spine-unity>
- Spine Runtimes License Agreement: <https://esotericsoftware.com/licenses/Spine-Runtimes-License-Agreement.pdf>

### 4.5 Store disclosure

- Steam Content Survey yêu cầu khai báo pre-generated AI content ship trong game; live-generated AI còn cần guardrail description: <https://partner.steamgames.com/doc/gettingstarted/contentsurvey?language=english>

## 5. Repo/repository học được gì

| Repo | Học được | Không được suy diễn |
|---|---|---|
| `0x0funky/agent-sprite-forge` | action sheet tách riêng, character anchor template, shared scale profile và deterministic frame/QC export giảm lỗi layout/pivot | MIT của script làm image output có quyền thương mại, hoặc postprocess tự sửa được anatomy/identity/temporal drift |
| `comfy-org/ComfyUI` | workflow graph có thể version, queue/batch, custom node | model bất kỳ chạy trong ComfyUI đều có quyền thương mại |
| `lllyasviel/ControlNet` | structural conditioning giúp khóa pose/edge/depth | output tự động có anatomy/silhouette đúng |
| `tencent-ailab/IP-Adapter` | reference image conditioning có thể kết hợp ControlNet | reference fidelity đồng nghĩa quyền dùng reference |
| `black-forest-labs/flux` | code và model weight có thể có license khác nhau | repo Apache-2.0 làm mọi FLUX weight thương mại được |
| `Stability-AI/sd3.5` | reference inference và ControlNet path | code MIT làm model weight không cần Community/Enterprise License |
| `guoyww/AnimateDiff` | motion module/video ideation | video generated là bộ sprite deterministic, không flicker |
| `pixellab-code/pixellab-js` | API client pattern cho batch generation | package SDK giải quyết art direction/provenance |

## 6. Rủi ro phải khóa bằng quy trình

### 6.1 Consistency

- Pose khác nhau làm accessory không khớp skeleton.
- Silhouette và facial proportion drift giữa hai rig.
- Tỷ lệ pixel/brush/noise khác nhau giữa batch.
- AI tạo chi tiết đẹp ở 1024 px nhưng biến mất hoặc nhòe ở gameplay size.

**Control:** locked mannequin, pose sheet, camera/grid/pivot template, limited palette/material sheet, image-to-image reference, human paint-over và QA ở target resolution.

### 6.2 Quyền và provenance

- Quyền của input reference không tự sinh ra chỉ vì output mới.
- Terms có thể khác theo free/paid/enterprise plan.
- License code, base model, LoRA, embedding và output service là các lớp riêng.
- Model/checkpoint cộng đồng có thể thiếu chain-of-title.
- Store disclosure là nghĩa vụ riêng, không được giải quyết chỉ bằng việc “asset đã chỉnh tay”.

**Control:** license allowlist, không upload IP nhạy cảm vào service chưa duyệt, provenance manifest, lưu terms snapshot/date, human approver và release disclosure checklist.

### 6.3 Animation

- AI frame-by-frame tạo temporal drift.
- Auto-inbetween không hiểu anticipation, hit-stop và gameplay timing.
- Video generation không bảo toàn pivot/hitbox/contact point.

**Control:** animation event/timing authored trên deterministic rig hoặc key poses; hitbox từ simulation data, không từ hình/Animator event; AI chỉ dùng để tìm pose/motion reference.

## 7. Spike đề xuất

Thực hiện trên cùng một character brief, không benchmark bằng các prompt khác nhau:

- Brief thực thi: [Phase 0 villager benchmark brief](../../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json).
- Cách đo/chốt evidence: [art pipeline benchmark scorecard](../../docs/templates/art-pipeline-benchmark-scorecard.md).
- Tool chỉ được chạy khi status cho phép trong [AI art tool allowlist](../../config/art/ai-art-tool-allowlist.json).

1. Hai view: side combat và 3/4 overworld.
2. Ba costume; hai tóc; một phụ kiện che một phần cơ thể.
3. Animation: idle, run, basic attack, hit, emote.
4. Tool lanes:
   - **First lane:** GPT Image 2 + Agent Sprite Forge `generate2dsprite` postprocess/QC + layered paint-over + Unity native rig;
   - GPT Image 2 trực tiếp + layered paint-over + Unity native rig làm control lane để đo overhead/benefit của workflow framework;
   - Scenario custom style + Unity native rig;
   - PixelLab/Aseprite cho pixel branch;
   - Spine challenger dùng cùng layered source.
5. Đo:
   - phút artist đến first usable;
   - phút cho một variant/correction;
   - tỷ lệ frame/part phải vẽ lại;
   - artifact ở gameplay size;
   - runtime draw calls/CPU/memory;
   - source round-trip và merge conflict;
   - license/provenance completeness;
   - chi phí mỗi accepted asset, không phải mỗi generated image.

## 8. Điều không khuyến nghị

- Không train LoRA trên art không chứng minh được quyền.
- Không dùng prompt có tên artist còn sống như một substitute cho style bible.
- Không ship raw generation chưa paint-over/QA.
- Không lưu prompt/asset input chỉ trong lịch sử chat hoặc account cá nhân.
- Không chọn tool vì một demo đẹp; benchmark bằng cùng brief và acceptance gate.
- Không coi `free`, `open source` hoặc `open weights` là đồng nghĩa với quyền thương mại cho mọi thành phần.
