# Làng Hóng — World & Narrative Bible v0.2

**Trạng thái:** Accepted cho premise/voice/Phase 0–1 cast; arc sau creator alpha là Exploring  
**Owner:** Product + Narrative Design  
**Canonical owner cho:** setting, theme, lore rule, NPC identity/voice/arc và narrative content budget  
**Runtime behavior:** [Dialogue and story runtime](../features/narrative/dialogue-and-story-runtime.md)  
**Localization/voice contract:** [Vietnamese Localization & Voice Guide](vietnamese-localization-and-voice-guide.md)  
**Playable content pack đầu tiên:** [Phase 0 prologue](../../content-source/narrative/phase0_prologue/README.md)  
**Common creature field guide:** [Nhiễu ven làng](../../content-source/narrative/common_monsters/README.md)  
**Last reviewed:** 2026-08-13

## 1. Narrative promise

Làng Hóng là một nơi người chơi **đến vì tò mò, ở lại vì dần trở thành người trong làng**. Farm, câu cá, combat và social không phải bốn menu rời: mỗi hoạt động giúp một con người, thay đổi một góc làng hoặc để lại một câu chuyện có thể kể lại.

Fantasy của người chơi không phải “đấng cứu thế”. Họ là cư dân mới nhận một khoảnh vườn bỏ trống trong chương trình hồi sinh khu chợ. Họ có giá trị vì biết lắng nghe, làm thật và kết nối những người vốn đều muốn giúp nhưng quen tự làm một mình.

Ba câu hỏi xuyên suốt:

1. Một câu chuyện trở nên có ý nghĩa vì nó viral, hay vì nó đúng lúc với một người?
2. Một cộng đồng có thể náo nhiệt mà vẫn tử tế không?
3. Ta để lại dấu ấn bằng thắng người khác, hay bằng điều gì thay đổi sau khi mình đi qua?

## 2. Setting — nơi sông, chợ và sóng gặp nhau

Làng Hóng là một thị trấn hư cấu ven sông, lấy chất liệu từ chợ nhỏ, xóm nhà, ruộng vườn, bến nước và văn hóa Internet Việt Nam đương đại. Trung tâm là **Quảng Trường–Chợ**, phía trên có một trạm truyền thanh cũ gọi là **Đài Hóng**. Ngày trước đài báo mưa, nước lớn, phiên chợ và lời nhắn giữa các xóm; về sau nó trở thành nơi phát Bản Tin, giải đấu biểu diễn và chuyện vui cộng đồng.

Một trận giông gần đây gây ra **Đêm Mất Sóng**: Đèn Hóng trên tháp tắt, bảng tin trắng trơn, nhiều thiết bị và biển chỉ đường bị “Nhiễu”. Không có một ác nhân bí mật phá làng. Sự cố xảy ra vì ai cũng cố phát tín hiệu của mình lớn hơn trong lúc hệ thống cũ đã quá tải. Sự thật này chỉ mở dần; ban đầu mỗi NPC đều nghĩ phần lỗi thuộc về mình.

Làng vẫn sống, nhưng các khu mất nhịp với nhau: chợ thiếu hàng, bến không còn cập nhật luồng cá, sân đấu thiếu điện, người dân nghe nhiều lời đồn hơn tin thật. Prologue là quá trình khiến Đèn Hóng sáng lại bằng những đóng góp nhỏ từ nhiều cách chơi.

## 3. Ba khái niệm lore có gameplay function

### Hào Quang

Hào Quang là ngôn ngữ hình ảnh cho khoảnh khắc một người làm điều gì đó có chủ ý và được người khác chứng kiến: một pha combat đẹp, vụ mùa đầu tiên, con cá kỷ lục, một lần giúp hàng xóm. Nó là **dấu ấn/mastery/cosmetic**, không phải số lượt thích và không quyết định phẩm giá hay sức mạnh trả phí.

Rule:

- Hào Quang không đọc suy nghĩ, không biến lời nói thành sự thật và không thay currency ledger.
- Rank có thể hiển thị Hào Quang presentation nhưng kết quả vẫn do simulation/server quyết định.
- NPC phản ứng với hành động/quest fact, không phản ứng với “độ nổi tiếng” mơ hồ.

### Nhiễu

Nhiễu là hiện tượng hư cấu khi tín hiệu bị lặp, cắt ngữ cảnh hoặc chồng quá nhiều lớp. Trong presentation nó làm chữ trên biển nhảy vị trí, radio rè, đom đóm sáng sai nhịp hoặc tạo **Bóng Nhiễu** nghịch ngợm ở activity/PvE riêng.

