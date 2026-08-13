# ADR-0007: Mục tiêu nâng lên Unity 6.5 Supported Update

**Trạng thái:** Proposed; package resolve/compile/EditMode pass, platform gates pending  
**Ngày:** 2026-08-08  
**Owner:** Technical Lead  
**Thay thế bởi:**

## Bối cảnh

Unity project ban đầu pin `6000.3.12f1`; evidence EditMode `4/4`, Windows build và headless smoke đều thuộc baseline đó. Ngày 2026-08-08, người dùng clean-created Universal 2D bằng `6000.5.7f1`; source/asmdef/tests và `.meta` Phase 0 đã được merge offline. Ngày 2026-08-09, owner xác nhận đường dẫn canonical là `game/LangHong`; `game/LangHong.Unity` chỉ còn là rollback source cục bộ. Cùng ngày, canonical project đã first-import/package-resolve/compile thành công, builder rig reuse return code `0` và EditMode pass `6/6`. Package lock resolve URP built-in `17.5.0`, vì vậy manifest được đồng bộ về graph thực tế này. Platform/build/profile gate vẫn phải chạy riêng.

Unity 6.5 bổ sung các capability liên quan trực tiếp đến game 2D/mobile như RenderSprite, Physics Core 2D, 2D Profiler, custom 2D light/shadow, on-tile post-processing, Android ThinLTO, uGUI API và Build Profile workflow. Người dùng đã xác nhận `6000.5.7f1` có sẵn trong Unity Hub và muốn dùng bản này nếu gate tương thích đạt.

Unity 6.5 **không phải LTS**. Theo release model chính thức, 6.5 là **Supported Update release**: production-ready, cùng mức QA/support với LTS trong thời gian nó còn là Update release hiện hành. Unity 6.3 mới là LTS hiện tại và được hỗ trợ đến tháng 12/2027.

## Decision drivers

- nhận sớm cải tiến 2D, URP/mobile, uGUI và Android trong giai đoạn foundation;
- tránh migrate muộn sau khi networking, prefab, animation và build pipeline đã khóa;
- giữ deterministic/server-authoritative boundary, không biến engine feature thành gameplay authority;
- không mất khả năng benchmark FishNet/Fusion do Editor chưa nằm trong support matrix của vendor;
- có rollback rõ ràng và evidence riêng cho Windows, Android, Linux Dedicated Server.

## Các phương án

### A — Giữ Unity 6.3 LTS

Ưu điểm: baseline đã có evidence; Photon Fusion 2 hiện liệt kê Unity `6.0.x` và `6.3.x`; vòng đời LTS rõ đến tháng 12/2027. Nhược điểm: bỏ lỡ hoặc phải tự thay thế các capability 6.5; migrate về sau có thể đắt hơn.

### B — Nâng có kiểm soát lên Unity `6000.5.7f1`

Ưu điểm: phù hợp project mới/đang giữa chu kỳ theo khuyến nghị Unity; nhận capability 2D/mobile mới trước khi content/network stack khóa. Nhược điểm: phải resolve lại package, rebuild `Library`, chạy lại toàn bộ platform gate; Unity 6.5 không có vòng đời hai năm như LTS và Photon Fusion chưa liệt kê 6.5 trong requirements tại thời điểm quyết định.

## Quyết định

