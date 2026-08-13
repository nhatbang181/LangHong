# Vietnam material culture & asset system — Làng Hóng

**Trạng thái:** Research input; không tự động là requirement  
**Owner:** Cultural Research + Art Direction  
**Last reviewed:** 2026-08-13  
**Canonical for:** bằng chứng, taxonomy và confidence của đất–nước, kiến trúc, thực vật, trang phục, đồ dùng và tín hiệu đời sống Việt Nam  
**Requirement owner:** [Visual Style Bible](../../docs/product/visual-style-bible.md), [AI-assisted art pipeline](../../docs/engineering/ai-assisted-2d-art-pipeline.md), GDD và feature spec tương ứng

## 1. Kết luận điều hành

“Convert mọi thứ về Việt Nam” được hiểu là **mọi asset nhìn thấy đều phải có ngữ cảnh Việt Nam hợp lý**, không phải mọi vật đều được dán hoa văn dân gian, nón lá hoặc chữ Việt.

Mỗi asset mới phải trả lời được: thuộc vùng nào, giai đoạn nào, ai dùng, dùng để làm gì, làm bằng gì, đặt ở đâu và nó liên hệ thế nào với đất–nước–sinh kế xung quanh. Một xô nhựa hoặc ghế nhựa có thể là vật phổ quát; cái làm nó thuộc Làng Hóng là loại, màu đã cũ, cách kê ở hiên/quán, người dùng, vật đi kèm và cảnh sống quanh nó.

Phase 0 khóa một lát cắt đủ cụ thể:

`xóm kênh nước ngọt + miệt vườn phù sa + chợ nhỏ Nam Bộ + ký ức 1998–2010`

Đây là làng hư cấu, không sao chép một địa điểm thật. Cảnh launch lấy ngữ pháp từ vùng miệt vườn/kênh rạch Cần Thơ–Vĩnh Long–Tiền Giang nhưng không trộn mặc định rừng tràm đất phèn, rừng ngập mặn ven biển, núi, ruộng bậc thang hoặc kiến trúc vùng khác vào cùng kit.

## 2. Độ tin cậy của nguồn

| Cấp | Nguồn | Được dùng để |
|---|---|---|
| `A` | cơ quan nhà nước, bảo tàng, thống kê quốc gia, WHO/UNESCO/MRC, viện nghiên cứu hoặc paper | khóa ecology, hiện vật, cấu tạo, thời kỳ và guardrail |
| `B` | tạp chí kiến trúc chuyên ngành, bài của chuyên gia, phỏng vấn cơ quan địa phương | khóa design grammar sau khi đối chiếu ít nhất một nguồn khác |
| `C` | bài quảng bá du lịch, báo chí, ảnh đương đại | nhận diện visual/activity candidate; không suy ra rằng mọi hộ/mọi tỉnh đều giống nhau |
| `D` | ký ức cá nhân, social post, ảnh không rõ nguồn | câu hỏi để kiểm chứng; không promote trực tiếp |

Ảnh trên mọi nguồn chỉ là `analysis_only` trừ khi license ghi rõ khác. Link công khai không đồng nghĩa được trace, style-transfer, conditioning hoặc ship.

## 3. Regional kit — không biến Việt Nam thành collage

| Kit | Vai trò | Thành phần đúng | Không trộn mặc định |
|---|---|---|---|
| `vn_south.delta_freshwater_orchard_1998_2010` | **Phase 0/launch anchor** | kênh/rạch nước ngọt, bờ phù sa, mương–liếp vườn, nhà vườn, chợ/bến nhỏ, cây ăn trái, ghe/xuồng, đường đất–gạch–bê tông | đước/mắm ven biển, rừng tràm U Minh, núi, ruộng bậc thang, nhà dài/nhà rông |
| `vn_south.delta_seasonal_floodplain` | mở rộng sau | đồng ngập theo mùa, sen/súng, tràm, điên điển, ngư cụ mùa nước, xuồng | vườn sầu riêng dày hoặc nhà/chợ launch copy-paste nguyên trạng |
| `vn_south.delta_brackish_mangrove` | mở rộng sau | bãi bùn, cửa sông, dừa nước/đước/mắm theo đúng sinh cảnh, nuôi trồng thủy sản, cầu/bến chịu triều | coi mọi kênh nước ngọt là rừng ngập mặn |
| `vn_south.urban_fringe_1998_2010` | mở rộng sau | nhà ống nhỏ, tiệm sửa xe/tạp hóa/net, đường nhựa, xe máy, bảng hiệu và dây điện dày hơn | biến xóm miệt vườn thành phố hiện đại thu nhỏ |
| Bắc Bộ, Trung Bộ, Tây Nguyên, hải đảo và community kit dân tộc/tôn giáo | DLC/biome hoặc narrative pack riêng | research và reviewer riêng cho từng vùng/cộng đồng | lấy một mái nhà, pattern hay trang phục làm sticker cho kit Nam Bộ |

Nam Bộ có cộng đồng Việt/Kinh, Khmer, Hoa, Chăm và nhiều lịch sử giao thoa. Đa dạng đó phải đi qua NPC, địa điểm, nghề, gia đình và review cụ thể; không rải trang phục/hoa văn thiêng như decoration ngẫu nhiên.

## 4. Đất, địa hình, nước và đường đi

Đồng bằng sông Cửu Long là đồng bằng thấp, có mạng sông–kênh dày và nhiều hệ đất/ngập khác nhau. Nguồn môi trường quốc gia phân biệt rõ đất ngập nước nội địa, cửa sông, bãi triều và rừng ngập mặn; tài liệu đất còn phân biệt phù sa, phèn và mặn. Vì vậy launch kit chỉ chọn **vùng nước ngọt phù sa**, còn phèn/mặn là biome riêng.

### 4.1 Asset family launch

| Family | Silhouette/material cần đọc | State/overlay | Gameplay/scene use |
|---|---|---|---|
| Kênh/rạch nhỏ | mép bờ không thẳng tuyệt đối, waterline, cọc neo, rễ/cỏ ven bờ | nước cao/thấp nhẹ, mưa, rác hữu cơ chọn lọc | câu cá, bến, shortcut, chia zone |
| Bờ phù sa và sân đất | mảng nâu ấm, vệt chân/bánh, chỗ nén cứng gần cửa | khô/ẩm/vũng nhỏ sau mưa | lối xóm, sân nhà, farm |
| Mương–liếp vườn | luống đất dài xen mương thoát/tưới, cầu ván nhỏ có công năng | khô/ướt, cỏ mọc, nước theo mùa | orchard navigation, watering, harvest |
| Đường gạch/bê tông hẹp | slab/brick rhythm không quá đều, mép cỏ và rãnh thoát | sạch/worn/wet | spine đi bộ/xe đạp |
| Bờ kè thô | cọc gỗ, đá/gạch/bê tông vá nối theo mức đầu tư | intact/repaired/eroded | landmark, quest sửa bờ |
| Ao cá/ruộng nước nhỏ | khác kênh ở bờ, độ tĩnh và cây thủy sinh | water level, sen/súng theo ecology | farm, fishing, world payoff |
| Cầu/bến | cầu ván hoặc bê tông nhỏ, lan can/cọc neo đúng tải trọng | khô/ướt/repaired | navigation, social spot |

### 4.2 Reject

- kênh nào cũng xanh ngọc trong, bờ đá fantasy hoặc cầu cong “châu Á”;
- dùng chung một terrain tile cho đất phù sa, đất phèn, bãi bùn mặn và sân đất;
- đặt đước/mắm/rừng ngập mặn vào giữa vườn cây nước ngọt chỉ vì trông nhiệt đới;
- mương/liếp không nối tới nước, bridge không dẫn tới đâu hoặc nhà nằm sát mép sạt lở mà không có nền/kè/logic;
- bề mặt sạch như theme park, hoặc ngược lại phủ bùn/rác/rỉ đồng đều để giả “nghèo”.

## 5. Nhà cửa, công trình và hạ tầng

Tài liệu kiến trúc nhấn mạnh nhà ở ĐBSCL thích ứng nóng ẩm bằng thông gió tự nhiên, mái/hiên che nắng mưa và tổ chức theo sông–đường–vườn. Tư liệu về nông thôn miền Tây khoảng ba thập kỷ trước còn ghi nhận nhà gạch, gỗ hoặc lá cùng mạng giao thông ghe/xuồng. Đây là cơ sở để launch có **nhiều mức vật liệu và mức sống**, không một kiểu “nhà tranh Việt Nam”.

