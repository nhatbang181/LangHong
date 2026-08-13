# World module

**Trạng thái:** Phase 0 local-playable + server-ready foundation  
**Owner:** World module  
**Canonical spec:** [Overworld foundation](../../../../../../docs/features/world/overworld-foundation.md)  
**Architecture:** [ADR-0009](../../../../../../docs/adr/ADR-0009-zone-scene-addressables-and-server-topology.md)

## Trách nhiệm và non-goals

- `Domain`: deterministic fixed-point top-down movement, facing, bounded position và shared visual/session clock.
- `Contracts`: versioned input/state/zone DTO và typed `ZoneId`/`SpawnPointId`.
- `Application`: advance world tick và transaction-like zone transition load-before-unload/rollback.
- `Infrastructure`: client Addressables catalog/loader; không được reference từ Server.
- `Presentation`: Input System local runner và Global Light 2D day/night presenter; không sở hữu gameplay authority.

Module không sở hữu crop/animal elapsed time, party reservation, combat simulation, UI hierarchy hoặc provider network SDK. Farming persistence dùng trusted UTC; SocialPartyShard sở hữu shard/party placement.

## Public API và authority

- `AdvanceWorldTickHandler` nhận `WorldInputFrameV1`, trả snapshot + `WorldStateFrameV1`.
- `ZoneTransitionCoordinator` chỉ biết `IZoneContentLoader`, không biết Addressables/SceneManager.
- Online: dedicated server/trusted activity host quyết định position/time/travel; client chỉ predict ngắn.
- Local: `LocalWorldRunner` dùng cùng Domain/Application in-process, không tạo rule offline riêng.

## Config và content

- `WorldSimulationProfileSO`: tick, fixed-point scale, movement bounds, clock và phase boundary.
- `DayNightVisualProfileSO`: cosmetic color/intensity curve.
- `ZoneCatalogAsset`: typed zone ID → Addressable scene reference phía client.
- Server ruleset/manifest tương ứng chưa implement; không load client catalog trên `UNITY_SERVER`.

Không có speed, phase time, scene path, color hoặc asset ID hard-code trong runner/presenter. Profile asset và authored scene cần được người dùng tạo trong Unity theo manual runbook.

## Failure, reconnect và telemetry

Destination load fail giữ current zone. Unload old fail sẽ unload destination để rollback; rollback fail trả stable error `world.zone.rollback_failed`. Cancellation được truyền qua async boundary. Reconnect/reservation/network transport và structured telemetry adapter sẽ được thêm cùng realtime slice; không giả pass trước evidence.

## Test

- deterministic movement, diagonal clamp, bounds và day rollover/phase;
- load-before-unload, load fail và rollback;
- Addressables PlayMode, authored scene/prefab, target-device, Linux DGS và network profile đều `PENDING USER-RUN`.

