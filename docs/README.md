# Làng Hóng — Engineering Documentation

## Agent entry point

- Bắt đầu tại [START_HERE.md](START_HERE.md).
- Current truth ngắn gọn: [status/CURRENT.md](status/CURRENT.md).
- Production objective/evidence ledger: [status/PRODUCTION_EVIDENCE.md](status/PRODUCTION_EVIDENCE.md).
- Luật chống phân mảnh/update: [DOCUMENTATION_GOVERNANCE.md](DOCUMENTATION_GOVERNANCE.md).
- Lịch sử material: [CHANGELOG.md](CHANGELOG.md).

## Nguồn sự thật

1. `AGENTS.md` — quy tắc bắt buộc cho mọi thay đổi.
2. `GAME_DESIGN_DOCUMENT.md` — quyết định sản phẩm và scope.
3. `docs/architecture/` — kiến trúc, authority, stack, chi phí và ADR.
4. `docs/product/` — phase phát triển và marketing.
5. `docs/features/` — feature spec sống cùng code.
6. `docs/templates/` — template bắt buộc.
7. [references/](../references/README.md) — research/ref; không tự động trở thành requirement.

## Điểm vào nhanh

- Kiến trúc tổng thể: [architecture/system-architecture.md](architecture/system-architecture.md)
- Cấu trúc repository/folder: [architecture/repository-and-folder-structure.md](architecture/repository-and-folder-structure.md)
- Các gói multiplayer/backend: [architecture/multiplayer-backend-options.md](architecture/multiplayer-backend-options.md)
- Database/persistence design: [architecture/database-and-persistence-design.md](architecture/database-and-persistence-design.md)
- Stack và trade-off: [architecture/tech-stack-and-tradeoffs.md](architecture/tech-stack-and-tradeoffs.md)
- Unity Editor adoption: [adr/ADR-0007-unity-6-5-supported-update-adoption.md](adr/ADR-0007-unity-6-5-supported-update-adoption.md)
- PlayFab managed meta decision: [adr/ADR-0008-playfab-managed-meta-backend.md](adr/ADR-0008-playfab-managed-meta-backend.md)
- Zone/scene/Addressables/server topology: [adr/ADR-0009-zone-scene-addressables-and-server-topology.md](adr/ADR-0009-zone-scene-addressables-and-server-topology.md)
- Quest/objective projection: [adr/ADR-0010-event-fed-quest-objective-projection.md](adr/ADR-0010-event-fed-quest-objective-projection.md)
- Narrative graph/outbox: [adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md](adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md)
- Home/Hometown/social-access topology: [adr/ADR-0012-instanced-home-neighborhood-and-social-access.md](adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)
- Pet lifecycle/follow authority: [adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md](adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md)
- Chance-based social activity/no-stake boundary: [adr/ADR-0014-no-stake-chance-based-social-activities.md](adr/ADR-0014-no-stake-chance-based-social-activities.md)
- Presentation tween/DOTween boundary: [adr/ADR-0015-presentation-tweening-boundary.md](adr/ADR-0015-presentation-tweening-boundary.md)
- Chi phí và scale: [architecture/cost-and-scaling.md](architecture/cost-and-scaling.md)
- Production readiness/release/operations: [architecture/production-readiness-and-delivery.md](architecture/production-readiness-and-delivery.md)
- Backend authority: [architecture/backend-authority.md](architecture/backend-authority.md)
- Networking/server: [architecture/networking-and-server.md](architecture/networking-and-server.md)
- Luật code/UI: [engineering/coding-and-ui-rules.md](engineering/coding-and-ui-rules.md)
- Hướng dẫn setup/test/build thủ công: [engineering/manual-setup-and-validation-guide.md](engineering/manual-setup-and-validation-guide.md)
- Codex CLI Lane A — platform/server/release: [engineering/agent-workstreams/codex-cli-lane-a-platform-server-release.md](engineering/agent-workstreams/codex-cli-lane-a-platform-server-release.md)
- Codex CLI Lane B — client/gameplay/content: [engineering/agent-workstreams/codex-cli-lane-b-client-gameplay-content.md](engineering/agent-workstreams/codex-cli-lane-b-client-gameplay-content.md)
- AI-assisted art/animation pipeline: [engineering/ai-assisted-2d-art-pipeline.md](engineering/ai-assisted-2d-art-pipeline.md)
- Phase 0 production asset catalog: [content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json](../content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json)
- Visual Style Bible: [product/visual-style-bible.md](product/visual-style-bible.md)
- World & Narrative Bible: [product/world-narrative-bible.md](product/world-narrative-bible.md)
- Vietnamese Localization & Voice Guide: [product/vietnamese-localization-and-voice-guide.md](product/vietnamese-localization-and-voice-guide.md)
- Combat skill/VFX feature spec: [features/combat/skill-and-vfx-system.md](features/combat/skill-and-vfx-system.md)
- Overworld movement/zone/day–night foundation: [features/world/overworld-foundation.md](features/world/overworld-foundation.md)
- Multi-channel chat/Kênh Làng/Loa Làng/emote: [features/social/chat-and-emotes.md](features/social/chat-and-emotes.md)
- Friends/Tri Kỷ/DM/invite/visit: [features/social/friendship-close-bond-visits-and-private-messaging.md](features/social/friendship-close-bond-visits-and-private-messaging.md)
- Social–Home end-to-end UX contract: [features/social/social-home-ux-orchestration.md](features/social/social-home-ux-orchestration.md)
- Personal home/decoration/interactive furniture: [features/housing/personal-home-and-interactive-furniture.md](features/housing/personal-home-and-interactive-furniture.md)
- Egg hatching/following pet companion: [features/companions/egg-hatching-and-following-pet.md](features/companions/egg-hatching-and-following-pet.md)
- Farm local vertical slice: [features/farming/local-farm-vertical-slice.md](features/farming/local-farm-vertical-slice.md)
- Fishing mastery prototype: [features/fishing/fishing-mastery-prototype.md](features/fishing/fishing-mastery-prototype.md)
- Solo PvE common-monster zone: [features/combat/solo-pve-common-monster-zone.md](features/combat/solo-pve-common-monster-zone.md)
- Quest/request objective system: [features/progression/quest-and-request-system.md](features/progression/quest-and-request-system.md)
- Dialogue/story runtime: [features/narrative/dialogue-and-story-runtime.md](features/narrative/dialogue-and-story-runtime.md)
- NPC interaction/quest presence: [features/narrative/npc-interaction-and-quest-presence.md](features/narrative/npc-interaction-and-quest-presence.md)
- Bài Hóng vertical slice: [features/card-game/bai-hong-vertical-slice.md](features/card-game/bai-hong-vertical-slice.md)
- Lô Tô Hội Làng social minigame: [features/social-activities/lo-to-hoi-lang.md](features/social-activities/lo-to-hoi-lang.md)
- Phase 0 prologue content pack: [content-source/narrative/phase0_prologue](../content-source/narrative/phase0_prologue/README.md)
- Common monster field guide: [content-source/narrative/common_monsters](../content-source/narrative/common_monsters/README.md)
- Stardew-inspired engagement research: [references/life-sim/stardew-inspired-engagement-research.md](../references/life-sim/stardew-inspired-engagement-research.md)
- Vietnam material-culture and content atlas: [references/culture/vietnam-material-culture-and-asset-system.md](../references/culture/vietnam-material-culture-and-asset-system.md)
- Vua Gió combat character kit: [features/combat/vua-gio-character-kit.md](features/combat/vua-gio-character-kit.md)
- Gió Vương combat character kit: [features/combat/gio-vuong-character-kit.md](features/combat/gio-vuong-character-kit.md)
- Gió Vương reusable full-sheet attack-expansion prompt: [content-source/characters/gio_vuong/prompts/motion-corrected-full-sheet-character-replacement-for-attack-expansion.md](../content-source/characters/gio_vuong/prompts/motion-corrected-full-sheet-character-replacement-for-attack-expansion.md)
- Machine-readable overworld style profile: [config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json](../config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json)
- 2D indie feel + Vietnamese translation research: [references/game-feel/2d-indie-feel-and-vietnamese-translation.md](../references/game-feel/2d-indie-feel-and-vietnamese-translation.md)
- Overworld pixel-inspired reference pack: [references/art-ai/style-packs/overworld-pixel-inspired-pack-001](../references/art-ai/style-packs/overworld-pixel-inspired-pack-001/README.md)
- Chef RPG video reference pack 002: [references/art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002](../references/art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md)
- Combat frame-step reference pack 001: [references/art-ai/combat-motion-packs/bleach-vs-naruto-itachi-EQLVj9Uf74Y-pack-001](../references/art-ai/combat-motion-packs/bleach-vs-naruto-itachi-EQLVj9Uf74Y-pack-001/README.md)
- Pixel VFX reference pack 001: [references/art-ai/vfx-reference-packs/user-supplied-pixel-vfx-sheets-pack-001](../references/art-ai/vfx-reference-packs/user-supplied-pixel-vfx-sheets-pack-001/README.md)
- Motion Reference Library batch 011: [references/art-ai/motion-library/user-batch-011](../references/art-ai/motion-library/user-batch-011/README.md)
- Motion Reference Library batch 012: [references/art-ai/motion-library/user-batch-012](../references/art-ai/motion-library/user-batch-012/README.md)
- Motion Reference Library batch 013: [references/art-ai/motion-library/user-batch-013](../references/art-ai/motion-library/user-batch-013/README.md)
- Motion Reference Library batch 014: [references/art-ai/motion-library/user-batch-014](../references/art-ai/motion-library/user-batch-014/README.md)
- Motion Reference Library batch 015: [references/art-ai/motion-library/user-batch-015](../references/art-ai/motion-library/user-batch-015/README.md)
- Prop Reference Packs: [references/art-ai/prop-reference-packs](../references/art-ai/prop-reference-packs/README.md)
- Phase 0 character brief: [content-source/characters/phase0_villager/brief](../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json)
- Art benchmark scorecard: [templates/art-pipeline-benchmark-scorecard.md](templates/art-pipeline-benchmark-scorecard.md)
- Definition of Done: [engineering/definition-of-done.md](engineering/definition-of-done.md)
- Production master plan: [product/production-master-plan.md](product/production-master-plan.md)
- CHƯA LÀM — Social, Chat, Nhà riêng, Trang trí, Pet và Minigame: [product/social-home-companion-not-implemented-backlog.md](product/social-home-companion-not-implemented-backlog.md)
- Phase và marketing: [product/phases-and-marketing.md](product/phases-and-marketing.md)
- Cấu trúc Google Docs tabs: [product/google-doc-tabs-structure.md](product/google-doc-tabs-structure.md)
- ADR index: [adr/README.md](adr/README.md)
- Feature specs: [features/README.md](features/README.md)
- BleachVsNaruto combat/VFX clean-room review: [references/project-reviews/bleach-vs-naruto-combat-vfx-review.md](../references/project-reviews/bleach-vs-naruto-combat-vfx-review.md)
- Templates: [templates/README.md](templates/README.md)
- Reference index: [references/README.md](../references/README.md)

## Quy tắc cập nhật

- Requirement đổi: cập nhật GDD/feature spec trước hoặc cùng code.
- Boundary/vendor/protocol đổi: thêm ADR.
- API/save/config đổi: ghi version + migration/compatibility.
- Tài liệu kiến trúc/chi phí phải có status, owner hoặc ngày xem lại phù hợp trước khi quyết định production.
- Mọi task material phải làm mandatory closeout trong `AGENTS.md` và chạy `tools/validation/validate-docs.ps1`.
- Một fact chỉ có một canonical owner; file khác dùng link/summary.

## Trạng thái hiện tại

Workspace đang ở pre-production/Phase 0 foundation. Xem trạng thái runtime/scaffold chính xác trong [CURRENT.md](status/CURRENT.md); package/vendor chưa qua spike vẫn giữ trạng thái Proposed.
