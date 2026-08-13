# Làng Hóng — Quy tắc bắt buộc khi phát triển

File này áp dụng cho toàn bộ repository. Mọi người và mọi coding agent phải đọc trước khi sửa code. Chi tiết nằm trong `docs/`; khi xung đột, ADR mới nhất đã được chấp thuận là nguồn quyết định.

## 0. Mandatory context load — mọi task

Agent không được bắt đầu bằng cách quét ngẫu nhiên toàn repo hoặc chỉ đọc file người dùng nhắc tới. Đọc theo thứ tự:

1. `AGENTS.md` — luật làm việc.
2. `docs/START_HERE.md` — bản đồ nguồn sự thật và đường đọc theo loại task.
3. `docs/status/CURRENT.md` — phase, quyết định đang hiệu lực, lựa chọn còn mở và trạng thái sync.
4. Feature/module/ADR liên quan được `START_HERE` trỏ tới.
5. Chỉ đọc research/reference khi spec hoặc task cần bằng chứng đó.

Trước khi sửa, agent phải xác định **canonical owner document** của requirement/decision. Không tạo file mới nếu một file hiện có đã sở hữu thông tin đó.

## 0A. Manual execution gate — tiết kiệm thời gian và usage

Mặc định agent được phép đọc/sửa file, tạo scaffold và chạy **một lượt kiểm tra tĩnh nhẹ** không khởi động Unity (link, JSON/schema, asmdef, format). Agent phải gom thay đổi và gom kiểm tra; không lặp MCP/browser/command chỉ để “xem lại cho chắc”.

Agent **không được tự khởi động** các thao tác sau nếu người dùng chưa cho phép rõ ràng trong yêu cầu hiện tại:

- mở Unity Editor, `AssetDatabase.Refresh`, package resolve/import hoặc compile;
- EditMode/PlayMode test, chạy game/headless server hoặc smoke test;
- client/server build, Gradle/Xcode, Addressables build;
- network/load/soak test, deploy hoặc gọi dịch vụ tính phí.

`Làm tiếp`, `hoàn thiện` hoặc yêu cầu sửa code không tự động được hiểu là cho phép chạy các thao tác trên. Agent phải chuẩn bị hướng dẫn thủ công theo [manual-setup-and-validation-guide.md](docs/engineering/manual-setup-and-validation-guide.md), nêu prerequisite, lệnh/menu, thời gian tương đối, side effect, artifact và dấu hiệu thành công. Kết quả chưa được người dùng/CI chạy phải ghi `PENDING USER-RUN`, không suy diễn là pass. Chỉ ghi nhận evidence do người dùng cung cấp hoặc log/artifact thực sự đã có.

CI do team cấu hình có thể chạy theo policy riêng; agent không được tự trigger workflow nặng. Web/MCP chỉ dùng khi thông tin cần thiết không có trong repo hoặc người dùng yêu cầu, và phải ưu tiên một lượt tra cứu gộp.

## 1. Architecture trước code

- Không bắt đầu feature từ prefab, UI hoặc MonoBehaviour. Bắt đầu bằng `docs/features/<module>/<feature>.md` theo template.
- Trước khi code phải chốt: owner module, authority, state machine, data/config, API/event, failure/reconnect, telemetry và test.
- Quyết định ảnh hưởng từ hai module trở lên, vendor, protocol, database, security hoặc chi phí phải có ADR.
- Không đổi boundary kiến trúc trong một “refactor tiện tay”. Tạo ADR và migration plan trước.

## 2. Không hard-code business/gameplay

Không hard-code trong code:

- item/currency/species/character/scene ID;
- reward, giá, cooldown, drop rate, crop time, damage, speed, tick/snapshot tuning;
- URL, region, environment, secret, feature flag;
- text hiển thị, màu theme hoặc đường dẫn asset.

Dùng typed configuration:

- ScriptableObject/catalog cho content tĩnh phía client;
- server ruleset/versioned config cho giá trị authoritative;
- versioned remote configuration cho live tuning/feature flag;
- environment/secret store cho endpoint và secret;
- Localization table cho text.

Hằng số kỹ thuật thật sự bất biến được phép, nhưng phải có tên, đơn vị và giải thích. Không magic number/string.

## 3. Quy tắc dependency theo tầng

Hướng phụ thuộc duy nhất:

`Domain <- Application <- Infrastructure/Presentation/ServerHost`