### 5.1 Building kit launch

| Archetype | Cấu trúc | Props kể chuyện | Modularity |
|---|---|---|---|
| Nhà vườn một tầng | mái tôn/ngói dốc vừa, hiên rộng, tường gạch tô/vôi hoặc mảng gỗ, cửa gỗ/sắt, nền cao vừa theo vị trí | võng, ghế, chậu/rổ, dây phơi, xe đạp/xe máy, cây trước sân | nền, wall bay, cửa, cửa sổ, mái, hiên, bậc, occluder |
| Nhà đơn sơ ven rạch | gỗ/gạch/lá hoặc tôn có vá sửa hợp lý; footprint nhỏ, bến/cọc neo liên hệ trực tiếp | xuồng, mái chèo, lưới, thau/chậu, đèn | body riêng; không skin-swap từ nhà vườn giàu |
| Nhà–tiệm kết hợp | phòng ở phía sau/bên, hiên trước thành quầy, bạt/tôn che, cửa mở lớn | kệ, cân, sọt, ghế thấp, bảng giá layer riêng | façade + stall slot + stock overlay |
| Quán nước/tạp hóa nhỏ | mái che nhẹ, tầm nhìn mở ra đường/kênh | bàn ghế nhựa/gỗ, bình nước/thermos, hũ/chai generic, radio/tivi theo hộ | base + furniture + stock + sign |
| Trường/lớp hoặc nhà sinh hoạt nhỏ | tường tô sáng, mái tôn/ngói, cửa chớp/cửa gỗ, sân cứng và cây bóng mát | bảng, bàn ghế, trống/loa nếu spec dùng | institutional kit riêng; không reuse nhà ở bằng recolor |
| Cầu/bến/chợ | kết cấu chịu lực đọc được, tiếp cận từ cả đường và nước khi phù hợp | cọc neo, đèn, dây, thùng hàng, cây bẹo chỉ ở hoạt động chợ nổi | author one-by-one cho collision-critical landmark |

### 5.2 Spatial grammar

- Mặt tiền quay về trục sinh hoạt thật: đường, kênh hoặc sân; không đặt cửa theo composition thuần túy.
- Hiên là không gian chuyển tiếp để ngồi, bán, sửa đồ, phơi hoặc trò chuyện.
- Bếp/service có thể phía sau/bên; sân, mương, vườn và chỗ rửa phải nối nhau hợp lý.
- Thông gió chéo, cửa mở, mái đua và bóng râm đọc được bằng hình; không cần biến mọi nhà thành nhà sàn.
- Nền/bậc/kè phản ánh độ ẩm/ngập và mức đầu tư của gia đình; weathering tập trung ở chân tường, mép mái, chỗ thoát nước và điểm chạm.
- Điện khí hóa là phần của ký ức 1998–2010: cột/dây điện, bóng huỳnh quang, quạt và thiết bị phải có đường cấp/điểm treo hợp lý.

### 5.3 Cấm

- pagoda roof, torii, shoji, đèn lồng phố Nhật/Trung hoặc cottage châu Âu làm shorthand cozy;
- toàn làng dùng nhà cổ gỗ chạm hoặc toàn nhà lá nghèo;
- mọi nhà cùng một màu/sự hao mòn/stock prop;
- bàn thờ, tượng, chữ tôn giáo hoặc họa tiết Khmer/Chăm/Hoa dùng khi chưa có household/community brief và cultural review;
- text/logo/nhãn hiệu bake vào façade; signage phải là localized layer.

## 6. Cây cối, trái cây, rau và cây thủy sinh

Nguồn du lịch/nông nghiệp chính thức xác nhận ĐBSCL là vùng lúa và cây ăn trái lớn với dừa, chuối, xoài, chôm chôm, nhãn, vú sữa, măng cụt, sầu riêng, mít, bưởi, ổi và nhiều giống địa phương. Không vì vậy đặt toàn bộ loài vào một vườn. Mỗi farm/orchard có `owner + soil/water + season + main crop + companion plants`.

### 6.1 Launch core — tạo master trước

| Family | Vai trò hình ảnh | Output production |
|---|---|---|
| Xoài | canopy lớn, tán rộng; benchmark tree chính | trunk/base, canopy mask, neutral, fruit overlay, wet/night, contact shadow |
| Chuối | cụm thân/lá nhận diện mạnh, hợp cạnh nhà/mương | accepted clump master, young/mature, fruit/flower overlay nếu feature dùng |
| Dừa | vertical landmark cho vườn/bến nhưng không phủ kín mọi scene | trunk + canopy, age variants author riêng, fruit overlay |
| Dừa nước | chỉ ven mép nước phù hợp; silhouette thấp/xòe khác dừa | bank cluster, occlusion mask; không dùng giữa sân khô |
| Mít | trunk/fruit relationship đặc trưng, payoff harvest rõ | tree master + fruit states, không prompt quả rải ngẫu nhiên trên tán |
| Ổi hoặc mận/roi | orchard mid-size, dễ tạo lane đi bộ | tree master + fruit overlay + harvest state |
| Me | cây bóng mát/landmark xã hội | unique tree, không cần crop loop nếu chỉ set dressing |
| Tre/trúc | boundary/wind layer có chọn lọc | cluster modules, không làm tín hiệu Việt duy nhất |
| Bờ bụi nhiệt đới | nối terrain, che seam, tạo chiều sâu | low/mid/tall clusters theo sort/occlusion |
| Sen/súng | ao hoặc biome nước thích hợp | leaf/flower modules, water-depth rule |

### 6.2 Orchard/crop expansion candidate

- `chôm chôm`, `nhãn`, `vú sữa`, `măng cụt`, `sầu riêng`, `bưởi`, `quýt/cam`, `dứa/khóm` và `đu đủ` mở khi có quest/economy/biome cụ thể;
- `lúa`, `rau muống`, `khoai`, `môn`, `sả`, `ớt`, `bầu/bí/mướp/khổ qua` cần species master, stage tăng trưởng và giàn/luống đúng công năng;
- `tràm`, `điên điển`, thảm thực vật đồng ngập là kit seasonal floodplain, không phải filler cho orchard launch;
- `đước`, `mắm` và quần xã mặn/lợ là kit cửa sông–rừng ngập mặn;
- thanh long, cao su, cà phê, chè, thông, sakura và cây tuyết không phải launch shorthand; chỉ vào đúng regional/agricultural kit.

### 6.3 Tree/crop rule

Mỗi cây phải có đúng `species silhouette`, origin/pivot, relation với đất/nước, canopy/occlusion và state gameplay. Không tạo “cây nhiệt đới generic” rồi recolor thành mười loài. Fruit overlay phải mọc ở vị trí sinh học đọc được; harvested state không biến cả tán thành cây khác.

## 7. Trang phục, tóc, phụ kiện và footwear

Ký ức launch là đời sống 1998–2010, vì vậy **base costume là quần áo thường ngày đương thời**, còn áo bà ba, khăn rằn, áo dài và nón lá là accent theo người/nghề/dịp. Nếu toàn bộ NPC mặc đồ “truyền thống”, game sẽ đọc như khu du lịch biểu diễn hơn là xóm đang sống.

### 7.1 Costume matrix

| Context | Base silhouette candidate | Accent hợp lý | Tránh |
|---|---|---|---|
| Người lớn ở nhà/chợ | áo thun, sơ-mi ngắn/dài tay, áo kiểu giản dị, quần dài rộng/vừa; đồ bộ ở không gian phù hợp | dép lê/sandal, khăn tay, túi vải/nhựa, nón vải | tất cả áo bà ba/nón lá |
| Làm vườn/đồng | áo dài tay, quần bền/thoải mái, ống tay/quần có logic lao động | khăn rằn, nón lá/nón vải, ủng/dép, găng; áo bà ba cho NPC phù hợp | costume lễ hội sạch bóng khi lao động |
| Đi ghe/câu cá | đồ nhẹ, dễ vận động, chống nắng/mưa | nón, khăn, áo mưa, dép có grip | đồ thủy thủ fantasy/tuk-tuk tourism costume |
| Học sinh | áo sáng/sơ-mi, quần/váy sẫm theo trường, dép/giày, cặp/backpack | khăn quàng chỉ đúng tuổi/trường; áo dài nữ sinh chỉ đúng cấp/dịp đã research | uniform Nhật/Hàn hoặc toàn bộ nữ NPC mặc áo dài hàng ngày |
| Tiệm/chợ/nghề | quần áo thường ngày + apron/protection theo việc | tạp dề, khăn, túi tiền, găng, mũ bảo hộ khi có lý do | costume nghề nghiệp sân khấu hóa |
| Lễ/Tết/cưới/sự kiện | outfit riêng theo NPC, gia đình, cộng đồng và thời kỳ | áo dài/áo bà ba đẹp hơn, trang sức, khăn/tóc | trộn nghi lễ vùng/ethnicity không có review |
| Trẻ em | áo thun/sơ-mi, quần short/dài, váy đơn giản | dép, cặp, kẹp tóc, nón | chibi baby proportions hoặc costume người lớn thu nhỏ |

