# Quy tắc code, data và UI

**Phạm vi:** toàn bộ client, dedicated server, Cloud Code, tool Editor và test.  
**Tính bắt buộc:** `MUST` chỉ được ngoại lệ bằng ADR hoặc feature spec ghi rõ lý do.

## 1. Không hardcode

Không hardcode gameplay/economy/config trong MonoBehaviour, UI hoặc network handler:

- damage, cooldown, tốc độ, tick rate, timeout, reward;
- item/currency/character/scene ID;
- URL, environment, region, quota;
- text hiển thị, màu semantic, spacing và asset path;
- rule theo mùa/event/feature flag.

Nguồn đúng:

- design-time catalog: ScriptableObject có stable ID;
- live balance/feature flag: Remote Config/catalog có version;
- text: Localization table;
- UI visual token: theme/design token asset;
- environment/secret: build config hoặc secret store, không commit secret.

Hằng số kỹ thuật cục bộ được phép khi bản chất không phải tunable, tên diễn đạt rõ và test bao phủ. Không dùng magic number/string rải rác.

## 2. Stable ID và data validation

- ID là opaque stable string hoặc typed ID; không dùng display name làm khóa.
- Rename asset không làm đổi ID.
- Catalog có schema version và tool validate duplicate/missing reference/range.
- Build CI fail khi ID trùng, reference mất, localization thiếu hoặc rule range sai.
- Runtime không `Resources.Load` bằng chuỗi tùy ý; dùng serialized reference/Addressables key được validate.

## 3. Dependency và pattern

- Dependency hướng vào trong: Presentation/Infrastructure → Application → Domain.
- Domain không tham chiếu Unity, PlayFab/Azure, FishNet, Photon, database, filesystem hoặc clock hệ thống.
- Side effect đi qua interface: `IClock`, `IRandomSource`, repository, gateway, allocator.
- Composition root là nơi duy nhất chọn implementation theo environment.
- Không tạo “Manager” toàn năng hoặc service locator toàn cục.
- Dùng event để thông báo fact đã xảy ra; dùng command cho ý định thay đổi state.
- Không dùng pattern chỉ để tăng abstraction; mỗi interface phải có boundary/test/khả năng thay implementation thật.

### 3.1 Pattern catalog được phép dùng có chủ đích

Pattern là ngôn ngữ chung để giữ boundary, không phải checklist phải nhét đủ vào mỗi feature.

| Pattern | Dùng khi | Áp dụng hiện hành |
|---|---|---|
| Pure state machine | Luật có state/transition rõ, cần deterministic test và server authority | Combat, World clock/movement, Farming, Fishing, quest progress, Narrative session |
| Command / Query handler | Tách intent thay đổi state khỏi truy vấn/hiển thị; boundary cần auth/validation | Application use case và server handler |
| Ports and Adapters | Có I/O/vendor/host có thể thay hoặc cần fake trong test | persistence, clock, random, transport, moderation, analytics |
| Composition Root | Chọn concrete adapter theo Client/Server/Editor/environment | `Bootstrap/Client`, `Bootstrap/Server`; không resolve dependency trong Domain |
| Repository + optimistic concurrency | Aggregate/session có version, retry hoặc nhiều writer | save, quest claim, narrative choice stateful |
| Transactional inbox/outbox | Một mutation được retry hoặc phải phát fact sang module khác đúng một lần | economy, quest reward, narrative outcome cross-module |
| Strategy/data-driven ruleset | Cùng flow nhưng rule/tuning/content thay theo catalog/version | crop/fish/combat rule, dialogue graph; không dùng reflection script |
| Domain event / typed fact | Module phát điều đã xảy ra để consumer project state riêng | quest objective projection, telemetry-safe gameplay facts |
| Presenter / ViewModel | UI prefab cần render state và phát intent mà không giữ business rule | HUD, dialogue, chat/emote, loading/error state |
| Specification nhỏ, typed | Điều kiện đọc được từ một snapshot bounded | narrative fact condition, matchmaking/filter; không thành DSL tổng quát |

### 3.2 Pattern bị cấm hoặc cần ADR

- global mutable singleton, service locator và class hậu tố `Manager` gom nhiều domain;
- reflection/string event bus, UnityEvent hoặc arbitrary script để cấp reward/sửa authoritative state;
- base class sâu chỉ để tái sử dụng vài field; ưu tiên composition và immutable value;
- generic repository/event abstraction không có aggregate, transaction hoặc consumer thật;
- “God state” chứa profile, world, quest, inventory và dialogue trong một object ghi chung;
- client Observer event được coi là transaction guarantee; side effect quan trọng phải qua inbox/outbox/idempotency.

