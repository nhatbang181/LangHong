# Hướng dẫn setup và validation thủ công

**Canonical for:** những lệnh/menu mà người dùng chủ động chạy để import, compile, test và build Unity.  
**Execution policy:** agent chỉ chuẩn bị/sửa file; không tự chạy các bước Unity nặng nếu chưa được người dùng cho phép rõ ràng trong yêu cầu hiện tại.

## 1. Trạng thái nền hiện tại

| Hạng mục | Trạng thái ghi nhận 2026-08-08 |
|---|---|
| Unity project | `game/LangHong`, pin Unity `6000.5.7f1` Universal 2D |
| Migration | Clean project + offline source/GUID merge đã xong; package resolve/compile/runtime gate còn pending |
| Phase 0 setup | Bootstrap, build settings, product/company và 6.5 URP/Input assets đã đặt bằng file; không chạy lại menu setup |
| Windows Build Support | Đã cài cho 6.5; build/smoke 6.5 chưa chạy |
| Android Build Support | Đã cài SDK/NDK/OpenJDK cho 6.5; build/device smoke chưa chạy |
| Linux Dedicated Server Support | Chưa cài cho 6.5; nay là Phase 0 server-ready gate do người dùng chủ động chạy |
| EditMode simulation | `4/4` chỉ là evidence 6.3 legacy; cần chạy lại trên 6.5 |

Mở Unity sẽ tự import/package-resolve/compile theo cơ chế của Editor. Vì vậy chỉ mở project khi bạn sẵn sàng chờ bước này hoàn tất.

**Phạm vi setup server từ đầu:** cài Linux Dedicated Server module, tạo local Linux server artifact, audit dependency và chạy localhost/headless smoke. Phạm vi này không tạo tài khoản hosting, không deploy Edgegap/PlayFab MPS, không mua capacity và không phát sinh chi phí cloud. Provider deployment chỉ bắt đầu bằng task/permission riêng sau khi local artifact và network benchmark pass.

## 2. Kiểm tra tĩnh nhẹ — không mở Unity

Tại PowerShell:

```powershell
Set-Location 'D:\2D_Game_new'
.\tools\validation\validate-docs.ps1
.\tools\validation\validate-repo.ps1
```

Dấu hiệu thành công là hai script kết thúc với thông báo validation passed. Các script đọc cấu trúc repo, JSON, package pins, link, dependency asmdef, narrative graph/localization/outcome và code-policy regex; .NET SDK compile syntax pure Farming/Fishing/LiveOpsProgression/Narrative Domain. Chúng không refresh/compile Unity project và không chạy NUnit/scene/game.

## 2A. Git baseline, DOTween intake và hai Codex CLI worktree — `PENDING USER-RUN`

Hai CLI không được cùng sửa `D:\2D_Game_new`. Mỗi CLI cần một Git worktree/branch riêng; package vendor chỉ import **một lần** trên integration branch trước khi tạo hai worktree. Official Codex worktree guidance cũng yêu cầu project nằm trong Git repository để mỗi phiên có checkout/branch độc lập.

### Trạng thái và prerequisite

- Repo root hiện đã có `.git` cục bộ trên branch `main` do một lượt chuẩn bị trước, nhưng chưa có commit/remote/push. Không cần chạy `git init` lần nữa và agent không được tự xóa `.git`.
- Root `.gitignore` bỏ qua hai rollback Unity source `game/LangHong.Unity*` và `tmp/`; canonical source duy nhất để commit là `game/LangHong`.
- Git LFS phải sẵn sàng trước baseline để các file PSD/PSB/Aseprite/audio/video/font/FBX/Blend dùng rules trong `.gitattributes`.
- Đóng Unity và hai CLI trước khi tạo/move worktree. Không đặt worktree con bên trong `D:\2D_Game_new`.

### Baseline do người dùng chạy — khoảng 3–10 phút, chưa tính upload LFS

```powershell
Set-Location 'D:\2D_Game_new'
git status --short --branch
git lfs install --local
git check-ignore -v 'game/LangHong.Unity' 'tmp/art-redo'
git lfs track
git add --all
git status --short
git commit -m 'chore: establish Lang Hong production baseline'
```

Trước `git add --all`, review file video/reference lớn và secret; không commit `.env`, key/keystore/token hoặc Unity `Library/Temp/Logs/UserSettings`. `git check-ignore` phải xác nhận rollback/scratch bị ignore. Sau commit mới thêm remote riêng của người dùng và push bằng URL/quyền do người dùng chọn; không ghi URL/token vào docs hoặc command history chia sẻ.

### DOTween optional intake — khoảng 5–20 phút + compile, chỉ người dùng chạy

DOTween không chặn Domain/Server/Lane A. Nếu muốn dùng cho client/UI, intake một lần trước khi tạo hai worktree:

1. Tạo branch `chore/dotween-intake` từ baseline.
2. Trong canonical `game/LangHong`, import exact DOTween version từ nguồn chính thức/Asset Store mà người dùng có quyền dùng; ghi version, source và license receipt/notes phù hợp.
3. Sau import, mở **Tools → Demigiant → DOTween Utility Panel → Setup DOTween...**. Chỉ bật module thật sự dùng. Vì project có custom asmdef, dùng Utility Panel tạo DOTween asmdef; giữ `DOTweenSettings.asset` và generated asmdef trong source control.
4. Chỉ thêm DOTween reference vào `*.Presentation`/`*.Presentation.Editor`; không reference từ Domain/Application/Contracts/Infrastructure/ServerHost. Xem [ADR-0015](../adr/ADR-0015-presentation-tweening-boundary.md).
5. Chờ import/compile sạch, chạy lại static validators và kiểm server dependency graph. Một View sample phải có interrupt/disable/re-enable/instant/reduced-motion path; runtime/device/DGS evidence chưa chạy vẫn `PENDING USER-RUN`.
6. Commit package/settings/asmdef/source một lần, merge vào `main`, rồi mới tạo worktree. Không import DOTween riêng trong Lane A/Lane B.

DOTween Pro, FishNet, Fusion, VContainer, UniTask hoặc framework khác **không cần cài trước**. Pro chỉ review khi có acceptance case cần tool Pro; FishNet/Fusion chờ Linux DGS + benchmark plan gate; DI/async library chờ code chứng minh built-in pattern là bottleneck.

### Tạo hai worktree sau baseline/vendor commit — khoảng 1–3 phút

```powershell
Set-Location 'D:\2D_Game_new'
git worktree add 'D:\2D_Game_new-wt-platform' -b 'agent/platform-server-release' main
git worktree add 'D:\2D_Game_new-wt-gameplay' -b 'agent/client-gameplay-content' main
git worktree list
```

- CLI A mở `D:\2D_Game_new-wt-platform` và nhận [prompt Lane A](agent-workstreams/codex-cli-lane-a-platform-server-release.md).
- CLI B mở `D:\2D_Game_new-wt-gameplay` và nhận [prompt Lane B](agent-workstreams/codex-cli-lane-b-client-gameplay-content.md).
- Không mở cùng canonical Unity project từ hai worktree cùng lúc; Unity `Library`/package import/serialized authoring chỉ ở integration checkout do người dùng điều phối.
- Hai lane không merge/push lẫn nhau. Integrator review từng commit, rebase/cherry-pick/merge theo milestone, rồi cập nhật `CURRENT`/`PRODUCTION_EVIDENCE`/`CHANGELOG` một lần.

**Dấu hiệu thành công:** baseline có commit + remote do người dùng kiểm soát; `git worktree list` có ba checkout khác path/branch; rollback/scratch không staged; LFS rule active; DOTween nếu chọn đã compile từ một integration commit và static rule chặn ngoài Presentation. Cho đến khi người dùng cung cấp log/commit/evidence, toàn bộ mục này là `PENDING USER-RUN`.

## 3. Mở project và setup lần đầu

1. Trong Unity Hub, chọn **Open** → `D:\2D_Game_new\game\LangHong`.
2. Dùng đúng Editor `6000.5.7f1`.
3. Chờ Package Manager/import/compile kết thúc và Console không còn compiler error.
4. Không chạy menu **Làng Hóng → Setup → Apply Phase 0 Scaffold**; migration đã đặt scene/settings bằng file.

Menu setup có gọi `AssetDatabase.Refresh`, nên không cần chạy lại sau mỗi thay đổi.

### 3A. First import sau clean migration `6000.5.7f1` — `PARTIAL PASS`, platform gates pending

Canonical decision/gate: [ADR-0007](../adr/ADR-0007-unity-6-5-supported-update-adoption.md). Unity 6.5 là Supported Update release, không phải LTS. Ngày 2026-08-09, canonical `game/LangHong` đã package-resolve/import/compile và EditMode pass `6/6`; hướng dẫn dưới đây vẫn là runbook tái lập và cho các platform gate chưa chạy.

**Prerequisite**

1. Giữ local rollback hiện có; không xóa project/baseline cũ trước khi các gate 6.5 pass.
2. Editor `6000.5.7f1`, Android Build Support và Windows Build Support đã có. Linux Dedicated Server Build Support có thể cài sau trước Linux gate.
3. Đóng mọi Unity process khác đang dùng project; xác nhận đủ dung lượng cho package cache/Library import.
4. Tạo Git baseline trước khi bắt đầu author serialized content mới.

**Thao tác do người dùng chạy**