### 7.2 Period bands

- `1998–2003`: đồ cũ/repair và điện tử analog nổi hơn; xe đạp, ghe/xuồng và xe máy cùng tồn tại theo hộ.
- `2004–2007`: điện, tivi và xe máy phổ biến hơn nhưng không đồng đều; vật cũ không biến mất.
- `2008–2010`: mũ bảo hiểm trở thành cue giao thông mạnh sau luật toàn quốc cuối 2007; keypad phone, VCD/DVD hoặc thiết bị mới chỉ xuất hiện theo household/wealth, không thành smartphone-era.

Game có thể dùng ký ức tổng hợp thay vì năm lịch cụ thể, nhưng mỗi NPC/location cần một `era bias`; cấm smartphone, QR, màn hình phẳng hiện đại, LED signage và streetwear 2020s nếu không phải joke/event feature-flagged.

### 7.3 Cultural sensitivity

Trang phục Khmer, Chăm Islam, Hoa hoặc cộng đồng khác không phải cosmetic pack chung. Cần character/community brief, nguồn bảo tàng/chuyên gia, người review và bối cảnh tôn giáo–xã hội. Pattern thiêng hoặc cưới/lễ không được dùng trên NPC nền chỉ để tăng màu.

## 8. Đồ dùng và material culture

Danh sách dưới đây là **semantic inventory**, không phải yêu cầu đặt mọi vật trong một scene. Prop chỉ vào scene nếu phục vụ hành động, kể chủ nhà/nghề/mức sống hoặc tạo navigation/readability.

### 8.1 Nhà và sân

- ghế nhựa/thấp, ghế gỗ, bàn nhỏ, võng, chiếu, màn/mùng, dây phơi, móc áo;
- lu/chum, thùng/chậu/xô, thau men hoặc nhựa, gáo, vòi/bơm/nơi rửa theo hạ tầng hộ;
- chổi, ki hốt, rổ rá, thúng/mẹt, sọt nhựa, bao tải, nia/sàng nếu household có việc dùng;
- chậu cây, lồng/chuồng nhỏ, cọc/dây, mái che/bạt, thùng sửa đồ;
- xe đạp, xe máy số, xe ba gác/xe kéo tay chỉ ở household/nghề phù hợp.

### 8.2 Bếp và ăn uống

- bếp củi/than/gas hoặc nồi cơm điện theo era/wealth; không bắt mọi nhà dùng cùng một bếp;
- nồi/chảo/ấm nhôm hoặc inox, rổ/rá, dao/thớt, tô/chén men/sứ, ly, đũa, vá/muỗng;
- bình thủy/thermos, lồng bàn, hũ/lọ, chai nước mắm/gia vị generic, giỏ đi chợ;
- bàn ăn thấp/chiếu hoặc bàn ghế theo household; món/stock là overlay riêng, không bake cả bữa ăn vào bàn.

### 8.3 Phòng khách và điện tử 1998–2010

- tivi CRT, radio/cassette, đầu VCD/DVD, anten, quạt bàn/đứng/trần, bóng tuýp, đồng hồ tường và lịch;
- điện thoại bàn hoặc keypad phone theo era/wealth; dây/ổ cắm/anten phải có logic;
- tủ/kệ gỗ–kim loại, bộ bàn ghế, rèm, khung ảnh generic; vật thờ/tôn giáo chỉ theo household brief;
- TV/xe máy không phải prop hiếm tuyệt đối: dữ liệu VHLSS cho thấy điện, tivi và xe máy tăng mạnh trong ĐBSCL giai đoạn 2002–2010, nhưng chênh lệch hộ nghèo/khá vẫn cần được thể hiện.

### 8.4 Chợ/quán/tiệm

- quầy gỗ–kim loại, bạt, kệ, ghế thấp, cân đĩa/cân treo, rổ/thúng/sọt/thùng xốp/chậu;
- rau, cá, trái cây, đồ khô, chai/lọ và hàng tạp hóa là stock module; empty/low/full/sold-out tách state;
- bảng giá/biển hiệu/vé/tem là localized layer; không gen chữ trong background;
- cây bẹo, ghe hàng và cách treo hàng chỉ dùng cho chợ nổi/boat vendor, không gắn lên quầy chợ đất;
- bao bì/brand thật không dùng nếu chưa clearance; tạo package language original nhưng đúng period/material.

### 8.5 Nông nghiệp, vườn và thủy sản

- cuốc, xẻng, dao/rựa, liềm, bình tưới, ống/máy bơm, sọt/giỏ, sào hái, thang và giàn;
- lưới, cần, chài, lờ/lọp/dớn/trúm, giỏ cá, mái chèo, sào chống, phao và dây neo theo activity;
- xuồng ba lá/tam bản, ghe nhỏ, tắc ráng/máy đuôi dài theo route và period; không dùng một “thuyền châu Á” generic;
- state `clean/in-use/muddy/wet/damaged/repaired` phải gắn vào story/gameplay, không phủ wear ngẫu nhiên.

### 8.6 Trẻ em, trường học và social memory

- vở ô ly/kẻ ngang, bảng phấn, phấn, bàn ghế lớp, cặp/backpack, bút/thước;
- bi, dây thun/dây nhảy, cầu đá, chong chóng, diều, banh và trò vẽ sân theo location;
- quán nước, ghế trước hiên, radio/loa, tiếng rao và chỗ tụ tập là social prop system, không chỉ background decoration.

### 8.7 Nghề/làng nghề candidate

Đóng ghe/xuồng, dệt khăn/chiếu, gạch–gốm đỏ, làm bánh/hủ tiếu, đan lục bình/cói và chế biến trái cây là nguồn quest/prop tốt, nhưng mỗi nghề cần một module nghiên cứu riêng trước khi author workshop. Không đặt cùng mọi làng nghề vào một xóm launch.

## 9. Những lớp thường bị quên khi “Việt hóa toàn bộ”

| Lớp | Quy tắc |
|---|---|
| Động vật | gà/vịt/chó/mèo/heo/trâu-bò và thủy sinh chỉ xuất hiện theo household/sinh kế; giống, chuồng, thức ăn và âm thanh phải hợp scene |
| Thức ăn | món ăn, nguyên liệu, dụng cụ và cách bày phải cùng vùng/ngữ cảnh; không làm buffet “đặc sản ba miền” trong một quán xóm |
| Phương tiện | đi bộ, xe đạp, xe máy, ghe/xuồng, phà và cầu cùng tạo logic route; không spawn như decoration |
| Biển hiệu | chữ Việt đủ dấu, kiểu sơn/in/vật liệu đúng era; layer riêng để localization và không dùng brand thật |
| Âm thanh | mưa trên mái tôn, nước/võng/quạt, ghe máy, ếch/côn trùng, gà/vịt, radio và tiếng rao theo giờ; không dùng một loop “rừng nhiệt đới” chung |
| Weather | nắng gắt, mưa rào, bề mặt ướt, nước lên/xuống nhẹ và thoát nước phải tác động material/route; không chỉ color grade |
| Bảo trì | vá tôn, sơn lại, buộc dây, kê chân, thay vật liệu và tái sử dụng tạo lịch sử; tránh cả hai cực “sạch showroom” và “nghèo bẩn” |
| Mức sống | cùng era có hộ đơn sơ, trung bình và khá; TV/xe máy/vật liệu/stock khác nhau nhưng không biến NPC nghèo thành caricature |

## 10. Coverage contract cho AssetBrief

Mọi environment, building, vegetation, costume, prop, vehicle, food/stock và ambient set mới phải có:

| Field | Ví dụ đúng |
|---|---|
| `RegionKitId` | `vn_south.delta_freshwater_orchard_1998_2010` |
| `EraBand` | `1998_2003`, `2004_2007`, `2008_2010` hoặc `persistent_old_object` |
| `SpaceId` | `canal_bank`, `garden_house_porch`, `land_market`, `classroom` |
| `UserOrProfession` | `orchard_household`, `fish_vendor`, `student` |
| `Function` | `sit_and_socialize`, `store_fish`, `shade_market_stock` |
| `MaterialConstruction` | cấu kiện, join, surface, repair và weathering |
| `EconomyRepairState` | `simple_repaired`, `average_kept`, `prosperous_mixed_old_new` |
| `EcologyRelation` | soil/water/sun/season hoặc `not_applicable` |
| `Sensitivity` | ethnic/religious/sacred/brand/private-person review nếu có |
| `Evidence` | source URL/record, grade, fact vs inference, allowed role/rights |
| `States` | open/closed, empty/full, dry/wet, young/ripe/harvested… |

Asset không cần “trông truyền thống”, nhưng không được `region=generic`, `era=generic`, `user=generic` ở production brief. Universal prop phải thắng bằng context; culturally specific prop phải thắng bằng research.

## 11. Thứ tự production hợp lý cho solo dev

### Benchmark ngay sau research

1. terrain micro-kit: đất/sân, cỏ, mép bê tông/gạch, bờ kênh, waterline và mương–liếp;
2. một nhà vườn một tầng modular + hiên có sinh hoạt;
3. một góc bến/cầu + xuồng nhỏ;
4. xoài master, chuối cluster, dừa nước bank cluster và low foliage;
5. quầy chợ base + bạt + cân + ba stock overlay;
6. cụm gia dụng `ghế nhựa + võng + rổ + chậu men/nhựa + bình thủy`;
7. costume test cho người lớn ở nhà, làm vườn, người bán hàng, học sinh, trẻ em và một NPC mặc áo bà ba đúng bối cảnh;
8. cùng góc scene ở noon/night/rain, có actor 48 px và chữ Việt layer riêng.

### Chỉ mở sau khi benchmark pass

- orchard species pack và crop growth pack;
- nhiều wealth/repair house variants;
- floating-market route, workshop/làng nghề;
- floodplain, mangrove/brackish hoặc ethnic/community kit;
- bulk convert asset user tải về.

“Tất cả Việt hóa” là **coverage gate**, không phải lệnh tạo hàng trăm asset ngay. Solo production vẫn làm theo lát cắt nhỏ, nhưng không asset nào được đi vòng qua region/era/function/cultural review.

## 12. Review/reject checklist

Reject nếu:

- screenshot chỉ đọc là Việt Nam nhờ chữ Việt, nón lá hoặc tre;
- một scene trộn hệ sinh thái/vùng/thời kỳ không có narrative reason;
- mọi NPC mặc trang phục truyền thống hoặc mọi nhà dùng cùng mức nghèo/giàu;
- object phổ quát bị dán motif dân gian thay cho construction/placement hợp lý;
- asset sacred/ethnic/community-specific thiếu reviewer;
- prop không có người dùng/chức năng/placement, chỉ “bày cho Việt”;
- nguồn ảnh không rõ quyền bị trace/conditioning/style-transfer;
- text/brand/giá bake vào art;
- modern smartphone/QR/LED/flat-screen/streetwear xuất hiện như default trong memory period;
- tree/fruit/terrain không đúng ecology hoặc state growth/harvest không giữ identity.

## 13. Nguồn chính

### Địa hình, nước và ecology