Static gate [validate-code-policy.ps1](../../tools/validation/validate-code-policy.ps1) bắt các dependency/ambient API/sidecar vi phạm dễ tự động hóa. Review vẫn phải đánh giá ownership, cohesion và abstraction vì regex không chứng minh code sạch.

## 4. Quy tắc module

Mỗi module có:

- `README.md`: trách nhiệm, public API, dependency, owner, data, event, test;
- assembly definition rõ ràng;
- namespace theo domain;
- public surface nhỏ; internal/private là mặc định;
- không truy cập data store của module khác trực tiếp;
- giao tiếp qua contract/application API/event versioned.

Không có circular dependency. Thay đổi ownership phải cập nhật [module-boundaries.md](../architecture/module-boundaries.md).

## 5. Gameplay simulation

- State transition quan trọng là pure C# hoặc gần-pure, chạy được ngoài Scene.
- Dùng explicit tick/time do simulation cung cấp, không gọi `Time.time` trong Domain.
- Random có seed/source được inject; kết quả quan trọng được server kiểm chứng.
- Animator, VFX, Rigidbody và UI phản ánh state, không sở hữu combat truth.
- Command invalid phải bị từ chối có reason code, không silently clamp trừ khi spec yêu cầu.

## 6. Async và lifetime

- Async operation phải nhận cancellation token nếu có thể hủy.
- Không `async void` trừ event handler presentation; exception phải được bắt/log.
- Object subscribe event phải unsubscribe theo lifetime.
- Không giữ static mutable state qua session/logout.
- Scene unload/reconnect phải có test hoặc checklist chống duplicate handler.

## 7. Error và logging

- Domain trả result/error typed; không dùng exception cho validation bình thường.
- Exception dành cho lỗi bất ngờ; boundary chuyển thành mã lỗi an toàn cho client.
- Log có timestamp, environment, build hash, correlation/session/player pseudonymous ID và event code.
- Không log access token, secret, chat riêng hoặc PII thô.
- Không hiện raw exception/server detail cho người chơi.

## 8. UI phải làm trong Editor

**Bắt buộc:** UI hierarchy, anchor, layout, transition và component wiring được author thành prefab/scene trong Unity Editor.

Runtime được phép:

- instantiate prefab đã author;
- bind ViewModel/presentation state;
- đổi localized text/icon/state class;
- populate list/grid từ item prefab;
- bật/tắt state, animation và accessibility option.

Runtime không được phép:

- tạo toàn bộ Canvas/panel/button/text bằng `new GameObject`/`AddComponent`;
- đặt pixel/màu/font/spacing bằng magic value trong gameplay code;
- tìm object bằng tên/string path để wiring;
- nhét gameplay/economy/network logic vào Button callback.

Ngoại lệ duy nhất: debug overlay/editor tooling tách khỏi player build, hoặc UI procedurally generated là yêu cầu sản phẩm đã có ADR.

## 9. UI architecture

- View: MonoBehaviour/prefab, chỉ render và phát user intent.
- Presenter/ViewModel: chuyển application state thành display state, test được.
- Application use case: thực thi command/query; không biết Button/Canvas.
- UI event không gọi trực tiếp PlayFab/Azure/FishNet; đi qua application port.
- Loading/error/empty/disabled/offline/retry là state thiết kế bắt buộc.
- Back navigation, safe area, landscape ratio và input touch được test trên thiết bị mục tiêu.

## 10. Server build guard

Assembly server không tham chiếu namespace/assembly presentation, UI, animation, audio, camera hoặc asset rendering. CI phải:

- build Linux Dedicated Server bằng define `UNITY_SERVER`;
- chạy dependency validation;
- scan forbidden reference;
- chạy headless smoke test start → health → create session → shutdown.

Các mục trên là acceptance gate của sản phẩm/CI, không phải quyền để agent tự chạy. Quyền thực thi tuân theo `Manual execution gate` trong [AGENTS.md](../../AGENTS.md); lệnh và cách người dùng tự kiểm tra nằm tại [manual-setup-and-validation-guide.md](manual-setup-and-validation-guide.md).

## 11. Code review gate

Reviewer kiểm tra theo thứ tự:

1. authority và security;
2. module/layer ownership;
3. correctness, retry/idempotency và lifecycle;
4. test + observability;
5. performance/allocation;
6. readability/style.

PR chứa feature nhưng không cập nhật spec/changelog/ADR liên quan là chưa hoàn thành.