Rule:

- Nhiễu không đại diện cho bệnh tâm lý, nhóm người hoặc nạn nhân bị bắt nạt.
- Không dùng Nhiễu để hợp thức hóa theo dõi, tung tin hay làm nhục NPC.
- Bóng Nhiễu chỉ thành enemy trong solo instanced PvE nếu feature đó được promote; không spawn quái realtime khắp farm/hub.
- Common archetype đầu là `Cục Nhiễu`, `Bóng Rơm Lạc Nhịp`, `Đom Đóm Rè`; field guide sở hữu lore/art/gameplay brief chi tiết, không thêm boss ở proof đầu.

### Mảnh Tín Hiệu

Mảnh Tín Hiệu là story/world-project token trừu tượng do **quest state** sở hữu, không phải currency farmable. Người chơi nhận bằng hoàn thành một trong các contribution path được chấp thuận; world state dùng chúng để mở thay đổi authored như bảng tin có chữ, đèn sáng hoặc stall mở cửa.

Rule:

- Không bán Mảnh Tín Hiệu.
- Không khóa main story sau Perfect Catch, rank hoặc một difficulty profile.
- Definition và world unlock được version; client không tự gửi số lượng.

## 4. Tone và ranh giới viết

### Tone target

- Ấm, lanh, hơi cà khịa nhưng không cay độc.
- Hài từ **mâu thuẫn tính cách + tình huống gameplay**, không từ meme chép nguyên hoặc xúc phạm ngoại hình/giai cấp/vùng miền.
- Cảm xúc thật được giữ ngắn và cụ thể; không biến mọi NPC thành máy pha trò.
- Bí ẩn nhẹ tạo tò mò, không đẩy game cozy thành kinh dị hay “lore tối” không liên quan gameplay.

### Writing rules

- Một beat thoại thông thường: 1–3 bubble; một scene quan trọng: tối đa khoảng 60–90 giây nếu không có gameplay xen kẽ.
- Câu đầu phải có intent; cắt câu chào/lore dump không thay đổi lựa chọn hoặc cảm xúc.
- Mỗi choice phản ánh **thái độ** của người chơi, không giả vờ tạo nhánh cốt truyện khổng lồ.
- Không có choice “đúng đạo đức” được thưởng mạnh hơn; tone choice chủ yếu đổi bark/relationship response.
- Main quest luôn có recap, skip nhanh và objective rõ; không bắt nhớ một câu thoại cũ để tránh soft-lock.
- Meme/slang chỉ dùng khi còn hiểu được nếu xu hướng biến mất sau hai năm.

### 4.1 Vietnamese-first và giọng theo người/map

- `vi-VN` là locale nguồn; regional voice là metadata của map/NPC/quan hệ, không copy toàn bộ bảng dịch thành các locale Nam–Trung–Bắc.
- UI, tutorial và objective dùng tiếng Việt rõ. Main dialogue chỉ dùng từ vùng miền với budget/context; bark/letter được đậm hơn nhưng không chặn hiểu.
- Giữ chính tả đầy đủ dấu; không respell phát âm để nhại giọng. Từ địa phương thật cần allowlist, meaning, phạm vi và native/cultural review.
- Xưng hô là relationship state được author thành cả câu/variant, không nối đại từ runtime hoặc đoán từ avatar/tên.
- Hài đến từ tính cách, nghề, đồ vật, callback và đảo nhịp; không từ accent, vùng, nghèo/giàu, ethnicity, ngoại hình hoặc meme/người thật.
- NPC đi sang map khác vẫn giữ origin voice và có thể code-switch/register tự nhiên; map không ép mọi cư dân cùng một giọng.

Key, variable, measure word, regional-token budget, humor device và QA thuộc [Vietnamese Localization & Voice Guide](vietnamese-localization-and-voice-guide.md). NPC dossier trong bible này vẫn sở hữu identity/voice intent; guide sở hữu cách đưa voice đó vào localization.

## 5. Địa điểm và world change