1. Unity Hub → **Open/Add project from disk** → `D:\2D_Game_new\game\LangHong` → chọn `6000.5.7f1`.
2. Chờ Package Manager resolve Addressables `2.9.1`, Localization `1.5.12` và loại package template không dùng; chờ import/compile hoàn tất.
3. Không chạy **Làng Hóng → Setup → Apply Phase 0 Scaffold**.
4. Xác nhận Console không có compiler error, Bootstrap scene tồn tại và `Packages/packages-lock.json` đã cập nhật; lưu Console/Editor log.
5. Chạy từng gate độc lập: EditMode → Windows client/smoke → Android build/device smoke. Linux DGS/dependency audit để sau khi cài module.

**Thời gian và side effect dự kiến**

- First import/resolve có thể mất 5–30 phút tùy mạng, SSD và package cache.
- Unity sẽ cập nhật `packages-lock.json`, import source/asmdef và có thể migrate serialized scene/settings 6.5.
- Evidence cũ của `6000.3.12f1` không tự động chuyển thành evidence cho 6.5.

**Artifact cần giữ**

- `ProjectVersion.txt`, `Packages/manifest.json`, `Packages/packages-lock.json` sau resolve;
- Editor/Package Manager/Console log đầu tiên;
- `editmode-results.xml`, từng `*-build.log` và artifact Windows/Android/Linux tương ứng;
- diff/snapshot của serialized asset/settings đã migrate.

**Dấu hiệu thành công**

- Console không có compiler error; package graph resolve ổn định;
- toàn bộ EditMode suite hiện hành pass; không dùng count legacy làm bằng chứng cho World/Social code mới;
- Windows startup/shutdown smoke, Android IL2CPP device smoke và Linux Dedicated Server build pass;
- server dependency audit không kéo Presentation/UI;
- Addressables/Localization, TextMeshPro font atlas, PSD/Aseprite/SpriteSkin và Bootstrap scene có smoke evidence.

Nếu fail, đóng Editor và restore toàn bộ baseline; không rollback bằng cách chỉ sửa tay `ProjectVersion.txt`.

## 3B. Author local overworld foundation — `PENDING USER-RUN`

Code foundation đã có trong `Modules/World`, `Modules/SocialPartyShard` và client/server composition root. Các bước dưới đây tạo **serialized assets/scene/prefab do người dùng author trong Editor**; agent không tự mở Unity hoặc runtime-build hierarchy.

**Prerequisite**

1. Tạo Git baseline trước khi sinh serialized content mới; giữ rollback source hiện có.
2. Hoàn thành first import/compile `6000.5.7f1`, Console không có compiler error.
3. Package resolve đúng Addressables `2.9.1`, Input System `1.20.0`, URP `17.5.0`; chưa cần FishNet/Fusion, PlayFab hoặc tài khoản hosting.
4. Dùng Input Actions hiện có tại `Assets/_Project/Settings/InputSystem_Actions.inputactions`; action `Player/Move` là `Vector2`.

**Tạo typed profile/catalog — khoảng 5–10 phút**

1. Trong Project window tạo thư mục authoring phù hợp dưới `Assets/_Project/Content/Catalogs/World` và `Assets/_Project/Settings/World`; giữ `.meta` trong version control.
2. Create → **Làng Hóng → World → Simulation Profile**. Dùng một dev profile rõ tên/version. Candidate để smoke nhanh, chưa phải production balance:

   | Field | Dev candidate |
   |---|---:|
   | Simulation ticks/second | `30` |
   | Maximum catch-up ticks/frame | `4` |
   | Position Q/world unit | `1000` |
   | Maximum step/tick Q | `100` |
   | Minutes/day | `1440` |
   | Ticks/game minute | `15` |
   | Dawn / Day / Dusk / Night start | `300 / 420 / 1080 / 1200` |
   | Initial minute | `480` |

   Bounds phải theo kích thước test map và chứa initial/spawn position; không copy một bounds tùy ý sang farm/hub production. Mọi số trên nằm trong asset config để thay/profile được, không đưa vào MonoBehaviour.
