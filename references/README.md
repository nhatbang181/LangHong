# Reference Index

Các tài liệu trong `references/` là bằng chứng, nghiên cứu hoặc review bên ngoài. Chúng **không tự động trở thành requirement, architecture decision hay source of truth**.

Muốn đưa một kết luận từ reference vào dự án phải cập nhật đúng canonical owner:

- product intent/scope: `GAME_DESIGN_DOCUMENT.md`;
- architecture/vendor/protocol: architecture document + ADR;
- feature behavior: feature spec;
- workflow rule: `AGENTS.md` hoặc documentation governance.

## Nhóm reference

- `fishing/` — research, review và design reference cho câu cá.
- `social/` — reference cho social world/community.
- [social/social-world-spec.md](social/social-world-spec.md) — Play Together/Palia/Sky official-source comparison, party/chat/shard research và clean-room translation cho Hometown, home visit, friends/DM/Tri Kỷ.
- [life-sim/stardew-inspired-engagement-research.md](life-sim/stardew-inspired-engagement-research.md) — tổng hợp cơ chế engagement life-sim và cách áp dụng inspired, không sao chép.
- [game-feel/2d-indie-feel-and-vietnamese-translation.md](game-feel/2d-indie-feel-and-vietnamese-translation.md) — ma trận Balatro/Hades/Stardew Valley/Play Together/Avatar/Chef RPG thành nguyên lý feel/UI/combat/social và cách dịch clean-room sang Làng Hóng Việt hóa.
- [culture/vietnam-material-culture-and-asset-system.md](culture/vietnam-material-culture-and-asset-system.md) — Vietnam content atlas/source map cho regional maps, địa hình–mặt nước, nhà, cây/nông sản, cá/thủy sinh, con vật, trang phục, gia dụng–nghề–chợ, xe/ghe, NPC/story/quest candidate và regional/era/conservation/sensitivity gate; launch khóa xóm kênh nước ngọt–miệt vườn phù sa Nam Bộ `1998–2010`.
- [art-ai/ai-sprite-animation-tools-review.md](art-ai/ai-sprite-animation-tools-review.md) — research tool/repo/license cho AI-assisted 2D art và animation.
- [art-ai/style-packs/overworld-pixel-inspired-pack-001/](art-ai/style-packs/overworld-pixel-inspired-pack-001/README.md) — bộ visual reference người dùng chọn cho overworld pixel-inspired; rights pending, chỉ phân tích thuộc tính thị giác.
- [art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/](art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md) — 60 frame từ sáu burst 1 fps xuyên video Chef RPG; dùng phân tích camera, nhân vật, environment, lighting, portrait/UI; rights pending.
- [art-ai/vfx-reference-packs/user-supplied-pixel-vfx-sheets-pack-001/](art-ai/vfx-reference-packs/user-supplied-pixel-vfx-sheets-pack-001/README.md) — 8 sheet pixel VFX người dùng cung cấp: elemental/projectile/impact/aura/status/teleport/summon/weapon breakdown; nguồn/license chưa xác minh, chỉ phân tích nội bộ và không dùng conditioning/runtime.
- [art-ai/motion-library/user-batch-011/](art-ai/motion-library/user-batch-011/README.md) — 10 file intake gồm humanoid combat/traversal/utility và animal front/back/side locomotion; giữ đủ mọi file dù catalog nhận ra 8 duplicate entry và 2 hash canonical mới, nguồn/license chưa xác minh nên chỉ dùng analysis.
- [art-ai/motion-library/user-batch-012/](art-ai/motion-library/user-batch-012/README.md) — 18 complete enemy/creature action preview gồm attack, special, hurt, death, idle và locomotion cho aquatic, arthropod, bird, quadruped, serpent, flying và humanoid families; nguồn/license chưa xác minh nên chỉ dùng analysis.
- [art-ai/motion-library/user-batch-013/](art-ai/motion-library/user-batch-013/README.md) — 8 motion sheet được chia riêng thành humanoid combat và animal directional action families; một duplicate vẫn được giữ để bảo toàn intake.
- [art-ai/motion-library/user-batch-014/](art-ai/motion-library/user-batch-014/README.md) — 3 slime sheet: locomotion/reaction/death và elemental attack mechanics; một exact duplicate vẫn được giữ vật lý.
- [art-ai/motion-library/user-batch-015/](art-ai/motion-library/user-batch-015/README.md) — 8 directional swordsman, rock-golem và elemental-slime sheet; body motion và detached combat FX được phân loại riêng cho production.
- [art-ai/prop-reference-packs/](art-ai/prop-reference-packs/README.md) — static environment/map props tách khỏi motion/VFX; pack đầu tiên chứa foliage/shrub material và size variants.
- [project-reviews/bo-lac-dau-phong-architecture-review.md](project-reviews/bo-lac-dau-phong-architecture-review.md) — review read-only client multiplayer và backend của dự án Bo Lac Dau Phong.
- [project-reviews/bleach-vs-naruto-combat-vfx-review.md](project-reviews/bleach-vs-naruto-combat-vfx-review.md) — review clean-room input/action/hit/projectile/effect patterns; repo GPL-3.0 và anime assets không phải nguồn để sao chép.