| Khu | Chức năng cảm xúc | Trạng thái đầu | Thay đổi nhìn thấy được |
|---|---|---|---|
| Quảng Trường–Chợ | nơi mọi đường chơi gặp nhau | Bản Tin trống, vài stall đóng, Đèn Hóng tắt | notice xuất hiện, đèn dây sáng, stall mở, ambience đông dần |
| Khoảnh Vườn Cư Dân | cảm giác sở hữu và quay về | 4–8 plot proof, kho nhỏ | cây/đường/biển tên và vật kỷ niệm từ quest |
| Bến Cá Kênh Trong | yên tĩnh, quan sát và mastery | đồng hồ nước kẹt, phao báo hỏng | biển hint hoạt động, nước sạch hơn, Aquarium contribution |
| Sân Hào Quang/Tiệm Net | cao trào, biểu diễn và cạnh tranh công bằng | nguồn điện chập chờn, banner cuộn | đèn sân, crowd bark, poster trận biểu diễn |
| Đài Hóng | đường chân trời chung | khóa tầng trên, đèn tắt | chỉ mở từng authored stage; không là dungeon vô hạn |

World change là **read model authored** do progression/world flag điều khiển. Dialogue không tự bật GameObject hay sửa scene; Presentation bind flag vào prefab/Addressables variant.

## 6. Cấu trúc truyện nhiều tầng

### Tầng A — chuyện của một phiên

Request 2–10 phút: giúp một NPC, thử một mechanic, trả một món đồ hoặc chọn một cách đóng góp. Nó phải vui/ý nghĩa ngay cả khi người chơi không theo dõi lore.

### Tầng B — character arc

Mỗi NPC launch có 3–5 beat: gặp mặt → thấy mâu thuẫn → cùng làm một việc → NPC tự đưa ra lựa chọn → một thay đổi/bark/prop lưu lại. Người chơi hỗ trợ, không “sửa chữa” toàn bộ con người NPC.

### Tầng C — world project

Nhiều hoạt động đóng góp vào một thay đổi chung như bật Đèn Hóng, mở Aquarium hoặc dựng Hội Chợ. Project có nhiều đường tương đương và không hết hạn gấp.

### Tầng D — seasonal mystery

Chỉ mở sau dữ liệu thật. Mỗi mùa trả lời một câu hỏi nhỏ về Đêm Mất Sóng và làm đổi một khu; không kéo dài bí ẩn bằng retcon hoặc cliffhanger bắt mua pass.

## 7. Cast production đầu tiên

Chỉ năm NPC có arc/voice đầy đủ trong lane đầu; hai người dùng lại playable combat character để giảm art/animation burden.

| NPC | Vai trò thế giới | Gameplay link | Mâu thuẫn đáng nhớ |
|---|---|---|---|
| **Cô Mây Bản Tin** | biên tập Bản Tin/điều phối cư dân mới | prologue, quest board, recap | muốn mọi tin phải hoàn hảo nên bảng cứ trống |
| **Dì Bảy Mầm** | giữ giống và stall nông sản | farm, order, market | chăm được mọi cây nhưng không chịu nhờ ai chăm mình |
| **Chú Tư Nước** | trông bến và ghi luồng cá | fishing, ecology hint | biết rất nhiều nhưng gọi giữ bí quyết là “để cá được yên” |
| **Vua Gió** | thợ quạt/điện kiêm đấu sĩ biểu diễn | combat, Đài Hóng, stage | nói mình điều khiển được mọi luồng gió nhưng sợ làm hỏng lần nữa |
| **Chị Chốt Đơn** | courier/điều phối chợ kiêm đấu sĩ | market order, combat rival | tối ưu được mọi tuyến hàng nhưng xem con người như checkbox |

