# Cấu trúc repository và folder

**Trạng thái:** Proposed target cho scaffold Phase 0  
**Owner:** Technical Lead  
**Mục tiêu:** feature-first, dependency nhìn thấy được, client/server dùng chung simulation nhưng không kéo presentation vào server.

## 1. Ba cách tổ chức có thể chọn

| Phương án | Khi phù hợp | Ưu điểm | Nhược điểm | Kết luận |
|---|---|---|---|---|
| A. Một monorepo, một Unity project, module dưới `Assets/_Project` | đội 1–8 người, Phase 0–soft launch | đơn giản nhất; client/server build từ cùng simulation; refactor xuyên module dễ | boundary phải được `.asmdef` và CI bảo vệ | **Khuyến nghị hiện tại** |
| B. Một monorepo, mỗi domain là local UPM package | module đã ổn định, nhiều người làm song song | dependency/package rất rõ; reuse/tooling tốt | ceremony, package manifest/version và import chậm hơn | Nâng cấp dần từ A, không cần làm hết ngày đầu |
| C. Nhiều repository | nhiều đội độc lập, release cadence/quyền truy cập khác nhau | isolation và ownership mạnh | contract sync, version, CI/CD và debugging phân tán | Không dùng trước khi có owner độc lập |

Không chọn cấu trúc theo độ “enterprise”. Chọn A, nhưng đặt seam để chuyển từng module sang B mà không đổi namespace/public contract.

## 2. Cây thư mục monorepo đề xuất

```text
/
├─ AGENTS.md
├─ GAME_DESIGN_DOCUMENT.md
├─ README.md
├─ game/
│  └─ LangHong/
│     ├─ Assets/
│     │  ├─ _Project/
│     │  │  ├─ Bootstrap/
│     │  │  │  ├─ Client/
│     │  │  │  ├─ Server/
│     │  │  │  └─ Editor/
│     │  │  ├─ Foundation/
│     │  │  ├─ Modules/
│     │  │  ├─ Presentation/
│     │  │  ├─ Content/
│     │  │  ├─ Generated/
│     │  │  ├─ Tests/
│     │  │  └─ ThirdPartyNotices/
│     │  └─ StreamingAssets/
│     ├─ Packages/
│     ├─ ProjectSettings/
│     └─ UserSettings/                 # ignore khỏi Git
├─ backend/
│  ├─ cloud-code/
│  │  ├─ LangHong.Meta.sln
│  │  ├─ src/
│  │  ├─ tests/
│  │  └─ deploy/
│  └─ custom-backend/                 # chỉ tạo khi ADR chấp thuận
├─ contracts/
│  ├─ api/
│  ├─ events/
│  ├─ realtime/
│  ├─ save/
│  └─ generated/
├─ config/
│  ├─ schemas/
│  ├─ defaults/
│  └─ environments/                   # không chứa secret
├─ content-source/                    # brief/provenance/benchmark metadata; không phải runtime tree
├─ deploy/
│  ├─ dedicated-server/
│  │  ├─ Dockerfile
│  │  ├─ healthcheck/
│  │  └─ providers/
│  │     ├─ edgegap/
│  │     ├─ playfab/
│  │     └─ gamelift/
│  ├─ observability/
│  └─ runbooks/
├─ tools/
│  ├─ content-pipeline/
│  ├─ contract-generation/
│  ├─ validation/
│  └─ load-test/
├─ tests/
│  ├─ contract/
│  ├─ end-to-end/
│  ├─ network-lab/
│  └─ performance/
├─ docs/
├─ references/
└─ .github/                            # hoặc CI provider tương đương
```

Đây là **target tree**, không phải yêu cầu tạo mọi folder rỗng. Folder chỉ được tạo khi có artifact thật; README/module spec đi cùng commit đầu tiên.

## 3. Cấu trúc Unity project

### 3.1 Foundation

```text
Assets/_Project/Foundation/
├─ DomainPrimitives/       # Result, typed ID, guard; pure C#
├─ ApplicationAbstractions/# clock, random, repository, bus ports
├─ Contracts/              # DTO nội process; không vendor type
├─ Configuration/          # schema, manifest, validated ruleset
├─ Observability/          # interface log/metric/trace
└─ Testing/                # fake clock/random/network
```