- [Báo cáo đa dạng sinh học quốc gia 2022](https://nbca.gov.vn/wp-content/uploads/2023/10/Bao-cao-da-dang-sinh-hoc-2022-Final.pdf) — hệ sinh thái đất ngập nước, cửa sông, rừng ngập mặn và phân bố khác nhau giữa vùng.
- [UNESCO — Water management in the Mekong Delta](https://unesdoc.unesco.org/in/rest/annotationSVC/DownloadWatermarkedAttachment/attach_import_d2a8fbb8-6cfb-4d8c-9cc7-8bbb596be697?_=127849eng.pdf) — soil/water zones và khác biệt phù sa–phèn–mặn.
- [Mekong River Commission — Hydrology, Flood and Drought report](https://www.mrcmekong.org/?document_id=01ULUAGOC22QZX7LFO2RFKLSYPA4HI32W4&download_document=1&name=Annual-Mekong-Hydrology%2C-Flood-and-Drought-Report-2018.pdf) — nhánh sông, kênh tưới và điều kiện nông nghiệp.
- [Cục Du lịch Quốc gia — miền Tây phù sa, kênh rạch và cây trái](https://vietnamtourism.gov.vn/printer/52671?type=1).

### Kiến trúc và làng/xóm

- [Tạp chí Kiến trúc — Nhà ở truyền thống ĐBSCL thích ứng khí hậu](https://www.tapchikientruc.com.vn/chuyen-muc/kien-truc-nha-o-truyen-thong-cua-nguoi-viet-thich-ung-voi-khi-hau-tai-dong-bang-song-cuu-long.html) — thông gió tự nhiên và thích ứng nóng ẩm.
- [Tạp chí Kiến trúc — Nhà ở nông thôn mới Sóc Trăng](https://www.tapchikientruc.com.vn/chuyen-muc/nha-o-nong-thon-moi-tinh-soc-trang.html) — tổ chức dân cư gắn với sông/kênh và đa văn hóa.
- [Tạp chí Kiến trúc — Phát huy bản sắc kiến trúc ĐBSCL](https://www.tapchikientruc.com.vn/chuyen-muc/phat-huy-ban-sac-kien-truc-dong-bang-song-cuu-long.html) — chống áp một mẫu chung và giữ bản sắc theo điều kiện địa phương.
- [Cục Du lịch — ký ức nông thôn miền Tây khoảng ba thập kỷ trước](https://ats.vietnamtourism.gov.vn/du-lich-cong-dong-mien-tay-ve-nghe-tieng-ech-keu/) — ghe/xuồng, rạch, dừa nước, cầu nhỏ và nhà gạch/gỗ/lá.

### Nông nghiệp, cây và trái

- [Cục Du lịch — cây trái chủ lực miền Tây](https://vietnamtourism.gov.vn/printer/52671?type=1) — chôm chôm, vú sữa, măng cụt, chuối, sầu riêng, dừa và hệ sản vật sông nước.
- [Agritrade/MARD — trái cây ĐBSCL](https://agritrade.mard.gov.vn/ViewArticle.aspx?ID=3944) — dừa, dứa, mít, bưởi, xoài, nhãn, vú sữa và cây quả hàng hóa.
- [Viện Cây ăn quả miền Nam](https://sofri.org.vn/vi/don-vi/don-vi-truc-thuoc/benh-vien-cay-an-qua-dong-bang-song-cuu-long-10.html) — đầu mối chuyên môn cho species/plant-health review về sau.
- [Cục Du lịch — Tràm Chim/Đồng Tháp Mười](https://vietnamtourism.gov.vn/post/35894) và [Gáo Giồng mùa nước nổi](https://vietnamtourism.gov.vn/post/27509) — tràm, sen/súng, điên điển và cảnh quan floodplain; dùng cho kit riêng, không làm launch orchard mặc định.

### Trang phục, đồ dùng, đời sống và period

- [Bảo tàng Phụ nữ Nam Bộ — cấu tạo áo bà ba qua hiện vật](https://baotangphunu.com/me-viet-nam-anh-hung-dang-thi-bia/) — cổ/thân/khuy/tà của một hiện vật cụ thể; không suy ra mọi era/biến thể.
- [Cục Du lịch — làng dệt khăn choàng Đồng Tháp](https://nongthon.vietnamtourism.gov.vn/lang-nghe-det-khan-choang-dong-thap-giu-hon-van-hoa-mo-loi-du-lich/) — khăn rằn trong sinh hoạt/lao động và nghề dệt địa phương.
- [VHLSS synthesis 2002–2010](https://www.researchgate.net/publication/261474369_ACCESS_TO_BASIC_SOCIAL_SERVICES_AN_EVALUATION_FROM_THE_VIET_NAM_HOUSEHOLD_LIVING_STANDARD_SURVEYS) — điện, tivi, xe máy và chênh lệch mức sống tăng/đổi theo thời gian tại ĐBSCL.
- [WHO — tác động luật mũ bảo hiểm 2007](https://www.who.int/vietnam/news/detail/11-12-2008-mandatory-helmet-law-one-year-on-lives-saved-loopholes-closed-but-more-to-do) — cue giao thông cho late-period.
- [Cục Du lịch — chợ nổi và cây bẹo](https://vietnamtourism.gov.vn/post/36257) — phương thức giao thương đường thủy và display hàng đúng bối cảnh.
- [Cục Du lịch — làng nghề Tây Nam Bộ](https://vietnamtourism.gov.vn/printer/65499?type=1) — đóng ghe/xuồng, chiếu, gốm/gạch, bánh/hủ tiếu và đan nón/lục bình làm candidate quest/workshop.
- [Bảo tàng Lịch sử Quốc gia — gốm Đông Nam Bộ](https://baotanglichsu.vn/VI/Articles/3101/69540/vung-gom-djong-nam-bo.html) — đồ gốm gia dụng và palette/men địa phương trong đời sống.

## 14. Giới hạn còn thiếu bằng chứng

Các nhóm sau chưa đủ để khóa final asset chỉ bằng desktop research: everyday fashion từng tỉnh/năm/độ tuổi; mặt bằng nhà bình dân cụ thể 1998–2010; bao bì tạp hóa không dính thương hiệu; dụng cụ nghề theo địa phương; nội thất theo mức sống; nghi lễ/tôn giáo và community-specific costume.

Trước production cần một **oral-history/photo audit nhỏ** với người từng sống ở Nam Bộ giai đoạn đó: mỗi category 5–12 ảnh gia đình có quyền hoặc ảnh bảo tàng/archive, ghi tỉnh/năm/hộ/ngữ cảnh; ít nhất một cultural reviewer ngoài người tạo asset. Không dùng ký ức của một người làm đại diện cho cả vùng.

## 15. Vietnam content graph — biến “nhiều đồ Việt” thành gameplay

Atlas mở rộng dùng graph:

```text
RegionKit
  -> Ecology + season/weather
  -> species/material/product
  -> tool + vehicle + profession
  -> NPC household/story
  -> quest/activity/dialogue
  -> visible world change + collection memory
```

Một content entry chỉ đáng production khi nối được ít nhất **hai consumer có ý nghĩa** ngoài việc đặt trang trí. Ví dụ:

`dừa nước → bờ kênh/erosion mask → nghề chằm lá → NPC sửa mái → quest chống mưa → mái hiên đổi state`

`cá rô đồng → ao/ruộng nước ngọt → behavior câu → món/đơn bếp → Fishdex local name → Aquarium`

`xuồng ba lá → route bến/vườn → NPC lái đò → chở nông sản → world shortcut → soundscape máy/chèo`

Atlas là **research/content pool**, không phải roadmap cam kết. GDD/spec chọn lát cắt nhỏ theo phase; stable ID/catalog về sau sở hữu content thật.

## 16. Candidate regional map atlas — toàn quốc nhưng không collage

| `RegionKitId` candidate | Cảnh quan/sinh kế | Content signal | Language/cultural gate |
|---|---|---|---|
| `vn_south.delta_freshwater_orchard_1998_2010` | kênh nước ngọt, mương–liếp, vườn, chợ/bến nhỏ | xoài/mít/chuối/dừa nước, xuồng, quầy nhà–tiệm, cá đồng | **launch**; voice Nam Bộ cụ thể theo NPC, không sân khấu hóa |
| `vn_south.delta_seasonal_floodplain` | đồng ngập, tràm, sen/súng, xuồng và ngư cụ theo mùa | cá linh/điên điển, lưới/lọp, đường đổi theo nước | không lãng mạn hóa thiệt hại/nghèo khó |
| `vn_south.delta_brackish_mangrove` | cửa sông/bãi bùn/rừng ngập mặn, nuôi thủy sản | đước/mắm/dừa nước, cá kèo/cua/tôm/nghêu | tide/salinity và conservation gate |
| `vn_south.urban_fringe_2004_2010` | nhà ống–tiệm–hẻm/đường nhỏ, bến xe/chợ | xe máy, tiệm net/sửa điện–máy, bảng sơn/in | period/slang gate; không đưa smartphone/QR/2020s vào mặc định |
| `vn_southeast.cashew_rubber_orchard` | đất đỏ/thấp đồi, điều/cao su/khoai mì | xe công nông, sân phơi, vườn chuyên canh | không copy farm ĐBSCL bằng đổi cây |
| `vn_north.red_river_dyke_village` | đê, bãi sông, ao/vườn/ruộng, làng nghề | tre/gạch/ngói, rau vụ, xe đạp/xe thồ | research kiến trúc–lịch mùa–xưng hô riêng |
| `vn_north.midland_tea_fruit` | đồi trung du, chè/cọ/quả theo tỉnh | lối dốc, giỏ/hái, sân chế biến | không trộn với highland/community kit |
| `vn_north.mountain_community_specific` | thung lũng/ruộng bậc thang/rừng và chợ vùng cao | giống cây/vật liệu/nhà/trang phục theo cộng đồng | **không author generic**; cần community owner và language review |
| `vn_central.river_garden_village` | sông ngắn, vườn/ruộng, mưa–lũ và xóm nghề | nhà/cầu/chợ, nông sản theo tỉnh | regional vocabulary/architecture review riêng |
| `vn_central.lagoon_fishing_village` | đầm phá, cồn cát, cửa biển, chợ sớm | thuyền/thúng/lưới, cá–tôm–hàu, gió/muối | lagoon/coast ecology; không viết méo giọng miền Trung |
| `vn_southcentral.dry_coast_dragonfruit` | khô/gió/cát, thanh long/nho/tỏi tùy nơi | giàn/trụ, tưới, thuyền biển | không gom mọi đặc sản duyên hải vào một huyện hư cấu |
| `vn_highlands.red_soil_community_specific` | đất đỏ, cà phê/tiêu/chè/cao su tùy cao độ | vườn/đồi, kho/sân phơi, mưa–khô | không dùng “nhà rông + cồng chiêng” làm sticker; community review bắt buộc |
| `vn_island.fishing_harbor` | đảo/cảng nhỏ, gió mặn, nước ngọt hạn chế | tàu/thúng/lưới, đồ phơi/sửa, hải sản | bảo tồn biển, nghề và thời tiết địa phương |

Mỗi kit về sau cần `TerrainProfile`, `WaterProfile`, `CropSpeciesAllowlist`, `FishHabitatAllowlist`, `ArchitectureKitId`, `VehicleRouteProfile`, `MapLanguageProfileId` và cultural reviewer. Tên tỉnh/đặc sản thật không tự động được dùng như thương hiệu hoặc endorsement.

## 17. Cây, nông sản và sản phẩm trồng trọt candidate

Danh sách dưới đây là pool phân loại. Mỗi giống cụ thể cần taxonomy, vùng, mùa, đất/nước và license/brand/GI review trước catalog.

### 17.1 Lương thực, củ, đậu và hạt

- lúa nước/lúa mùa/lúa nếp theo vùng; bắp/ngô;
- khoai lang, khoai mì/sắn, khoai môn, khoai sọ, củ từ/củ mài candidate;
- đậu xanh, đậu đen, đậu đỏ, đậu nành, đậu phộng/lạc, mè/vừng;
- củ năng, ấu, sen lấy hạt/ngó/củ chỉ ở sinh cảnh nước phù hợp;
- mía, dừa lấy nước/dầu, thốt nốt chỉ ở vùng/cộng đồng phù hợp.

### 17.2 Rau, giàn và gia vị

- rau muống, cải xanh/cải ngọt, rau dền, mồng tơi, rau ngót, xà lách;
- bầu, bí, mướp, khổ qua/mướp đắng, dưa leo, dưa gang, dưa hấu;
- cà chua, cà tím/cà pháo theo vùng, đậu bắp, đậu đũa, ớt;
- hành, hẹ, tỏi, gừng, nghệ, riềng, sả;
- ngò/rau mùi, ngò gai/mùi tàu, húng, tía tô, kinh giới, rau răm, diếp cá;
- bông súng, ngó sen, rau nhút, bông điên điển chỉ theo wetland/flood-season kit;
- nấm rơm và nấm trồng khác cần substrate/workshop riêng, không mọc ngẫu nhiên ngoài map.

### 17.3 Trái cây Nam Bộ và Đông Nam Bộ

- xoài, chuối, dừa, mít, ổi, mận/roi, me, khế;
- chôm chôm, nhãn, vú sữa, măng cụt, sầu riêng;
- bưởi, cam, quýt, chanh; mãng cầu/na, sapôchê/hồng xiêm;
- dứa/khóm/thơm, đu đủ, thanh long, dưa hấu;
- điều, cacao candidate; cao su/khoai mì là crop sinh kế, không food prop trực tiếp.

### 17.4 Bắc Bộ, Trung Bộ, cao nguyên và ôn đới cao

- vải, nhãn, hồng, mận, đào, lê, quýt/cam/bưởi theo vùng;
- chè/trà, cà phê, hồ tiêu, điều, cao su, dâu tằm;
- nho, táo ta, thanh long, tỏi/hành vùng khô duyên hải candidate;
- atisô, dâu tây, rau/hoa khí hậu mát chỉ ở highland/urban-agriculture period kit phù hợp;
- quế, hồi, mắc khén hoặc thảo quả là region/community-specific ingredient; không rắc vào món “Việt Nam chung”.

### 17.5 Hoa, cây bóng mát và cây vật liệu

- sen, súng, mai vàng, đào, cúc, vạn thọ, mào gà, hoa giấy, lài/nhài;
- phượng, me, bàng, sao/dầu, bằng lăng, gạo/mộc miên, đa candidate theo map;
- tre/trúc, cau, dừa, dừa nước, tràm, đước, mắm, bần theo ecology;
- lục bình/bèo tây là loài ngoại lai/xâm lấn nhưng có lịch sử vật liệu–nghề; phải thể hiện ecology/management, không tô hồng thành “cây bản địa”.

### 17.6 Product/quest outputs

Không chỉ thu `crop item`. Candidate output gồm:

- hạt giống, cây con, cành ghép, hoa/quả non/chín/quá chín, phụ phẩm;
- rổ/mớ/bó/nải/buồng/mẻ, đồ phơi/sấy/muối/ngâm/nấu;
- lá/vỏ/xơ/gỗ/rơm/trấu dùng craft, che mái, đan, ủ hoặc fuel theo spec;
- giống truyền nhà, giống đi theo NPC di cư, giống cứu sau mùa nước;
- quality/readiness qua hình–mùi–âm thanh/cách chạm, không chỉ sao màu.

## 18. Cá và thủy sinh candidate atlas

Tên địa phương có thể chỉ nhiều taxon hoặc một taxon có nhiều tên. Production record cần `SpeciesDefinitionId + ScientificTaxonId + LocalNameKeys[] + HabitatProfile + ConservationStatus + SourceDate`; display name không làm stable ID.

### 18.1 Launch nước ngọt–ao/kênh/vườn candidate

- cá rô đồng, cá lóc/cá quả, cá trê vàng/cá trê đồng;
- cá sặc rằn, cá sặc bướm candidate; cá chép;
- cá bống tượng/cá bống nước ngọt phù hợp, cá tai tượng;
- cá thát lát, cá chạch đồng, lươn đồng;
- tôm càng xanh, tép, cua đồng, ốc bươu đồng;
- ếch đồng chỉ khi activity/food/ecology spec tách khỏi Fishdex cá.

Proof câu cá chỉ chọn ba loài với silhouette/behavior khác nhau sau fisheries/cultural review; không biến toàn danh sách thành launch scope.

### 18.2 Sông lớn và mùa nước candidate

- cá linh, cá he, cá mè vinh, cá chốt, cá trèn;
- cá kết, cá leo, cá tra, cá basa, cá hú và nhóm cá da trơn khác **cần taxonomic review kỹ**;
- cá bông lau/cá dứa/cá ngát chỉ đúng tuyến sông–cửa sông/salinity;
- tôm càng xanh, tép/cua/ốc và sản vật mùa nước;
- các loài di cư phải gắn time/water band, không spawn quanh năm chỉ theo rarity.

### 18.3 Nước lợ, cửa sông và rừng ngập mặn candidate

- cá kèo, cá đối, cá chẽm, cá bống/thòi lòi theo habitat;
- tôm sú, tôm đất, cua biển/ba khía candidate;
- nghêu/ngao, sò huyết, hàu và nhuyễn thể theo bãi/nuôi;
- mudflat/mangrove species không xuất hiện ở ao vườn nước ngọt chỉ vì cùng miền Nam.

### 18.4 Đầm phá và biển candidate

- cá cơm, cá nục, cá thu, cá ngừ, cá trích;
- cá hồng, cá mú, cá chim, cá dìa, cá đối, cá chẽm tùy vùng;
- mực ống, mực nang, bạch tuộc;
- ghẹ, cua, tôm hùm, tôm biển;
- nghêu/ngao, sò, ốc biển, hàu, điệp theo ecology và nghề;
- basket/longline/net catch cần gear/habitat khác rod fishing; không gom vào cùng minigame chỉ vì là seafood.

### 18.5 Miền Bắc/nước lạnh–hồ chứa candidate

- cá chép, diếc, trắm cỏ, trắm đen, mè, trôi, rô, lóc, trê, chạch theo thủy vực;
- cá suối/loài bản địa miền núi cần survey cụ thể;
- cá hồi/cá tầm nuôi vùng lạnh là bối cảnh hiện đại/specialized aquaculture, không default cho ký ức làng 1998–2010.

### 18.6 Conservation-only

Cá tra dầu, cá hô, cá đuối nước ngọt khổng lồ, cá sấu Xiêm, rái cá, cá heo Irrawaddy, bò biển, rùa biển và loài threatened/protected không là loot, recipe, trophy hoặc pet. Nếu xuất hiện, role là lore/conservation sighting/world project có chuyên gia review. Catalog phải hỗ trợ `Catchability = prohibited`, không chỉ rarity cực thấp.

### 18.7 Fish personality và câu chữ

Mỗi species candidate có:

- silhouette + habitat + time/water/weather band;
- một behavior chính và tối đa một modifier;
- local/common name, measure word, market/food/aquarium/conservation role;
- một NPC hint theo quan sát thật và một catch line có humor device;
- ít nhất một output-to-world ngoài bán: món/đơn, Aquarium, bait/material, quest, record/story;
- không gán tính cách đạo đức kiểu “cá xấu/cá ngu”; joke dựa vào động tác/encounter.

## 19. Con vật, chim, côn trùng và sinh vật quanh người

### 19.1 Household/farm candidate

- trâu, bò/bê, heo/lợn, dê;
- gà/trống/mái/con, vịt, ngan, ngỗng;
- chó, mèo; bồ câu/chim nuôi chỉ theo household;
- thỏ hoặc vật nuôi mới hơn chỉ khi đúng period/household, không mặc định farm truyền thống;
- ong mật, tằm, trùn/quế candidate cho nghề/loop riêng.

### 19.2 Ambient familiar candidate

- chim sẻ, én, cò/vạc/diệc, bói cá, sáo, cuốc/cốc, quạ candidate theo habitat;
- ếch, nhái, cóc, thằn lằn/thạch sùng, tắc kè theo map;
- chuồn chuồn, đom đóm, ve, dế, bướm, ong, kiến, bọ rùa, bọ nước;
- cua/ốc/tép, cá con, nòng nọc ở mép nước;
- chuột đồng/chuột nhà phải tách ecology và không dùng để bêu hộ nghèo.

### 19.3 Rule

- vật nuôi cần thức ăn/chỗ ở/người chăm/sound schedule; không spawn như prop;
- animal variant kể household/sinh kế, không chỉ rarity màu;
- wildlife không tự động là huntable/catchable/pettable;
- loài hoang dã/threatened phải kiểm danh mục bảo tồn hiện hành trước gameplay role;
- không biến lễ hội, đua/chọi hoặc khai thác động vật thành minigame nếu thiếu welfare/cultural review.

## 20. Con người, nghề nghiệp và đời sống candidate

| Nhóm | Candidate role | Prop/space liên quan | Quest tốt hơn fetch |
|---|---|---|---|
| vườn–ruộng | người giữ giống, làm vườn, tưới/bơm, thu mua, ghép cây | mương–liếp, giàn, sọt, sào, máy bơm | nhận biết cây/mùa, sửa nước, chia giống, cứu một lứa không đều |
| sông–cá | người câu/lưới, lái đò, trông bến, đóng/sửa xuồng, làm lưới | bến, xưởng, xuồng, lưới, thước nước | đọc nước, chọn gear, sửa route, ghi local fish name |
| chợ–bếp | người bán rau/cá/trái, quán nước, bếp, giao hàng, làm đá | stall, cân, bạt, bếp, sổ nợ | sắp tuyến/stock theo người cần, nấu từ nguyên liệu có câu chuyện |
| sửa chữa | sửa xe/máy bơm/radio–TV/quạt/điện, thợ mộc, thợ hàn | tiệm, bàn nghề, phụ tùng, đồ vá | nghe lỗi, tìm cause, chọn sửa/giữ dấu cũ thay vì thay mới |
| giáo dục–tin tức | giáo viên, học sinh, thủ thư nhỏ, bưu tá, phát thanh/bản tin | trường, bảng, thư, radio/loa | ghi ký ức, kiểm chứng tin, làm glossary/map |
| may–đan–gốm | thợ may, đan rổ/chiếu/lục bình, gốm/gạch, làm nón | workshop và vật liệu địa phương | học công đoạn, chọn pattern có owner, repair heirloom |
| dịch vụ xóm | cắt tóc, chụp ảnh, y tế cơ sở, bán tạp hóa, trông trẻ | shop/interior riêng | portrait/story, accessibility/help, inventory có người dùng |
| giao thông | lái xe/đò/phà, phụ xe, người chở hàng | bến/trạm/route | chọn tuyến theo nước/chợ/người, không time-trial giao hàng vô hồn |

Poverty, manual labor hoặc rural life không là costume/punchline. NPC có năng lực, lựa chọn, giới hạn và quan hệ; người chơi hỗ trợ một beat chứ không “cứu người quê khỏi lạc hậu”.

## 21. Xe cộ, ghe xuồng và route objects

### 21.1 Đường bộ

- đi bộ, xe đạp thường/xe đạp có giỏ/xe chở hàng;
- xe máy số, xe tay ga late-period theo household; model original, không dùng logo/brand;
- xe lôi/xe kéo, xe ba gác đạp/máy theo địa phương–thời kỳ;
- xe bò/trâu hoặc xe ngựa chỉ ở route/map có research, không shorthand “làng quê”;
- máy cày nhỏ/công nông, máy xới, máy gặt/xe tải nhỏ theo farm scale và EraBand;
- xích lô, xe buýt/xe khách nhỏ, taxi candidate chủ yếu urban/town map.

### 21.2 Đường thủy

- xuồng ba lá, xuồng tam bản, xuồng cui candidate theo địa phương;
- ghe chở hàng/ghe máy, tắc ráng/máy đuôi dài theo route và era;
- đò ngang, phà, tàu khách nhỏ;
- ghe/thuyền đánh cá, thúng/chai miền Trung, thuyền neo bến/cảng;
- bè/đăng/giàn nuôi chỉ trong aquaculture activity phù hợp.

### 21.3 Production rule

Mỗi vehicle có `route + capacity + operator + cargo/passenger + era + sound + repair + parking/mooring + direction/footprint`. Không spawn ghe giữa kênh hoặc xe ba gác trước nhà chỉ như decoration. Brand/model thật cần clearance; silhouette phải original nhưng period-readable.

## 22. NPC naming system và candidate cast pool

### 22.1 Naming grammar

Display name có thể gồm:

`xưng hô theo quan hệ + tên gọi + biệt danh nghề/đồ/vật liệu đã được người đó chấp nhận`

Rules:

- Stable ID không dùng dấu và không đổi khi xưng hô thay đổi: `npc.ba_nam_va_luoi`.
- Không cho mọi NPC Nam Bộ mang số thứ tự; số trong xưng hô phải có logic gia đình/cộng đồng.
- Không suy giới tính, tuổi hoặc quan hệ từ tên; dossier sở hữu address profile.
- Biệt danh phải có câu chuyện và không xúc phạm ngoại hình/giai cấp/ethnicity.
- Tránh trùng người nổi tiếng/nhãn hiệu hoặc nhân vật lịch sử thật ở combination dễ nhận ra.
- Community-specific name cần writer/reviewer cộng đồng; không generate từ “danh sách tên dân tộc”.

Candidate given-name pool để prototyping, chưa tự động là canon:

- `An, Bình, Hạ, Hạnh, Hiền, Hòa, Hương, Lan, Lam, Liên, Mai, Mây, Minh, Nam, Nhi, Ngọc, Phúc, Quang, Sơn, Tâm, Thành, Thủy, Tín, Trâm, Trí, Vân`;
- nghề/đồ biệt danh candidate: `Mầm, Nước, Lưới, Máy, Đò, Ong, Đèn, Chén, Bờ, Muối, Gốm, Trà` — chỉ gắn sau dossier, không ghép ngẫu nhiên.

### 22.2 Expansion NPC candidates — Exploring, không tăng launch budget

| Candidate | Map/role | Mâu thuẫn/câu chuyện | Signature quest seed | Persistent payoff |
|---|---|---|---|---|
| **Bà Năm Vá Lưới** | launch/bến, sửa lưới | giữ mọi mảnh vá vì nhớ ai từng dùng, nhưng lưới nặng dần | chọn mảnh nào giữ/kể lại, mảnh nào thay; thử lưới bằng cue | lưới treo ở bến có patch/story tag |
| **Anh Tín Máy** | launch, sửa máy bơm/xuồng | nghe máy rất giỏi nhưng giải thích bằng âm thanh khó ai hiểu | thu ba sound cue, chẩn đoán cause thay vì nhặt phụ tùng | máy/bơm đổi sound/route hoạt động |
| **Cô Hường Bếp** | launch/chợ, bếp | ghét bỏ nguyên liệu lệch cỡ, nhưng quầy muốn hàng “đẹp đều” | phối mớ nông sản/cá không hoàn hảo thành món/đơn | món ngày + quầy bớt waste |
| **Thầy Tâm Bảng** | launch/trường | muốn lưu mọi chuyện xóm nhưng học sinh chỉ nhớ chuyện buồn cười | phỏng vấn ba người, chọn headline + detail đúng nguồn | bản đồ/kỷ yếu xóm có entry player |
| **Bé Nhi Chạy Tin** | launch/học sinh | nhanh hơn Bản Tin nhưng đôi khi nhanh hơn kiểm chứng | lần theo một lời đồn về cá/cây bằng evidence | mở rumor confidence/Sổ Hóng tutorial |
| **Chú Mười Đò** | launch/đò ngang | thuộc đường nước cũ nhưng mực nước/route đã đổi | đọc cọc nước, chọn route an toàn và giúp một hành khách | shortcut/đò schedule authored |
| **Chị Lam May** | launch/thợ may | sửa đồ giỏi nhưng ai cũng đòi “làm mới như chưa từng rách” | chọn giữ đường vá/kỷ niệm hay che lại theo chủ đồ | costume repair variant có provenance |
| **Bác Hai Ong** | launch/vườn/ong | muốn tăng trái nhưng không muốn biến vườn thành máy sản lượng | bố trí hoa/giờ chăm để pollination và lối người cùng tồn tại | vườn có ong/hoa ambience, yield cosmetic hint |
| **Cậu Phúc Đèn** | urban fringe/điện | thích thêm bóng/biển nhưng nguồn điện xóm có giới hạn | phân tuyến ánh sáng theo nhu cầu, không “bật tất cả” | night map readable + stall priorities |
| **Bà Út Chén** | launch/quầy đồ cũ | nhớ người qua bộ chén, nhưng bán đi đồng nghĩa ký ức rời quầy | ghép đúng mảnh/chuyện/chủ mới; không đồ cổ quý bí mật | household prop mang story tag |
| **Cô Thu Bờ Bãi** | north river-dyke candidate | trồng theo lịch bãi nhưng thế hệ trẻ chỉ nhìn lịch điện thoại | đọc đất/gió/nước, chọn crop window có fail-soft | bãi sông đổi crop/route theo mùa |
| **Bác Quang Gốm** | north/central craft candidate | sản phẩm đẹp nhưng lò/đất/nhiệt mỗi mẻ khác | quan sát clay/heat cue, chọn usable set không perfect-only | workshop display và household set |
| **Chị Hạ Đầm** | central lagoon candidate | biết đầm bằng mùi/gió, khó chuyển thành bản đồ cho người mới | đặt marker theo cue, kiểm chứng local fish name | lagoon guide + safe fishing spots |
| **Anh Phước Thuyền** | central coast candidate | vá thuyền để đi tiếp, nhưng một vết nứt báo route không còn hợp | inspect–repair–route choice, không fetch gỗ đơn thuần | thuyền/route/weather board đổi |
| **Cô Mai Muối** | south-central coast candidate | muốn giữ nghề nhưng không muốn mọi ngày thành trình diễn du lịch | cân nắng/gió/nước, chọn mẻ và người nhận | salt field/workshop state + recipe links |
| **Community-owned NPC placeholder** | mountain/highlands/community kit | chỉ tạo sau community brief | quest do writer/reviewer cộng đồng đồng sở hữu | không có auto-generated name/costume/lore |

Core five trong World & Narrative Bible vẫn là cast production đầu. Bảng này chỉ cung cấp story seam cho map tương lai.

## 23. Quest seed bank — Việt Nam từ hành động, không từ fetch list

| Quest seed | Loop | Quyết định/nghi thức | Hài/voice hook | World payoff |
|---|---|---|---|---|
| **Một Tiếng Gọi Ba Nhà** | dialogue/social | chọn cách xưng hô theo quan hệ, hỏi lại khi không chắc | lá thư rất lịch sự nhưng không biết gọi người nhận là gì | unlock address/glossary entry, không moral reward |
| **Bản Tin Ba Cách Nói** | narrative/map | gom ba lời kể, tách fact khỏi giọng | mỗi NPC chắc mình kể “ngắn nhất” | headline chung + local subline/barks |
| **Con Cá Hai Cái Tên** | fishing/lore | đối chiếu tên chợ, tên bến và taxon | cá không quan tâm bảng tên, Fishdex thì có | local-name entry + correct habitat hint |
| **Phao Im, Bến Không Im** | fishing/social | nghe/nhìn cue, chọn spot/time | người ngồi câu nói nhiều hơn phao | bảng cue/bark crowd đổi |
| **Lưới Vá Nhớ Người** | craft/fishing | sửa theo damage/material/story | mỗi miếng vá có “ý kiến” qua chủ lưới | prop provenance + gear visual state |
| **Luống Không Thẳng Vẫn Chín** | farm | bố trí theo nước/bóng/đường đi thay vì perfect grid | Dì Bảy chê đúng một góc rồi khen cả rổ | farm path/stall reaction |
| **Hạt Đi Lạc** | farm/NPC | truy nguồn giống qua người/tỉnh/đất; chọn thử plot nhỏ | hạt đi xa hơn người giữ nó | new crop trial + migration story |
| **Mớ Không Đều** | market/cooking | phân loại theo món/người dùng, không chỉ quality star | “trái biết điều” được xếp chung | waste giảm, món/quầy đổi |
| **Mưa Gõ Mái Nào** | audio/repair | tìm leak bằng sound + wet marks | mái tôn tố cáo chỗ dột rất có nhịp | house rain variant/soundscape đổi |
| **Máy Ho Lúc Nước Lên** | repair/world | đọc sound + water load, chọn repair/route | thợ máy phiên dịch tiếng ho | pump/boat route opens |
| **Xuồng Nhớ Đường Cũ** | navigation/water | dùng cọc nước, cây bờ, lời người lái; route changes | bản đồ đúng, con nước không ký tên | shortcut + map marker update |
| **Bẹo Treo Sai Chỗ** | floating market | hiểu display hàng đúng ghe/vendor | ghe bán bí nhưng treo thứ khiến ai cũng đoán là bầu | stock/sign system corrected |
| **Chiếc Radio Hai Giọng** | localization/audio | tune hai chương trình, giữ meaning nhưng đổi local subline | radio rè đúng lúc người dẫn tự tin nhất | map broadcast variants |
| **Đồ Sửa Chưa Chịu Nghỉ** | household/craft | chọn giữ repair scar hay refinish theo chủ | đồ cũ “khó nghỉ hơn chủ” | furniture state + relationship bark |
| **Rổ Ổi Đi Đường Vòng** | courier/social | route qua người cần, không time trial tối ưu tuyệt đối | Chị Chốt thêm mục “không tính KPI” | delivery board flexible route |
| **Một Bữa, Ba Đường Đến** | farm/fish/market | chọn crop/fish/help path tương đương | ai cũng nhận mình “chỉ phụ một tay” | communal meal/world project |
| **Tên Trên Tấm Bảng Cũ** | school/narrative | đọc ảnh/đồ/người kể, xác nhận trước khi viết | bảng nhớ phấn, người nhớ lỗi chính tả | school/archive display |
| **Hoa Nở Cho Ai Xem** | ecology/farm | bố trí hoa cho ong/người/route, không chỉ decor score | ong không chấm điểm bố cục | pollinator ambience + garden identity |
| **Đèn Sáng Có Chỗ Nghỉ** | electricity/night | phân tải/safety/readability, không bật mọi thứ | Vua Gió gọi tắt bớt đèn là “kỹ thuật tạo cao trào” | night scene/stall priority |
| **Mẻ Gốm Không Sinh Đôi** | craft | chọn usable/repair/display theo result | hai cái chén lệch nhau nhưng cùng cãi là bản chính | household set + maker story |

## 24. Content coverage manifest

Mỗi map/content pack phải báo coverage, không cần sản xuất đầy đủ ngay:

| Group | Minimum manifest fields |
|---|---|
| terrain/water/weather | ecology, season, transitions, route impact |
| architecture/infrastructure | household/owner/function/material/wealth/repair |
| plants/crops/products | taxon/variety, soil/water/season, states, outputs |
| fish/aquatic | taxon/local names, habitat/time, behavior, conservation/catchability |
| animals/wildlife | domestic/ambient/protected role, care/habitat/sound |
| food/market | ingredients, tool/process, seller/eater, stock/state |
| costume/people/profession | era, age, work, community/sensitivity, animation need |
| vehicle/route | model family, era, operator, cargo, footprint, sound/repair |
| language | map/speaker voice, regional lexicon, address/register, reviewer |
| NPC/story/quest | desire/conflict, activity connection, choice, world payoff |
| audio/signage/social memory | time/weather, localization layer, source/rights |

Status per entry: `research_pool → reviewed_candidate → phase_selected → authored_source → runtime_candidate → approved`. Không nhảy từ danh sách này thẳng sang prompt/runtime.

## 25. Nguồn bổ sung cho atlas mở rộng

- [Trang thông tin quốc gia về bảo tồn thiên nhiên — vai trò đa dạng sinh học](https://nbca.gov.vn/vai-tro-da-dang-sinh-hoc-trong-nen-kinh-te-quoc-gia-va-doi-song-nguoi-dan-viet-nam/) — quy mô đa dạng thực vật, động vật, cá nước ngọt/biển; lý do phải có conservation/taxonomy gate thay vì catalog tùy ý.
- [Mekong River Commission — Photos of Common Fishes](https://www.mrcmekong.org/publications/photos-of-common-fishes-in-the-lower-mekong-river-basin-2/) — công cụ chuẩn hóa nhận diện cá thông dụng; dùng cho taxonomic review, không thay Vietnam/local-market naming review.
- [MRC Fish Abundance and Diversity Monitoring 2018–2022](https://www.mrcmekong.org/wp-content/uploads/2023/12/Fish-Abundance-and-Diversity-Monitoring-Report-2018-2022.pdf) — assemblage thay đổi theo zone/habitat và có conservation pressure.
- [MARD/Agro — vùng sản xuất nông nghiệp tập trung](https://agro.gov.vn/vn/tID139_bo-nong-nghiep-va-phat-trien-nong-thon.html) — lúa theo đồng bằng, cà phê Tây Nguyên, chè trung du/miền núi, cao su/cây ăn quả theo vùng; không trộn crop pool toàn quốc vào một farm.
- [MARD/Agro — nông lâm kết hợp Việt Nam](https://agro.gov.vn/images/2007/04/San%20xuat%20nong%20lam%20ket%20hop%20o%20Viet%20Nam.pdf) — khác biệt hệ phù sa/phèn/mặn và kết hợp tràm/lúa/cá hoặc rừng ngập mặn/thủy sản.
- [Cục Du lịch Quốc gia — làng nghề đóng xuồng mùa nước nổi](https://vietnamtourism.gov.vn/post/27394) — xuồng cui, ba lá, tam bản, ghe/lưới và quan hệ mùa nước–nghề.
- [Cục Du lịch Quốc gia — miệt vườn cù lao An Bình](https://vietnamtourism.gov.vn/printer/21334?type=1) — mương vườn, cá tai tượng và xuồng/ghe như route household; nguồn mô tả du lịch cần đối chiếu oral-history trước final.
