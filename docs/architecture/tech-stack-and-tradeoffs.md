# Tech stack và trade-off

**Trạng thái:** PlayFab meta Accepted theo ADR-0008; realtime/Unity migration còn Proposed  
**Cập nhật:** 2026-08-13  
**Mục tiêu:** ít chi phí cố định, server-authoritative, mobile mượt và có đường thoát khi quy mô tăng.

## 1. Stack khuyến nghị

| Lớp | Chọn | Vai trò | Ghi chú |
|---|---|---|---|
| Client | Unity `6000.5.7f1` Universal 2D (Supported Update, không phải LTS) | Android/iOS và tool trong Editor | Source đã merge; runtime validation còn `PENDING USER-RUN`, xem ADR-0007 |
| Input/content | Input System, Addressables, Localization | input đa thiết bị, additive zone content, đa ngôn ngữ | Typed catalog/zone/spawn theo ADR-0009; không nhúng ID/balance/path vào code |
| UI runtime | uGUI prefab + TextMeshPro | HUD, menu, popup, responsive layout | Tạo hierarchy trong Editor; runtime chỉ bind/instantiate prefab |
| UI/camera motion | DOTween Free candidate sau project-owned Presentation adapter | tween cosmetic UI/camera/VFX | Proposed ADR-0015; chưa import/compile, cấm Domain/Application/Server và không làm gameplay timing truth |
| Realtime | FishNet + Tugboat UDP candidate | prediction, reconciliation, replication | Baseline có điều kiện; **chưa cài**, chỉ pin sau Unity 6.5 compatibility + common benchmark |
| Match server | Unity Linux Dedicated Server | combat, community shard và activity room | Không render, audio, UI hoặc asset presentation |
| Meta backend | PlayFab Identity/Economy v2/Player-Entity data + Azure Functions C# qua CloudScript | account, inventory, farm, reward, config | ADR-0008; client không có privileged secret hoặc authoritative write |
| Social | PlayFab Friends/Groups/Leaderboards; Party/voice chỉ khi feature cần | friend, presence, rank, chat/voice | Quyền riêng tư, block, consent và moderation kiểm tra server-side |
| Session | Project-owned ports + PlayFab Lobby/Matchmaking adapter khi slice cần | session, join grant, placement metadata | Không để PlayFab DTO/ID lọt vào Application/Domain |
| Public hosting | PlayFab MPS và Edgegap cùng là challenger qua provider adapter | chạy dedicated server theo nhu cầu | Benchmark Việt Nam/Đông Nam Á; ADR-0008 chưa khóa MPS production |
| CI/CD | Git + Git LFS, CI runner, Azure/PlayFab deploy tooling, Docker | build, test, deploy, schema/config validation | Server build Linux là artifact độc lập |
| Quan sát | structured JSON log + crash/error tracker + adapter telemetry | lỗi, latency, correction, economy audit | PlayFab/UGS telemetry optional không được thành gameplay authority |

### 1.1 Unity 6.5 capability watchlist

**Canonical for:** các capability Unity 6.5 cần nhớ khi migrate/thiết kế feature. Quyết định adoption và gate nằm tại [ADR-0007](../adr/ADR-0007-unity-6-5-supported-update-adoption.md).

