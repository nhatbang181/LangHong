# Content pipeline tools

Tool ở đây chỉ xử lý metadata/source contract tĩnh; không tự mở Unity, gọi dịch vụ AI hoặc upload asset.

```powershell
.\tools\content-pipeline\validate-art-records.ps1
```

Validator kiểm:

- tool allowlist không trùng ID và có review metadata;
- character brief có hai rig Phase 0, semantic slots, animation set, AI safety flags và rights gate;
- Phase 0 art production catalog không trùng stable ID/set/batch/address, file stem/address/localization key derive đúng, Addressables label có giới hạn và mọi catalog entry chưa duyệt giữ `runtimeEligible=false`;
- non-character/costume brief khớp catalog về ID/version/set/footprint/slot/source/address/atlas, không còn `DRAFT:` khi lock và giữ rights/AI/human gate;
- tool được dùng trong `allowedToolIds` thực sự được phép chạy internal spike;
- provenance record thật (nếu có) không thiếu generation/human approval/hash.

JSON Schema là contract cho editor/CI về sau; script PowerShell giữ fast gate không cần cài package ngoài. Nó không thay visual QA, legal review, Unity import hoặc target-device profile.

## Scaffold workspace từ production catalog

Không tạo tên/folder asset bằng tay. Chọn stable ID trong `content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json`, rồi chạy:

```powershell
.\tools\content-pipeline\new-art-asset-workspace.ps1 `
  -AssetId 'env.delta_fw.vegetation.tree_mango.v001'
```

Script tạo workspace `brief/references/generations/selected/layered-source/exports/provenance` và một non-character/costume brief draft. Script không ghi đè brief hiện có nếu thiếu `-Force`; draft không được đổi sang `locked` trước khi thay placeholder, gắn evidence/rights và review.

## Deterministic Aseprite export

Sau khi human cleanup và source được chọn, export PNG + JSON tags/slices + hash manifest mà không overwrite source:

```powershell
.\tools\content-pipeline\export-aseprite-source.ps1 `
  -AsepritePath 'C:\path\to\aseprite.exe' `
  -SourcePath 'D:\path\to\env_delta_fw_vegetation_tree_mango_v001.aseprite' `
  -OutputDirectory 'D:\path\to\exports' `
  -ExportRevision r001
```

Output vẫn `runtimeEligible=false` cho tới khi art/cultural/technical/rights gate và Unity import/scene/device evidence pass. Script yêu cầu source stem đúng stable naming và dùng Aseprite CLI profile `PNG + json-array + tags/slices + padding + extrude`.

## Narrative pack validation

```powershell
.\tools\content-pipeline\validate-narrative-content.ps1
```

Validator đọc `config/narrative/*.json`, đối chiếu localization key trong authored Markdown source và reject ID/reference/outcome lạ, node unreachable, thiếu terminal hoặc cycle. Nó không đánh giá giọng viết, pacing, localization overflow, economy reward hay runtime prefab; các gate đó vẫn thuộc human review/Unity/backend evidence.

## Blender/Mixamo motion intake miễn phí

Blender portable `5.2.0 LTS` hiện có tại:

```text
C:\Users\nhatb\AppData\Local\LangHongTools\Blender-5.2.0\blender-5.2.0-windows-x64\blender.exe
```

Sau khi người dùng tự đăng nhập Mixamo và tải FBX có quyền sử dụng, xuất sample trung lập bằng:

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

Exporter giữ cả ba trục rotation và không tự suy luận projection 2D. File JSON là motion reference có hash/provenance, `runtimeEligible=false`; artist/technical-art owner vẫn phải chọn trục side-view, retarget vào rig chuẩn, sửa silhouette/joint overlap và duyệt target-size. Không commit FBX tải về nếu license/source policy không cho phép phân phối lại.

`One-to-All Animation`/video diffusion chỉ là nhánh R&D để tham khảo nhịp/pose, không tạo final sprite sheet. GPU RTX 3050 Laptop 4 GB của máy hiện tại không phải target local cho model video này; dùng Kaggle miễn phí khi cần thử nghiệm và không upload IP chưa được phép.

## Complete-frame palette variants

`create-whole-body-palette-variant.py` học ánh xạ màu deterministic từ một cặp whole-body SkinA/SkinB đã khóa, rồi áp dụng lên toàn bộ complete animation frames mà không đổi alpha hoặc geometry. Dùng script này cho action-sheet flatten; `create-palette-variant.py` cũ vẫn sở hữu lane semantic-part.

```powershell
python .\tools\content-pipeline\create-whole-body-palette-variant.py `
  --reference-source <neutral-skin-a.png> `
  --reference-variant <neutral-skin-b.png> `
  --input <processed-action-frame-directory> `
  --output <skin-b-frame-directory> `
  --manifest <variant-manifest.json> `
  --variant-id <versioned-variant-id>
```
