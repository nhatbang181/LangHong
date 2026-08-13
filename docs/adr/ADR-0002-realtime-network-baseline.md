# ADR-0002: FishNet baseline có điều kiện, Photon Fusion là challenger

**Trạng thái:** Proposed  
**Ngày:** 2026-08-08

## Bối cảnh

Combat 1v1 cần prediction/reconciliation và server-authoritative. NGO chỉ cung cấp client anticipation, còn tự xây full rollback có rủi ro cao. Ngân sách đầu thấp nhưng trải nghiệm mạng không được hy sinh.

## Quyết định

Phase 0 triển khai cùng một vertical slice bằng FishNet/Tugboat và Photon Fusion Server Mode. FishNet là baseline để bắt đầu; chỉ chuyển ADR thành Accepted nếu đạt gate trong `networking-and-server.md`. Nếu fail gate hoặc implementation cost vượt timebox, chọn Fusion và chấp nhận phí/vendor dependency.

Simulation combat không tham chiếu API của hai framework. Adapter chuyển input/snapshot/event giữa transport và simulation.

## Cổng xác nhận

- 60 FPS client trên thiết bị mục tiêu;
- server 60 Hz không vượt tick budget p95;
- không desync ở 20/80/150 ms, jitter/loss profile;
- correction magnitude/rate không phá cảm giác;
- bandwidth, memory, CPU và thời gian phát triển nằm trong budget;
- soak/reconnect pass.

## Migration/rollback

Không làm ranked/economy reward trước khi ADR Accepted. Network-facing contracts và replay test dùng chung để thay adapter.

## Nguồn

- https://fish-networking.gitbook.io/docs/guides/features/prediction
- https://doc.photonengine.com/fusion/current/manual/network-topologies
- https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/advanced-topics/client-anticipation/

