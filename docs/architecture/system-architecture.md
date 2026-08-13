# System Architecture

**Status:** Proposed  
**Scope:** client mobile, dedicated realtime server, managed meta backend và live operations

## 1. Quyết định tổng thể

Dùng **modular monolith + hexagonal boundaries**, không microservices ở giai đoạn đầu.

- Một Unity repository chứa client, pure simulation, shared contracts và ServerHost.
- Backend meta dùng C# Azure Functions đăng ký qua PlayFab CloudScript, tách module theo domain nhưng deploy trong số ít Function App/host có owner rõ; tránh hàng chục function nhỏ gọi chéo nhau.
- Mỗi domain sở hữu state/rule của nó. Hạ tầng/vendoring nằm sau interface.
- Tách deployable vì lý do runtime: mobile client, Linux dedicated server, C# meta functions và content/config; không tách service chỉ để “trông enterprise”.

## 2. Các runtime

### Mobile Client

Chịu trách nhiệm input, prediction, render, animation, audio, UI, cache content và UX offline/reconnect. Client không quyết định state có giá trị.

### Dedicated Realtime Server

Linux headless build chạy combat/community instance. Server nhận input/intent, chạy simulation, phát snapshot/event và ký/gửi match result. Không UI, camera, audio, VFX hoặc asset trình bày.

### Meta Backend

PlayFab Identity + Economy v2 + Player/Entity data + Leaderboards/Statistics, với authoritative command chạy bằng Azure Functions C# đăng ký qua PlayFab CloudScript. Xử lý inventory, currency, farm time, reward, party permission, ruleset và live ops. Client không giữ privileged secret và không được authoritative write; trusted function/server gọi bằng identity quyền tối thiểu. Xem ADR-0008.

### Hosting/Orchestration

Local Docker trong dev; một Linux VM cho internal/creator test ổn định; PlayFab MPS và Edgegap được benchmark cho public spikes. Provider được bọc bằng `IGameServerAllocator` để có thể chuyển MPS/Edgegap/GameLift/private fleet mà không đổi simulation.

## 3. Dependency rule

```text
                    +------------------+
                    | Presentation/UI  |
                    +--------+---------+
                             |
Client/Server Host --> Application --> Domain
        |                    |            ^
        v                    v            |
 Infrastructure --------> Contracts ------+
        |
        +--> PlayFab / Azure Functions / FishNet / hosting / telemetry
```

Quy tắc:

- Domain không tham chiếu ra ngoài.
- Application khai báo port; Infrastructure implement.
- Presentation chỉ gọi use case và render state.
- ServerHost không reference Presentation.
- Cross-module dùng command/query/event contract, không truy cập database/config nội bộ.

## 4. Authority matrix

| State | Client | Dedicated server | Cloud Code/meta |
|---|---|---|---|
| Input local | Capture/predict | Validate/consume | Không |
| Combat state/result | Render dự đoán | Source of truth | Verify/grant reward |
| PvE enemy/encounter | Render/predict player | Activity host source of truth khi online | Verify signed result/grant |
| Currency/inventory | Read/cache | Không tự sửa | Source of truth |
| Farm/fishing/card reward | Gửi intent | Có thể xác nhận session | Source of truth |
| NPC presence/quest indicator | Render shared presence + personal projection | World/session presence | Quest/story mutation truth theo owner |
| UI/audio/VFX | Source of presentation | Không tồn tại | Không |
| Party/presence | Hiển thị/request | Enforce trong session | Permission/routing truth |
| Config | Cache version | Load authoritative ruleset | Publish/version truth |

## 5. Data/config flow

- Content authoring: ScriptableObject + validation -> export `ContentManifest` versioned.
- Live tuning: versioned PlayFab Content/Configuration -> meta cache -> server ruleset snapshot -> client presentation hint.
- Server không tin giá trị client gửi dù client đang hiển thị đúng config.
- Mỗi match/transaction ghi `protocolVersion`, `rulesetVersion`, `contentVersion` và correlation ID.
- Config thay đổi giữa match chỉ áp dụng match mới, không mutate simulation đang chạy.

## 6. Môi trường

Tối thiểu ba environment tách ID/secret/data:

- `dev`: local/integration, dữ liệu xóa được.
- `staging`: build gần production, creator alpha và load test.
- `prod`: người chơi thật; deploy cần approval và rollback artifact.

Không dùng một PlayFab Title, Azure Function App hoặc một secret cho cả ba.

## 7. Mở rộng mà không viết lại

- Phase đầu: managed services + modular monolith giảm vận hành.
- Khi một module chạm limit/cost, tách deployable sau port hiện có.
- Nếu rời PlayFab: implement adapter bằng .NET 10 LTS + PostgreSQL; Domain/Application không đổi.
- Nếu rời Edgegap: thay allocator/container deploy; protocol client-server và server build giữ nguyên.
- Nếu rời FishNet: simulation nhận `InputFrame` và phát `StateFrame` qua abstraction; presentation không gọi API FishNet trực tiếp.

## 8. Anti-pattern bị cấm

- “Manager” toàn cục biết mọi feature.
- Client gọi thẳng Economy write/Leaderboard submit.
- Domain đọc ScriptableObject, PlayerPrefs, singleton hoặc `Time.time`.
- Một prefab/scene chứa logic economy/network authority.
- Microservice cho từng feature trước khi có tải thật.
- Shared database table bị nhiều module sửa trực tiếp.