| Capability | Cơ hội cho Làng Hóng | Guard/gate trước khi dùng |
|---|---|---|
| `RenderSprite` / `RenderSpriteInstanced` | render số lượng lớn sprite/FX/decoration không cần một GameObject cho mỗi sprite | Chỉ dùng khi 2D Profiler chứng minh GameObject/SpriteRenderer overhead; giữ ngoài Domain/Server |
| Physics Core 2D | simulation/query số lượng lớn, transform writing song song/tuỳ chỉnh; có thể giảm build size nếu bỏ module physics cũ | Không làm combat authority; benchmark determinism, hierarchy và package/vendor compatibility trước khi thay physics module |
| 2D Profiler + Sprite Atlas data | đo sprite count, atlas/page usage và texture waste trên thiết bị mục tiêu | Thêm vào art/target-device QA; không tối ưu theo Editor desktop đơn lẻ |
| Custom 2D Lights/Shadows | stage lighting và visual identity có provider tuỳ chỉnh | Presentation-only; profile overdraw, memory và thermal trên Android |
| Sprite BlendShape API | FFD deformation/secondary motion ngoài bone rig | Đây là foundation API cho tool developer, không phải final animation workflow; phải qua art pipeline/provenance/target-size QA |
| Tilemap Entity ID/native `SetTiles` | cập nhật tile hiệu quả hơn nếu Phase sau có world/farm thật | Không dựng full world trước phase; stable content ID không được lấy từ transient Entity ID |
| On-Tile Post Processing + Tile-Only Mode | HDR/tone mapping/color grading/vignette ít bandwidth, pin và nhiệt hơn trên Vulkan/Metal | Chỉ bật effect được hỗ trợ; profile GPU/battery/thermal và kiểm camera/URP renderer không phá tile path |
| PSO tracing/prewarming, Lighting Search, Shader Graph Switch/HLSL reflection | giảm shader hitch, batch-edit light, author shader/graph nhanh hơn | Pipeline State cache phải có target build evidence; shader tùy chỉnh vẫn cần mobile fallback |
| uGUI `RaycastReceiver`, Selectable/GridLayout API, TMP asset callbacks | touch target không cần Graphic trong suốt, UI prefab/presenter sạch hơn | Vẫn author bằng prefab/scene; không runtime-generate product UI; kiểm safe area/accessibility/localization |
| UI Toolkit `PanelRenderer`, ATG mặc định, unmanaged style data | giảm GC và cải thiện Unicode nếu dùng UI Toolkit cho tooling/runtime phù hợp | Không migrate product UI khỏi uGUI nếu chưa có feature/ADR và prefab-equivalent QA |
| Android ThinLTO + IL2CPP Master, edge-to-edge/multi-window/foldable API | cải thiện startup/load/CPU/memory và thích nghi màn hình mới | Benchmark Release vs Master/ThinLTO về build time, size, startup, CPU, nhiệt và crash trên device matrix |
| Build Profile API, project-local Editor logs, All Samples view | tự động hóa Windows/Android/Linux DGS và giữ log theo project | Log/build output phải ignore khỏi runtime/Git; build profile không được kéo Presentation vào server |
| Entity ID 64-bit + Editor Lifecycle API / đường tới CoreCLR | nền hợp nhất object/entity và domain-reload workflow tương lai | Không dùng Entity ID/Instance ID transient làm content/save/network ID; CoreCLR chưa phải runtime promise để phụ thuộc |
| Profiler AI Assistant / Project Auditor | hỗ trợ tìm bottleneck và migration issue | Chỉ là diagnostic aid; kết luận phải có profiler trace/evidence, tuân thủ data/license policy |
| Scriptable Audio Generators + Enhanced Audio Foundation experimental | streaming/generator/audio backend mới | Không đưa experimental audio foundation vào release nếu chưa có ADR/platform/audio QA |
| Stateful/Local Cloud Code experimental | local debug và state theo player/session cho turn-based/meta | Không thay realtime combat DGS; economy/state quan trọng vẫn cần auth, idempotency, ledger, access control và ADR riêng |

Manifest/package lock canonical đã resolve Input System `1.20.0`, URP `17.5.0`, Addressables `2.9.1`, Localization `1.5.12`, Aseprite `5.0.3`, PSD Importer `14.0.3`, SpriteShape `15.0.3` và Tilemap Extras `8.0.3` trên `6000.5.7f1`. Mỗi update vẫn phải review changelog, target-device/profile và server dependency; không tự nâng package theo “latest”.

## 2. Tại sao FishNet chỉ là baseline có điều kiện

