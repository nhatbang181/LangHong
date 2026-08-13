# START HERE — Agent Context Map

**Mục đích:** giúp người và agent lấy đúng context trong 5–10 phút mà không đọc toàn repo.  
**Luật:** đọc `AGENTS.md` trước file này; sau đó đọc `status/CURRENT.md`.

## 1. Context tối thiểu cho mọi task

1. [AGENTS.md](../AGENTS.md) — rule bắt buộc.
2. [CURRENT.md](status/CURRENT.md) — trạng thái hiện tại, decision/gate còn mở.
3. [PRODUCTION_EVIDENCE.md](status/PRODUCTION_EVIDENCE.md) nếu task hỏi mức độ hoàn thành, proof hoặc next production gate.
4. Chọn đúng đường đọc ở mục 3 bên dưới.
5. Khi xong, làm checklist trong [DOCUMENTATION_GOVERNANCE.md](DOCUMENTATION_GOVERNANCE.md).

Không đọc toàn bộ `references/` “cho chắc”. Research chỉ là bằng chứng; requirement thật nằm ở GDD/spec/ADR.

## 2. Source-of-truth map

| Câu hỏi | Canonical owner | Không được dùng thay thế |
|---|---|---|
| Game là gì, scope/loop/phase nào? | [GAME_DESIGN_DOCUMENT.md](../GAME_DESIGN_DOCUMENT.md) | research, chat transcript |
| Art style/camera/tỷ lệ/lighting/animation presentation? | [Visual Style Bible](product/visual-style-bible.md) + GDD §15 | reference pack hoặc prompt đơn lẻ |
| Tiếng Việt, key/variable localization, giọng map/NPC và humor? | [Vietnamese Localization & Voice Guide](product/vietnamese-localization-and-voice-guide.md) + NPC voice intent trong [World & Narrative Bible](product/world-narrative-bible.md) | hard-coded text, prompt hoặc bảng từ địa phương rời |
| Luật code/authority/UI/docs? | [AGENTS.md](../AGENTS.md) | comment rải trong code |
| Kiến trúc hiện hành? | [architecture/README.md](architecture/README.md) + ADR Accepted | GDD summary, vendor tutorial |
| Stack/folder/BE/DB options? | `docs/architecture/` options papers | bảng copy trong nhiều file |
| Quyết định khó đảo ngược? | [adr/](adr/) | “team đã nói miệng” |
| Một feature phải làm gì? | `docs/features/<module>/<feature>.md` | UI prefab, task description cũ |
| Module sở hữu gì? | module `README.md` theo template | tên folder/class |
| Đang làm phase nào, next gate gì? | [CURRENT.md](status/CURRENT.md) | roadmap cũ, changelog |
| Mục tiêu production đã có proof đến đâu? | [PRODUCTION_EVIDENCE.md](status/PRODUCTION_EVIDENCE.md) | số lượng file hoặc mô tả “đã setup” chung chung |
| Lịch sử đã thay đổi gì? | [CHANGELOG.md](CHANGELOG.md) | CURRENT hoặc Git message đơn lẻ |
| Reference/review ngoài? | `references/` | requirement nếu chưa được promote |

## 3. Đường đọc theo loại task

### Gameplay/feature

1. GDD section liên quan.
2. Feature spec trong `docs/features/`.
   - Combat behavior/skill/VFX: [skill-and-vfx-system.md](features/combat/skill-and-vfx-system.md).
   - Vua Gió character-specific moveset/art plan: [vua-gio-character-kit.md](features/combat/vua-gio-character-kit.md).
   - Realtime workload/network evidence: [realtime-1v1-vertical-slice.md](features/combat/realtime-1v1-vertical-slice.md).
   - Farm proof/state machine: [local-farm-vertical-slice.md](features/farming/local-farm-vertical-slice.md).
   - Fishing Kéo–Nhả: [fishing-mastery-prototype.md](features/fishing/fishing-mastery-prototype.md).
   - Quest/request progress: [quest-and-request-system.md](features/progression/quest-and-request-system.md) + [ADR-0010](adr/ADR-0010-event-fed-quest-objective-projection.md).
   - Lore/NPC/thoại/story: [World & Narrative Bible](product/world-narrative-bible.md) → [Vietnamese Localization & Voice Guide](product/vietnamese-localization-and-voice-guide.md) khi viết key/câu/xưng hô/humor/giọng map → [dialogue-and-story-runtime.md](features/narrative/dialogue-and-story-runtime.md) → [ADR-0011](adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md) → content pack được spec link.
   - NPC interaction/quest marker/RPG feel: [npc-interaction-and-quest-presence.md](features/narrative/npc-interaction-and-quest-presence.md).
   - PvE quái thường: [solo-pve-common-monster-zone.md](features/combat/solo-pve-common-monster-zone.md) → [common monster field guide](../content-source/narrative/common_monsters/README.md).
   - Bài Hóng: [bai-hong-vertical-slice.md](features/card-game/bai-hong-vertical-slice.md).
   - Lô Tô Hội Làng/chance-based social activity: [lo-to-hoi-lang.md](features/social-activities/lo-to-hoi-lang.md) → [ADR-0014](adr/ADR-0014-no-stake-chance-based-social-activities.md); không dùng “lô đề/xổ số” chat transcript làm requirement.
   - Friends/unfriend/block/DM/Tri Kỷ/invite/visit: [friendship-close-bond-visits-and-private-messaging.md](features/social/friendship-close-bond-visits-and-private-messaging.md) → [ADR-0012](adr/ADR-0012-instanced-home-neighborhood-and-social-access.md).
   - Nhà riêng/trang trí/đồ tương tác/Hometown: [personal-home-and-interactive-furniture.md](features/housing/personal-home-and-interactive-furniture.md) → [ADR-0012](adr/ADR-0012-instanced-home-neighborhood-and-social-access.md).
   - UX xuyên Friends/DM/invite/Home/editor/furniture: [social-home-ux-orchestration.md](features/social/social-home-ux-orchestration.md); file này sở hữu IA/action/feedback/error/notification, không sở hữu business rule.
   - Chat Khu/Party/Room/DM/Kênh Làng/Loa Làng: [chat-and-emotes.md](features/social/chat-and-emotes.md); implementation status nằm trong spec + CURRENT, provider/retention chỉ chọn sau gate.
   - Pet từ trứng/nở/đi theo: [egg-hatching-and-following-pet.md](features/companions/egg-hatching-and-following-pet.md) → [ADR-0013](adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md).