`Foundation` phải nhỏ. Không biến nó thành “Shared” chứa mọi thứ dùng ở hai nơi. Một type chỉ được chuyển vào Foundation khi không thuộc domain cụ thể và có ít nhất hai consumer thật.

### 3.2 Mỗi product module

```text
Assets/_Project/Modules/Combat/
├─ README.md
├─ Domain/
│  ├─ Model/
│  ├─ Rules/
│  ├─ Events/
│  └─ LangHong.Combat.Domain.asmdef
├─ Application/
│  ├─ Commands/
│  ├─ Queries/
│  ├─ Ports/
│  └─ LangHong.Combat.Application.asmdef
├─ Contracts/
│  └─ LangHong.Combat.Contracts.asmdef
├─ Infrastructure/
│  ├─ Networking/
│  │  ├─ FishNet/
│  │  └─ FusionSpike/
│  ├─ Persistence/
│  └─ LangHong.Combat.Infrastructure.asmdef
├─ Presentation/
│  ├─ Prefabs/
│  ├─ Views/
│  ├─ Presenters/
│  ├─ Animation/
│  ├─ Audio/
│  └─ LangHong.Combat.Presentation.asmdef
├─ Server/
│  ├─ Host/
│  ├─ Replication/
│  └─ LangHong.Combat.Server.asmdef
├─ Editor/
└─ Tests/
   ├─ Unit/
   ├─ Integration/
   └─ PlayMode/
```

Áp dụng tương tự cho `IdentityProfile`, `SocialPartyShard`, `Farming`, `Fishing`, `CardGame`, `InventoryEconomy`, `Housing`, `Companions`, `Narrative`, `LiveOpsProgression` và `Moderation`.

Không tạo `Scripts/`, `Managers/`, `Misc/`, `Utils/` hoặc `Common/` ở cấp module. Những tên đó che ownership và dần thành bãi chứa.

### 3.3 Presentation và UI chung

```text
Assets/_Project/Presentation/
├─ UI/
│  ├─ DesignSystem/
│  │  ├─ Tokens/
│  │  ├─ Atoms/
│  │  ├─ Molecules/
│  │  └─ Validation/
│  ├─ Navigation/
│  ├─ SharedScreens/
│  └─ PrefabVariants/
├─ World/
│  ├─ Camera/
│  ├─ Rendering/
│  └─ Occlusion/
└─ Accessibility/
```

UI đặc thù feature nằm trong module; chỉ component thật sự dùng chéo mới vào Design System. Runtime không tạo hierarchy UI bằng code.

### 3.4 Content

```text
Assets/_Project/Content/
├─ Catalogs/
├─ Characters/
├─ Crops/
├─ Animals/
├─ Fish/
├─ Cards/
├─ Locations/
├─ Localization/
└─ AddressablesGroups/
```

Content asset không chứa authority rule độc quyền phía client. Build pipeline export `ContentManifest`/`Ruleset` versioned cho server và backend.

## 4. Assembly dependency matrix

| Assembly | Được tham chiếu | Cấm tham chiếu |
|---|---|---|
| `*.Domain` | DomainPrimitives | UnityEngine, SDK, Presentation, Persistence |
| `*.Application` | Domain, Contracts, ApplicationAbstractions | MonoBehaviour, vendor SDK |
| `*.Contracts` | typed primitives | Entity/Repository/SDK type |
| `*.Infrastructure` | Application ports, Contracts, vendor SDK | Presentation business logic |
| `*.Presentation` | Application, Contracts, Unity UI | database, service credential |
| `*.Server` | Domain, Application, Contracts, network adapter | UI, Animator, Audio, Camera, Addressables presentation |

CI đọc `.asmdef` graph và fail khi có cạnh cấm. `UNITY_SERVER` chỉ là lớp bảo vệ bổ sung, không thay thế dependency graph đúng.

## 5. Backend folder

