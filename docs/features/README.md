# Feature specifications

Mỗi feature bắt đầu từ [feature-spec-template.md](../templates/feature-spec-template.md) và nằm trong thư mục riêng theo module, ví dụ:

```text
docs/features/combat/rematch.md
docs/features/social/friend-teleport.md
docs/features/farming/neighbor-harvest.md
```

Feature spec là tài liệu sống cùng code: PR thay rule/authority/data/UX phải cập nhật spec. Research trong `references/` chỉ là đầu vào; quyết định sản phẩm phải được viết lại thành requirement và acceptance criteria tại đây hoặc trong GDD.

Không tạo spec chỉ để mô tả implementation đã viết xong. Spec phải nói rõ vấn đề, non-goal, authority, data/config, failure/reconnect, telemetry/cost, test và rollout.

## Specs hiện có

- Combat: [realtime-1v1-vertical-slice.md](combat/realtime-1v1-vertical-slice.md) — cùng một authoritative workload để so FishNet/Tugboat và Photon Fusion.
- Combat: [skill-and-vfx-system.md](combat/skill-and-vfx-system.md) — command resolver, skill timeline/data, combat event, projectile và runtime VFX contract cho Phase 1.
- Combat/PvE: [solo-pve-common-monster-zone.md](combat/solo-pve-common-monster-zone.md) — architecture/content proof cho solo activity zone, ba quái thường, không boss và co-op deferred.
- Combat character: [vua-gio-character-kit.md](combat/vua-gio-character-kit.md) — full design candidate cho Vua Gió: moveset, timing, normalized hitbox, cancel, animation và fan/wind VFX bundle.
- Combat character: [gio-vuong-character-kit.md](combat/gio-vuong-character-kit.md) — identity gate và reference-first ba-stage `J,J,J` combo contract cho Gió Vương.
- World: [overworld-foundation.md](world/overworld-foundation.md) — deterministic movement, shared day–night clock, zone transition và Addressables/server seam.
- Social: [chat-and-emotes.md](social/chat-and-emotes.md) — implementation audit + Zone/Party/Room/DM/System, bounded Kênh Làng cohort, Loa Làng transaction/safety và emote staged rollout.
- Social: [friendship-close-bond-visits-and-private-messaging.md](social/friendship-close-bond-visits-and-private-messaging.md) — friends/unfriend/block, online DM, typed invite/home visit, Tri Kỷ consent/safety và staged offline inbox.
- Social/Home UX: [social-home-ux-orchestration.md](social/social-home-ux-orchestration.md) — capability-driven action hierarchy, ≤2-action golden flows, ReturnContext, feedback/error/notification grammar và mobile/accessibility gates.
- Housing: [personal-home-and-interactive-furniture.md](housing/personal-home-and-interactive-furniture.md) — one-room layout revision/batch placement, async showcase, on-demand visit session và whitelisted interactive furniture.
- Companions: [egg-hatching-and-following-pet.md](companions/egg-hatching-and-following-pet.md) — deterministic egg/incubation/hatch, pet identity/loadout và client-side breadcrumb follower không stream transform.
- Farming: [local-farm-vertical-slice.md](farming/local-farm-vertical-slice.md) — proof 2D direct-control 4–8 plot/3 crop với trusted elapsed time và pure crop state machine.
- Fishing: [fishing-mastery-prototype.md](fishing/fishing-mastery-prototype.md) — Kéo–Nhả deterministic, onboarding/fail-soft và proof 1 spot/3 fish.
- Progression: [quest-and-request-system.md](progression/quest-and-request-system.md) — objective projection từ typed domain event, claim authoritative và guardrail chống checklist/FOMO.
- Narrative: [dialogue-and-story-runtime.md](narrative/dialogue-and-story-runtime.md) — graph hội thoại versioned, fact condition, trusted stateful choice và typed outcome/outbox boundary.
- Narrative/World/Quest: [npc-interaction-and-quest-presence.md](narrative/npc-interaction-and-quest-presence.md) — NPC presence, one-icon priority, interaction offer và post-quest reaction tạo RPG/MMO feel chi phí thấp.
- CardGame: [bai-hong-vertical-slice.md](card-game/bai-hong-vertical-slice.md) — luật v1 40 lá/Mâm Hóng/Mẩu Tin, hidden-state authority và casual 2–4 người không cược.
- SocialActivities: [lo-to-hoi-lang.md](social-activities/lo-to-hoi-lang.md) — minigame gọi số hội làng miễn phí, đồng thắng, reward chance-neutral và ranh giới tuyệt đối không đặt cược/đổi thưởng.
