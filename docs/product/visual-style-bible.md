# Làng Hóng — Visual Style Bible

**Trạng thái:** Accepted direction v0.5 — working canon; production metrics vẫn chờ Phase 0 art benchmark  
**Owner:** Art Director + Technical Artist  
**Last reviewed:** 2026-08-13  
**Review trigger:** thêm reference pack, chốt mannequin đầu tiên, hoặc benchmark target device  
**Canonical for:** ngôn ngữ hình ảnh chi tiết, tỷ lệ, camera, pixel grammar, lighting, environment, character identity và animation presentation  
**Related:** [GDD §15](../../GAME_DESIGN_DOCUMENT.md#15-art-direction-và-pipeline-ai-sprite), [AI-assisted pipeline](../engineering/ai-assisted-2d-art-pipeline.md), [Vietnam material-culture research](../../references/culture/vietnam-material-culture-and-asset-system.md), [ADR-0006](../adr/ADR-0006-ai-assisted-2d-art-pipeline.md)

## 1. Vai trò và mức độ khóa

GDD sở hữu lời hứa sản phẩm và hai visual rig. Tài liệu này sở hữu các quy tắc art chi tiết để nhiều artist/tool tạo asset mà vẫn nhìn như cùng một game. Pipeline engineering sở hữu cách tạo, lưu, import, provenance và QA kỹ thuật.

### Đã khóa ở cấp hướng đi

- Một thế giới, một identity system, nhưng có `CombatRig`, `OverworldRig` và portrait hội thoại riêng.
- Overworld là **medium-resolution pixel-inspired 2D**: pixel rõ và có chủ đích, nhưng composition, ánh sáng và material giàu hơn retro pixel art thuần.
- Bản sắc launch là **xóm chợ ven kênh Việt Nam, Nam Bộ-inspired**, gợi ký ức tuổi thơ khoảng `1998–2010`: nông thôn có điện, tivi/radio, mái tôn, ghế nhựa, xe đạp/xe ba gác và biển sơn tay; không phải làng cổ, bảo tàng dân gian hoặc “châu Á chung chung”.
- Chất dân gian đi vào shape, color block, pattern, biển hiệu và UI accent có chọn lọc; không trộn Đông Hồ, Hàng Trống, Chăm, Khmer, đình/chùa và trang phục vùng miền như một bộ sticker.
- Combat là HD 2D pixel-inspired, silhouette lớn và VFX tách khỏi body.
- Nhân vật phải bắt đầu từ locked identity/mannequin; không generate từng pose hoặc từng direction như các nhân vật độc lập.
- Khi người dùng khóa một combat visual master cụ thể, neutral rig phải bảo toàn silhouette/anatomy của master đó ở cấp pixel; rig không được tự kéo thân hoặc chia khớp làm đổi hình chỉ để dễ animate.
- AI chỉ tạo concept/reference-guided variant; final cần human cleanup, layered/editable source và target-size QA.

### Candidate — phải benchmark trước khi Accepted

- Logical reference resolution `640×360` cho overworld 16:9.
- Base tile `32×32` logical pixels; sub-grid `16×16` cho trim/decal.
- Standard adult overworld body cao `44–48` logical pixels, tương đương khoảng `132–144` screen pixels ở integer scale 3× trên 1080p.
- Standard-adult overworld mannequin khoảng `2.8–3.2` skeletal heads tall, đo hộp sọ không gồm tóc/mũ/tai/phụ kiện; silhouette có tóc lớn có thể đọc ngắn hơn nhưng không được làm khung xương thành baby-chibi.
- Hướng sáng môi trường cố định từ upper-left screen; bóng đổ xuống lower-right.
- Visual pose cadence khoảng 8–12 fps cho locomotion overworld, dù simulation/render update có thể cao hơn.

Các số candidate là giả thuyết sản xuất, không phải asset contract cho đến khi một character + một street kit + một interior kit pass benchmark ở gameplay size.

## 2. Art pillars

1. **Việt Nam đương đại có đời sống:** mái tôn, gạch, bê tông, gỗ, biển hiệu, hàng quán, sân vườn và đồ dùng phải có logic địa phương; không ghép biểu tượng “Á Đông” ngẫu nhiên.
2. **Readable trước, đẹp cận cảnh sau:** shape lớn, silhouette và value grouping phải đọc được ở camera thật trước khi thêm texture.
3. **Ấm, dí dỏm, không đồ chơi nhựa:** màu có sức sống nhưng vật liệu vẫn có trọng lượng, tuổi và bề mặt.
4. **Pixel có nhịp:** cụm pixel có chủ đích, không phủ noise/dither đồng đều và không trộn nhiều pixel density trong cùng scene.
5. **Identity sống qua mọi rig:** người chơi nhận ra cùng một người từ overworld sprite, combat body, portrait và costume variant.
6. **Hoài niệm từ vật thật, không từ filter:** giấy vở, sổ nợ, tem, biển sơn, tôn cũ, nhựa màu, men sứ, mây tre và âm thanh đời sống tạo ký ức; không phủ sepia/CRT/scanline lên mọi scene.

### 2.1 Cultural lock cho Phase 0

Phase 0 dùng một làng hư cấu ven kênh làm anchor để tránh “nồi lẩu Việt Nam”. Tên gọi, kiến trúc và đạo cụ hiện có như `Dì Bảy`, `Chú Tư`, bến nước, chợ và trạm tiếp sóng phù hợp với hướng Nam Bộ ven sông. Launch ecology khóa ở `xóm kênh nước ngọt + miệt vườn phù sa + chợ nhỏ Nam Bộ + ký ức 1998–2010`; đồng lũ/rừng tràm, rừng ngập mặn–nước lợ, đô thị ven sông và các vùng Bắc/Trung/Tây Nguyên chỉ mở bằng kit riêng có research và cultural review. Không thêm một mái đình, cây đước hay pattern lẻ vào kit launch để đại diện cả nước.

Ba lớp nhận diện bắt buộc:

1. **Địa hình và sinh kế:** bờ kênh, cầu ván/cầu bê tông nhỏ, vườn cây, ao/ruộng, bến ghe, chợ và đường đất–gạch–bê tông nối nhau có công năng.
2. **Vật liệu và đời sống:** mái tôn/mái ngói, tường vôi–gạch–bê tông, cửa sắt/gỗ, bạt che, ghế nhựa, rổ rá, thúng, chum/lu, chậu men, sọt nhựa, bao tải, xe đạp/xe ba gác và đồ điện cũ có vị trí hợp lý.
3. **Ký ức xã hội:** bảng phấn, vở học trò, sổ nợ, tem/phiếu, biển sơn tay, trò chơi sân xóm, quán nước, tiếng radio/loa và dấu vết người dân dùng đồ vật; không chỉ bày prop như bảo tàng.

Một screenshot không có text/logo vẫn phải đọc là Việt Nam qua ít nhất ba tín hiệu thuộc hai lớp khác nhau. Nếu chỉ nhận ra nhờ nón lá, tre hoặc chữ Việt thì scene chưa pass.

Mọi family asset nhìn thấy trong production phải có ngữ cảnh Việt Nam rõ ở cấp brief, nhưng **không phải mọi object đều cần hoa văn dân gian**. Một ghế nhựa, ổ điện, tủ lạnh hay áo thun phổ thông trở thành đúng bối cảnh nhờ model/era, người dùng, vị trí, vật liệu, độ cũ và cụm vật dụng quanh nó; dán họa tiết dân gian lên object phổ thông chỉ tạo ra “Vietnamese sticker art”. Canonical taxonomy, regional kits và evidence nằm tại [Vietnam material-culture and asset system](../../references/culture/vietnam-material-culture-and-asset-system.md).

Full-coverage contract cho brief mới:

- không dùng `generic_vietnam`, `generic_asia` hoặc `tropical` như vùng sinh thái cuối cùng;
- phải có `RegionKitId`, `EraBand`, `SpaceId`, người dùng/nghề, công năng, vật liệu/cấu tạo, trạng thái kinh tế–sửa chữa, quan hệ sinh thái và nguồn đối chiếu;
- vật thuộc cộng đồng/vùng cụ thể, tín ngưỡng hoặc di sản phải tách thành sensitivity review; không dùng như decoration chung;
- chênh lệch giàu nghèo, đồ sửa lại, đồ truyền đời, đồ mới mua và tốc độ điện khí hóa/cơ giới hóa phải xuất hiện có chủ đích để xóm có lịch sử sống.

### 2.2 Dịch reference thành nguyên lý, không thành collage

Canonical research matrix nằm tại [2D indie game feel — nghiên cứu và cách dịch sang Làng Hóng](../../references/game-feel/2d-indie-feel-and-vietnamese-translation.md). Influence budget của Visual Style Bible:

| Reference | Chỉ lấy | Chuyển thành ngôn ngữ Làng Hóng | Cấm bê nguyên |
|---|---|---|---|
| Balatro | hierarchy, tactile state, cohesive resolution/palette/UI rules | giấy sổ, tem, dấu mộc, thẻ chợ; snap/squash có kiểm soát | CRT/casino/neon, card layout, joker/score treatment |
| Hades | combat silhouette, telegraph, four-beat impact hierarchy | body/FX/target tách lớp, contact rõ, hit-stop/audio/camera theo cấp | Greek ornament, boon UI, portrait frame, effect/choreography cụ thể |
| Stardew Valley | connected life-sim loops, readable growth/time/world change | farm–câu–quest–combat cùng làm làng đổi thay | map, calendar, crop grid, UI, NPC hoặc minigame cụ thể |
| Play Together + Avatar | shared destination, avatar expression, activity ngắn, collection/showcase | chợ/bến là hub, emote dẫn vào hoạt động, farm visit và đồ khoe | content volume, economy, mascot, map, UI hoặc time gate cụ thể |
| Chef RPG local packs | camera/density/layering/local lights/portrait bridge | dựng lại architecture, food, foliage, signage và material theo Việt Nam | biển hiệu/kiến trúc Nhật, layout/palette/asset cụ thể, conditioning rights-pending |

Không game nào được chiếm quá một subsystem ở cấp “hình thức dễ nhận ra”. Nếu screenshot khiến reviewer gọi tên reference trước khi gọi tên Làng Hóng, asset/flow phải quay lại brief.

## 3. Camera, projection và pixel grammar

### 3.1 Overworld projection

Cardinal-direction contract của profile v0.3:

- Hướng west/east dùng **body yaw gần 90°** so với camera, sai số tối đa `10°`; không dùng thân 45°/diagonal để giả dáng đi ngang. Camera cao chỉ cho thấy một phần bề mặt trên hộp sọ/vai, không xoay mặt phẳng ngực về phía camera.
- Silhouette ngang bất đối xứng theo hướng nhìn: trán–mũi–cằm có profile, một mắt gần đọc rõ, vai/hông xếp chồng theo chiều sâu; tay/chân xa chỉ ló `10–30%`, target `20%`.
- Torso ngang rộng `0.62–0.74×`, target `0.68×`, so với south view. Đây là độ sâu nhìn nghiêng, không phải phép thu nhỏ nguyên dáng front.

- Orthographic 3/4 top-down, không có vanishing point và không thu nhỏ vật theo chiều sâu.
- Ground/path đọc gần top-down; façade gần front-facing; roof/top surface dùng một family độ nghiêng cố định.
- Không trộn true isometric 2:1 với top-down/front façade tùy asset. Khi đã chốt roof pitch và ellipse ratio, mọi building/prop cùng category phải dùng lại template.
- North/south/east/west là bốn hướng locomotion baseline. East/west có thể mirror nếu costume không bất đối xứng; chữ, logo, túi chéo, tóc lệch và vũ khí cần variant thật.

### 3.2 Pixel density

- Một logical pixel có cùng kích thước trên character, building, prop, VFX và UI pixel layer trong một camera.
- Outer contour overworld mặc định 1 logical pixel; 2 pixel chỉ dành cho occlusion/deep crease hoặc silhouette cần nhấn.
- Không dùng chi tiết đơn lẻ 1 pixel nếu nó không sống được ở target display; chi tiết nhận diện nên là cluster tối thiểu 2×2 hoặc một shape có value contrast rõ.
- Không scale asset bằng hệ số lẻ. Resize pixel asset chỉ dùng integer nearest-neighbor; nếu cần kích thước khác phải author/export lại.
- Texture filtering: Point, compression None và mipmap off cho pixel branch; toàn bộ sprite trong Pixel Perfect camera dùng cùng PPU và pixel-aligned pivot.

### 3.3 Candidate grid

| Thành phần | Candidate logical size | Quy tắc |
|---|---:|---|
| Terrain tile | 32×32 px | một tile = một world module; không bake collision vào art |
| Trim/decal sub-grid | 16×16 px | cạnh, crack, cỏ, rác, highlight |
| Adult overworld body | 44–48 px cao; benchmark target 48 px | standard archetype; không resize theo từng frame |
| Sprite cell | 32×64 px tối thiểu | tăng cell cho tóc/phụ kiện, không thu nhỏ body để vừa |
| Door module | 32 px rộng | chiều cao chốt bằng mannequin/camera benchmark |
| Portrait bust | 192–256 px cao | asset riêng, cùng identity palette, không scale từ overworld sprite |

## 4. Shape, line và material language

### 4.1 Shape hierarchy

Mỗi asset phải đọc theo ba tầng:

1. **Primary shape:** silhouette/khối công năng nhận ra ở thumbnail.
2. **Secondary shape:** cửa, mái, tóc, áo, tán cây, mặt bàn hoặc bộ phận tương tác.
3. **Tertiary detail:** vết xước, gạch nhỏ, cỏ, nút áo; được bỏ trước nếu scene nhiễu.

Mật độ tertiary detail của background thấp hơn actor và interactable tại cùng vùng màn hình.

### 4.2 Outline

- Không dùng pure black đại trà. Outline lấy hue tối gần vật liệu; deep occlusion mới tiến gần neutral dark.
- Phía tối dày/đậm hơn phía sáng; cạnh trong không viền kín mọi shape.
- Foliage, tóc và vải dùng broken contour để mềm; máy móc, cửa và UI dùng contour cứng hơn.
- Không anti-alias bán trong suốt ở pixel branch. Curve được làm bằng cluster/step có nhịp ổn định.

### 4.3 Material cues

| Material | Cách đọc chính | Tránh |
|---|---|---|
| Gỗ | grain theo chiều cấu kiện, cạnh mòn ấm, shadow joint rõ | noise ngẫu nhiên trên toàn mặt |
| Gạch/đá | mortar rhythm không đều nhẹ, value grouping lớn | vẽ từng viên cùng contrast |
| Tôn/kim loại | highlight dài có hướng, cạnh sắc, rust có vị trí hợp lý | specular trắng trên mọi gờ |
| Kính | shape phản chiếu lớn, 1–2 highlight band | transparency/gradient mềm làm vỡ pixel style |
| Vải | fold ở joint và trọng lực, color block lớn | texture nhỏ phủ đều |
| Foliage | tán lớn → cụm lá → vài accent leaf | từng lá ngang nhau trên cả cây |
| Đất/cỏ | patch value lớn, edge transition có cluster | checker/noise lặp dễ thấy |

## 5. Color system

- Không ép toàn game vào một palette 16/32 màu. Dùng **master palette families** và material ramps để giữ phong phú nhưng có kiểm soát.
- Mỗi material/character region ưu tiên 4–6 value steps: outline/deep shadow, shadow, local color, light và accent highlight.
- Shadow dịch hơi lạnh hoặc tím/xanh; highlight dịch hơi ấm. Không chỉ cộng/trừ brightness trên cùng hue.
- Scene distribution candidate: khoảng 70% base/environment, 20% regional/seasonal accent, 10% interaction/character/VFX accent.
- Skin, hair và costume identity colors có swatch ID; không chọn lại bằng mắt ở từng direction/portrait.
- Interactive object phải thắng background bằng value edge hoặc accent, không chỉ bằng saturation.
- Kiểm tra grayscale, color-blind simulation và screenshot mobile trước approval.

## 6. Lighting, time of day và weather

### 6.1 Baked lighting contract

- Primary daylight direction cố định upper-left → lower-right trong toàn overworld pack.
- Mỗi object có authored local shading và contact shadow; time-of-day không đổi hướng bóng đã bake.
- Shadow shape là cụm pixel rõ, không dùng blur mềm cho shadow chính.
- Character face/torso luôn giữ đủ value separation để đọc trên cỏ, đất, gạch và interior tối.

### 6.2 Runtime lighting policy

- Global 2D light/color grade điều khiển ambient hue và intensity theo ngày/đêm/thời tiết.
- Local 2D lights dùng cho đèn đường, cửa sổ, bếp, biển hiệu, kỹ năng và điểm tương tác quan trọng.
- Normal map không phải mặc định cho mọi sprite. Chỉ benchmark trên surface lớn/VFX; tránh normal-map character nhỏ vì dễ làm material thành nhựa và phá authored clusters.
- Bloom, vignette, fog và color grading phải giữ pixel silhouette; không được che contact point hoặc giảm gameplay contrast.
- Rain/snow/fog là layer riêng, không bake vào base asset. Weather animation dùng density bands và depth layers để tránh phủ nhiễu đều toàn màn hình.

### 6.3 Lighting states cần lock

Mỗi environment benchmark cần ít nhất bốn screenshot cùng camera:

- clear noon;
- warm late afternoon;
- night với local lights;
- rain/overcast.

Nếu cùng asset chỉ đẹp ở một state thì style system chưa pass.

## 7. Environment, nhà cửa và map kit

### 7.1 Modular construction

- Building không generate thành một bitmap khổng lồ để ship. Tách foundation, wall bays, door/window, roof segments, trim, sign, props và foreground occluder.
- Mọi module bám base grid; collision và walkable area là data riêng.
- Dùng Rule Tile/tileset cho terrain transition; unique landmark có source riêng nhưng vẫn dùng chung camera/material templates.
- Mỗi kit có `clean`, `worn`, `wet/night-lit` variant ở cấp overlay/material khi có thể; tránh nhân bản toàn bộ tileset.

### 7.2 Architecture grammar

- Silhouette building được phân biệt bằng roofline, width rhythm, entrance và landmark prop trước khi dùng màu.
- Door/window scale lấy từ locked overworld mannequin. Không tự đổi kích thước cửa để lấp khoảng trống composition.
- Signage là layer author riêng; text hiển thị/localized không được bake bằng AI vào background.
- Interior giữ cùng logical grid và mannequin; wall cutaway/occlusion phải theo một rule thống nhất, không đổi camera giữa phòng.
- Foreground occluder có fade/mask policy trong runtime; art source vẫn giữ full silhouette.
- Launch kit ưu tiên nhà một tầng/nhà ống nhỏ, mái tôn hoặc ngói, hiên có công năng, hàng quán ghép vào mặt tiền, sân xi măng/gạch và cầu/bến quy mô xóm; không dùng pagoda roof, shoji, torii, lantern street hoặc medieval cottage làm shorthand “cozy Asian”.
- Mái, tường, cửa, bạt, biển, dây điện và đồ kê ngoài hiên phải kể được ai dùng nơi đó và dùng để làm gì. Weathering tập trung ở mép mái, chân tường, khe thoát nước và điểm tay/người chạm; không rải rêu/rỉ/noise đồng đều.

### 7.3 Depth and sorting bands

1. ground base;
2. ground transitions/decals;
3. low props và contact shadows;
4. actors theo feet pivot;
5. tall props/building façade theo sort point;
6. roofs/canopy/foreground occluders;
7. weather/VFX;
8. UI.

Feet pivot là authority cho sorting actor. Bounding-box center không được dùng thay vì tóc, mũ và vũ khí làm thứ tự nhảy.

### 7.4 Vietnamization gate cho terrain, architecture, vegetation và prop

“Việt hóa” không có nghĩa là recolor asset nước ngoài hoặc gắn nón lá/tre vào silhouette cũ. Mỗi asset brief phải trả lời đủ:

1. `RegionKitId`, ecology và season/flood state nào sở hữu vật;
2. vật này là gì, ai dùng, ở space nào, trong `EraBand` nào và phục vụ hành động/câu chuyện nào;
3. material/cấu tạo địa phương nào tạo silhouette và nó mới/cũ/sửa chắp ra sao;
4. state gameplay nào cần tách (`empty/full`, `young/ripe`, `dry/wet`, `open/closed`, `intact/broken`);
5. footprint, pivot, occlusion, collision và sorting band;
6. detail nào là recognition signal, detail nào chỉ là trang trí;
7. evidence grade, source/reference có quyền gì và chỉ được dùng ở role nào;
8. có đụng cộng đồng/tín ngưỡng/di sản cần sensitivity review hay không.

Launch terrain/architecture chỉ lấy từ kit nước ngọt–phù sa: kênh/rạch, bờ bùn–cỏ, vườn lên liếp, đường đất–gạch–bê tông nhỏ, mương thoát nước, cầu ván/cầu bê tông, bến ghe, nhà một tầng/nhà ống nhỏ và quầy ghép mặt tiền. Bãi triều, đước/mắm, cồn cát ven biển, nhà rông hoặc nhà Bắc Bộ không được xuất hiện nếu chưa chuyển scene sang regional kit tương ứng.

Launch vegetation core là xoài, chuối, dừa, dừa nước, mít, ổi/mận, me, tre/trúc, bờ bụi nhiệt đới và sen/súng; dừa thân cao và dừa nước phải là hai family khác nhau. Chôm chôm, nhãn, vú sữa, măng cụt, sầu riêng, bưởi/cam/quýt, khóm và đu đủ là expansion orchard có ecology/season riêng; đước/mắm/tràm floodplain/mangrove không được dùng như foliage trang trí chung. Cây lớn/collision-critical phải author một cây một lần với trunk, canopy/foreground mask, fruit/state overlay, contact shadow và stump/log riêng; không cắt thẳng cả showcase sheet thành atlas runtime.

Market/storage kit dịch từ semantic slot, không từ hình thức reference: `khung kệ/quầy`, `rổ rá/thúng mẹt`, `bao tải`, `sọt nhựa`, `lu/chum`, `chai/lọ`, `khay/chậu men`, `cân`, `rau/cá/trái cây` là layer rời để đổi trạng thái hàng. Thùng barrel/crate kiểu fantasy chỉ là bằng chứng về composition, không là baseline Việt Nam.

Reject nếu asset:

- vẫn đọc rõ là Nhật/Trung/Âu fantasy khi bỏ text;
- dùng generic tropical palm cho mọi cây hoặc tre/nón lá như dấu hiệu duy nhất;
- trộn prop cổ, đồ hiện đại, hệ sinh thái hoặc vật liệu vùng miền không có logic thời gian/sinh kế;
- làm mọi hộ gia đình có cùng mức giàu nghèo, công nghệ, độ mới và cách sửa đồ;
- trang trí object phổ thông bằng họa tiết dân gian thay cho nghiên cứu công năng/ngữ cảnh;
- có shadow bake sai hướng, baked floor, collision footprint mơ hồ hoặc canopy che tương tác mà không có occlusion plan;
- trace layout/silhouette hoặc style-transfer trực tiếp từ reference rights-pending.

## 8. Character consistency — gate quan trọng nhất

### 8.1 Identity Lock Sheet

Không tạo asset character nào trước khi có một `Identity Lock Sheet` gồm:

- rights-approved photo/concept inputs;
- neutral full-body front, 3/4 và side reference;
- face close-up và simplified face map;
- silhouette đen;
- exact palette swatches;
- height archetype và normalized landmark table;
- hair front/back mass;
- costume construction, seams và accessory attachment;
- các chi tiết bất đối xứng;
- combat, overworld và portrait identity thumbnails đặt cạnh nhau.

### 8.2 Identity invariants

Mỗi output phải giữ tám nhóm marker:

1. outer head/hair silhouette;
2. hairline, parting và main hair masses;
3. face shape + eye/brow/nose/mouth spacing ở rig tương ứng;
4. skin/hair/eye color ramp IDs;
5. standing-equivalent height và head/body ratio;
6. shoulder/torso/hip width relationship;
7. costume primary/secondary shape và color blocks;
8. signature accessory hoặc motif.

Không dùng “trông tương tự” làm acceptance. Reviewer phải tick từng marker trên overlay/side-by-side sheet.

### 8.3 Proportion and anchor contract

Side-view art gate của v0.3: reject nếu đầu còn oval đối xứng, hai vai/tay/chân lộ ngang nhau, hoặc ngực hướng về camera. Những dấu hiệu này là leakage của pose 45°, không phải side profile dưới camera cao. Far foot được lệch dọc `0–2 px`, target `1 px`, để tách lớp sâu mà không biến thành dáng chéo.

Directional face-marker gate của mannequin: south/front có đúng hai eye cluster tối, đối xứng và mỗi cluster phải sống tối thiểu `2×2` logical pixels ở target size; west/east có đúng một near-eye cluster; north/back không có face marker. Đây là cue kiểm tra head yaw/readability, chưa phải thiết kế khuôn mặt hoặc identity final.

- Mỗi body archetype có một mannequin duy nhất. Character variant thay mặt/tóc/costume nhưng không tự thay skeleton proportions.
- Standard overworld candidate: `44–52 px` standing height, target `48 px`, và `2.8–3.2` skeletal heads tall, target `3.0`; exact number khóa sau benchmark.
- Head unit luôn đo hộp sọ, không gồm tóc, mũ, tai hoặc phụ kiện. Với nhân vật đầu trọc, không được nới hộp sọ để lấp thể tích silhouette thường do tóc tạo ra.
- Head top, chin, shoulder, elbow, wrist, hip, knee, ankle và feet baseline được ghi bằng logical-pixel coordinate trong mannequin.
- Candidate landmark ở mannequin 48 px: head top `0`, chin `15`, shoulder `17`, elbow `27`, hip `29`, wrist `33`, knee `40`, ankle `46`, feet baseline `48`. Đây là geometry gate để benchmark, không phải production canon trước art review.
- Shoulder width candidate `1.25–1.45×` skeletal-head width; hip width `0.85–1.10×`. Reviewer còn phải kiểm tra torso taper, visible leg length, limb thickness và foot size; head-count một mình không đủ phân biệt adult stylization với toy-like chibi.
- Machine-readable profile hiện hành cho brief world/costume/prop mới nằm tại [`config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json`](../../config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json). v0.5 giữ geometry/cardinal-yaw và cultural/UI contract v0.4, đồng thời thêm full-coverage region/ecology/era/user/material/evidence và sensitivity reject gates. Các mannequin/identity candidate lịch sử vẫn trỏ v0.3, còn character brief/record đang xác thực bằng validator v0.4 vẫn giữ v0.4 để bảo toàn provenance; không mass-retag record lịch sử. Mannequin v007 hiện là candidate kết hợp rendering hữu cơ kiểu v004, side geometry v0.3 và face markers sống ở target size; vẫn phải qua human review trước accepted master.
- Sau khi người dùng xác nhận quyền ảnh/consent, [`identity master v001`](../../content-source/characters/phase0_villager/identity-master-v001/identity-master-v001.candidate.json) được derive từ geometry/camera/feet-line của v007 và ba ảnh identity restricted. Candidate khóa đầu trọc adult-size, áo sơ-mi sáng họa tiết thưa, quần đen, giày tối, cardinal profile `2/1/0` và 24-color binary-alpha target 48 px. Đây chỉ là identity benchmark chờ user art review, human paint-over và layered source; không phải runtime/final asset.
- Cùng character/direction/action giữ standing-equivalent scale; drift tolerance mục tiêu `≤ 1 logical pixel` ở feet baseline và `≤ 3%` ở body height. QC processor gate tối đa vẫn không vượt `8%` body-scale CV.
- Pose cúi/nhảy được phép đổi bounding box tự nhiên nhưng không zoom camera hoặc đổi anatomical scale.
- Left/right mirror chỉ khi mọi identity marker đối xứng; chi tiết bất đối xứng cần authored variant.

### 8.4 Hai rig và portrait

| Representation | Giữ chung | Được thay đổi |
|---|---|---|
| Overworld 3/4 | palette, hair mass, face cue, costume blocks, accessory | head/body ratio, limb simplification, four-direction readability |
| Combat side | palette, face cue, costume construction, accessory, locked combat-master silhouette, limb thickness và feet/root | source canvas/detail density và deformation topology; không được kéo thân cao, tạo anatomy mới hoặc để part separation làm lộ khớp |
| Dialogue portrait | face shape, hairline, mắt/mày, costume neckline, palette | biểu cảm, crop và lighting portrait |

Tạo theo chuỗi `Identity master → Overworld master → Combat master → Portrait master`. Không tạo ba lane song song từ prompt text rồi cố sửa cho giống nhau sau.

`Combat master` phải có stable `SkeletonProfileId` và giữ identity markers của mannequin/identity master. Proportion giữa overworld và combat có thể khác khi một combat visual master riêng đã được người dùng/art owner chấp thuận, nhưng tỷ lệ combat đã khóa không được drift giữa neutral, skin và action. Phase 0 villager hiện khóa combat side theo đúng turnaround gốc do người dùng chọn, khoảng `3.7` skeletal heads, thay vì ép về mannequin overworld `3.0` đầu rồi làm biến dạng silhouette. Được phép author ở canvas lớn hơn để pose/cluster sạch hơn rồi xuất về target, nhưng tăng resolution không được biến thành đổi anatomy. Mọi idle, locomotion, normal attack và skill body deformation đều derive từ master/anchor này; một pose generated có head ratio, độ dài chân hoặc torso khác bị reject dù nhìn riêng lẻ đẹp.

### 8.5 Trang phục và giai đoạn sống

Trang phục hằng ngày `1998–2010` là baseline: áo thun/sơ-mi/áo khoác mỏng, quần dài/quần short/váy, dép/giày, đồ đi học, đi chợ, làm vườn, đi câu và sửa máy được phân biệt bằng công năng, mức kinh tế, tuổi và nghề. Áo bà ba, khăn rằn, nón lá và áo dài là contextual accent cho đúng người/việc/dịp; không mặc đồng loạt để ép nhận diện Việt Nam.

Brief costume phải khóa một trong ba band `1998–2003`, `2004–2007`, `2008–2010`; thiết bị cầm tay, kiểu áo, mũ bảo hiểm và đồ bảo hộ phải phù hợp band. Từ cuối `2007`, mũ bảo hiểm trở thành cue giao thông phổ biến hơn nhưng không được retroactively phủ lên toàn bộ scene trước đó. Trang phục Khmer, Chăm, Hoa hoặc cộng đồng cụ thể cần brief cộng đồng và sensitivity review riêng; không trộn pattern để tăng “độ dân gian”.

Machine-readable combat contract hiện hành là [`lang-hong-combat-pixel-inspired.v0.4.json`](../../config/art/style-profiles/lang-hong-combat-pixel-inspired.v0.4.json). Profile này giữ khóa exact-original master v004 khoảng `3.7` đầu từ v0.3 nhưng supersede choreography remote/fan-as-attack đã bị user reject: normal attack là empty-hand palm/kick, còn một electronic fan model duy nhất chỉ dùng cho physical deploy skill qua `retrieve -> lower -> plant -> open -> press visible switch`. Body, fan, wind/impact và target reaction vẫn tách layer. Đây là candidate contract chờ art review, không biến raw AI generation thành final asset.

## 9. Portrait system

- Portrait là asset riêng, không upscale overworld sprite.
- Crop baseline: bust/waist-up, mặt chiếm tỷ lệ ổn định trong frame; eye line và nameplate clearance dùng template.
- Outer contour 1–2 logical pixels tùy output size; facial features dùng clusters, không dùng anti-aliased brush mềm lẫn vào pixel line.
- Portrait lighting dùng cùng direction và palette logic với scene, nhưng value separation cao hơn để đọc biểu cảm.
- Expression variant thay brow/eyes/mouth/cheek/pose có kiểm soát; không thay face width, hairline hoặc costume neckline.
- Mỗi expression được so với neutral master bằng overlay trước approval.

## 9A. UI, interaction feedback và screen identity

UI phải cảm thấy như đồ vật thuộc xóm nhưng vẫn đọc nhanh trên mobile. Metaphor chính là `vở/sổ`, `thẻ chợ`, `tem/phiếu`, `biển sơn`, `khung gỗ–kim loại–men`, không phải một bộ skin nâu phủ lên mọi panel.

### 9A.1 Hierarchy và vật liệu

- Gameplay view luôn là ngôi sao; HUD nền chỉ giữ thông tin cần cho hành động hiện tại. Một screen có đúng một primary action thắng rõ bằng shape/value/position.
- Panel lớn dùng giấy/kim loại/gỗ theo chức năng; tooltip/tag có thể dùng mảnh giấy, tem hoặc nhãn hàng. Không dùng cùng một texture cho shop, dialogue, combat và system settings.
- Góc, border, rivet, tape và shadow là cluster có chủ đích; không phủ grain/noise toàn panel hoặc dùng nine-slice làm border méo pixel.
- Icon cùng một family pixel density, perspective và contour. Emoji, outline icon hiện đại, vector phẳng và skeuomorphic pixel không được trộn trong cùng screen.
- Body text ưu tiên font hỗ trợ đầy đủ dấu tiếng Việt như Be Vietnam Pro/Noto Sans; display/bitmap font chỉ dùng khi mọi dấu đã test ở target size. Text không bake vào background/AI art.

### 9A.2 Tactile state — học nguyên lý từ Balatro

Mỗi object tương tác author bốn state `idle → focus/selected → pressed/held → commit/result`. Candidate feel budget:

- acknowledge input trong `80–120 ms`;
- press/snap/settle thường `120–240 ms`;
- payoff thường `240–600 ms`;
- reveal hiếm `600–1200 ms`, có skip và reduced-motion.

Motion ưu tiên translate `1–3` logical px, scale nhẹ có pixel-snap, squash/settle ngắn, shadow shift và sound vật liệu. Không dùng blur, elastic overshoot dài, camera wobble hoặc scanline để thay feedback state. Giá trị đổi phải cho người chơi thấy nguồn → phép đổi → đích, không phun số rời khắp màn hình.

Các số trên là candidate nằm trong typed UI motion/theme profile trước implementation; không hard-code rải trong Presenter/View.

### 9A.3 Combat và social UI

- Combat HUD nhỏ và ổn định; threat/contact ưu tiên đọc trong world. UI flash không được che fighter, contact point hoặc telegraph.
- Hit, block, guard break, quest complete và rare reward có hierarchy riêng qua shape/cadence/audio; không chỉ recolor cùng một toast.
- Chat/emote bubble dùng contour/palette Làng Hóng, giới hạn màn hình và không đè prompt tương tác. Emote quan trọng phải đọc được khi tắt text.
- Reduced motion/flash, color-blind shape cue, safe area và touch target là acceptance, không là polish cuối.

### 9A.4 UI reject conditions

Reject nếu screen giống casino/CRT của Balatro, boon menu/portrait frame của Hades, inventory/calendar của Stardew hoặc mobile MMO icon wall; nếu nostalgia chỉ đến từ sepia/noise; nếu font thiếu dấu; hoặc nếu đóng UI không trả quyền điều khiển đúng context.

## 10. Animation language

### 10.1 Nguyên tắc

- Root motion/gameplay timing do simulation sở hữu. Art biểu diễn state; Animator event không quyết định hit, reward hoặc movement authority.
- Animate pose-to-pose: contact, recoil, passing, extreme và settle trước; thêm secondary motion sau.
- Ưu tiên strong readable key pose và held frame hơn tween đều.
- Tóc, áo, túi và phụ kiện follow-through sau body 1 beat; không tạo chuyển động ngẫu nhiên độc lập.
- Grounded action giữ feet/root line; không lateral drift toàn body nếu gameplay không di chuyển.
- Combat không được review bằng body sheet riêng. Mọi attack benchmark phải có composite proxy gồm attacker, target reaction/trajectory, contact marker và VFX origin để kiểm tra quan hệ nhân quả; proxy không sở hữu hit/tick gameplay.
- Composite combo phải bắt đầu từ endpoint thật của action trước. Một hit thứ ba không được reset attacker, prop hoặc target về neutral chỉ để sheet dễ vẽ; hit/block/whiff dùng reaction branch riêng và target contact -> recoil/skid/launch -> landing phải là một quỹ đạo liên tục.
- Một số authored drawing có thể hold nhiều render frame trong setup/recovery, trong khi release/contact chỉ tồn tại một vài frame. Không phát đều mọi drawing chỉ vì sheet có `4/6/8` frame.
- Weapon/prop fantasy phải nối được thành một force line từ grip/socket → arc/release → contact. Prop đứng cạnh nhân vật hoặc effect nổ xa nguồn không được tính là combat-readable.

### 10.2 Overworld locomotion candidates

| Action | Frames | Visual cadence | Contract |
|---|---:|---:|---|
| Idle | 4 | 4–6 fps | thở/settle nhỏ; feet và pelvis không trôi ngang |
| Walk | 6 | 8–11 fps | contact → down → pass → up; bob tối đa khoảng 1 logical px |
| Run | 6 | 11–15 fps | lean rõ hơn; root vẫn do gameplay điều khiển |
| Interact/use | 4–6 | 8–12 fps | hand/object contact rõ; prop/VFX tách khi cần |
| Emote | 6–12 | variable holds | một silhouette beat chính, settle về idle |
| Hurt/knockback | 4–6 | one-shot | không áp grounded anchor gate cho airborne frames |

Frame duration có thể không đều; Aseprite tag lưu action semantic ID và từng frame có duration riêng. Source dùng layer/cel link để phần không đổi không bị vẽ lệch giữa frame.

### 10.3 Walk consistency checklist

- west/east giữ body yaw gần 90° trong mọi contact/passing/recoil frame; đầu có thể liếc tối đa `10°` về camera nhưng xương vai/ngực không quay theo;
- tay/chân xa ở side chỉ xuất hiện như lớp sâu có kiểm soát; không mở hai chân sang hai bên như south view;

- cùng camera, cell, body height và feet baseline ở bốn hướng;
- contact foot không slide ngược hướng di chuyển;
- arm/leg opposition rõ ở front/side, được simplify hợp lý ở back;
- head/hair mass không đổi size hoặc parting;
- costume hem và accessory có secondary motion nhưng không vượt cell;
- loop cuối nối đầu không pop value, outline hoặc silhouette;
- preview trong crowd, dưới mưa và cạnh building door — không chỉ xem GIF nền trống.

### 10.4 Generation/QC policy

- Một raw generation chỉ chứa một representation: mannequin, overworld master, overworld animation, combat master/animation hoặc portrait. Không trộn full-body concept, portrait và gameplay thumbnail trong cùng ảnh.
- Một action family trên một raw multi-row grid; 4 frame dùng 2×2, 6 frame dùng 2×3.
- Không generate raw 1×N character strip và không trộn idle/run/interact trong một sheet.
- Locked master và character anchor sheet điều khiển identity, camera distance, feet line và padding.
- Khi exact combat master đã khóa, mannequin chỉ còn là geometry measurement/debug overlay; không được dùng làm conditioning reference, target proxy hoặc runtime reaction art. Target review dùng intact master/skin variant hoặc master thật của fighter đối phương.
- Body sheet giữ body/weapon gọn; slash, muzzle, projectile, dust và impact là FX sheet riêng.
- Với source pixel đã flatten, không dùng whole-sprite weighted mesh: tam giác và weight không có layer anatomy đúng để biến dạng nên có thể xé áo/chân dù neutral còn giống master. Giữ sprite nguyên khối và author cả action family bằng complete-frame swap có chung feet pivot; skeletal/mesh chỉ được dùng khi có layered source và weight được art review.
- Agent Sprite Forge chỉ postprocess: chroma cleanup, split, alignment, scale profile, metadata và GIF/QC. Human vẫn sửa anatomy, clusters, loop và layer.
- Processor pass không phải art approval. Reject nếu thân/chân bị nén, bald cranium phình như khối tóc, age-read thành baby-chibi, hoặc skin/vải bị phủ stipple, micro-noise, faux dithering hay resize blur.
- Processor scale/root/alpha pass vẫn reject nếu composite chỉ là pose sequence: không có anticipation sâu, release/smear, contact, target reaction, overshoot/recoil hoặc timing hold có chủ đích.

### 10.5 Combat VFX language

Canonical runtime/gameplay contract nằm tại [Combat skill và VFX system](../features/combat/skill-and-vfx-system.md); generation/production flow nằm tại [AI-assisted pipeline §13](../engineering/ai-assisted-2d-art-pipeline.md#13-combat-skillvfx-generation-pipeline). Phần này chỉ sở hữu ngôn ngữ hình ảnh.

#### Four-beat readability

Mỗi skill signature phải đọc được bằng bốn beat, kể cả khi tắt âm thanh:

1. **Anticipation:** hướng, range class và mức nguy hiểm có silhouette/shape warning.
2. **Release/action:** vector lực rõ; arc/trail dẫn mắt từ nguồn tới vùng đe dọa.
3. **Contact:** hit, block và guard break có shape + cadence riêng.
4. **Aftermath/recovery:** energy giảm nhanh, trả lại độ rõ cho nhân vật và stage.

Không dùng bloom hoặc full-screen flash để thay cho key pose yếu. VFX phải làm rõ chuyển động đã có, không che việc body animation thiếu anticipation/contact/recovery.

#### Shape hierarchy

- Core có silhouette sạch và hướng truyền lực rõ trước khi thêm fringe/debris.
- Slash dùng root dày → taper mảnh; projectile dùng core ổn định + short controlled trail; impact dùng contact center → radial/directional breakup.
- Defense/block ưu tiên shape chắn/deflect; guard break ưu tiên fracture/opening; hit thường ưu tiên directional burst. Ba family không chỉ recolor cùng một sprite.
- Pixel breakup tập trung ở fringe, fade và debris; cấm phủ micro-noise/dither đều trên core.
- Character motif xuất hiện ở một hoặc hai marker có chủ đích — ví dụ fan/wind ribbon, stamp/parcel angle — không nhồi icon/text literal vào mọi frame.

#### Color và value

- Effect có một bright core, một local-color body và một dark/colored edge hoặc breakup ramp theo profile; số ramp exact chờ combat style benchmark.
- Hào Quang/ultimate có accent tier cao nhất nhưng không chiếm mọi màu sáng của scene trong suốt action.
- Friendly/hostile, hit/block/guard-break và telegraph không phụ thuộc hue duy nhất; shape, timing, edge/core và motion cũng phải phân biệt.
- Runtime light/bloom là accent. Base sprite/VFX phải đọc được khi 2D light hoặc bloom bị giảm/tắt.
- Không để VFX palette phá identity palette của character; signature family dùng màu bổ trợ và giữ mặt/thân/weapon đọc được.

#### Layer, contact và screen occupancy

- Body silhouette và opponent contact point luôn có một khoảng đọc được ở action peak.
- Ground FX có baseline ổn định; không bake floor tile/shadow khiến effect nổi hoặc lệch khi đặt stage khác.
- Attached aura/slash/projectile/impact là layer riêng. Không cho wide effect làm body sprite nhỏ đi trong fixed cell.
- Sorting intent: ground/contact-under → body-under FX → actor → weapon/body-over FX → foreground debris → screen/camera. Cue cụ thể dùng typed sorting profile.
- Full-screen overlay chỉ dùng cho ultimate/round-critical beat, thời gian ngắn và có reduced-flash variant; không spam trong basic chain.

#### Animation cadence

- Anticipation có hold đủ đọc; peak/contact có thể ngắn và sắc; aftermath giảm density nhanh.
- Ưu tiên held key shape + decisive change hơn tween đều hoặc particle soup.
- Travel loop của projectile không đổi diameter/camera; engine di chuyển entity, sprite chỉ pulse nội bộ.
- Hit spark không tự bắt đầu trước confirmed contact để “trông responsive”; client chỉ được phát cosmetic anticipation theo prediction policy.

#### Reject conditions

Reject nếu effect:

- chỉ đẹp khi zoom lớn, thành blob ở gameplay size;
- che cả hai fighter hoặc contact point quá lâu;
- đảo hướng sáng/profile giữa frame;
- trộn body, projectile, impact và background trong một raw sheet;
- dùng soft airbrush, excessive blur/bloom, random sparks hoặc uniform faux dithering để che shape yếu;
- làm hit/block/guard-break chỉ khác màu;
- có baked text/logo/anime motif/IP hoặc AI artifacts;
- không có reduced-motion/reduced-flash fallback cho screen/camera-heavy cue.

## 11. AI consistency workflow

1. **Reference intake:** gán vai trò và quyền cho từng ảnh; reference pending chỉ được phân tích, không upload làm conditioning.
2. **Style targets:** artist tạo rights-clean palette/material/camera examples từ các thuộc tính đã chọn và ghi contract máy đọc tại [`config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json`](../../config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json).
3. **Mannequin lock:** khóa grid, proportion, landmark, feet pivot và four-direction silhouettes.
4. **Identity master:** dùng ảnh người thật/concept có quyền để stylize một neutral master; chọn một output và human paint-over.
5. **Rig derivation:** edit từ master để tạo overworld/combat/portrait; không prompt lại từ đầu.
6. **Anchor generation:** lặp accepted master vào action grid để khóa scale/root trước khi đổi pose.
7. **Action generation:** một action mỗi sheet, built-in ImageGen trên `#FF00FF` cho postprocess.
8. **Human production:** sửa pixel clusters/anatomy, layer source, costume occlusion và direction variants.
9. **Target-size QA:** scene/crowd/lighting/weather preview.
10. **Provenance:** model/version/reference IDs/hash/human changes/approval.

Reject ngay nếu: pixel density thay đổi giữa asset, identity marker drift, feet/root trôi, lighting direction đảo, perspective không cùng family, palette sinh thêm màu rác, uniform micro-noise/faux dithering, bald cranium phình theo hair volume, thân/chân bị nén thành toy-like chibi, chi tiết AI text/logo, hoặc animation chỉ đẹp khi phóng lớn.

## 12. Unity implementation contract

- Overworld pixel branch dùng một PPU duy nhất sau khi benchmark; candidate là `32 PPU` nếu `32 px = 1 world unit`. Combat rig có camera/PPU contract riêng.
- Pixel branch: Point filter, Compression None, mipmap off, pixel-aligned custom pivot và integer camera scaling.
- Dùng Pixel Perfect Camera để giữ art crisp/stable giữa resolution; snap increment bằng `1 / PPU`.
- Aseprite source giữ palette, layers, frames, tags và slices; tag name trùng animation semantic ID.
- PSD/PSB layered rig dùng 2D PSD Importer + Skinning Editor + Sprite Library/Resolver cho costume/hair swap.
- Flattened combat candidate dùng một `SpriteRenderer` nguyên khối, không `SpriteSkin`, bone hay weighted mesh; source SHA, feet pivot và alpha silhouette được khóa giữa skin. Production action dùng complete-frame swap theo cùng action family; tóc/phụ kiện/vũ khí có thể là overlay semantic riêng.
- Sprite sorting của actor dựa trên feet pivot/sort point; background, foreground và weather theo sorting-band contract.
- 2D Light chỉ tác động sprite/material đã chỉ định; character readability không phụ thuộc hoàn toàn vào runtime light.
- Mọi giá trị candidate phải trở thành typed art/import profile trước production; không cấu hình tay lệch nhau trên từng texture.

Unity import/build/profile vẫn `PENDING USER-RUN` theo manual execution gate.

## 13. Visual QA gates

Một asset hoặc pack không pass nếu thiếu bất kỳ bằng chứng nào:

- 100% gameplay-size screenshot, không chỉ zoomed source;
- silhouette test trên ít nhất ba background value khác nhau;
- palette/value check và grayscale check;
- pixel density/outline check cạnh asset cùng kit;
- camera/projection/door/mannequin overlay;
- `RegionKitId`/ecology/era/user/function/material/evidence coverage và no-cross-kit review;
- household wealth/repair/technology variation review; universal object không bị folk-motif hóa vô cớ;
- costume occupation/age/era/sensitivity review;
- character identity marker checklist;
- animation feet/root/scale/loop QC;
- day/night/rain preview khi asset chịu lighting;
- modular seam và repetition test cho tile/building kit;
- source/editability/provenance/rights gate.

## 14. Reference intake — người dùng cung cấp thêm gì

Mỗi reference nên có link/source nếu biết, mục đích thích và điều không muốn copy. Ưu tiên theo thứ tự:

1. **Character proportion:** 5–10 ảnh full-body overworld có người đứng cạnh cửa/bàn/cây.
2. **Identity conversion:** ảnh cùng một nhân vật ở overworld, portrait và action/animation.
3. **Walk/idle:** GIF/video hoặc 4–8 frame liên tiếp, đủ front/back/side nếu có.
4. **Buildings:** exterior + interior cùng game, đặc biệt roof, façade, door/window và occlusion.
5. **Lighting:** cùng location ở noon/night/rain/snow hoặc ít nhất bốn mood mong muốn.
6. **Materials:** wood, brick, concrete, metal roof, glass, foliage, water và food/market props.
7. **Map composition:** street, village, forest, market, restaurant, farm và crowd density.
8. **Portrait/UI:** dialogue portrait, frame, font scale và spacing.
9. **Negative references:** ảnh “đẹp nhưng không muốn game mình thành như vậy”, kèm lý do.

Không cần gửi quá nhiều ảnh giống nhau. Mỗi nhóm 3–8 ảnh có vai trò rõ tốt hơn một folder hàng trăm ảnh không được phân loại.

Video intake phải được chia thành burst có mục đích thay vì lấy hàng nghìn frame liên tục. Baseline research là `1 fps` cho composition/lighting/state transition; animation timing chỉ được khóa từ clip native-fps hoặc frame-step có quyền sử dụng. [Video reference pack 002](../../references/art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md) là evidence cho cách phân nhóm này, không phải animation timing authority.

## 15. Phase 0 style-lock benchmark

Trước khi đổi trạng thái tài liệu thành Accepted, phải tạo một **vertical art slice** từ cùng source:

- một standard mannequin;
- một nhân vật từ identity input có quyền;
- overworld four-direction neutral + walk;
- combat side neutral + một attack pose reference;
- Phase 0 villager neutral phải pixel-match combat turnaround gốc đã khóa; benchmark phải chứng minh không có `SpriteSkin`/weighted mesh trên source flatten, complete-frame swap giữ feet/root/scale và không làm đổi anatomy trước khi motion được duyệt;
- Phase 0 villager action-sheet v005 là benchmark candidate gồm `Idle 4`, `Run 6`, `Attack 6`; processor/scale gate không thay art approval. Reject hoặc corrective cleanup nếu profile đầu, pattern áo, limb thickness, side yaw, contact pose hay loop drift khi xem GIF/gameplay-size.
- một neutral + hai expression portrait;
- một góc xóm chợ ven kênh **nước ngọt–miệt vườn phù sa** gồm ground transition, façade mái tôn/ngói, xoài hoặc mít, bụi chuối, dừa nước ven bờ, bạt/quầy, bến/cầu, local light, biển layer riêng và interactive prop;
- một household/occupation cluster gồm bếp hoặc hiên, đồ điện/đồ chứa/đồ sửa chắp, dụng cụ sinh kế và ba mức mới–cũ–đã sửa;
- một costume matrix `12` người theo tuổi/nghề/kinh tế và ít nhất hai `EraBand`; trang phục truyền thống không quá số role thật sự cần;
- một UI micro-slice gồm dialogue, inventory/reward card và một interaction prompt ở `idle/focus/pressed/result`, đủ dấu tiếng Việt và reduced-motion;
- cùng scene ở noon/night/rain;
- crowd preview 12 nhân vật/costume variants;
- source mở/sửa/reimport được bởi artist thứ hai;
- scorecard, provenance và target-device screenshot complete.

Sau benchmark mới khóa: logical resolution, tile size, exact character height/head ratio, PPU, outline family, palette ramps, lighting intensities và animation cadence.

## 16. Research basis

Reference packs hiện tại gồm [12 still images trong pack 001](../../references/art-ai/style-packs/overworld-pixel-inspired-pack-001/README.md) và [60 frame video trong pack 002](../../references/art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md). Chúng được đối chiếu với [Chef RPG official Steam page](https://store.steampowered.com/app/1796790/Chef_RPG/), [World 2 Studio/Pixel Architect development updates](https://chef-rpg.backerkit.com/hosted_preorders/project_updates?page=4) và video nguồn được ghi trong pack 002. Đây là nguồn phân tích, không phải giấy phép sao chép hoặc conditioning input.

Nghiên cứu feel/UI/social bổ sung nằm tại [2D indie game feel — nghiên cứu và cách dịch sang Làng Hóng](../../references/game-feel/2d-indie-feel-and-vietnamese-translation.md). Tài liệu đó tổng hợp Balatro, Hades, Stardew Valley, Play Together và Avatar ở mức nguyên lý; mọi rule đã promote nằm trong Visual Style Bible/GDD/spec, không nằm trong reference.

Nghiên cứu cảnh quan, nhà ở, cây/trái, trang phục, đồ gia dụng–sinh kế–chợ và regional/era guardrails nằm tại [Vietnam material-culture and asset system](../../references/culture/vietnam-material-culture-and-asset-system.md). Tài liệu đó là evidence/taxonomy input; các rule production đã promote trong §2.1, §7.4, §8.5 và pipeline §16 mới là requirement hiện hành.

Technical production rules dựa trên tài liệu chính thức:

- [Unity 2D Pixel Perfect](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.2d.pixel-perfect.html)
- [Unity sprite preparation for Pixel Perfect Camera](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/2d-pixelperfect-prep-sprites.html)
- [Unity 2D PSD Importer](https://docs.unity3d.com/6000.0/Documentation/Manual/com.unity.2d.psdimporter.html)
- [Unity Sprite Library assets](https://docs.unity3d.com/Packages/com.unity.2d.animation@13.0/manual/SL-Asset.html)
- [Unity Aseprite Importer](https://docs.unity3d.com/Packages/com.unity.2d.aseprite@3.0/index.html)
- [Unity URP 2D Renderer Data](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@15.0/manual/2DRendererData-overview.html)
- [Unity Rule Tile](https://docs.unity3d.com/Packages/com.unity.2d.tilemap.extras@6.0/manual/RuleTile.html)
- [Aseprite tilemap](https://www.aseprite.org/docs/tilemap/), [tags](https://www.aseprite.org/docs/tags/), [CLI/export](https://www.aseprite.org/docs/cli/)
