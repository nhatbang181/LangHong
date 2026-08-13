# ADR-0004: UI runtime phải được author bằng prefab/scene

**Trạng thái:** Accepted  
**Ngày:** 2026-08-08

## Bối cảnh

UI tạo hierarchy bằng code khó chỉnh trong Editor, dễ hardcode spacing/font/màu và làm designer phụ thuộc programmer. Game cần landscape mobile, nhiều mode và content cập nhật.

## Quyết định

Runtime UI dùng uGUI prefab + TextMeshPro. Hierarchy, anchor, layout, transition và serialized reference được author trong Unity Editor. Runtime chỉ instantiate prefab, bind state, populate collection và điều khiển state/animation. Gameplay/backend/network logic không nằm trong View.

## Ngoại lệ

Debug overlay/editor tooling bị loại khỏi player build; procedural UI chỉ khi có ADR riêng và test accessibility/layout.

## Hệ quả

Designer chỉnh được không cần sửa code; prefab variant/theme/localization dễ kiểm tra. Cần naming, prefab review và presenter/ViewModel rõ ràng để tránh prefab spaghetti.

