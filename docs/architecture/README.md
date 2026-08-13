# Architecture Index

**Status:** Proposed target architecture  
**Owner:** Technical Lead  
**Review cadence:** cuối mỗi phase hoặc khi chi phí/CCU tăng gấp đôi

## Đọc theo thứ tự

1. `system-architecture.md` — toàn cảnh và dependency rule.
2. `repository-and-folder-structure.md` — cây monorepo/Unity/backend/contract/deploy chi tiết.
3. `module-boundaries.md` — chia module và tầng.
4. `backend-authority.md` — server authority, data flow và security.
5. `networking-and-server.md` — combat 60 Hz, headless server và smoothness.
6. `multiplayer-backend-options.md` — năm gói lựa chọn end-to-end.
7. `database-and-persistence-design.md` — DB options, logical schema, ledger/outbox/backup.
8. `tech-stack-and-tradeoffs.md` — lựa chọn stack, phương án thay thế và gate đổi.
9. `cost-and-scaling.md` — free tier, cost driver và đường scale.
10. `production-readiness-and-delivery.md` — CI/CD, environment, security, observability, incident và release gate.
11. `../engineering/ai-assisted-2d-art-pipeline.md` — source, AI provenance, rig/animation và content QA.
12. `../engineering/coding-and-ui-rules.md` — rule thực thi hằng ngày.
13. `../product/production-master-plan.md` — execution plan từ scaffold đến soft launch.
14. `../product/phases-and-marketing.md` — combat-first, TikTok và rollout.

## ADR hiện có

- [ADR-0001: modular monolith và boundaries](../adr/ADR-0001-modular-monolith-and-boundaries.md)
- [ADR-0002: realtime network baseline](../adr/ADR-0002-realtime-network-baseline.md)
- [ADR-0003: managed meta và server hosting](../adr/ADR-0003-managed-meta-and-server-hosting.md)
- [ADR-0004: prefab-authored UI](../adr/ADR-0004-prefab-authored-ui.md)
- [ADR-0005: monorepo và một Unity project](../adr/ADR-0005-monorepo-one-unity-project.md)
- [ADR-0006: AI-assisted 2D art pipeline](../adr/ADR-0006-ai-assisted-2d-art-pipeline.md)
- [ADR-0007: mục tiêu Unity 6.5 Supported Update](../adr/ADR-0007-unity-6-5-supported-update-adoption.md)
- [ADR-0008: PlayFab managed meta, hosting giữ độc lập](../adr/ADR-0008-playfab-managed-meta-backend.md)
- [ADR-0009: zone, scene, Addressables và server topology](../adr/ADR-0009-zone-scene-addressables-and-server-topology.md)
- [ADR-0010: event-fed quest/objective projection](../adr/ADR-0010-event-fed-quest-objective-projection.md)
- [ADR-0011: data-driven narrative graph và transactional outbox](../adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md)
- [ADR-0012: nhà instance theo demand, Hometown directory và quyền social thống nhất](../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)
- [ADR-0013: pet aggregate authoritative, follower cosmetic mô phỏng phía client](../adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md)
- [ADR-0014: chance-based social activity miễn phí, không đặt cược và reward chance-neutral](../adr/ADR-0014-no-stake-chance-based-social-activities.md)
- [ADR-0015: DOTween chỉ là presentation adapter, không làm gameplay truth](../adr/ADR-0015-presentation-tweening-boundary.md)

## Quy tắc thay đổi

Architecture diagram mô tả hướng phụ thuộc, không mô tả thứ tự runtime. Mọi mũi tên mới giữa module phải đi qua contract hoặc được ghi trong ADR.