3. Module README.
4. ADR được feature spec link.
5. Definition of Done.

### Networking/dedicated server

1. [system-architecture.md](architecture/system-architecture.md)
2. [networking-and-server.md](architecture/networking-and-server.md)
3. [multiplayer-backend-options.md](architecture/multiplayer-backend-options.md)
4. [backend-authority.md](architecture/backend-authority.md)
5. ADR-0002/0008 và test gate.

### Backend/database/economy

1. [backend-authority.md](architecture/backend-authority.md)
2. [database-and-persistence-design.md](architecture/database-and-persistence-design.md)
3. [cost-and-scaling.md](architecture/cost-and-scaling.md)
4. ADR-0008 và feature spec economy/farm liên quan.

### Unity structure/code/UI

1. [repository-and-folder-structure.md](architecture/repository-and-folder-structure.md)
2. [module-boundaries.md](architecture/module-boundaries.md)
3. [coding-and-ui-rules.md](engineering/coding-and-ui-rules.md)
4. [manual-setup-and-validation-guide.md](engineering/manual-setup-and-validation-guide.md) nếu task liên quan setup, compile, test hoặc build.
5. Với movement/scene/Addressables/day–night: [Overworld foundation](features/world/overworld-foundation.md) + [ADR-0009](adr/ADR-0009-zone-scene-addressables-and-server-topology.md).
6. Với chat/emote/Kênh Làng/Loa Làng: [Chat đa kênh, Loa Làng và emote](features/social/chat-and-emotes.md); chỉ đọc provider research khi task chọn vendor/cost/privacy.
7. Với friend graph, DM, home invite/visit, Tri Kỷ hoặc Hometown: [Social relationship spec](features/social/friendship-close-bond-visits-and-private-messaging.md) + [Housing spec](features/housing/personal-home-and-interactive-furniture.md) + [Social–Home UX orchestration](features/social/social-home-ux-orchestration.md) + [ADR-0012](adr/ADR-0012-instanced-home-neighborhood-and-social-access.md).
8. ADR-0001/0004/0005/0007.

### Art/content/AI animation