- Chọn **B làm mục tiêu migration được đề xuất**: Unity `6000.5.7f1`.
- Filesystem/project pin migration đã xảy ra: `ProjectVersion.txt` là `6000.5.7f1`; package graph đã resolve/compile và EditMode canonical pass. ADR vẫn chưa Accepted cho đến khi Git baseline cùng Windows/Android/Linux và các smoke/profile gate còn lại có evidence.
- Capability watchlist, điều kiện sử dụng và phần không được biến thành dependency nằm trong [tech-stack-and-tradeoffs.md](../architecture/tech-stack-and-tradeoffs.md#11-unity-65-capability-watchlist).
- Không dùng Physics Core 2D, Rigidbody2D, Animator event, RenderSprite hoặc Sprite BlendShape làm nguồn sự thật hit/damage/tick. Chúng chỉ thuộc Presentation/tooling trừ khi một ADR sau chứng minh deterministic behavior phù hợp.
- Không dùng Stateful Cloud Code experimental thay Linux Dedicated Server cho realtime combat hoặc làm economy authority nếu chưa có ADR/security/transaction gate riêng.
- Cho phép `com.coplaydev.unity-mcp` tag `v10.0.0` (MIT) làm optional local Editor automation để refresh, gọi menu, chạy Test Runner và chụp Game/Scene view. Package/server không được làm gameplay authority, không được gọi provider tạo asset có phí và phải bị loại khỏi client/server artifact nếu dependency audit cho thấy runtime assembly được ship.
- Review lại Editor line trước creator alpha, khi Update release kế tiếp thay 6.5, hoặc khi Unity 6.7 LTS phát hành; không tự động nhảy minor giữa milestone.

## Hệ quả

### Tích cực

- feature 2D/mobile quan trọng được lưu thành watchlist có owner thay vì phụ thuộc trí nhớ/chat;
- migration diễn ra sớm, khi rollback còn rẻ;
- build/profile workflow có cơ hội dùng 2D Profiler, on-tile post-processing và Android ThinLTO từ foundation.

### Tiêu cực

- evidence `6000.3.12f1` không chứng minh `6000.5.7f1`;
- package 2D/URP/Input/Localization/Addressables có thể resolve sang graph khác;
- phải cài lại Android và Linux Dedicated Server modules đúng Editor version;
- phải theo nhịp Supported Update hoặc chuyển sang LTS phù hợp trước production lock.

### Rủi ro và cách giảm

- **Photon Fusion:** tại ngày 2026-08-08, Fusion 2.1.1 chỉ liệt kê Unity `6.0.x`, `6.3.x`. Trước benchmark phải có vendor support cho 6.5, evidence spike chấp nhận được, hoặc cập nhật ADR-0002 để ghi rõ waiver/phương án.
- **Package migration:** lưu baseline có thể phục hồi; không xóa Editor cũ cho đến khi gate pass; review diff serialized/package lock sau import.
- **Known issues:** đọc release notes `6000.5.7f1`, test Addressables/Localization, TextMeshPro font atlas, enter/exit Play Mode và Windows shutdown smoke.
- **Chưa có Git metadata tại canonical path:** `game/LangHong.Unity` hiện được giữ nguyên làm rollback source cục bộ; phải tạo Git baseline cho `game/LangHong` trước khi thêm serialized content production mới.
- **Editor MCP package có Runtime asmdef auto-referenced:** chỉ dùng cho local automation; trước mọi build phải audit managed dependency/output. Nếu stripping không loại sạch, remove package khỏi build graph hoặc maintain editor-only fork bằng ADR riêng.

## Cổng xác nhận

ADR chỉ chuyển `Accepted` khi có đủ evidence sau:

1. Có snapshot/version-control baseline phục hồi được trước migration.
2. Unity Hub đã cài `6000.5.7f1` cùng Android Build Support (SDK/NDK/OpenJDK) và Linux Dedicated Server Build Support.
3. First import/package resolve/compile hoàn tất, Console không có compiler error; `ProjectVersion.txt` và package lock phản ánh graph thật.
4. Static docs/repo validation pass sau khi cập nhật pins/schema liên quan.
5. EditMode deterministic simulation pass tối thiểu baseline `4/4`.
6. Windows client build + startup/shutdown smoke pass.
7. Android IL2CPP build pass và smoke/profile trên thiết bị mục tiêu; ThinLTO/Master chỉ bật sau benchmark build time, size, startup, CPU và crash.
8. Linux Dedicated Server build pass và dependency audit xác nhận không kéo Presentation/UI.
9. Addressables/Localization, TextMeshPro font atlas, PSD/Aseprite importer, SpriteSkin/animation và Bootstrap scene có smoke evidence.
10. FishNet/Fusion benchmark plan ghi rõ compatibility của `6000.5.7f1`; không suy diễn support từ compile đơn lẻ.

Mọi gate chưa được người dùng hoặc CI chạy giữ trạng thái `PENDING USER-RUN`.

## Migration/rollback

- Migration thực hiện theo chuỗi: clean Universal 2D project → merge source/GUID offline → mở bằng `6000.5.7f1` → chờ import/resolve/compile → review package lock/serialized diff → chạy từng gate độc lập.
- Không chạy menu setup scaffold: Bootstrap path, build settings, product/company và 6.5 URP/Input assets đã được đặt bằng file.
- Nếu compile/package/platform gate fail vượt timebox, đóng Editor và khôi phục toàn project từ local 6.3 legacy hoặc Git baseline; không downgrade bằng cách chỉ sửa `ProjectVersion.txt`.
- Giữ installer `6000.3.12f1` cho đến khi ADR `Accepted`.

## Nguồn

- https://unity.com/releases/unity-6/support
- https://discussions.unity.com/t/unity-6-5-is-now-available/1723176
- https://unity.com/releases/editor/whats-new/6000.5.0f1
- https://issuetracker.unity3d.com/ (các issue ghi fix version `6000.5.7f1`)
- https://github.com/FirstGearGames/FishNet-Documentation/blob/main/overview/readme/features/unity-compatibility.md
- https://doc.photonengine.com/fusion/v2/getting-started/sdk-download