- `Domain`: pure C#, deterministic; không UnityEngine, networking/backend SDK, UI, file/network I/O.
- `Application`: use case, command/query, interface/port; chỉ phụ thuộc Domain và Contracts.
- `Contracts`: DTO, typed ID, protocol/version; không logic vendor hoặc Unity type.
- `Infrastructure`: adapter PlayFab/Azure, hosting provider, persistence, analytics, clock, random, network.
- `Presentation`: MonoBehaviour, animation, audio, VFX và UI prefab; không quyết định reward/economy/win state.
- `ServerHost`: composition root và transport adapter; không tham chiếu Presentation.

Module khác chỉ được gọi qua public contract/port hoặc domain event. Không đọc thẳng internal state, ScriptableObject hay database collection của module khác.

## 4. Server authoritative tuyệt đối cho state quan trọng

Client chỉ gửi **ý định/input**, không gửi kết quả đáng tin.

Dedicated server/trusted backend quyết định:

- hit, damage, cooldown, vị trí authoritative và kết quả combat;
- currency, inventory, reward, purchase, leaderboard;
- crop/animal time, harvest, Hái Ké và đơn hàng;
- fish encounter/result, Bài Hóng shuffle/turn/result;
- party/shard reservation và quyền teleport.

Mọi mutation kinh tế cần authentication, validation, idempotency key, transaction log và rate limit. Client write trực tiếp tới Economy/profile data/Leaderboard authoritative phải bị deny; privileged PlayFab/Azure secret không được ship trong client.

## 5. Server chỉ có logic — không UI/presentation

- Linux Dedicated Server build, headless, `UNITY_SERVER`.
- Server assembly không được reference: UI, TextMeshPro, URP/rendering, Camera, Audio, Animator, VFX, localization presentation hoặc client Addressables.
- Không load texture/sprite/animation/audio ở server. Server dùng ruleset/blob dữ liệu tối thiểu.
- CI phải fail nếu server dependency graph chứa assembly presentation bị cấm.
- Server log là structured JSON; không dựa vào màn hình debug/runtime UI.

## 6. UI phải sửa được trong Editor

- Không xây product UI bằng `new GameObject`, `AddComponent` hoặc code tạo hierarchy runtime.
- Screen/HUD/modal phải là prefab/scene (uGUI + TextMeshPro) với serialized reference và Presenter/View binding.
- Danh sách động được phép instantiate/pool **item prefab đã author sẵn**; không tự sinh layout/style trong code.
- Không dùng `GameObject.Find`, string path, `Resources.Load` hoặc service locator để nối UI.
- UI code chỉ hiển thị state và phát intent. Không chứa business rule.
- Thay đổi UI cần prefab validation, safe-area check, touch target và ảnh/screenshot QA.

## 7. Multiplayer smoothness là acceptance criterion

- Combat simulation fixed 60 Hz, deterministic theo input/tick; render tách khỏi simulation.
- Không dùng Rigidbody2D/Dynamic physics hoặc Animator event làm nguồn sự thật hit/gameplay.
- Client prediction + server reconciliation; remote interpolation; input buffer và replay ngắn.
- Test bắt buộc ở 20/80/150 ms RTT, jitter và 1–3% packet loss.
- Mọi network message có protocol version, size budget và rate limit.
- Ranked/kinh tế không dùng client-host. Relay chỉ cho private/low-stakes nếu feature spec cho phép.

## 8. Code rules

- Composition root rõ ràng; constructor injection cho pure C#, serialized injection cho View. Không global mutable singleton.
- Một class có một lý do thay đổi; tránh “Manager” gom nhiều domain.
- Async phải nhận `CancellationToken`; timeout/retry có giới hạn và chỉ retry operation idempotent.
- Clock, random, ID generator và persistence phải qua interface để test được.
- Không swallow exception. Map thành typed error, log correlation ID và trả UX state phù hợp.
- Save/API/message đều versioned; migration được viết trước khi bỏ schema cũ.
- Không TODO mơ hồ. TODO phải có issue/owner/điều kiện xóa.

## 8A. Art/content và AI provenance