```text
backend/cloud-code/
├─ LangHong.Meta.sln
├─ src/
│  ├─ LangHong.Meta.Host/
│  ├─ LangHong.Meta.Foundation/
│  ├─ LangHong.Meta.Identity/
│  ├─ LangHong.Meta.Economy/
│  ├─ LangHong.Meta.Farming/
│  ├─ LangHong.Meta.Fishing/
│  ├─ LangHong.Meta.Social/
│  ├─ LangHong.Meta.Progression/
│  └─ LangHong.Meta.Adapters.PlayFab/
├─ tests/
│  ├─ Unit/
│  ├─ Integration/
│  └─ Contract/
└─ deploy/
   ├─ environments/
   └─ scripts/
```

Azure Functions C# và Unity có runtime compatibility khác nhau. Không copy DLL tùy tiện giữa hai bên. Contract xuyên deployable lấy schema làm nguồn sự thật trong `/contracts`, rồi generate DTO/client hoặc duy trì package tương thích đã được CI kiểm tra. PlayFab/Azure SDK chỉ nằm trong adapter/host.

Nếu custom backend được chấp thuận sau này:

```text
backend/custom-backend/
├─ src/
│  ├─ ApiHost/
│  ├─ WorkerHost/
│  ├─ Modules/
│  └─ Adapters/
├─ db/
│  ├─ migrations/
│  ├─ seeds-dev/
│  └─ verification/
├─ tests/
└─ deploy/
```

Không tồn tại `DatabaseService` chung cho mọi module. Mỗi module sở hữu repository/schema và expose application contract.

## 6. Contract-first folder

`/contracts` là nguồn cho dữ liệu đi qua process/network, không chứa entity nội bộ:

- `api/`: OpenAPI/JSON Schema cho meta command/query;
- `events/`: domain integration event có version;
- `realtime/`: packet/input/snapshot schema hoặc generator input;
- `save/`: schema version + migration fixtures;
- `generated/`: output máy sinh, có header “do not edit”.

Quy tắc compatibility:

- thêm field optional trước, reader chịu field lạ;
- không đổi nghĩa/đơn vị của field cũ;
- enum có `Unknown`/version gate;
- breaking change tạo version mới và khoảng hỗ trợ client cũ;
- contract test chạy giữa client, dedicated server và backend artifact.

## 7. Config và secret

- `/config/schemas`: schema/range/unit/validation.
- `/config/defaults`: giá trị dev an toàn.
- `/config/environments`: tên environment, feature flag baseline và endpoint public; không secret.
- Secret nằm CI secret store/provider secret manager, inject lúc deploy.
- Không có `appsettings.Production.json` chứa credential trong Git.

## 8. File/folder naming

- Folder/domain: PascalCase; asset content có stable ID, không dựa filename.
- C# file trùng public type chính; một top-level public type/file.
- Suffix nói vai trò: `Command`, `Handler`, `Policy`, `Repository`, `Adapter`, `Presenter`, `View`.
- Không suffix mọi thứ bằng `Manager`, `System`, `Helper`.
- Generated code nằm đúng `Generated/`, không sửa tay.
- Third-party asset giữ nguyên vendor folder và license; không trộn code dự án vào đó.

## 9. Git và binary asset

- Git LFS cho PSD/PSB, audio lossless, video, texture/source binary lớn.
- Commit `.meta`; ignore `Library`, `Temp`, `Logs`, `Obj`, build output và `UserSettings`.
- Không commit server image, APK/AAB/IPA hoặc secret dump.
- Art source có thể tách storage/repo khi lịch sử Git quá nặng, nhưng exported game-ready asset vẫn version theo build.
- `content-source/` trong Git giữ brief/provenance/benchmark metadata nhỏ; raw generation/reference nhạy cảm nằm approved art storage, còn binary source được duyệt dùng LFS.

## 10. Scaffold gate

Trước khi thêm gameplay thật, scaffold tối thiểu phải chứng minh:

1. Client build Android/Editor chạy Bootstrap.
2. Linux Dedicated Server build không kéo Presentation.
3. Pure Domain test chạy không mở Unity Scene.
4. Contract generation + compatibility test pass.
5. Một `InputFrame -> Simulation -> StateFrame` đi qua adapter FishNet và adapter spike Fusion.
6. CI phát hiện được một dependency cấm cố ý trong fixture test.
