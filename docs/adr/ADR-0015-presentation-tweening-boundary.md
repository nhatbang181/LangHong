# ADR-0015: DOTween chỉ là presentation adapter, không làm gameplay truth

**Trạng thái:** Proposed  
**Ngày:** 2026-08-13  
**Owner:** Technical Lead + Client/UI Lead  
**Thay thế bởi:**

## Bối cảnh

Làng Hóng cần motion cho menu, HUD, popup, camera feedback và vật thể trang trí để giao diện có nhịp, nhưng tween library là dependency dùng xuyên nhiều feature và dễ bị lạm dụng làm timer, movement hoặc hit timing. Project hiện dùng asmdef phân tầng và Linux Dedicated Server phải tuyệt đối không kéo UI/presentation. Người dùng dự kiến tự cài DOTween trước khi hai Codex CLI bắt đầu implementation song song, nên boundary phải được khóa trước package intake.

DOTween chưa có trong `Packages/manifest.json` hoặc canonical Unity source tại thời điểm lập ADR. Việc import, chạy Utility Panel, package resolve và compile vẫn là thao tác do người dùng chủ động theo manual execution gate.

## Decision drivers

- motion UI/camera/VFX đủ mượt nhưng không làm bẩn Domain/Application;
- có instant/reduced-motion fallback và không khóa product vào một vendor;
- không có tween orphan, callback sau khi View bị hủy hoặc allocation spike khó kiểm soát;
- Linux DGS dependency graph không chứa DOTween/UI/Presentation;
- một lần setup/version/license rõ ràng cho mọi worktree, không import package riêng trên từng branch;
- có thể thay asset/prefab mà không đổi gameplay rule hoặc transport contract.

## Các phương án

### A — Không dùng tween library, tự viết coroutine/animation cho từng View

Ít dependency nhưng dễ tạo nhiều implementation lifecycle/easing/cancellation khác nhau, khó giữ reduced-motion và làm tốn thời gian solo. Vẫn giữ làm rollback tối thiểu qua instant transition/Animator authored.

### B — DOTween Free sau một project-owned presentation port

API và tooling đủ cho UI/camera feedback thông thường. Rủi ro chính là code gọi `DG.Tweening` lan sang gameplay, lifecycle không được kill và asmdef/package setup lệch giữa máy. Có thể giảm bằng adapter, asmdef rule, settings trong source control và static validation. Đây là candidate được chọn để spike.

### C — DOTween Pro hoặc framework animation/UI lớn hơn ngay từ đầu

Có thêm authoring component/tool nhưng tăng chi phí và dependency trước khi có acceptance workload. Chưa cần cho Phase 0; chỉ review lại khi prefab authoring chứng minh free/code lane tạo bottleneck thật.

## Quyết định

Chọn **B ở trạng thái Proposed** với các invariant:

1. `DG.Tweening`/DOTween asmdef chỉ được tham chiếu từ assembly `*.Presentation` hoặc `*.Presentation.Editor`. Domain, Application, Contracts, Infrastructure, ServerHost và backend không được biết DOTween.
2. Tween chỉ điều khiển presentation: UI transition, alpha/scale/anchored position, cosmetic prop, camera shake, VFX/audio parameter. Nó không quyết định world movement, simulation tick, hit window, cooldown, crop/fish timer, quest result, network interpolation truth hoặc economy mutation.
3. Product UI vẫn được author bằng prefab/scene theo ADR-0004. Không dùng DOTween component hoặc code để dựng runtime hierarchy.
4. Project-owned presenter/adapter phải có instant fallback, reduced-motion path, cancellation/kill khi disable/destroy và không phát business event từ completion callback nếu authoritative state chưa đổi.
5. DOTween version/source/license, `DOTweenSettings.asset`, module selection và generated asmdef phải được version-control một lần trên integration branch trước khi tách worktree. Không cài/update package riêng trong hai lane.
6. Không mua Pro trong Phase 0. Mở review riêng khi một acceptance case cần visual editor/component Pro và lợi ích đo được lớn hơn license/migration cost.
7. Không gọi `DOTween.Init` rải rác. Nếu cần global capacity/log/safe-mode setting, composition root Presentation sở hữu một configuration asset và profile bằng evidence.

## Hệ quả

### Tích cực

- gameplay/server không phụ thuộc tween vendor;
- cùng prefab có thể dùng DOTween, Animator authored hoặc instant fallback;
- thay sprite/UI skin/asset không đổi simulation;
- package rollback nhỏ vì dependency tập trung ở Presentation.

### Tiêu cực

- cần viết một lớp adapter/presenter mỏng thay vì gọi DOTween ở mọi nơi;
- một số sequence đặc thù vẫn cần lifecycle test;
- setup asmdef/settings phải được commit và giữ đồng bộ.

### Rủi ro và cách giảm

- **DOTween lọt vào server:** static code/asmdef validation + Linux DGS dependency audit.
- **Tween chạy sau View bị hủy:** link ownership/cancellation, kill trong lifecycle phù hợp và test disable/re-enable.
- **UI đẹp nhưng input chậm:** motion budget, skip/instant path và không chặn primary action bằng animation dài.
- **GC/allocation spike:** capacity/profile trên target Android; không tối ưu theo Editor desktop.
- **Update vendor phá Unity 6.5:** pin exact imported version, xem changelog và chạy lại compile/device/server graph gate trước merge.

## Cổng xác nhận

ADR chỉ chuyển `Accepted` khi người dùng/CI cung cấp đủ:

- canonical Unity project import + compile sạch với exact version/source đã ghi;
- generated DOTween asmdef và settings được giữ trong source control;
- static validation chặn `DG.Tweening`/DOTween reference ngoài Presentation;
- một prefab UI sample chứng minh play/interrupt/disable/re-enable/instant/reduced-motion không callback muộn;
- Windows + Android smoke không có startup/runtime exception hoặc allocation regression ngoài budget đã khóa;
- Linux DGS build/dependency graph không chứa DOTween, Presentation, UI hoặc rendering assembly.

Nếu một gate fail, giữ ADR `Proposed`, gỡ reference khỏi product code và dùng instant/Animator fallback; không sửa gameplay timing để né lỗi tween.

## Migration/rollback

- Giữ call site sau project-owned presentation interface; thay implementation bằng instant transition hoặc Animator mà không đổi Domain/Application API.
- Kill toàn bộ active tween do adapter sở hữu trước khi unload scene/prefab.
- Gỡ DOTween reference khỏi Presentation asmdef, xóa vendor package/settings theo hướng dẫn version tương ứng, compile lại và chạy server dependency audit.
- Không migrate save/protocol/ruleset vì tween không được sở hữu state bền vững.

## Nguồn

- DOTween official Get Started: https://dotween.demigiant.com/getstarted
- DOTween official download/changelog: https://dotween.demigiant.com/download
- DOTween official support/asmdef guidance: https://dotween.demigiant.com/support.php/documentation.php?api=Init
- [ADR-0004: prefab-authored UI](ADR-0004-prefab-authored-ui.md)
- [Coding và UI rules](../engineering/coding-and-ui-rules.md)