FishNet có prediction/reconciliation, dedicated server, UDP transport và không tính phí theo CCU. Scene stacking cũng phù hợp nếu sau benchmark muốn đặt nhiều arena trong một process.

Rủi ro:

- dự án chịu trách nhiệm vận hành server, matchmaking/placement và giám sát;
- đội phải hiểu tick simulation, prediction và rollback, không thể chỉ kéo component;
- ecosystem/support thương mại nhỏ hơn Photon.

Do đó ADR chỉ được nâng từ `Proposed` thành `Accepted` sau spike latency/loss, profiler và soak test trong [networking-and-server.md](networking-and-server.md).

## 3. Các phương án realtime khác

### Photon Fusion

**Ưu:** prediction, rollback/resimulation, lag compensation và tooling hoàn thiện; giảm rủi ro tự xây lớp networking chiến đấu.  
**Nhược:** phí CCU/băng thông; Server Mode vẫn cần tự thuê máy chạy Unity headless; tăng phụ thuộc nhà cung cấp.

**Khi chọn:** FishNet không đạt cổng correction/latency, thời gian triển khai prediction vượt ngân sách, hoặc support thương mại đáng giá hơn phí vận hành.

### Netcode for GameObjects

**Ưu:** Unity chính chủ, tích hợp hệ sinh thái tốt, dễ tuyển người biết Unity.  
**Nhược:** client anticipation không phải full prediction + rollback/replay; phần còn lại phải tự viết và rủi ro cao cho game đối kháng.

**Kết luận:** không dùng làm baseline combat 1v1. Có thể đánh giá lại cho activity low-stakes nếu không làm phân mảnh stack.

### Photon Quantum

**Ưu:** deterministic simulation và rollback mạnh.  
**Nhược:** workflow/data model riêng, phí và độ học cao hơn; quá nặng cho mục tiêu Phase 1 hiện tại.

**Kết luận:** chỉ mở ADR mới nếu combat cạnh tranh trở thành sản phẩm độc lập và Fusion vẫn không đủ.

## 4. Hosting dedicated server

| Phương án | Phù hợp khi | Điểm mạnh | Trade-off |
|---|---|---|---|
| Local Docker | dev/CI | gần như không tốn hosting | không đại diện latency thật |
| Một VM nhỏ | test nội bộ dài giờ | rẻ, dễ SSH/log | capacity thủ công, single point of failure |
| Edgegap PAYG | creator alpha, traffic TikTok biến động | deploy theo nhu cầu, nhiều location | compute + egress + matchmaker; cần đo cold start |
| PlayFab MPS | cần fleet managed trong hệ Microsoft | quota đánh giá miễn phí, scale/fleet tools | vị trí miễn phí không hợp latency VN; chi phí VM khi public |
| GameLift Servers | quy mô lớn/AWS ecosystem | Spot, fleet/queue, nhiều region | vận hành AWS phức tạp hơn cho đội nhỏ |
| Agones/Kubernetes | đội platform trưởng thành | portable, kiểm soát cao | chi phí DevOps quá sớm |

Không gọi API đặc thù nhà cung cấp từ Domain/Application. `IServerAllocator`, `ISessionDirectory` và `IHealthReporter` là ports; adapter Edgegap/PlayFab/GameLift nằm ở Infrastructure.

## 5. Meta backend

Ma trận năm gói end-to-end và luồng control/data/meta plane nằm tại [multiplayer-backend-options.md](multiplayer-backend-options.md). Thiết kế database/ledger/outbox/backup nằm tại [database-and-persistence-design.md](database-and-persistence-design.md).

### Chọn ban đầu: PlayFab managed meta

Lý do: đội đã quen PlayFab/Azure; Economy v2 đã GA và có inventory/currency, idempotency, ETag/concurrency cùng transaction history; Azure Functions cho authoritative code C# không tham chiếu `UnityEngine`. Xem quyết định và boundary đầy đủ tại [ADR-0008](../adr/ADR-0008-playfab-managed-meta-backend.md).