1. GDD art direction và hai visual rig.
2. [Visual Style Bible](product/visual-style-bible.md) cho camera, tỷ lệ, lighting, environment, identity và animation presentation.
3. [ai-assisted-2d-art-pipeline.md](engineering/ai-assisted-2d-art-pipeline.md)
   - Combat skill/VFX generation: [§13](engineering/ai-assisted-2d-art-pipeline.md#13-combat-skillvfx-generation-pipeline), sau khi gameplay timeline trong [feature spec](features/combat/skill-and-vfx-system.md) đã có.
4. Khi chọn hoặc tạo world/costume/crop/fish/UI asset, tra [Phase 0 production catalog](../content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json) trước; dùng stable ID/set/batch đã có, rồi scaffold brief bằng `tools/content-pipeline/new-art-asset-workspace.ps1`. Catalog là queue `runtimeEligible=false`, không thay brief/provenance.
5. [Phase 0 character brief](../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json), [non-character/costume AssetBrief schema](../config/schemas/art-asset-brief.schema.json) + [benchmark scorecard](templates/art-pipeline-benchmark-scorecard.md) khi thực hiện art spike.
6. [ADR-0006](adr/ADR-0006-ai-assisted-2d-art-pipeline.md)
7. Chỉ đọc [tool research](../references/art-ai/ai-sprite-animation-tools-review.md) khi đánh giá vendor/model/license.
8. Chỉ đọc [overworld pixel-inspired reference pack 001](../references/art-ai/style-packs/overworld-pixel-inspired-pack-001/README.md) khi định nghĩa style profile/benchmark; pack đang rights pending và không được dùng làm conditioning input.
9. Đọc [Chef RPG video reference pack 002](../references/art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md) khi cần evidence theo thời gian về lighting, traversal, portrait/UI và biome variation; pack cũng rights pending và không được dùng làm conditioning input.
10. Chỉ đọc [pixel VFX reference pack 001](../references/art-ai/vfx-reference-packs/user-supplied-pixel-vfx-sheets-pack-001/README.md) khi cần phân tích vòng đời/silhouette/origin/layering của elemental, projectile, impact, aura/status, teleport hoặc summon VFX; nguồn/license chưa xác minh nên chỉ dùng analysis, không conditioning/runtime.
11. Query [Motion Reference Library](../references/art-ai/motion-library/catalog/README.md) thay vì quét toàn bộ sheet khi cần pose/mechanic; batch mới phải chia subfolder theo asset family như humanoid combat, animal directional hoặc creature action. [User batch 013](../references/art-ai/motion-library/user-batch-013/README.md) là ví dụ taxonomy hiện hành.
12. Static environment/map props phải tra ở [Prop Reference Packs](../references/art-ai/prop-reference-packs/README.md), không đưa vào Motion Library hoặc VFX packs. Mọi pack user-supplied chưa rõ nguồn/license chỉ dùng analysis, không conditioning/runtime.
13. Chỉ đọc [2D indie feel + Vietnamese translation research](../references/game-feel/2d-indie-feel-and-vietnamese-translation.md) khi cần quyết định feel/UI/combat/social influence hoặc kiểm tra output có đang clone reference; requirement đã promote vẫn thuộc GDD/Visual Style Bible/spec.
14. Đọc [Vietnam material-culture and content atlas](../references/culture/vietnam-material-culture-and-asset-system.md) khi làm terrain, nhà/công trình, cây/trái/crop, cá/thủy sinh, con vật, costume, household, sinh kế/chợ, phương tiện, NPC/quest candidate, signage hoặc regional/era review. Đây là evidence/taxonomy/idea pool; requirement production vẫn thuộc GDD/Visual Style Bible/World Bible/pipeline/spec.

### Release/production/operations

1. [production-readiness-and-delivery.md](architecture/production-readiness-and-delivery.md)
2. [production-master-plan.md](product/production-master-plan.md)
3. Authority/database/network docs theo deployable bị thay đổi.
4. CURRENT cho gate/blocker/environment hiện tại.
5. Nếu chạy hai Codex CLI song song, đọc [Lane A platform/server/release](engineering/agent-workstreams/codex-cli-lane-a-platform-server-release.md) và [Lane B client/gameplay/content](engineering/agent-workstreams/codex-cli-lane-b-client-gameplay-content.md); hai file chỉ là execution brief, requirement vẫn thuộc spec/ADR được link.

### Product/marketing/Google Docs

1. GDD.
2. [phases-and-marketing.md](product/phases-and-marketing.md)
3. Với trạng thái/thứ tự **chưa làm** của Social/Chat/Home/Pet/Social Minigame: [social-home-companion-not-implemented-backlog.md](product/social-home-companion-not-implemented-backlog.md); behavior vẫn đọc owner specs được file này link.
4. [google-doc-tabs-structure.md](product/google-doc-tabs-structure.md)
5. CURRENT mirror status.

## 4. Decision precedence

Khi hai file xung đột:

1. User instruction hiện tại.
2. `AGENTS.md` về workflow/rule.
3. ADR `Accepted` mới nhất cho kiến trúc.
4. Feature spec được duyệt cho hành vi cụ thể.
5. GDD cho product intent/scope.
6. Options paper/architecture `Proposed`.
7. Research/reference.

Không tự “merge hai phiên bản”. Ghi conflict vào CURRENT, sửa canonical owner hoặc mở ADR.

## 5. Agent pre-flight

- [ ] Đã đọc AGENTS + CURRENT.
- [ ] Xác định task thuộc phase hiện tại/foundation được phép.
- [ ] Xác định canonical doc và module owner.
- [ ] Đã đọc ADR/spec liên quan, không dựa memory/chat cũ.
- [ ] Biết docs nào phải update nếu implementation đổi.

## 6. Agent closeout

- [ ] Canonical doc đổi cùng code.
- [ ] CURRENT đổi nếu status/decision/gate/next step đổi.
- [ ] CHANGELOG có entry nếu thay đổi material.
- [ ] Index/link cập nhật nếu file thay đổi.
- [ ] Static docs validation pass hoặc ghi `NOT RUN`; Unity compile/build/test tuân theo manual execution gate.
- [ ] Google Docs `SYNCED` hoặc CURRENT ghi `SYNC PENDING`.
- [ ] Handoff ghi Docs impact + validation + sync status.