Các fighter còn lại chỉ nhận bark/cameo sau khi art + combat scope được duyệt; không viết arc dài để tạo nghĩa vụ sản xuất sớm. Candidate người/nghề/NPC map tương lai nằm trong [Vietnam content atlas §22](../../references/culture/vietnam-material-culture-and-asset-system.md#22-npc-naming-system-và-candidate-cast-pool); đó là `Exploring`, không tăng budget core five.

## 8. Character dossiers

### 8.1 Cô Mây Bản Tin

- **Surface want:** phát lại một Bản Tin không có sai sót.
- **Hidden need:** chấp nhận rằng câu chuyện nhỏ vẫn có giá trị trước khi trở nên hoàn hảo.
- **False belief:** nếu đăng thiếu một chi tiết, cả làng sẽ chỉ nhớ lỗi đó.
- **Player relationship:** ban đầu coi người chơi là “nguồn chưa kiểm chứng”; về sau nhờ họ làm người nghe thử đầu tiên.
- **Voice:** câu ngắn, chính xác, thường hỏi “Nguồn đâu?”; ít slang; khi xúc động sẽ bỏ quên dấu chấm trong bản nháp.
- **Never:** không đọc trộm tin nhắn, không ép player tiết lộ chuyện riêng, không biến thành máy giao quest.
- **Arc beats:** Bản Tin Trắng → Ba Nguồn Một Chuyện → Dòng Trống Cuối Bản Tin → tự ký tên vào bài viết cộng đồng.
- **Persistent payoff:** bảng tin có một mục nhỏ “Chuyện chưa hoàn hảo nhưng đáng kể”.

### 8.2 Dì Bảy Mầm

- **Surface want:** mở stall bằng một lứa cây “đẹp đều như in”.
- **Hidden need:** để người khác tham gia dù kết quả không theo đúng cách của mình.
- **False belief:** nhờ giúp tức là làm phiền và mắc nợ.
- **Voice:** ví von bằng đất/nước/mùa; khô mà ấm; khen bằng cách chỉ ra một lỗi rất nhỏ sau lời công nhận.
- **Never:** không đe cây chết vì người chơi vắng, không dùng quê mùa làm trò cười.
- **Arc beats:** Hạt Mượn Đất → Một Luống Không Đều → Người Tưới Hộ → mở giỏ hạt chia sẻ.
- **Persistent payoff:** stall có khay “hạt thử”, farm nhận biển gỗ do Dì viết tay.

### 8.3 Chú Tư Nước

- **Surface want:** sửa thước nước và chứng minh bến chưa “hết cá”.
- **Hidden need:** truyền kinh nghiệm bằng cue dễ hiểu thay vì giữ bí quyết để được cần tới.
- **False belief:** nói hết cách câu sẽ làm người ta chỉ săn phần thưởng, không nhìn mặt nước.
- **Voice:** nhịp chậm, tả âm thanh/gió/nước cụ thể; joke đến sau một khoảng ngừng; không nói triết lý dài.
- **Never:** không bịa RNG như “do duyên”, không chê profile Thư Giãn.
- **Arc beats:** Nước Có Tin → Con Cá Không Trong Lời Đồn → Một Cái Phao Cho Người Khác.
- **Persistent payoff:** bến có bảng cue do Chú vẽ; Fishdex hint đầu tiên rõ hơn.

### 8.4 Vua Gió

- **Surface want:** tự sửa Đèn Hóng và làm một trận biểu diễn “thổi sáng cả làng”.
- **Hidden need:** tách giá trị bản thân khỏi việc lúc nào cũng phải làm màn lớn nhất.
- **False belief:** nếu cần người kiểm tra lại, mình không còn là Vua Gió.
- **Voice:** nhịp ba, tự đặt tên cho thao tác, khoe vừa đủ; khi lo sẽ nói chi tiết kỹ thuật quá nhanh.
- **Never:** không biến thành bản sao người thật, không nhạo đối thủ/fan, không gào ở mọi câu.
- **Arc beats:** Gió Không Chạy KPI → Ba Nấc Một Lần Thật → Trận Đấu Có Người Coi → tự hạ quạt để nghe crowd.
- **Persistent payoff:** quạt thông gió/đèn sân chạy ổn; có một victory bark bớt khoe và cảm ơn crew.

### 8.5 Chị Chốt Đơn

- **Surface want:** mở chợ đúng giờ và không có một đầu việc trễ.
- **Hidden need:** hiểu rằng hiệu quả phục vụ con người, không thay thế việc hỏi họ cần gì.
- **False belief:** một kế hoạch tốt không cần khoảng trống.
- **Voice:** động từ trước, câu nhanh, ví chuyện thành tuyến/đơn/dấu; khi quan tâm sẽ lén thêm “mục không tính KPI”.
- **Never:** không quảng bá mua sắm thật, không coi người chơi là nhân viên, không reward hành vi làm việc quá sức.
- **Arc beats:** Đơn Không Giao Được → Một Tuyến Đi Vòng → Chốt Sau Khi Nghe → để trống một ô lịch cho phiên chợ tự phát.
- **Persistent payoff:** order board có lựa chọn linh hoạt và một dòng “không gấp”.

## 9. Relationship model — gần gũi, không grind tim

Bốn mức đọc được bằng story fact, không hiển thị số tình cảm chi li:

1. **Biết Mặt:** bark chức năng, tutorial/request đầu.
2. **Quen Chuyện:** NPC nhớ một lựa chọn/thành tích nhỏ và mở scene cá nhân.
3. **Tin Việc:** NPC nhờ người chơi tham gia quyết định hoặc dùng đồ của họ.
4. **Thân Tình:** mở pose/decoration/letter và một payoff authored; không cộng sức mạnh rank.

Progress đến từ quest beat, world project và một số interaction có cap; không spam tặng đồ giống nhau. Choice tone có thể đổi bark/response nhưng không khóa gameplay, nhân vật hay ending chính.

Romance/marriage không thuộc launch. `Bạn Thân/Cặp Bài Trùng` social giữa player với player theo GDD là hệ khác và cần consent hai phía.

## 10. Quest grammar

Mỗi quest pitch phải trả lời:

- **Ai cần gì, vì sao hôm nay?**
- **Người chơi đưa ra quyết định nào ngoài đi tới/chạm?**
- **Có alternate path cho activity chính không?**
- **Thất bại dạy/hint gì và có fail-soft không?**
- **Điều gì trong NPC/khu vực thay đổi sau đó?**
- **Quest phát fact/event nào; module nào sở hữu?**
- **Vật/cây/cá/nghề/map nào của Việt Nam đang được hiểu qua hành động, và world payoff nào chứng minh nó không chỉ là set dressing?**

Không dùng:

- mang 20 món chỉ để kéo thời gian;
- deadline thật cho main story;
- “nói chuyện với A → B → A” nếu không có lựa chọn/reveal/gameplay;
- reward mạnh vì chọn câu “đúng”;
- quest tự đọc inventory/farm/combat state nội bộ thay vì typed contribution theo ADR-0010.

## 11. Content budget và gate

### Phase 0–1 approved budget

- 5 NPC dossier, nhưng chỉ 3–5 cần xuất hiện trong authored proof tùy asset sẵn có.
- 1 prologue chain, 3 alternate activity path, 2 fighter side quest.
- Tối đa 5 dialogue graph production đầu; mỗi graph khoảng 4–10 node, tối đa 3 choice/node.
- 1 permanent world change nhỏ: Bản Tin/Đèn Hóng sáng lại.
- Text Vietnamese-first; mọi runtime line đi qua Localization key và voice/entry metadata theo [Localization & Voice Guide](vietnamese-localization-and-voice-guide.md), không nằm trong C#.

### Gate trước khi viết thêm

- ≥80% tester tóm tắt được “làng đang cần gì” sau prologue bằng ngôn ngữ của họ.
- Skip/fast reader hoàn thành onboarding không bị chặn; người đọc kỹ nhận ra ít nhất hai NPC khác giọng.
- Ít nhất một choice khiến tester muốn xem phản ứng, nhưng không ai tưởng choice khóa build/ending lớn.
- Tỷ lệ hoàn thành không phụ thuộc một mode người chơi ghét.
- Thời gian tạo/import/review một graph đạt budget solo; localization overflow và missing key = 0.

Nếu gate fail, sửa premise/scene đầu/voice trước khi thêm lore hoặc NPC mới.

## 12. Future arcs — Exploring, không phải committed scope

- **Mùa Nước Kể:** Aquarium và ký ức ở bến; mở nếu fishing proof pass.
- **Mùa Chợ Tự Phát:** farm/order/social collaboration; mở nếu economy không thành chore.
- **Mùa Tín Hiệu Lạ:** Bóng Nhiễu solo PvE; chỉ sau combat content throughput và PvE gate.
- **Tầng Trên Đài Hóng:** trả lời nguyên nhân hệ thống của Đêm Mất Sóng; không yêu cầu villain bí mật.

Tên/arc có thể thay sau playtest. Chúng không được dùng trong marketing như feature chắc chắn trước khi phase tương ứng được duyệt.

Map/crop/fish/animal/vehicle/NPC/quest pool toàn quốc nằm trong [Vietnam material-culture and content atlas §15–25](../../references/culture/vietnam-material-culture-and-asset-system.md#15-vietnam-content-graph--biến-nhiều-đồ-việt-thành-gameplay). Chỉ promote một entry khi feature spec chọn phase, evidence/cultural gate pass và entry nối được ít nhất hai consumer có ý nghĩa.

## 13. Canon discipline

- GDD sở hữu product promise/scope; bible này sở hữu lore/NPC/voice.
- Feature spec sở hữu runtime behavior; ADR sở hữu boundary.
- `content-source/narrative/<pack>` sở hữu line/quest beat cụ thể.
- [Vietnamese Localization & Voice Guide](vietnamese-localization-and-voice-guide.md) sở hữu key/variable syntax, regional-language budget, humor grammar và localization QA; bible này sở hữu NPC voice intent.
- Config/catalog sở hữu ID/version/localization key, không sở hữu bản dịch cuối.
- Một detail chưa nằm trong các owner trên chỉ là idea, không phải canon.