Giới hạn cần chấp nhận:

- vendor dependency, throttling và nhiều consumption meter;
- transaction phức tạp nhiều domain khó hơn database riêng;
- Azure Functions là Azure subscription/chi phí riêng ngoài PlayFab;
- phải giữ developer secret khỏi client, dùng identity quyền tối thiểu và audit rotation;
- read-after-write có thể eventual nên cần ETag/bounded retry và UX pending.

### Escape hatch: custom backend

Chỉ khởi động khi có ít nhất một trigger đo được:

- chi phí PlayFab + Azure dự báo cao hơn vận hành riêng trong ba tháng liên tiếp;
- transaction/query không biểu diễn an toàn hoặc hiệu quả trên PlayFab;
- cần dữ liệu/region/compliance PlayFab không cung cấp;
- vendor outage/SLA trở thành rủi ro kinh doanh đã được chứng minh.

Stack escape hatch: **.NET 10 LTS modular monolith + PostgreSQL + Redis tùy nhu cầu**, chạy container. Không tách microservice trước khi có bottleneck và owner riêng. Hợp đồng application giữ độc lập với storage để có thể chuyển dần từng capability.

### Không chọn Supabase làm game authority

Supabase hữu ích cho backoffice hoặc dữ liệu sản phẩm phụ, nhưng database/realtime API không thay thế authoritative match simulation, anti-cheat, matchmaking và economy command validation.

### Không chọn Nakama ngay

Nakama là escape hatch open-source tốt cho auth/social/chat/match runtime. Tuy nhiên self-host thêm PostgreSQL, backup, patch, monitoring và on-call; clustering managed nằm ngoài phạm vi khởi đầu tiết kiệm.

## 6. Protocol và versioning

- Realtime input/snapshot: packed binary qua UDP, tick + sequence + ack khi cần.
- Meta command: HTTPS/JSON, idempotency key, correlation ID, schema version.
- Không gửi `float` nhạy deterministic nếu fixed-point/quantized integer phù hợp.
- Mọi packet/event/save đều versioned; server hỗ trợ cửa sổ tương thích có giới hạn.
- Không deserialize type tùy ý từ client; giới hạn kích thước, tần suất và enum range.

## 7. Điều chưa được phép khóa sớm

- Không chọn microservices, Kubernetes, Kafka hoặc Redis chỉ vì “sau này sẽ scale”.
- Không mua fleet cố định trước khi concurrency ổn định.
- Không cho phép gameplay phụ thuộc trực tiếp PlayFab/Azure/FishNet SDK; luôn đi qua interface/adapter.
- Không cho phép gameplay/server phụ thuộc DOTween; chỉ `*.Presentation` được reference sau khi ADR-0015 qua compile/device/DGS gate.
- Không lấy benchmark desktop LAN làm bằng chứng cho Android 4G Việt Nam.

## 8. Nguồn chính thức

- Unity 6 support: https://unity.com/releases/unity-6/support
- ADR PlayFab baseline và nguồn chi tiết: [ADR-0008](../adr/ADR-0008-playfab-managed-meta-backend.md)
- PlayFab pricing: https://developer.microsoft.com/en-us/games/products/playfab/pricing/
- PlayFab CloudScript + Azure Functions C#: https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/service-gateway/automation/cloudscript-af/
- FishNet prediction: https://fish-networking.gitbook.io/docs/guides/features/prediction
- FishNet scene stacking: https://fish-networking.gitbook.io/docs/guides/features/scene-management/scene-stacking
- NGO client anticipation: https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/advanced-topics/client-anticipation/
- Photon Fusion topologies: https://doc.photonengine.com/fusion/current/manual/network-topologies
- Photon pricing: https://doc.photonengine.com/photon/current/pricing
- Edgegap pricing: https://edgegap.com/resources/pricing
- .NET support policy: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