- AI chỉ hỗ trợ concept/variation/cleanup; không ship raw generation hoặc bộ final animation được prompt frame-by-frame độc lập.
- Character production theo [AI-assisted 2D art pipeline](docs/engineering/ai-assisted-2d-art-pipeline.md): locked brief/mannequin, layered source, semantic slots, human paint-over, import/rig và target-size QA.
- Tool/model/LoRA/checkpoint phải nằm trong versioned license allowlist. Không coi license của code là license của model weight/output.
- Mọi asset AI-assisted trong release phải có provenance manifest, human owner và art/technical/rights approval.
- Prompt/raw reference/source không được vô tình import vào runtime build; server không reference presentation content.
- Gameplay timing, hitbox và reward không lấy từ sprite/Animator event.

## 9. Definition of Done

Một feature chưa xong nếu thiếu bất kỳ mục nào:

- feature spec `.md` đã cập nhật;
- unit test Domain/Application;
- integration/PlayMode test phù hợp;
- server-authority và abuse cases;
- telemetry events + dashboard/query dự kiến;
- failure, offline/reconnect và rollback UX;
- config validation và không còn magic value;
- client/server protocol compatibility;
- changelog/ADR nếu đổi boundary;
- evidence build client + Linux server từ người dùng hoặc CI; nếu chưa chạy phải ghi rõ `PENDING USER-RUN`, không báo Done production.

## 10. Tài liệu sống cùng code

- Mỗi module có `README.md`: trách nhiệm, public API, dependency, config, authority và test.
- Mỗi feature có spec theo `docs/templates/feature-spec-template.md`.
- Mỗi quyết định lớn có ADR theo `docs/templates/adr-template.md`.
- Code và tài liệu phải đổi trong cùng change set. Không chấp nhận “viết docs sau”.
- Nếu code khác tài liệu, coi đó là bug; sửa một trong hai ngay.
- **Một fact chỉ có một canonical owner.** File khác link tới nguồn, không copy nguyên rule/table để rồi lệch nhau.
- `docs/status/CURRENT.md` chỉ tóm tắt trạng thái hiện hành và link; không thay GDD/ADR/spec.
- Google Docs là mirror đọc/review. Nếu nội dung canonical trong repo đổi, phải sync mirror hoặc ghi `SYNC PENDING` có phạm vi/lý do trong `CURRENT.md`.

## 11. Phase và scope

- Chỉ làm việc thuộc phase hiện tại hoặc phần foundation đã ghi rõ phục vụ phase kế tiếp.
- Phase 1 ưu tiên combat 1v1 có thể marketing: 2 nhân vật, 1 stage, local/training và authoritative online slice.
- Không dựng trước full farm/social/home chỉ vì “sau này sẽ cần”. Chỉ dựng contract/boundary/migration seam cần thiết.
- Feature flag mọi hệ thống chưa public; rollout dev -> internal -> creator alpha -> percentage -> public.

## 12. Mandatory closeout — mỗi task hoàn tất

Trước khi báo hoàn thành, agent bắt buộc:

1. Phân loại `Docs impact`: `none`, `feature`, `architecture`, `product`, `operations` hoặc nhiều loại.
2. Cập nhật canonical `.md` trong cùng change set; không tạo “notes-final-v2.md”.
3. Nếu thêm/xóa/đổi tên tài liệu, cập nhật `docs/README.md` và đường đọc liên quan.
4. Nếu phase, scope, stack, ADR status, gate, blocker hoặc next step đổi, cập nhật `docs/status/CURRENT.md`.
5. Nếu thay đổi material, append một entry ngắn vào `docs/CHANGELOG.md`; không rewrite lịch sử cũ.
6. Có thể chạy đúng một lượt `tools/validation/validate-docs.ps1` và static repo validation vì các script này không mở Unity; không tự chạy compile/build/test nặng. Nếu người dùng yêu cầu không chạy cả static check, ghi rõ `NOT RUN`.
7. Nếu GDD/product/architecture mirror bị ảnh hưởng, sync Google Docs và xác nhận lưu; nếu chưa thể sync, đánh dấu `SYNC PENDING` trong `CURRENT.md`.
8. Final handoff phải ghi rõ: file canonical đã cập nhật, validation đã chạy và trạng thái Google Docs.

Task **chưa Done** nếu code đúng nhưng tài liệu liên quan còn stale, hoặc mirror lệch mà không được ghi nhận.

## 13. Ngoại lệ

Muốn phá một rule phải có ADR ghi: lý do, phạm vi, rủi ro, thời hạn trả nợ và người chịu trách nhiệm. Không có ADR nghĩa là không có ngoại lệ.
