# ADR-0009: Zone, scene, Addressables và server topology

**Trạng thái:** Accepted  
**Ngày:** 2026-08-12  
**Owner:** Technical Lead  
**Thay thế bởi:**

## Bối cảnh

Làng Hóng cần chạy local sớm cho một người phát triển, nhưng code foundation không được buộc farm, hub, PvE và combat vào một scene lớn hoặc một server process duy nhất. Overworld có direct-control 2D, nhiều khu có vòng đời khác nhau, content nặng phía client và state authority khác nhau. Transport FishNet/Fusion và nhà cung cấp hosting vẫn đang benchmark theo ADR-0002/ADR-0003.

## Decision drivers

- local không cần cloud vẫn chạy cùng Domain/Application với production;
- solo developer có thể author, test và thay từng khu độc lập;
- client chỉ tải content cần thiết; Linux server không kéo sprite, UI, audio hoặc rendering;
- community, activity/PvE và combat có tick rate, capacity và scale trigger khác nhau;
- thay transport/hosting không bắt sửa gameplay hoặc scene content.

## Các phương án

### A — Một scene và một runtime/server chung

Ít setup ban đầu nhưng content, memory, authority, deploy và scale bị dính nhau. Một thay đổi farm có thể làm tăng rủi ro build/server combat; server headless dễ kéo nhầm presentation asset.

### B — Bootstrap bền vững + zone additive Addressables + workload pools

Bootstrap giữ composition/session tối thiểu. Mỗi zone là một authored scene được map bằng typed `ZoneId`, load/unload additive qua một port. Client catalog chứa Addressables reference; server dùng ruleset/zone manifest tối thiểu riêng. Server process được phân theo workload thay vì theo tên scene.

### C — Nhiều Unity project hoặc microservice cho từng zone ngay từ đầu

Cách ly mạnh nhưng tăng package/GUID/config drift, build time và vận hành quá mức cho một người. Trái ADR-0005 và chưa có CCU/profile chứng minh nhu cầu.

## Quyết định

Chọn **B** với các rule sau:

1. `Bootstrap` là scene built-in nhỏ, tồn tại suốt phiên và chỉ composition các service/session chung. Login/loading overlay được author bằng scene/prefab; không sở hữu gameplay state.
2. Farm, Home, public district, Fishing, CardGame, PvE activity và Combat là **zone scene additive**. Chuyển zone đi qua `IZoneContentLoader` và `ZoneTransitionCoordinator`; gameplay không gọi thẳng `SceneManager` hoặc Addressables.
3. `ZoneId`/`SpawnPointId` là stable typed ID. Client map ID tới `AssetReference` trong catalog author bằng Editor. Server map cùng ID tới versioned ruleset/blob không chứa presentation asset.
4. Loader phải load destination thành công trước khi unload current zone; fail/cancel giữ hoặc rollback về zone cũ. Không dùng string scene path, `Resources.Load`, `GameObject.Find` hoặc global service locator.
5. Domain/Application của World chạy được local và server. Local host chỉ là composition adapter; không tạo một bộ rule “offline” khác. State quan trọng khi online vẫn server-authoritative.
6. Runtime production chia tối thiểu ba workload pool: `Community` cho public zone, `Activity` cho co-op/PvE room và `Combat` cho 1v1. Async farm/home persistence đi qua trusted backend, không giữ dedicated process 24/7 cho mỗi người chơi.
7. Tick/snapshot/capacity là versioned config theo pool. Combat giữ fixed simulation 60 Hz theo ADR-0002; community/activity chỉ khóa số cụ thể sau profiler và network benchmark.
8. Một process có thể host nhiều room cùng workload chỉ sau memory/CPU/isolation benchmark. Không ghép community và ranked combat vào cùng process để tiết kiệm sớm.
9. FishNet/Fusion chỉ được thêm trong Infrastructure/ServerHost sau benchmark và package compatibility gate; ADR này không chọn transport hoặc hosting provider.

## Hệ quả

### Tích cực

- local playable không phát sinh cloud cost nhưng vẫn dùng đúng boundary production;
- content stream theo khu, giảm memory và thời gian load lại toàn game;
- server dependency graph sạch, từng workload scale độc lập;
- scene, transport và hosting có thể thay qua adapter.

### Tiêu cực

- cần catalog, loading/error state và transition test từ sớm;
- additive scene đòi hỏi ownership rõ cho camera, lighting, input và object bền vững;
- chưa có network vendor nên realtime replication vẫn là `PENDING`.

### Rủi ro và cách giảm

- duplicate global object: chỉ Bootstrap được giữ service bền vững; zone validator reject duplicate camera/session root;
- Addressables load fail: typed error, cancellation, rollback và loading UX author sẵn;
- zone ID/catalog drift: validator kiểm duplicate/missing ID và release manifest pin catalog/ruleset version;
- quá nhiều server loại: bắt đầu local artifact + ba logical profile, chỉ tách deployable khi load/cost chứng minh.

## Cổng xác nhận

- static dependency validation chứng minh Server không reference Presentation/Addressables content;
- EditMode test movement/time/transition pass; Addressables scene transition PlayMode test do người dùng/CI chạy;
- local client chạy qua ít nhất Bootstrap → Overworld test zone → Bootstrap mà không leak handle;
- Linux DGS build + dependency audit pass;
- network profile 20/80/150 ms, jitter, 1–3% packet loss pass trước online rollout;
- profiler xác nhận memory/CPU/capacity trước khi thay logical workload profile thành deploy pool thật.

Các Unity/build/network gate chưa chạy trong change set foundation này là `PENDING USER-RUN`.

## Migration/rollback

- Zone contract không chứa Addressables/FishNet type; thay loader/transport bằng adapter khác mà giữ ID và Application API.
- Nếu additive scene gây lỗi nghiêm trọng, một zone có thể tạm load single qua adapter riêng; không chuyển business rule vào scene.
- Nếu một workload chưa đủ traffic, các logical profile có thể chạy chung host/container nhưng giữ config, metrics và composition boundary riêng.

## Nguồn

- [ADR-0001](ADR-0001-modular-monolith-and-boundaries.md)
- [ADR-0002](ADR-0002-realtime-network-baseline.md)
- [ADR-0005](ADR-0005-monorepo-one-unity-project.md)
- [Overworld foundation spec](../features/world/overworld-foundation.md)
- [Unity Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@2.9/manual/index.html)

