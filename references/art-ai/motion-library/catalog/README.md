# Motion Reference Library v1

Thư viện này là motion evidence, không phải identity/style authority và không chứa runtime asset. Ảnh gốc trong `user-batch-*` được giữ bất biến; catalog chỉ thêm metadata và báo duplicate.

## Build và validate

```powershell
& tools/art-reference/build-motion-catalog.ps1
& tools/art-reference/validate-motion-catalog.ps1
```

Canonical hand-authored tags nằm trong `catalog/annotations/*.json`. Build merge annotation vào batch/aggregate generated files, cập nhật hash/kích thước/path và regenerate `catalog.generated.jsonl`; không sửa tay generated batch manifests.

## Query không blind-pick

1. Sao chép `templates/motion-query.template.json` thành query của action cụ thể.
2. Khai báo `hardConstraints`, `softPreferences` và từng `fallbackSteps[].requiredFields`.
3. Chạy:

```powershell
& tools/art-reference/query-motion-catalog.ps1 -QueryPath <query.json> -OutputPath <result.json>
```

Contract:

- exact match luôn thử trước;
- fallback chỉ được bỏ constraint khi query đã khai báo rõ required fields còn giữ;
- fallback không được bỏ toàn bộ hard constraints;
- kết quả hợp lệ vẫn là `REVIEW_REQUIRED`, không auto-select;
- không có candidate đủ điều kiện trả `NO_MATCH`;
- `discoveryCandidates` chỉ giúp tìm ảnh nên review/tag tiếp và luôn có `eligibleForSelection=false`.

## Progressive review

Không cần tag sâu cả thư viện ngay. Khi production cần một action, query catalog; nếu `NO_MATCH`, review/tag những source còn khớp tiêu chí hoặc bổ sung reference. Sau đó chọn tối đa một primary và hai secondary reference theo vai trò trong `reference-selection.template.json`.

Chỉ crop/contact-sheet/GIF những action đã chọn. Final generation ưu tiên exact master, project anchor sheet và storyboard đã duyệt; raw external reference không được tự động truyền vào generator.