3. Create → **Làng Hóng → World → Day Night Visual Profile**. Author Gradient + Intensity Curve dựa [Visual Style Bible §6](../product/visual-style-bible.md#6-lighting-time-of-day-và-weather); giữ character silhouette đọc được ở Night và không dùng bloom để cứu base value yếu.
4. Create → **Làng Hóng → World → Zone Catalog** và **Zone Transition Target**. Dev ID đề xuất có namespace/version rõ như `zone.foundation.test` và `spawn.entry`; không dùng scene filename làm business ID.

**Author Bootstrap/player và Addressable test zone — khoảng 15–30 phút**

1. Duplicate `Assets/_Project/Settings/Scenes/URP2DSceneTemplate.unity` thành một test zone trong `Assets/_Project/Scenes/World/`; giữ scene này ngoài Built-in Build Settings và mark Addressable trong group dev riêng.
2. Trong test zone, author environment/collision tối thiểu và một root có `ZoneSpawnPointRegistry`. Thêm đúng một entry `spawn.entry` trỏ tới authored Transform; duplicate/missing ID sẽ bị transition reject.
3. Trong `Bootstrap.unity`, author một persistent player root/prefab có SpriteRenderer/Animator presentation, `LocalWorldRunner` và Transform actor. Bind Simulation Profile + `Player/Move`. Không dùng Dynamic Rigidbody2D hoặc Animator event làm movement truth.
4. Thêm Global Light 2D + `DayNightLightingPresenter`, bind runner/light/visual profile. Camera/Pixel Perfect/occlusion được author trong Editor; không tạo bằng code.
5. Thêm `ClientWorldRuntimeHost`, bind Zone Catalog, Simulation Profile, runner và initial Zone Transition Target. Catalog entry phải map `zone.foundation.test` tới AssetReference của test scene; target map tới `spawn.entry`.
6. Nếu thêm loading/error UI, dùng prefab uGUI + TextMeshPro có serialized reference. `TransitionCompleted` trả typed result/error để Presenter bind; không dựng Canvas/button runtime.

**Thao tác kiểm tra do người dùng chạy — khoảng 5–15 phút sau compile**

1. Test Runner → EditMode → chạy `LangHong.World.Tests` và `LangHong.SocialPartyShard.Tests` cùng suite hiện có.
2. Play `Bootstrap`: Addressables load test zone additive, resolve `spawn.entry`, player xuất hiện đúng vị trí, WASD/stick đi được và tốc độ chéo không nhanh hơn trục thẳng.
3. Tăng tốc dev clock nếu cần để quan sát `Dawn → Day → Dusk → Night → next day`; kiểm silhouette/noon-night theo Visual Style Bible.
4. Trigger lại cùng zone/spawn và một target invalid để xác nhận không duplicate scene/player; invalid target giữ current zone và trả error.
5. Mở Addressables Event Viewer/Profiler nếu cần một lượt để xác nhận handle được unload khi chuyển/rollback; sau đó lưu Console log/screenshot.

**Side effect và artifact**

- Unity import/compile tạo/cập nhật Library, `packages-lock.json` nếu chưa resolve, `.meta`, Addressables settings/catalog, profile assets và serialized scene/prefab.
- Artifact cần commit/review: profile/catalog/target asset + `.meta`, Bootstrap/test-zone/prefab diff, Addressables group/schema, EditMode XML, Console log và gameplay-size noon/night screenshot.
- Success: compile sạch; World/Social tests pass; Bootstrap → zone additive + typed spawn thành công; movement/day-night chạy; invalid transition rollback; không có presentation dependency trong Server assembly.

Cho tới khi người dùng/CI chạy, toàn bộ compile/EditMode/PlayMode/Addressables/device evidence ở mục này là `PENDING USER-RUN`.

## 3C. Chat/emote UI và local development gateway — `PENDING USER-RUN`

1. Chỉ author UI sau khi 3B compile sạch: uGUI/TMP prefab cho collapsed feed, drawer, input/draft/error và emote wheel; list động pool item prefab đã author.
2. Tạo một client composition adapter dùng `LocalDevelopmentSocialGateway` **chỉ trong Editor/Development Build**, truyền allowlist `EmoteId` từ catalog. Gateway này giúp local UI loopback và kiểm idempotency, không phải moderation production.
3. Bind UI intent tới `SendChatMessageHandler`/`SendEmoteHandler`; giữ cùng idempotency key khi retry. Chỉ hiển thị public message/emote sau accepted receipt.
4. Test keyboard safe idle, safe area, touch target, reduced motion, mute và error code localized. Không mở Zone free text/Kênh Làng/Loa Làng production trước provider/privacy/retention/abuse/cost gate.

Expected time `15–30 phút` cho greybox prefab sau compile; side effect là prefab/catalog/localization asset mới. Success là chat/emote loopback không duplicate, text invalid/unknown emote bị reject và release build không dùng local pass-through gateway. UI/provider/load evidence vẫn `PENDING USER-RUN`.

## 4. Phase 0 combat rig reuse benchmark

Prerequisite: Editor `6000.5.7f1` đã resolve package graph, không còn compiler error, package `2D Animation` + `2D Sprite` hoạt động và có graphics device nếu cần evidence PNG.

1. Mở project canonical `game/LangHong`; chờ import hai texture mới và compile, thường khoảng `1–3 phút` tùy Library cache.
2. Chọn **Làng Hóng → Art → Build Phase 0 Combat Rig Benchmark**, rồi chọn `config/art/rig-profiles/phase0-villager-combat-rig.v0.1.json`. Builder schema v5 xác nhận neutral cùng SHA của 32 action-frame PNG, kiểm tra alpha SkinA/SkinB theo từng frame, import `FullRect` với feet pivot chung, rồi regenerate Sprite Library, prefab có `CombatFrameSwapPresenter`, shared frame-index `Idle`/`Run`/`Attack`, benchmark scene và evidence.
3. Mở Test Runner → EditMode và chạy `CombatRigReuseTests`; sau đó xem scene `Assets/_Project/Scenes/ArtBenchmarks/Phase0VillagerRigReuse.unity` ở 100% gameplay zoom.

Thời gian tương đối cho import 32 PNG + builder + bốn EditMode test là `2–5 phút` sau compile. Side effect: scene hiện tại được thay bằng scene benchmark; prefab/controller/clip/library/material cùng đường dẫn bị regenerate, importer chuyển frame về `FullRect`/Point/Uncompressed và clip cũ chỉ-rung-Transform bị thay bằng stepped `actionIndex/frameIndex` curves. Artifact mong đợi là `artifacts/art-benchmark/phase0-villager-combat-intact-neutral.png`, `phase0-villager-combat-intact-motion.png`, `phase0-villager-combat-intact-frame-swap.json` và XML test hiện hành.

Dấu hiệu thành công: Console có `Complete-frame combat animation benchmark built`; mỗi nhân vật có đúng một `SpriteRenderer` + một `CombatFrameSwapPresenter`, không `SpriteSkin`/bone/child anatomy; Idle thật sự đổi 4 frame, Run đổi 6 frame và Attack đổi 6 frame với non-uniform cadence. SkinB phải giữ cùng pose/alpha nhưng đổi palette; clip chỉ bind `actionIndex/frameIndex`, không Transform và không AnimationEvent. Bốn presentation tests pass. Sau technical pass vẫn xem GIF/scene ở gameplay size để reject identity/motion drift. Cho tới khi người dùng chạy, schema v5 Unity evidence là `PENDING USER-RUN`; evidence schema v2/v3 là rejected/stale và schema v4 chỉ là fallback lịch sử.

### 4.1 Optional local Unity MCP automation

Project pin editor-only automation package `com.coplaydev.unity-mcp` tại tag `v10.0.0`; local Codex skill nằm ở `C:\Users\nhatb\.codex\skills\unity-mcp-skill`, `uv/uvx` phải có trong PATH. Khi package import xong, Console phải có `StdioBridgeHost started` và `.codex/config.toml` phải có block `[mcp_servers.unityMCP]` trỏ tới `mcpforunityserver==10.0.0`. Khởi động lại Codex sau lần setup đầu để tool/resource Unity xuất hiện native trong task mới.

MCP chỉ dùng cho Editor discovery, build menu, test và screenshot; không phải runtime/gameplay dependency, không gọi asset-generation provider và không thay manual gate. Screenshot QA phải copy ra `artifacts/art-benchmark/`, sau đó xóa `Assets/Screenshots` để ảnh evidence không lọt vào player build. Trước client/server build phải dependency-audit xác nhận assembly/tooling MCP không được ship; nếu package runtime assembly xuất hiện trong artifact thì remove package cho build hoặc tạo ADR/fork editor-only trước khi tiếp tục.

### 4A. Intake motion miễn phí qua Mixamo + Blender — user-auth step

**Prerequisite**

- Adobe ID cá nhân và animation humanoid đã chọn trên Mixamo; người dùng tự kiểm tra/ghi terms tại lúc tải.
- Blender portable `5.2.0 LTS` tại `C:\Users\nhatb\AppData\Local\LangHongTools\Blender-5.2.0\blender-5.2.0-windows-x64\blender.exe`.
- Không upload character/reference chưa có quyền; không dùng Enterprise/Federated ID cho Mixamo.

**Thao tác do người dùng chạy**

1. Đăng nhập Mixamo, chọn animation, tải FBX về thư mục source ngoài Unity `Assets`.
2. Chạy exporter, thay các placeholder bằng record thật:

```powershell
$blender = 'C:\Users\nhatb\AppData\Local\LangHongTools\Blender-5.2.0\blender-5.2.0-windows-x64\blender.exe'
$exporter = 'D:\2D_Game_new\tools\content-pipeline\blender\export-mixamo-motion.py'

& $blender --background --python $exporter -- `
  --input 'D:\path\to\downloaded-motion.fbx' `
  --output 'D:\2D_Game_new\content-source\motion\mixamo\motion-id.motion-source.json' `
  --fps 12 `
  --source-id 'mixamo.motion-id.v001' `
  --source-url 'https://www.mixamo.com/' `
  --source-license 'Adobe Mixamo terms recorded at acquisition' `
  --rights-note 'Downloaded by the project owner for this project'
```

**Thời gian/side effect/artifact**

- Download + export thường 5–15 phút mỗi motion; không mở Unity và không gọi dịch vụ tính phí.
- Exporter mở Blender headless, import FBX trong scene tạm và chỉ ghi một `*.motion-source.json`; không sửa FBX gốc.
- JSON chứa SHA-256, license note, resolved bones và sample local XYZ ở 12 fps; trạng thái mặc định là `motion_reference_pending_2d_projection_and_human_review`, `runtimeEligible=false`.

**Dấu hiệu thành công**

- Blender exit code `0`, stdout in đúng đường dẫn JSON và record có `root`, `chest`, hai upper arms, hai upper legs.
- Technical-art owner chọn đúng trục side-view, retarget vào rig chuẩn và review feet/root, silhouette, joint overlap ở target camera trước khi tạo clip Unity.
- FBX/raw motion không nằm trong runtime `Assets`; clip Unity không có authoritative AnimationEvent.

### 4B. Character sprite in-game validation và feedback loop — `PENDING USER-RUN`

Canonical lifecycle và failure routing nằm tại [AI-assisted art pipeline §15](ai-assisted-2d-art-pipeline.md#15-flow-chung-rough-sprite--runtime--in-game-iteration). Chỉ chạy bước này khi một action đã qua GIF/human cleanup/static export gate và có approved-for-import candidate; không import trực tiếp full-sheet rough, prompt, reference hoặc raw generation.

**Prerequisite**

1. Mỗi action có transparent frame PNG, semantic action ID, frame duration, loop/one-shot flag và feet/root pivot; weapon action có socket/origin metadata.
2. Processor report xác nhận zero empty/output-edge/paste-clamp; grounded action dùng cùng scale profile.
3. Candidate source/version và rollback export trước đó được giữ riêng; provenance draft có input/tool/model/human owner.
4. Người dùng chủ động cho phép mở Unity trong task hiện tại; nếu chưa có thì giữ `PENDING USER-RUN`.

**Thao tác do người dùng chạy**

1. Mở `D:\2D_Game_new\game\LangHong` bằng Unity `6000.5.7f1`, chờ import/compile hết và xác nhận Console không có compiler error.
2. Import chỉ approved candidate exports vào authoring path của client; Point filter, Compression None, mipmap off, shared custom feet pivot. Không đưa `raw/`, `references/`, prompt hoặc layered source vào runtime `Assets`.
3. Bind action vào authored prefab/catalog bằng complete-frame `SpriteRenderer` swap. Không thêm `SpriteSkin`/weighted mesh cho flattened source và không dùng AnimationEvent làm hit authority.
4. Mở art benchmark/combat test scene, xem ở 100% gameplay zoom và phát từng action độc lập: idle, walk, run, jump, từng attack, hit/block/whiff branch và weapon/VFX composite liên quan.
5. Quay video hoặc frame-step capture; ghi `asset ID`, version, action ID, frame/transition lỗi, camera/PPU, device và mô tả triệu chứng.
6. Chạy EditMode/prefab validation phù hợp và target-device smoke nếu candidate dự kiến được promote. Gửi evidence/log/capture lại để phân loại theo pipeline §15.3.

**Thời gian và side effect dự kiến**

- Import/compile + scene review thường `5–15 phút` cho một action family sau khi project đã warm; device smoke có thể thêm `10–30 phút`.
- Unity có thể tạo/cập nhật `.meta`, importer settings, prefab/controller/catalog và Library cache. Scene/prefab serialized phải được lưu có chủ đích; không overwrite approved rollback export.

**Artifact cần giữ**

- transparent exports + source/provenance hash;
- importer/pivot/tag/duration/socket metadata;
- prefab/catalog diff;
- gameplay-size screenshot hoặc video có action/version;
- Console/EditMode/device log;
- reject reason và stage quay lại nếu fail.

**Dấu hiệu thành công**

- identity/readability chấp nhận được ở gameplay size; không chỉ đẹp khi zoom lớn;
- idle/walk/run loop không pop; walk/run đổi chân sạch, root/feet/pivot ổn định;
- jump có landing; attack có anticipation/contact/follow-through/recovery;
- weapon/VFX socket, sorting và branch presentation đúng; gameplay hit/timing vẫn khớp simulation;
- không crop, alpha fringe, scale drift, filter blur hoặc device-only artifact;
- evidence được gắn đúng source/version và candidate mới chỉ promote sau art/technical/rights gate.

Nếu fail, không sửa ngẫu nhiên toàn sheet. Dùng symptom routing tại pipeline §15.3 để quay về đúng stage nhỏ nhất, giữ approved version trước làm rollback và review lại action bị ảnh hưởng.

### 4C. Asset production catalog + Aseprite export — `PENDING USER-RUN`

**Prerequisite:** Aseprite CLI có bản quyền/quyền sử dụng phù hợp và đường dẫn thật tới `aseprite.exe`. Catalog/scaffold không cần Unity, server hoặc cloud; generation provider chỉ được gọi sau khi brief/rights lock.

**Scaffold một asset — khoảng 1–2 phút**

```powershell
cd D:\2D_Game_new
.\tools\content-pipeline\new-art-asset-workspace.ps1 `
  -AssetId 'env.delta_fw.terrain.path_dirt.v001'
```

Side effect: tạo workspace dưới `sourceRoot` đã khai trong [production catalog](../../content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json) và một `*.brief.json` draft. Không dùng `-Force` trừ khi chủ động thay brief draft; script không tự generate ảnh, download reference hoặc mở Unity.

Success sign: Console in `Created draft art workspace`, brief có stable ID/file stem/address/atlas khớp catalog và toàn bộ trường `DRAFT:` vẫn rõ để human điền. Sau khi điền function/material/evidence/reference/rights, chạy:

```powershell
.\tools\content-pipeline\validate-art-records.ps1
```

Chỉ đổi brief sang `locked` khi validator pass, không còn `DRAFT:` và rights review approved.

**Export source Aseprite đã human-cleanup — khoảng dưới 1 phút mỗi source nhỏ**

```powershell
.\tools\content-pipeline\export-aseprite-source.ps1 `
  -AsepritePath 'C:\path\to\aseprite.exe' `
  -SourcePath 'D:\path\to\env_delta_fw_terrain_path_dirt_v001.aseprite' `
  -OutputDirectory 'D:\path\to\exports' `
  -ExportRevision r001
```

Side effect/artifact: tạo `__r001.png`, `__r001.json` và `__r001.export.json` có SHA-256; không overwrite `.aseprite`. Success sign: ba file tồn tại, JSON có tags/slices cần thiết và manifest giữ `runtimeEligible=false`.

Unity Aseprite import, Sprite Atlas V2, Addressables group/label, gameplay-size scene/noon/night/rain, target-device profile và art/cultural/technical/rights release approval vẫn `PENDING USER-RUN/review`. Raw generation/reference nhạy cảm không được copy vào `Assets`.

## 5. EditMode test do người dùng chạy

Lựa chọn nhẹ nhất trong Editor: **Window → General → Test Runner → EditMode → Run All**.

Hoặc chạy batch khi bạn chủ động muốn:

```powershell
Set-Location 'D:\2D_Game_new'
.\tools\validation\invoke-unity-validation.ps1
```

Kết quả nằm ở `artifacts/unity-validation/editmode-results.xml`; log nằm ở `artifacts/unity-validation/editmode-tests.log`. Source hiện có Combat Domain/Presentation, World, SocialPartyShard, Farming, Fishing, LiveOpsProgression và Narrative suites; count chính xác chỉ được ghi từ XML sau compile/discovery trên Unity `6000.5.7f1`. Sau khi sửa code, chỉ coi change đã pass khi XML mới xác nhận toàn bộ suite được discover và không có fail/skip ngoài policy đã duyệt.

### 5A. Farm/Fishing/Quest/Narrative pure foundation — `PENDING USER-RUN`

**Prerequisite**

- Unity `6000.5.7f1` mở đúng project `D:\2D_Game_new\game\LangHong` và package resolve xong.
- Không cần author scene/prefab, không cần mạng, FishNet, PlayFab hoặc Linux module để chạy bốn pure suite.

**Thao tác**

1. Chờ Console compile hết; nếu có lỗi, lưu lỗi compiler đầu tiên thay vì tiếp tục author content.
2. Mở **Window → General → Test Runner → EditMode**.
3. Chạy riêng `LangHong.Farming.Tests`, `LangHong.Fishing.Tests`, `LangHong.LiveOpsProgression.Tests`, `LangHong.Narrative.Tests`; sau đó chạy `Run All` để phát hiện dependency/regression liên module.
4. Lưu/export XML nếu Test Runner hỗ trợ hoặc dùng batch script ở §5; gửi XML/log/ảnh Console lại cho project.

**Thời gian/side effect/artifact**

- Import/compile lần đầu thường `2–10 phút`; bốn pure suite thường dưới một phút sau khi warm.
- Unity có thể tạo Library cache và import `.meta`; không tạo cloud account, network request, scene hoặc economy data.
- Artifact mong đợi: Console compile sạch và `editmode-results.xml`/ảnh Test Runner có đủ bốn assembly test.

**Dấu hiệu thành công**

- Farming: plant/stage/care-idempotent/harvest/clock-regression pass.
- Fishing: deterministic trace/catch/break/slack/grace-reset pass.
- LiveOpsProgression: matching/filter/cap/completion/terminal state pass. Inbox/dedup vẫn chờ Application/persistence test.
- Narrative: graph reference/reachability/cycle, fact condition, deterministic transition, terminal session và typed outcome pass. Persistence/optimistic concurrency/outbox vẫn chờ Application/integration test.
- Không assembly Domain nào reference `UnityEngine`; dependency validator vẫn pass.

Đây mới là evidence cho pure rules. Feel/touch/animation/save/backend replay/claim vẫn `PENDING USER-RUN/CI`, không được suy ra từ EditMode pass.

## 6. Build từng target — chạy độc lập, không chạy cả bộ

Đặt biến dùng chung trong phiên PowerShell:

> Các lệnh dưới đây trỏ tới canonical Editor `6000.5.7f1`. Chỉ chạy sau khi first import/compile ở bước 3A không còn compiler error.

```powershell
$unityEditor = 'C:\Program Files\Unity\Hub\Editor\6000.5.7f1\Editor\Unity.exe'
$unityProject = 'D:\2D_Game_new\game\LangHong'
$buildLogs = 'D:\2D_Game_new\artifacts\unity-validation'
New-Item -ItemType Directory -Path $buildLogs -Force | Out-Null
```

### Windows client

```powershell
& $unityEditor -batchmode -nographics -quit -projectPath $unityProject `
  -executeMethod LangHong.Bootstrap.Editor.BuildCommands.BuildWindowsClient `
  -logFile "$buildLogs\windows-build.log"
```

Artifact dự kiến: `artifacts/builds/windows-client/LangHong.exe`.

### Android client

Trong Unity Hub, bảo đảm `Android Build Support`, Android SDK/NDK và OpenJDK đều đã cài, rồi chạy:

```powershell
& $unityEditor -batchmode -nographics -quit -projectPath $unityProject `
  -executeMethod LangHong.Bootstrap.Editor.BuildCommands.BuildAndroidClient `
  -logFile "$buildLogs\android-build.log"
```

Artifact dự kiến: `artifacts/builds/android-client/LangHong-dev.apk`. Đây là gate đang `PENDING USER-RUN` sau khi bổ sung Android JNI module.

### Linux Dedicated Server

Trước hết vào Unity Hub → Installs → `6000.5.7f1` → Add modules và cài **Linux Dedicated Server Build Support**. Sau đó chạy:

```powershell
& $unityEditor -batchmode -nographics -quit -projectPath $unityProject `
  -executeMethod LangHong.Bootstrap.Editor.BuildCommands.BuildLinuxDedicatedServer `
  -logFile "$buildLogs\linux-server-build.log"
```

Artifact dự kiến: `artifacts/builds/linux-server/LangHong.Server`. Chỉ sau khi build này pass mới xác nhận server assembly không kéo presentation ở build thực.

## 6. Cách báo kết quả để cập nhật evidence

Gửi một trong các dữ liệu sau:

- dòng cuối Console/log có `Succeeded` hoặc lỗi đầu tiên;
- file `*-build.log` tương ứng;
- `editmode-results.xml`;
- ảnh Unity Console nếu chạy trong Editor.

Agent sẽ phân tích log, sửa đúng lỗi và cập nhật [CURRENT.md](../status/CURRENT.md). Không cần gửi toàn bộ `Library/` hoặc artifact build.

## 7. Lỗi đã biết

- Manifest 6.5 pin Input System `1.20.0`, URP `17.5.0`, Addressables `2.9.1`, Localization `1.5.12` và Test Framework `1.7.0`. Lượt resolve canonical ngày 2026-08-09 xác nhận URP built-in thực tế là `17.5.0`; manifest đã được đồng bộ với package lock thay vì giữ request `17.6.0` không được Editor này resolve.
- Android module đã cài và manifest có `com.unity.modules.androidjni: 1.0.0`, nhưng Android build/device smoke chưa được xác nhận.
- Linux server build sẽ fail hoặc target không xuất hiện nếu thiếu module Linux Dedicated Server.
- Package/import lần đầu có thể lâu; không đóng Editor giữa package resolve nếu không có lỗi treo rõ ràng.
- Unity 6.5 là Supported Update, không phải LTS; khi 6.5 không còn là Update hiện hành hoặc trước creator alpha phải review lại Editor line.
- Photon Fusion 2.1.1 chưa liệt kê Unity 6.5 trong requirements tại ngày 2026-08-08; benchmark trên 6.5 cần vendor support, evidence spike hoặc cập nhật ADR-0002.
