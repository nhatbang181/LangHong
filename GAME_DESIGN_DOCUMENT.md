# LÀNG HÓNG: ĐẠI CHIẾN VIRAL

## Game Design Document — Bản định hướng tiền sản xuất

**Thể loại:** 2D social arena brawler + life simulation nhẹ  
**Nền tảng:** Mobile (Android/iOS), màn hình ngang  
**Engine:** Unity `6000.5.7f1` — Unity 6.5 Supported Update; adoption/release gate theo ADR-0007  
**Mô hình:** Free-to-play công bằng; doanh thu chủ yếu từ ngoại hình, biểu cảm, nội thất và season pass  
**Trạng thái:** Pre-production; canonical Unity project và foundation code đã có, runtime evidence xem `docs/status/CURRENT.md`  
**Architecture baseline:** 2026-08-13; đọc `AGENTS.md`, `docs/START_HERE.md` và `docs/status/CURRENT.md` trước khi sửa  

---

## 1. Tóm tắt sản phẩm

**Câu giới thiệu một dòng:**

Làng Hóng là một thế giới xã hội 2D đậm chất Internet Việt, nơi người chơi hóa thân thành các “idol hệ content” hư cấu, xây nông trại, câu cá, chơi Bài Hóng, lập party chơi minigame, ghé hái ké nhà bạn bè và thách đấu 1v1.

**Fantasy cốt lõi:**

Người chơi không chỉ “chọn một võ sĩ để đánh rank”. Họ xây dựng một đời sống trong game: nhân vật mình thích, phong cách chiến đấu, nông trại riêng, giống cây quý, đàn vật nuôi, bộ sưu tập, căn nhà, danh hiệu mùa giải và những mối quan hệ trong cộng đồng.

**North Star của trải nghiệm:**

Mỗi phiên chơi 10–15 phút phải tạo ra ít nhất một khoảnh khắc người chơi muốn kể lại hoặc khoe với bạn bè: một pha lật kèo, thu hoạch được giống cây siêu hiếm, một con cá kỷ lục, ván Bài Hóng nghẹt thở, party phối hợp hỏng mà vui hoặc một màn tương tác đáng nhớ ở community.

**Điểm khác biệt:**

- Combat 2D ngắn, dễ vào nhưng có chiều sâu; tối ưu cho thao tác mobile.
- Hài hước và văn hóa mạng Việt Nam, nhưng dùng nhân vật hư cấu có bản sắc riêng thay vì sao chép người thật.
- Khu cộng đồng là giao diện sống của game: người chơi đi tới địa điểm/NPC để vào hoạt động.
- Party, presence, chat, emote và Đến bên bạn nối mọi hoạt động; người chơi không bị tách thành các menu rời rạc.
- Mọi hoạt động cùng nuôi một danh tính và nền kinh tế chung, nhưng không làm hỏng tính công bằng của rank.
- Nông trại bất đồng bộ kiểu Nông Trại Vui Vẻ/Zing Me tạo thói quen quay lại: cây vẫn lớn khi offline, bạn bè có thể ghé thăm, giúp đỡ và hái ké trong giới hạn vui vẻ.
- “Cozy + competitive”: người thích đối kháng, trồng trọt, chăn nuôi, sưu tầm, câu cá, trang trí hoặc giao lưu đều có lý do quay lại.

### 1.1 Premise và lời hứa cốt truyện

Làng Hóng là một thị trấn hư cấu ven sông nơi chợ, ruộng, bến cá, sân đấu và một trạm truyền thanh cũ cùng chia sẻ **Đài Hóng**. Sau “Đêm Mất Sóng”, đèn trên đài tắt, bảng tin trống và các khu mất nhịp với nhau. Người chơi là cư dân mới nhận một khoảnh vườn trong chương trình hồi sinh chợ; họ không phải người được chọn, mà trở thành người trong làng bằng cách lắng nghe và đóng góp theo cách mình thích.

Main story nối farm, fishing, combat và social bằng world project có nhiều đường tương đương. Tone ấm, lanh, hơi cà khịa nhưng không độc hại; không dùng người thật, meme chép nguyên, lore tối hoặc choice giả để hứa nhánh khổng lồ. Setting, Hào Quang/Nhiễu/Mảnh Tín Hiệu, NPC voice/arc và content budget nằm trong [World & Narrative Bible](docs/product/world-narrative-bible.md).

### 1.2 NPC và quest là lớp nhập vai chung

Người chơi đi tới NPC trong world để trò chuyện, nhận/tiếp tục/trả quest hoặc vào activity/service. Mỗi NPC chỉ hiện một overhead semantic ưu tiên; interaction sheet tối đa bốn offer để tránh icon/menu rối. NPC có dialogue trước/đang/sau quest và ít nhất một bark, prop hoặc khu vực phản ứng sau beat quan trọng. Không auto-start thoại khi player chỉ đi ngang, không nhét logic quest/reward vào prefab và không bắt main story thắng activity khó.

Hub/player presence/chat/emote tạo cảm giác MMO; quest/story indicator là projection cá nhân; Farm/Home/Fishing/PvE/CardGame dùng snapshot hoặc activity instance phù hợp. Canonical UX/authority nằm trong [NPC interaction và quest presence](docs/features/narrative/npc-interaction-and-quest-presence.md).

---

## 2. Quyết định quan trọng ngay từ đầu

### 2.1 Không dùng trực tiếp tên, mặt, giọng nói hoặc thương hiệu của TikToker/người nổi tiếng thật

Ý tưởng “các TikToker Việt Nam đánh nhau” rất dễ lan truyền, nhưng dùng danh tính người thật tạo rủi ro về quyền hình ảnh, nhãn hiệu, phỉ báng và khai thác thương mại. Hướng an toàn và bền vững hơn là xây dựng **các archetype hư cấu lấy cảm hứng từ văn hóa Internet**, ví dụ:

- Vua Gió — đấu sĩ dùng quạt, thiên về đẩy lùi và khống chế không gian.
- Chị Chốt Đơn — sát thủ tốc độ, dùng dây ruy-băng và “combo chốt đơn”.
- Thánh Review — nhân vật phản đòn, soi điểm yếu và gắn debuff.
- Ông Hoàng Drama — grappler dùng micro, kéo đối thủ vào “tâm bão”.
- Pháp Sư Filter — trickster tạo ảnh ảo và đổi vị trí.
- Chiến Thần Mukbang — tanker chậm, lì đòn và hồi phục có điều kiện.

Nếu muốn hợp tác với người thật, cần giấy phép bằng văn bản quy định rõ quyền sử dụng tên, hình ảnh, giọng nói, phạm vi lãnh thổ, thời hạn và doanh thu.

### 2.2 Không biến nhân vật trả phí thành sức mạnh trả phí

Nhân vật có thể là nguồn doanh thu, nhưng toàn bộ nhân vật ảnh hưởng gameplay phải có đường mở khóa bằng chơi game. Rank chuẩn hóa chỉ số; không có trang bị cộng lực chiến. Người chơi trả tiền để mở nhanh hơn, mua skin, hiệu ứng, biểu cảm hoặc nội thất — không trả tiền để thắng.

### 2.3 Không làm “MMO seamless” ở giai đoạn đầu

Game nên được xây dưới dạng nhiều **khu vực instanced nhỏ** cùng chia sẻ hồ sơ người chơi:

- Public community zone: 20–30 người mỗi shard; nhiều bản sao dùng chung account/economy.
- Combat: instance 2 người.
- Câu cá: 8–12 người hoặc instance riêng.
- Nhà: instance của chủ nhà, tối đa 8 khách.
- Khu dân cư: 8–12 mặt tiền nhà được gán động theo bạn bè/người online.

Cách này tạo cảm giác một thế giới chung nhưng giảm đáng kể chi phí server, đồng bộ và chống gian lận.

### 2.4 Bốn prototype phải chứng minh được niềm vui: combat, nông trại, câu cá và social

Không xây sảnh và shop lớn trước khi bốn loop graybox đạt yêu cầu:

- Một trận đấu khiến tester chủ động bấm “đấu lại”.
- Một lượt gieo → chăm → thu hoạch khiến tester muốn quay lại xem cây tiếp theo.
- Một lượt câu common khiến người mới hiểu Kéo–Nhả trong dưới 60 giây; cả tester cozy lẫn tester thích kỹ năng đều muốn câu thêm một con.
- Một community graybox khiến tester tự emote, rủ party, chơi cùng rồi rematch/kết bạn mà không cần người điều phối nhắc.

Combat tạo cao trào; nông trại tạo thói quen dài hạn; câu cá nối khoảng chờ bằng tiền chủ động và sưu tập; social biến các hoạt động thành ký ức chung. Một loop lõi yếu thì sản phẩm mất bản sắc hybrid. Bài Hóng có vertical slice riêng ở Phase 4 trước khi được coi là nguồn economy chính.

**Nguyên tắc thực thi local-playable + server-ready:** combat training/local versus, farm và fishing phải vui ở solo/local trước, nhưng dedicated-server foundation được setup song song từ đầu: pure simulation, server authority boundary, versioned contract/config, client/server composition root và Linux DGS local build. Marketing được phép dùng build local thật; cloud hosting, autoscale, matchmaking public và backend có chi phí chỉ bật theo gate khi có nhu cầu tester/người chơi thật. Cách này tránh viết lại gameplay mà không phải trả chi phí server trong thời gian phát triển solo.

### 2.5 Nông trại là trụ cột persistent, không phải minigame phụ

Farm của mỗi người là một outdoor instance tồn tại lâu dài, chạy theo thời gian server ngay cả khi chủ farm offline. Trồng trọt, chăn nuôi, giống hiếm, chợ nông sản và thăm farm bạn bè phải xuất hiện ngay trong MVP; chỉ cắt bớt số lượng cây/con và khu vực, không cắt loop cốt lõi.

---

## 3. Trụ cột thiết kế

### Trụ cột 1 — Dễ chơi trong 30 giây, luyện 30 ngày vẫn tiến bộ

Tân thủ có auto-facing, combo cơ bản và nút phòng thủ chung. Người chơi giỏi hơn học cancel, spacing, punish, quản lý thể lực và Hào Quang.

### Trụ cột 2 — Mỗi nhân vật là một “hệ content” đáng nhớ

Nhân vật khác nhau ở nhịp chiến đấu, silhouette, câu thoại, biểu cảm và hoạt ảnh chiến thắng. Không chỉ đổi skin hoặc cộng chỉ số.

### Trụ cột 3 — Nông trại Việt Nam là nơi người chơi quay về mỗi ngày

Ruộng cây đẹp, vật nuôi có tính cách, giống hiếm, chợ phiên và tương tác hàng xóm tạo cảm giác sở hữu. Combat tạo cao trào; farm tạo nhịp sống và ký ức cộng đồng.

### Trụ cột 4 — Công bằng có thể nhìn thấy

Rank chuẩn hóa sức mạnh. Phần thưởng top không tăng chỉ số. Kết quả cạnh tranh được xác thực ở server. Thay đổi cân bằng có patch note và số liệu rõ ràng.

### Trụ cột 5 — Social an toàn theo thiết kế

Tương tác tích cực phải dễ hơn quấy rối: emote nhanh, đấu tay đôi cần đồng thuận, block/report ở ngay profile, chat có lọc, không cho PK tự do trong hub.

---

## 4. Đối tượng người chơi và định vị

**Đối tượng chính:**

- Người chơi Việt Nam 13+ thích game mobile, văn hóa meme, social world và trận đấu ngắn.
- Người từng thích Nông Trại Vui Vẻ/Zing Me, Avatar, Play Together, Stardew Valley, game đối kháng anime hoặc platform fighter.
- Nhóm bạn muốn có nơi gặp nhau, khoe đồ và thách đấu mà không phải học game đối kháng quá khó.

**Định vị cảm xúc:** vui, hơi “cà khịa” nhưng không độc hại; náo nhiệt ngoài quảng trường, căng thẳng trong rank, ấm cúng khi về nhà.

**Phiên chơi mục tiêu:**

- Nhanh: 3–5 phút — thu hoạch/chăm farm, một trận hoặc một lượt câu cá.
- Tiêu chuẩn: 10–15 phút — xử lý đơn hàng farm, ghé bạn bè, chơi 1–2 hoạt động và qua hub.
- Dài: 30–45 phút — chơi cùng bạn, săn giống hiếm, leo rank, trang trí nhà/farm hoặc tham gia sự kiện.

---

## 5. Vòng lặp gameplay

### 5.1 Vòng lặp từng phút

Di chuyển/tương tác → đưa ra quyết định có kỹ năng → nhận phản hồi mạnh → nhận phần thưởng nhỏ → thấy tiến độ tiếp theo.

### 5.2 Vòng lặp một phiên

1. Vào Quảng Trường–Chợ và nhận “Bản Tin Hôm Nay”.
2. Gặp người chơi khác, xem hoạt động nổi bật hoặc mời bạn.
3. Chọn một địa điểm: Nông Trại, Tiệm Net/combat, Bến Cá, bàn Bài Hóng, Khu Vui Chơi hoặc Hometown.
4. Chơi hoạt động 2–5 phút.
5. Nhận Xu Hóng, Hào Quang, vật phẩm sưu tầm hoặc tiến độ nhiệm vụ.
6. Dùng phần thưởng để mở nhân vật, đồ trang trí, emote hoặc nâng cấp không gian cá nhân.
7. Khoe thành quả, đấu lại hoặc đổi hoạt động.

### 5.3 Vòng lặp ngày/tuần/mùa

- **Ngày:** thu hoạch theo nhịp cây, hoàn thành đơn chợ và ba nhiệm vụ linh hoạt; không để cây chết nếu người chơi vắng mặt.
- **Tuần:** giống cây mục tiêu, bộ sưu tập cá, thử thách nhân vật, giải Bài Hóng, hội chợ nông sản, party quest và bảng xếp hạng bạn bè.
- **Mùa 6–8 tuần:** rank reset mềm, chủ đề hub mới, một nhân vật hoặc stage mới, season pass cosmetic và sự kiện cộng đồng.

### 5.4 Đồng hồ thế giới và ngày–đêm

Overworld có đồng hồ ngày–đêm dùng chung để đổi ánh sáng, ambience, lịch NPC, encounter và event window về sau. Foundation đầu tiên gồm `Dawn / Day / Dusk / Night`, chuyển liên tục bằng profile dữ liệu và không hard-code màu/thời lượng trong scene hay MonoBehaviour. Khi online, session/world host sở hữu clock; client chỉ nội suy phần nhìn. Khi local, in-process host chạy đúng cùng Domain/Application để không tạo một bộ rule khác production.

Đồng hồ hình ảnh **không** là nguồn thời gian cho cây trồng, vật nuôi, reward ngày hoặc economy. Các state persistent đó dùng trusted UTC/backend, nhờ vậy đổi tốc độ ngày–đêm, tắt game hoặc sửa clock thiết bị không làm cây lớn sai hay nhận thưởng hai lần. Chi tiết movement/clock/zone nằm trong [Overworld foundation spec](docs/features/world/overworld-foundation.md).

### 5.5 Nguyên lý engagement life-sim — inspired, không sao chép

Làng Hóng học từ sức hút của Stardew Valley và life-sim tốt ở **cấu trúc động lực**, không sao chép map, UI, nhân vật, lịch, nội dung hoặc minigame. Mỗi trụ cột phải nối bốn lớp:

1. thao tác từng giây có phản hồi rõ và một quyết định nhỏ;
2. mục tiêu một phiên cho người chơi tự chọn farm, câu, combat, khám phá hoặc social;
3. tiến độ nhiều phiên làm farm/làng/bộ sưu tập thay đổi nhìn thấy được;
4. thành quả có câu chuyện để khoe/chia sẻ với người khác.

Item/hoạt động mới chỉ đáng production khi có ít nhất hai kết nối có ý nghĩa tới loop khác, không tạo currency/level/shop biệt lập và có metric chứng minh. Ngày/mùa tạo ưu tiên mềm, không phạt vắng mặt. Quest gợi ý và mở chân trời dài hạn; không trở thành daily checklist bắt chơi mode người dùng ghét. Fishing/farm có mastery nhưng onboarding/fail-soft phải cho người mới học trước khi đòi execution khó.

Bằng chứng nghiên cứu và diễn giải nằm tại [Stardew-inspired life-sim research](references/life-sim/stardew-inspired-engagement-research.md); behavior chi tiết thuộc feature spec tương ứng.

### 5.6 Experience gates rút từ case study 2D indie

Các case study chỉ được promote thành sáu gate sản phẩm, không thành danh sách feature phải copy:

1. **Nhỏ nhưng dày trước rộng:** Phase 0 chứng minh một khu xóm có landmark, đường lệch, NPC và micro-discovery đáng nhớ trước khi tăng diện tích hoặc số zone.
2. **NPC có hành động quan hệ:** mỗi NPC chính trong vertical slice cần ít nhất một tương tác đặc trưng có phản ứng bằng hành vi/animation, thoại và/hoặc thay đổi nhỏ ở thế giới; quest marker và hộp thoại đơn thuần chưa đủ.
3. **Activity trả giá trị về thế giới:** farm, câu, combat hoặc minigame phải đưa đầu ra về ít nhất một NPC/đơn hàng, vật trưng bày, unlock hoặc world change; không mở currency/shop/level biệt lập.
4. **MMO feel không đòi mega-server:** cảm giác xã hội đến từ thấy nhau, emote/rủ nhau, cùng làm, quay về và khoe thành quả. Solo vẫn vui; người khác làm trải nghiệm tốt hơn nhưng không khóa tiến độ.
5. **Hoài niệm có tiện nghi hiện đại:** giữ luật pixel/palette/material nhất quán và bản sắc tuổi thơ Việt Nam, nhưng ưu tiên control mượt, readability mobile, remap input và reduced-motion hơn mô phỏng giới hạn máy cũ.
6. **Feel trước breadth:** combat chain, một NPC interaction và một cầu nối activity phải qua proof nhỏ nhất cùng comfort/readability gate trước khi thêm moveset, NPC, minigame hoặc content pack mới.

Ma trận nguồn, độ tin cậy, scope warning và proof đề xuất nằm tại [2D indie game-feel research](references/game-feel/2d-indie-feel-and-vietnamese-translation.md). Feature spec tương ứng vẫn là owner của behavior/authority/test; case study không tự cấp quyền đổi phase hoặc kiến trúc.

### 5.7 Vietnam content graph và regional voice

Mục tiêu dài hạn là càng nhiều cây, nông sản, cá, con vật, đồ dùng, nghề, xe, món, người và câu chuyện Việt Nam càng tốt, nhưng không sản xuất như một danh sách sticker. Mỗi content entry phải nằm trong graph:

`vùng/sinh cảnh → loài/vật liệu → nghề/công cụ/phương tiện → NPC/quest → world change/collection/social story`

Một entry chỉ được production khi nối ít nhất hai consumer có ý nghĩa và đúng phase. Launch vẫn là xóm kênh nước ngọt–miệt vườn phù sa Nam Bộ `1998–2010`; vùng khác là map/kit riêng có ecology, architecture, language và cultural review riêng. Protected species/community/sacred content không là loot/cosmetic joke.

Game viết Vietnamese-first. `vi-VN` là locale nguồn; giọng vùng miền thuộc speaker/map/relationship metadata, không nhân thành ba bộ locale. UI/objective phải rõ, thoại/bark có regional-token budget và hài từ tính cách–nghề–callback, không nhại accent/meme hoặc vùng miền. [Vietnamese Localization & Voice Guide](docs/product/vietnamese-localization-and-voice-guide.md) sở hữu key/variable/voice/humor/QA; [Vietnam content atlas](references/culture/vietnam-material-culture-and-asset-system.md#15-vietnam-content-graph--biến-nhiều-đồ-việt-thành-gameplay) là research pool, không tự tăng scope.

---

## 6. Combat 1v1 — hệ thống cốt lõi

Command resolution, startup/active/recovery, cancel, projectile, combat event và VFX runtime contract được chi tiết hóa trong [Combat skill và VFX system](docs/features/combat/skill-and-vfx-system.md). GDD chỉ sở hữu product promise/moveset scope; feature spec sở hữu behavior và acceptance.

### 6.1 Format trận đấu

- Góc nhìn ngang 2D, màn hình landscape.
- 1v1, thắng 2 hiệp trước; mỗi hiệp 75 giây.
- Stage nhỏ có platform nhưng không quá nhiều hazard trong rank.
- Mục tiêu hiệu năng: 60 FPS trên thiết bị tầm trung.
- Auto-facing trong rank để giảm thao tác quay mặt trên mobile.

### 6.2 Bộ điều khiển mobile

**Bên trái:** joystick/4 hướng dùng chung với hub.  
**Bên phải:**

- Đánh thường — chạm liên tục thành chuỗi 3 hit; hướng + đánh tạo đòn khác.
- Kỹ năng 1 — công cụ chủ lực của nhân vật.
- Kỹ năng 2 — công cụ tình huống/counter/mobility.
- Phòng thủ — chạm để né, giữ để đỡ; dùng chung một thanh Thể Lực.
- Tuyệt kỹ — chỉ sáng khi đủ Hào Quang.

**Quy tắc tái sử dụng input:**

- `Move` luôn giống nhau ở Hub, Combat, Fishing và Home.
- `Interact/Primary` ở hub trở thành Đánh thường trong combat, Quăng cần ở câu cá, Đặt đồ trong build mode.
- Dùng các Input Action Map riêng (`Hub`, `Combat`, `Fishing`, `Build`) nhưng giữ cùng tên action cốt lõi.
- Không bắt người chơi học lại cách di chuyển khi đổi mode.

### 6.3 Tam giác đối kháng

- Đòn đánh nhanh thắng lúc đối thủ đang khởi động kỹ năng chậm.
- Đỡ thắng chuỗi đánh dễ đoán nhưng mất Thể Lực.
- Quăng/phá đỡ thắng người thủ quá lâu.
- Né và di chuyển thắng đòn quăng/phá đỡ nhưng có thể bị bắt hồi chiêu.

Đây là bộ khung giúp combat có đọc vị thay vì chỉ spam nút.

### 6.4 Hệ thống Hào Quang — hook đặc trưng

Người chơi tăng Hào Quang bằng hành động “có chất”: phản đòn đúng lúc, combo đa dạng, né sát hitbox, punish hoặc tương tác với cơ chế riêng của nhân vật. Spam một đòn cho ít Hào Quang dần.

Khi đầy thanh, người chơi chọn một trong hai cách:

- **Bùng Nổ:** dùng tuyệt kỹ tạo khoảnh khắc cao trào.
- **Giữ Sóng:** không dùng tuyệt kỹ để nhận buff nhỏ cho chuỗi hành động kế tiếp.

Hệ thống này tạo quyết định chiến thuật và gắn gameplay với chủ đề viral/fame mà không biến “fame” thành tiền mua sức mạnh.

### 6.5 Quy tắc công bằng

- Rank chuẩn hóa HP, sát thương và tốc độ theo bảng cân bằng của phiên bản.
- Skin, nội thất, pet và tài khoản level không tăng sức mạnh rank.
- Mỗi nhân vật là một sidegrade: có matchup thuận/nghịch nhẹ, không có rarity quyết định sức mạnh.
- Người chơi có thể thử toàn bộ nhân vật trong Training.
- Có vòng xoay nhân vật miễn phí hàng tuần.
- Phần thưởng top 20 là danh hiệu, aura, trophy đặt trong nhà và premium cosmetic; không phải chỉ số.

### 6.6 Mode combat

**MVP/Soft launch:**

- Training với bot và hiển thị hitbox/damage.
- Phòng riêng bằng mã để solo với bạn.
- Casual 1v1.
- Ranked 1v1 theo mùa.

**Sau khi core ổn:**

- 2v2 Crew Clash.
- Co-op đánh boss “Drama Khổng Lồ”.
- Event rule-set vui: trọng lực thấp, kỹ năng ngẫu nhiên, map hazard — không tính rank.
- Tournament cuối tuần.

### 6.7 Matchmaking và rank

- Điểm ẩn MMR dùng để ghép trận; bậc rank hiển thị dùng để tạo mục tiêu.
- Ưu tiên độ trễ, sau đó MMR; nới dần khoảng MMR theo thời gian chờ.
- Rank reset mềm mỗi mùa, không đưa người giỏi về quá thấp.
- Chống smurf bằng tốc độ tăng MMR ban đầu cao và placement match.
- Thưởng top 20 server, top phần trăm, bậc rank và mốc cá nhân. Nhờ vậy người chơi trung bình vẫn có động lực.
- Kết quả rank chỉ được ghi bởi dedicated server/Cloud Code; client không tự gửi điểm đã “thắng”.

---

## 7. Roster nhân vật mẫu

### Vua Gió — Zoner/Mobility

- Vũ khí: quạt lớn.
- Fantasy: tạo gió, đẩy lùi, đổi hướng trên không.
- Điểm mạnh: kiểm soát khoảng cách, hồi phục vị trí.
- Điểm yếu: bị áp sát, kỹ năng có nhịp đọc được.
- Tuyệt kỹ: “Bão Bình Luận” cuốn đối thủ vào vòng xoáy comment.

Command map, Gió Ba Nấc, quạt lắp sàn, hitbox/timing/cancel và animation/VFX plan nằm trong [Vua Gió combat character kit](docs/features/combat/vua-gio-character-kit.md). Tài liệu này chỉ giữ product fantasy và roster scope.

### Chị Chốt Đơn — Rushdown

- Vũ khí: dây ruy-băng, hộp hàng, con dấu.
- Fantasy: áp sát cực nhanh, “chốt” combo bằng dấu xác nhận.
- Điểm mạnh: gây áp lực, combo góc tường.
- Điểm yếu: tầm đánh ngắn, hao Thể Lực.

### Thánh Review — Counter/Technical

- Vũ khí: kính soi và bảng đánh giá.
- Fantasy: quan sát, tìm “điểm trừ”, phản công.
- Điểm mạnh: punish, debuff ngắn hạn.
- Điểm yếu: khó chơi, sai counter bị phạt nặng.

### Ông Hoàng Drama — Grappler

- Vũ khí: micro và dây cáp.
- Fantasy: kéo người khác vào tâm điểm, quăng mạnh.
- Điểm mạnh: sát thương lớn khi áp sát, phá đỡ.
- Điểm yếu: chậm, dễ bị thả diều.

### Pháp Sư Filter — Trickster

- Vũ khí: vòng filter/ảo ảnh.
- Fantasy: clone, đổi vị trí, đánh lừa hướng nhìn.
- Điểm mạnh: mix-up, biến hóa.
- Điểm yếu: máu thấp, cần quản lý hồi chiêu.

### Chiến Thần Mukbang — Tank/Brawler

- Vũ khí: nồi/chảo cách điệu.
- Fantasy: lì đòn, tích “No”, bung sức mạnh ngắn hạn.
- Điểm mạnh: sống lâu, giao tranh trực diện.
- Điểm yếu: hitbox lớn, di chuyển chậm.

**Phạm vi nội dung:** vertical slice chỉ cần Vua Gió và Chị Chốt Đơn; soft launch 4 nhân vật; mùa đầu nâng lên 6. Không sản xuất 10–20 nhân vật trước khi pipeline art và cân bằng đã chứng minh được tốc độ.

---

## 8. Community — trái tim xã hội

> **Mục tiêu:** từ lúc nhìn thấy một người chơi tới lúc cùng làm một hoạt động không quá hai thao tác.

Social có vòng lặp riêng: **thấy người → chào/rủ → lập party → chơi cùng → nhận kỷ niệm/phần thưởng → giữ liên lạc → hẹn lần sau**. Không coi hub là phòng chờ có nhiều avatar đứng yên. Contract/policy foundation của chat và emote nằm trong [chat/emote spec](docs/features/social/chat-and-emotes.md); friend/DM/invite/Tri Kỷ nằm trong [social relationship spec](docs/features/social/friendship-close-bond-visits-and-private-messaging.md). UI, provider và moderation production vẫn đi qua gate riêng.

Tiêu chuẩn ưu tiên là **UX level max cho toàn bộ chuỗi social–home**, không phải tăng số quest. [Social–Home UX orchestration](docs/features/social/social-home-ux-orchestration.md) khóa ba entry point dùng chung capability model, một primary CTA theo context, ≤2 thao tác từ người/friend card tới đúng invite, phản hồi local ngay nhưng không giả server success, ReturnContext giữ draft/scroll/zone và error luôn có CTA cứu luồng. Quest chỉ là lớp nối tùy chọn sau khi flow cơ bản đã tự vui.

Đặc tả đầy đủ nằm tại `references/social/social-world-spec.md`.

### 8.1 Có chia khu, nhưng không làm một “mega-server” liền mạch

Account, Friends, inventory và economy dùng chung toàn game; realtime được chia thành **zone chức năng**, mỗi zone có nhiều bản sao shard. Soft launch dùng ba nhóm:

1. **Quảng Trường–Chợ:** spawn, Bản Tin, Chợ Nông Sản, Studio và Tiệm Net.
2. **Bến–Khu Vui Chơi:** Bến Cá, bàn Bài Hóng, social minigame và Chợ Đêm.
3. **Hometown/Xóm Nhà Tôi:** khu dân cư gán động theo own home anchor, Tri Kỷ/party/friends/recent positive và nhà Showcase opt-in; nhà và farm là instance riêng.

Mỗi public shard mục tiêu 20–30 người, phù hợp mobile và đủ đông để nhìn thấy hoạt động. Không nhồi hàng trăm avatar vào một scene. Sự kiện lớn dùng nhiều instance có cùng tiến độ cộng đồng.

Shard Router ưu tiên theo thứ tự: party → bạn bè joinable → Crew/Cặp Bài Trùng → người vừa chơi cùng → ngôn ngữ/latency/capacity. Giữ sticky shard khoảng 20–30 phút để đám đông không đổi liên tục. Người chơi không cần chọn “server 1/2/3”; họ dùng **Đến bên bạn**, Đổi khu hoặc mã phòng.

### 8.2 Party xuyên hoạt động

- Launch tối đa 4 người; party tồn tại khi đổi zone và đổi activity.
- Join policy: Chỉ mời / Bạn bè được vào / Mở theo mã.
- Leader chọn activity; ready-check trước khi kéo người chơi khỏi khu hiện tại.
- Leader rớt mạng có grace period rồi mới chuyển leader; không giải tán party ngay.
- Party tray luôn hiện portrait, leader, Ready/Busy, khu hiện tại và **Đến bên bạn**.
- Sau kết quả có Chơi lại / Đổi trò / Kết bạn / Về cùng party.

Nút **Rủ chơi** không chỉ gửi invite chung chung. Card lời mời ghi rõ hoạt động, thời lượng dự kiến, số chỗ và reward category để người nhận quyết định nhanh.

### 8.3 Đến bên bạn và Follow Party

- Chỉ Friends/Party và phải qua privacy check.
- Dịch chuyển tới cổng/điểm tập kết gần bạn, không lộ tọa độ chính xác.
- Không vào ranked, tutorial, cutscene, farm/home riêng tư hoặc instance đã khóa.
- Shard còn chỗ thì giữ reservation ngắn; nếu đầy, router đề nghị chuyển cả party sang shard tương thích.
- **Follow Leader** là opt-in: thành viên nhận toast “Đi cùng”, không bị kéo bất ngờ.
- Block/Invisible lập tức ẩn presence chi tiết và vô hiệu invite/teleport.

### 8.4 Minigame chơi cùng

Social minigame kéo dài 60–180 giây, giải thích dưới 15 giây, dùng control grammar chung và không loại người chơi sớm. Bộ đề xuất:

- **Nhảy Sạp:** rhythm co-op, cứu nhịp cho nhau.
- **Ném Vòng Hội Làng:** timing/aim, solo hoặc 2v2.
- **Chuyền Nước:** relay co-op, đọc hướng đồng đội.
- **Lô Tô Hội Làng — Exploring:** MC NPC gọi số bằng câu vần Việt hóa, mọi người dò bảng và cùng `HÔ!`; miễn phí, một bảng/cơ hội ngang nhau, nhiều người đồng thắng và reward có giá trị chỉ theo participation/milestone cố định.
- Sau launch: Bắt Đom Đóm, Kéo Co Phố và Trốn Mưa Chợ.

Minigame có thưởng nhưng không phải nguồn economy chính. Thưởng chủ yếu là Vé Hội, nhiệm vụ, sticker, emote, pose, badge và decoration; chỉ có Xu Hóng nhỏ ở first-play/ngày rồi giảm dần. Mục tiêu nguồn tiền từ social minigame dưới khoảng 5–10%.

Lô Tô không mô phỏng lô đề/xổ số thật: không buy-in/stake/pot, mua thêm bảng/reroll/odds, kết quả ngoài đời, cash-out/trade hay prize vật thật. Tốc độ bấm `HÔ!` không quyết định reward; server tự xác nhận mọi người đủ pattern sau cùng một lượt gọi để latency/accessibility không tạo bất công. Canonical behavior nằm trong [Lô Tô Hội Làng spec](docs/features/social-activities/lo-to-hoi-lang.md), boundary bắt buộc tại [ADR-0014](docs/adr/ADR-0014-no-stake-chance-based-social-activities.md).

### 8.5 Tương tác nhanh và emote

Chạm người gần đó mở radial: Hồ sơ / Kết bạn / Rủ chơi / Mời party / Đấu / Thăm nhà / Mute–Block–Report.

- Tap nút emote mở tám ô yêu thích; hold mở wheel đầy đủ.
- Quick ping: Xin chào / Chơi cùng không? / Chờ mình / Cảm ơn.
- Emote bắt cặp: high-five, đập tay, chụp ảnh, ngồi ghế, câu cạnh nhau; tương tác đụng chạm/di chuyển avatar cần bên kia chấp nhận.
- Prop emote không chặn đường, che UI hoặc spam âm thanh; có cooldown và tùy chọn mute.
- Touch target tối thiểu 48dp; phản hồi 80–150ms, motion 150–300ms, hỗ trợ reduced motion.

### 8.6 Chat nhiều lớp, Kênh Làng và Loa Làng

- **Khu vực:** chỉ cùng public zone/shard.
- **Party:** xuyên khu và activity.
- **Phòng:** trong minigame/private room.
- **Bạn bè 1:1:** direct message; MVP chỉ bạn bè đã đồng thuận và online.
- **Kênh Làng:** world-feel feed vượt một shard nhưng chia cohort theo build/safety/ngôn ngữ/region/capacity; không gửi mọi message tới toàn cầu.
- **Loa Làng:** broadcast card nổi bật để tuyển party, Mở Cửa Nhà hoặc hội chợ; moderation/cooldown/eligibility nghiêm hơn và có mute/report riêng.
- **Hệ thống:** invite, kết quả, moderation và event.

Chat mặc định thu gọn còn 2–3 dòng; tap mở drawer có tab, unread badge, quick reply và Report theo message. Khi bàn phím mở, avatar chuyển safe idle; không để gameplay control nằm dưới bàn phím. Có DND/Busy/Invisible, mute kênh và chặn DM ngoài Friends.

Không tạo mega world-chat firehose. Zone/Party/Room/online Friend DM mở trước; Kênh Làng đi từ read-only/preset topic tới free text theo percentage cohort, Loa Làng chỉ mở sau safety/cost gate. Nếu Loa là item, Economy chỉ consume sau moderation allow + broadcast reservation thành công; trả tiền không được bypass cooldown, reach, block hoặc moderation. Contract đầy đủ và trạng thái code nằm trong [chat spec](docs/features/social/chat-and-emotes.md).

Offline inbox/**Thư Hàng Xóm** chỉ mở sau retention, parental control, moderation SLA và cost gate. Preset postcard/sticker không reward là bước thử trước free text.

### 8.7 PK trong hub

Không cho PK tự do. Thay bằng **Vòng Thách Đấu** hoặc lời mời đồng thuận. PK tự do dễ biến community thành nơi bắt nạt người mới, làm gián đoạn chat và tăng chi phí moderation.

---

## 9. Câu cá — cozy ritual có mastery

> **Lời hứa trải nghiệm:** người chơi có thể ngồi cạnh nước, nghe nhạc và kiếm chút tiền; nhưng cũng có thể săn một con cực khó để khoe với cả server.

Research cho thấy người chơi không đơn giản “thích” hoặc “ghét” câu cá. Một nhóm thích minigame chủ động, tiền đầu game, cá hiếm, Perfect và cảm giác lên tay; nhóm khác cần nhịp thư giãn; nhóm ghét thường bị tutorial kém, control khó và một lỗi nhỏ xóa sạch tiến độ. Vì vậy game dùng **một cơ chế Kéo–Nhả nhưng có hai profile Thư Giãn/Tiêu Chuẩn**. Không khóa Fishdex, nhiệm vụ hoặc cốt truyện sau độ khó cao.

Research, raw review, transcript, ảnh và đặc tả đầy đủ được lưu tại `references/fishing/`.

### 9.1 Vòng lặp và vai trò trong game

Chọn điểm nước → quan sát ripple/bóng cá → chọn cần/mồi → quăng → bắt tín hiệu cắn → Kéo–Nhả theo hành vi → nhận catch card → bán/giữ/hiến tặng/trưng bày.

- Common fish: mục tiêu 15–25 giây; rare 25–40 giây; legendary không quá khoảng 60 giây.
- Fishing là **tiền chủ động đầu game**: thu nhập tốt khi farm còn chờ chín, đổi lại cần chú ý liên tục.
- Farm là lợi nhuận theo lô và scale tốt hơn ở mid/late game; combat là cạnh tranh/progression. Không hệ nào được trở thành máy in tiền tối ưu duy nhất.
- Cá còn dùng cho recipe, phân/bait, đơn hàng, bể cá và Community Aquarium; không chỉ là món đem bán.

### 9.2 Ba phase của một lần câu

**A — Quăng cần:** giữ để tăng lực, kéo nhẹ chọn hướng, thả để quăng. Ripple báo vùng có cá. Perfect Cast chỉ tăng nhẹ cơ hội quality/treasure; có Auto-cast trong accessibility.

**B — Cá cắn:** phao, âm thanh và haptic cùng báo hiệu để không phụ thuộc màu. Tutorial/common có cửa sổ hook rộng; profile Thư Giãn có thể bật Auto-hook.

**C — Kéo–Nhả:**

- Giữ vùng **Reel** để thu dây: khoảng cách giảm, tension tăng.
- Nhả để hạ tension: cá lấy lại một ít khoảng cách.
- Cá telegraph trước khi burst. Nhả đúng lúc tránh đứt dây; kéo khi cá mệt để thắng khoảng cách.
- Dây chỉ đứt nếu ở vùng đỏ liên tục; hook chỉ tuột nếu quá lỏng liên tục. Một lỗi đơn không làm fail ngay.
- Tension dùng màu + sọc/pattern + âm/haptic; Distance là thanh riêng để người chơi luôn thấy mình đang tiến hay lùi.

Đây là mechanic riêng, không sao chép thanh xanh bám cá của Stardew.

### 9.3 Hành vi cá thay cho randomness vô lý

- **Êm:** bơi đều, burst chậm; dùng để học.
- **Giật:** burst ngắn theo nhịp; kiểm tra phản xạ.
- **Chạy:** kéo dài ra xa; kiểm tra timing và kiên nhẫn.
- **Lặn:** tension tăng dần rồi cá mệt; buộc quản lý dây.
- **Nhảy:** có telegraph mặt nước; tap theo nhịp để giữ hook.
- **Lừa:** giả burst nhưng luôn có cue phân biệt; chỉ dành cho rare/legendary.

Mỗi loài có một behavior chính và tối đa một modifier. Legendary dùng pattern học được và có “tính cách”, không chỉ tăng tốc ngẫu nhiên.

### 9.4 Hai profile và Ao Luyện Tập

**Thư Giãn:** Auto-hook tùy chọn; tension tăng chậm hơn khoảng 30–40%; grace dài; chống thua liên tiếp ở common/uncommon. Người chơi vẫn hoàn thành Fishdex, quest và economy, nhưng kết quả không vào giải cạnh tranh.

**Tiêu Chuẩn:** pattern/tension đầy đủ, Perfect, treasure side objective, personal record và leaderboard. Gear tạo thuận lợi nhưng không auto-win.

**Ao Luyện Tập:** chọn behavior, không tốn bait hay thời gian server; hiển thị ghost hold/release và nguyên nhân fail. Ba bài đầu là Êm → Giật → Lặn; con đầu bắt thành công bảo đảm.

### 9.5 Perfect và fail-soft

Perfect Catch yêu cầu không tích lũy danger quá ngưỡng, không để dây quá lỏng và hoàn thành trong par time mềm. Reward là quality, XP và catch-card effect; không khóa species/quest item sau Perfect.

Khi thất bại:

- Vẫn nhận Fishing Insight/XP nhỏ và mở một hint behavior trong Fishdex.
- Hai lần fail đầu tutorial không mất common bait.
- Sau hai lần trượt common/uncommon liên tiếp, adaptive assist mở rộng grace trong giới hạn; có setting tắt.
- Legendary để lại **Dấu Vảy**; tích đủ có thể craft mồi gọi lại, tránh mất hàng giờ vì RNG.

Target playtest: tutorial 100% nếu làm theo cue; common 90–98%; uncommon 75–90%; rare 50–70%; legendary 20–40% sau khi đã học pattern và có gear phù hợp.

### 9.6 Progression, economy và đường chơi thụ động

- Level mở cần, dây, phao/lure, bait và crab pot.
- Rod tăng slot module; line tăng khả năng kiểm soát; lure đổi encounter table. Upgrade không biến legendary thành auto-catch.
- Crab pot/bẫy là đường thụ động cho người không thích minigame: đặt mồi rồi quay lại thu tôm/cua/ốc/rác.
- Rác được recycle thành scrap, bait compost hoặc dùng cho nhiệm vụ dọn kênh; không là phần thưởng rỗng.
- Giá bán: `BaseSpeciesValue × Quality × SizeBand × MarketModifier`. Modifier Chợ Phiên có trần server-side.
- Không tạo vòng kinh tế vô hạn cá → phân → cây → bait → cá mà thiếu chi phí/giới hạn.

### 9.7 Fishdex, Aquarium và kho báu

Fishdex có silhouette, vùng, time band, thời tiết, behavior hint, personal best, best quality và số lần bắt. Gợi ý mở dần:

- Chưa gặp: silhouette + vùng rộng.
- Đã thấy/trượt: mở một hint thời gian hoặc hành vi.
- Đã bắt: mở data và lore ngắn đầy đủ.
- Có thể pin tối đa ba loài; HUD chỉ nhắc khi điều kiện hiện tại phù hợp, giảm nhu cầu tra wiki.

Community Aquarium nhận mỗi species một lần và mở decoration, recipe, bait blueprint cùng visual upgrade cho bể chung. Personal aquarium giữ đúng size/quality/owner data để trưng bày.

Rương trôi là side objective hiếm trong lúc kéo cá. Reward chỉ là vật liệu nâng cần, furniture, bait, cosmetic nhỏ hoặc collection note; không chứa đồ premium độc quyền và không xuất hiện trong tournament chuẩn hóa.

Soft launch có bốn legendary hư cấu theo vùng Việt Nam, ví dụ **Cá Chép Mây, Cá Lóc Sấm, Mực Đêm Sao, Cá Trê Trăng**; tên sẽ được kiểm chứng văn hóa/sinh thái trước khi khóa.

### 9.8 Chất Việt và social fishing

- Ao/ruộng/kênh: cá rô đồng, cá lóc, cá trê, cá chép, lươn, cua đồng, ốc.
- Sông: cá bống, cá ngát, cá tra/basa, tôm càng xanh và loài hư cấu theo biome.
- Biển: cá nục, cá thu, cá cơm, cá hồng, mực, ghẹ, tôm hùm.

Người chơi thấy nhau ngồi câu, phao và catch reaction nhưng encounter/reward là riêng. Party chỉ tăng nhẹ tốc độ phát hiện điểm cá, không buff rare-rate lớn. Giải tuần dùng cần/mồi chuẩn hóa và encounter table versioned; top reward là cosmetic/trophy. Catch card chỉ hiện nút khoe nổi bật với new/rare/record để không spam.

Âm thanh nước, côn trùng, gió và thay đổi ánh sáng là một phần của gameplay. UI không được che cảnh nước; fishing phải đủ dễ chịu để chơi khi nghe nhạc/podcast.

### 9.9 UI/UX landscape mobile

- Môi trường chiếm tối thiểu 70% màn hình; top edge chỉ giữ spot, time/weather và bait; bottom edge giữ rod/bait/Fishdex shortcut.
- Vùng Reel ở bên phải, tối thiểu 64–72dp và dùng được một ngón cái; có layout tay trái.
- Tap feedback 80–150ms; motion 150–300ms; haptic chỉ dùng ở bite, danger pulse và catch.
- Không dùng màu làm tín hiệu duy nhất; hỗ trợ reduced motion, haptic off và UI scale.
- Catch card common nhỏ, bỏ qua được sau 1–1,5 giây. New/rare/record mới dùng card lớn với tên, rarity, size, personal-best delta, quality, Fishdex progress và Giữ/Bán nhanh.

### 9.10 Ngày/đêm và discovery

Dùng clock UTC dạng time band và chu kỳ thẩm mỹ nhẹ thay vì mô phỏng lịch phức tạp. Hub đổi palette, đèn và ambience; combat không phụ thuộc clock. Fishing spawn theo biome + time band + weather + bait. Điều kiện hiếm luôn có gợi ý trong Fishdex/NPC để không biến collection thành wiki chore.

### 9.11 Backend và chống gian lận

Fishing không cần dedicated realtime server, nhưng reward là server-authoritative:

- Server/Cloud Code tạo encounter seed từ spot, time band, weather, bait và progression.
- Client chạy state machine deterministic, gửi input trace nén + kết quả.
- Server replay/sanity-check duration, state transition, gear và seed rồi mới cấp cá/XP/leaderboard.
- Transaction dùng idempotency key; reconnect không grant hai lần.
- Tournament dùng ruleset/seed table versioned. Offline chỉ cho practice hoặc không có economic reward.

Data cốt lõi: `FishDefinition`, `FishingEncounter`, `FishingResult`, `FishRecord`.

### 9.12 Phạm vi và tiêu chí nghiệm thu

**Vertical slice:** 1 spot đẹp, 8 species, 3 behavior, 1 legendary, 2 rod tier và Ao Luyện Tập.

**Mục tiêu soft launch:** 3 water biome trong một vùng sản xuất gọn (ao/kênh, sông, biển), 24 species thường/hiếm + 4 legendary, 6 behavior profile, 3 rod tier, crab pot, Community Aquarium, personal aquarium cơ bản và một giải tuần.

Chỉ mở rộng sau khi đạt các gate:

- Ít nhất 80% tester mới mô tả đúng Kéo–Nhả sau tutorial.
- Không nhóm device/input nào có catch-rate common thấp hơn target quá 10 điểm phần trăm.
- Relaxed vẫn tạo cảm giác “đang câu”, không thành auto-play.
- Người thích skill thấy Perfect/legendary đủ chiều sâu.
- Fishing không vượt khoảng 35–40% tổng soft currency ở midgame nếu farm/combat đều được sử dụng.

---

## 10. Nhà cửa và khu dân cư

### 10.1 Kiến trúc đúng

Không tạo một prefab riêng cho mỗi nhà. Mỗi căn nhà là:

- Một `HomeTemplate` quy định kích thước, tường, sàn và điểm neo.
- Một layout revision chứa `PlacedFurniture {itemInstanceId, definitionId, anchor, facing, variant, state}`.
- Các món đồ được spawn từ catalog/Addressables khi vào phòng.
- Client preview/undo local; backend commit batch có idempotency + expected revision, kiểm quyền sở hữu, surface/footprint/budget/lối đi trước khi lưu.

Solo home và nhà Showcase offline chỉ load snapshot, không giữ DGS. `HomeVisitSession` chỉ allocate theo demand khi có khách/shared interaction và đóng sau grace; topology/quyền nằm trong [ADR-0012](docs/adr/ADR-0012-instanced-home-neighborhood-and-social-access.md), behavior chi tiết nằm trong [Housing spec](docs/features/housing/personal-home-and-interactive-furniture.md).

### 10.2 Luồng di chuyển

- Nút **Về Nhà** đưa thẳng tới interior instance của người chơi.
- Nút **Về Farm** đưa tới outdoor farm instance; farm và interior dùng cùng chủ sở hữu nhưng là hai scene/data layout riêng.
- Khi ra cửa, người chơi tới Hometown shard.
- Hometown không chứa toàn bộ nhà trên server. Nó hiển thị 8–12 mặt tiền được gán sticky theo phiên; mặt tiền của chính mình có slot neo, slot còn lại ưu tiên Tri Kỷ/party/bạn bè/người vừa tương tác rồi mới tới Showcase opt-in.
- Chạm mặt tiền để xem chủ nhà và xin vào nếu quyền riêng tư cho phép.
- Mời về nhà từ Friends/Profile tạo card + reservation và luôn spawn khách tại `HomeGate`, không lộ tọa độ trong phòng. Ra nhà dùng `ReturnContext` về xóm cũ hoặc một Xóm Nhà Tôi tương thích.

### 10.3 Đồ vật tương tác

Chỉ furniture có interaction profile được whitelist: ghế/pose nghỉ, đèn–tủ mở đóng, TV/radio/jukebox preset, bể cá/trophy inspect, photo spot và portal tới arcade/table game. Không cho script tùy ý từ nội dung người dùng. Slot dùng chung do HomeVisitSession lease để hai avatar không chiếm cùng ghế; đồ nhà không tự grant economy reward.

Home editor phải usable bằng tap + nudge/rotate, không bắt kéo chính xác. Ghost/footprint phản hồi ngay; Undo/Redo, draft recovery, stale-layout diff, search/category/scroll và trạng thái `đang lưu/đã lưu/lỗi` không được làm mất công người chơi. Visitor/furniture flow dùng cùng feedback–error–notification grammar của UX contract.

### 10.4 Che khuất trong game 2D

Không dùng “tàng hình” gameplay. Dùng ba lớp:

- Y-sorting cho nhân vật/đồ vật.
- Trigger làm mái/tường phía trước fade còn 20–35% alpha.
- Silhouette/outline nhẹ cho nhân vật khi đi sau vật lớn.

Điều này giữ cảnh đẹp mà người chơi luôn thấy avatar của mình.

### 10.5 Nhà là social object, không phải showroom tĩnh

- **Mở Cửa Nhà:** host gửi direct invite trước; public directory/title/theme chỉ mở sau capacity/moderation gate.
- Visitor mặc định `UseOnly`: ngồi, nghe preset, xem bộ sưu tập, chụp pose; không move/take furniture. Co-decorate là phase sau với quyền tạm, audit và undo.
- Chủ vắng có thể publish snapshot read-only theo Friends/Showcase; game ghi rõ “chủ đang vắng”, không dựng avatar/presence giả.
- Dấu ấn khách launch chỉ là preset postcard/sticker/reaction bị cap và không có reward. Free text guestbook/ranking nhà bị hoãn để tránh moderation cost, bot và áp lực nổi tiếng.
- Cụm nội thất ưu tiên tương tác Việt Nam: bàn trà/mâm cơm, radio–cassette, TV cũ, góc cá cảnh, ghế đá/sạp trước hiên và photo spot hội làng; cultural/art evidence vẫn theo content atlas/pipeline.

---

## 11. Nông trại vui vẻ — trụ cột persistent

### 11.1 Fantasy và vòng lặp chính

Nông trại lấy tinh thần từ Nông Trại Vui Vẻ/Zing Me: đơn giản để chạm chơi ngay, cây cối nhìn ngon mắt, chờ thu hoạch tạo háo hức và farm bạn bè luôn có chuyện để xem.

Đây là **khu vực 2D có nhân vật điều khiển trực tiếp**, không phải dashboard farm hoặc một màn hình gồm các ô UI. Người chơi đi lại trong outdoor map 3/4 top-down, cầm công cụ, đứng gần đất/cây/con vật rồi thao tác theo ngữ cảnh. UI chỉ hỗ trợ chọn công cụ, xem trạng thái, kho và đơn hàng; cảnh, nhân vật, tilemap, cây/con và prop là lớp chơi chính để tận dụng asset 2D đã có.

1. Chuẩn bị đất → chọn giống → gieo hạt.
2. Tưới/chăm/bón phân tùy chọn → cây đổi qua các giai đoạn hình ảnh rõ ràng.
3. Thu hoạch đúng độ chín → nhận nông sản, XP nghề và cơ hội rơi giống hiếm.
4. Giữ để làm đơn hàng/craft, bán ở chợ hoặc trưng bày thành tích.
5. Nâng cấp đất, chuồng, kho và mở vùng canh tác mới.
6. Ghé farm bạn bè để tưới giúp, bắt sâu, thả tim và hái ké có giới hạn.

Cây phát triển theo thời gian server khi người chơi offline. Cây **không chết** vì người chơi bận; thiếu nước chỉ làm chậm tăng trưởng hoặc giảm một bậc chất lượng để vẫn giữ tính chăm sóc mà không trừng phạt lịch sống.

### 11.2 Cấu trúc farm MVP

- Một outdoor instance 3/4 top-down, bắt đầu với 12 ô đất; mở rộng lên 24–36 ô.
- Nhà kho, chuồng nhỏ, ao nước, bảng đơn hàng và cổng thăm bạn.
- Camera orthographic đi theo nhân vật trong biên map, có dead zone/pan nhẹ; không xoay camera để art dễ đọc.
- Ground grid chỉ hiện khi đặt đất/đồ, bình thường được che bằng cỏ và đường mòn để farm trông tự nhiên.
- Đồ trang trí không cản ô thao tác quan trọng; có chế độ Edit riêng.
- Di chuyển, va chạm tĩnh, Y-sort, occlusion và tương tác dùng cùng chuẩn overworld; người chơi không dịch chuyển con trỏ giữa các ô như một game farm thuần giao diện.

### 11.3 Cây trồng Việt Nam và độ hiếm

Mỗi cây có 5–7 hình thái: hạt/đất mới gieo, mầm, lá, ra nụ, có trái, chín và trạng thái đặc biệt. Silhouette phải phân biệt được ngay ở kích thước gameplay.

**Nhóm khởi đầu:** lúa, rau muống, cải xanh, mồng tơi, cà chua, ớt, khoai lang, đậu đũa, bầu/bí, ngô, dưa hấu, sen.  
**Vùng mở rộng:** thanh long, cà phê, chè, hồ tiêu, dừa, sầu riêng, vải, nhãn và hoa theo lễ hội.

Độ hiếm gồm:

- Phổ thông: mua ổn định tại cửa hàng giống.
- Đặc sản vùng: mở bằng cấp farm hoặc bản đồ.
- Lai tạo: có xác suất nhận khi trồng cặp giống/điều kiện phù hợp.
- Gia truyền: hiếm, gắn sự kiện, thành tựu hoặc chuỗi đơn hàng.

Giống hiếm không bị người khác lấy mất và không bán trực tiếp theo kiểu pay-to-win. Người chơi có thể thử nhân giống, đổi token sự kiện hoặc hoàn thành bộ sưu tập để sở hữu.

### 11.4 Chăn nuôi

MVP có gà, vịt, heo và bò/trâu; mỗi loài có chuồng, thức ăn và sản phẩm riêng.

- Cho ăn → thời gian sản xuất → thu trứng/sữa/nguyên liệu.
- Vệ sinh/chải lông là tương tác ngắn tăng chất lượng, không phải việc lặp bắt buộc nhiều lần.
- Con vật không chết hoặc bệnh nặng khi người chơi vắng mặt; sản xuất tạm dừng khi kho chuồng đầy.
- Có thể bán con trưởng thành lấy Xu Hóng hoặc giữ làm giống.
- Biến thể màu/hoa văn hiếm là mục tiêu sưu tầm; bonus economy nhỏ và có trần.
- Animation idle, ăn, ngủ, vui/bực giúp farm có sức sống; chạm vào vật nuôi có phản ứng và âm thanh riêng.

### 11.5 Bán nông sản và Chợ Phiên

- Giá cơ sở luôn tồn tại để người chơi bán ngay.
- Chợ Phiên đổi nhóm “được giá” theo chu kỳ, tạo lý do đa dạng cây nhưng không khiến người chơi phải canh giờ cực đoan.
- Đơn hàng xe ba gác/thuyền hàng yêu cầu bộ nông sản cụ thể và trả thưởng ổn định.
- Nông sản hiếm có thể dùng cho blueprint, món ăn, mồi câu hoặc đồ trang trí thay vì chỉ đổi ra tiền.
- Kho có giới hạn tăng dần để tạo quyết định giữ/bán, nhưng không bán dung lượng theo cách gây khó chịu.
- Không để một loại cây có lợi nhuận/phút vượt trội quá lâu; giá và thời gian trồng là live data server-side.

### 11.6 Thăm farm bạn bè và cơ chế “Hái Ké”

Hái trộm là ký ức vui của Nông Trại Vui Vẻ, nhưng cần đổi ngôn ngữ thành **Hái Ké** và thiết kế để tạo câu chuyện, không phá công sức.

- Chỉ được hái ké ở farm của bạn bè đã kết nối; không quét farm người lạ.
- Chủ farm có **15 phút bảo hộ đầu tiên** sau khi cây chín.
- Mỗi khách chỉ lấy tối đa 1 đơn vị/cây và tối đa 3 ô trong một lượt thăm.
- Tổng lượng bị hái ké không vượt 10% sản lượng một vụ; chủ farm luôn giữ tối thiểu 90%.
- Cây gia truyền, sản phẩm premium, giống, vật phẩm event quan trọng và lần thu hoạch đầu tiên của cây mới được bảo vệ.
- Mỗi người có hạn mức Hái Ké theo ngày; backend xử lý giao dịch atomic để hai khách không lấy quá giới hạn.
- Chủ farm nhận nhật ký vui: “Minh đã hái ké 2 trái cà chua và tưới giúp 3 ô”.
- Khách được khuyến khích **làm một việc tốt trước khi hái**: tưới cây, bắt sâu hoặc cho vật nuôi ăn để nhận Điểm Hàng Xóm.
- Bù lại cho chủ farm một lượng XP hàng xóm/phân hữu cơ nhỏ; bị ghé nhiều trở thành tín hiệu farm nổi tiếng thay vì chỉ là mất mát.

### 11.7 Chống khó chịu và chống griefing

- Cài đặt farm: Bạn bè được ghé / Chỉ party / Riêng tư. Hái Ké chỉ bật khi quyền ghé cho phép.
- Block một người sẽ ngăn họ ghé farm, hái, chat và gửi invite.
- Không có vật phẩm trả tiền giúp “ăn trộm nhiều hơn”.
- Chó giữ vườn/bù nhìn là minigame và cosmetic: cảnh báo, tạo thử thách timing hoặc giảm một lượt hái; không bảo vệ tuyệt đối để tránh pay-to-protect.
- Không thông báo push kiểu gây giận dữ; chỉ gửi “Farm có cây chín” hoặc “Hàng xóm vừa ghé giúp”.
- Nhật ký server lưu ai đã lấy gì, thời điểm và transaction ID để xử lý lỗi/dupe.

### 11.8 Tương tác 2D trực tiếp và UI ngữ cảnh

Giữ điểm mạnh **farm chiếm gần toàn màn hình và cây/con/nhân vật là ngôi sao**, nhưng cách chơi gần một adventure/life-sim 2D hơn dashboard Nông Trại Vui Vẻ. Không sao chép asset/UI cụ thể của reference.

**Bố cục landscape:**

- Joystick/Move ở trái dùng chung với hub; Interact/Primary ở phải đổi hành vi theo công cụ đang cầm và vật thể trước mặt.
- Tool belt gọn ở cạnh dưới cho Bàn tay, Cuốc, Hạt giống, Tưới và công cụ mở khóa; không biến mỗi thao tác thành một cửa sổ UI.
- Object gần nhân vật có outline/reticle và một prompt ngắn; trên đất chỉ hiện status bubble khi thực sự cần như thiếu nước, đã chín hoặc kho đầy.
- Kho, Shop, Đơn Hàng và Bạn Bè mở thành prefab screen riêng khi tương tác với rương/NPC/bảng/cổng hoặc shortcut phù hợp; đóng màn hình trả ngay quyền điều khiển nhân vật.
- Batch action như tưới/thu hoạch hàng loạt là nâng cấp công cụ hoặc vùng tác động trong thế giới, không phải kéo ngón tay qua một bảng ô UI.
- HUD mặc định chỉ giữ farm level/XP, currency cần thiết, tool đang cầm và nhiệm vụ pin; chi tiết sức chứa, giá và lịch sử nằm trong screen tương ứng.

**Tiêu chuẩn mobile:** vùng chạm tối thiểu 44×44 pt iOS hoặc 48×48 dp Android, cách nhau ít nhất 8 px/dp; phản hồi nhấn trong 80–150 ms; micro-animation 150–300 ms; tôn trọng safe area. Màu không phải tín hiệu duy nhất — icon và hình dạng trạng thái phải khác nhau.

### 11.9 Ngôn ngữ hình ảnh “nông thôn Việt Nam đáng yêu”

- Góc nhìn 3/4 top-down, **medium-resolution pixel-inspired 2D**, hình khối mềm/hơi phóng đại và material richness có kiểm soát; không chuyển thành dashboard farm hoặc minh họa painterly mờ pixel.
- Phase 0 đặt tại xóm chợ ven kênh hư cấu, Nam Bộ-inspired, gợi ký ức tuổi thơ khoảng `1998–2010`; đây là anchor nhất quán chứ không phải mô phỏng lịch sử hay đại diện trộn mọi vùng Việt Nam.
- Mái tôn/mái ngói, hiên, hàng rào tre/gỗ/lưới, lu/chum, ao sen, giàn bầu, đống rơm, bạt, ghế nhựa, xe đạp/xe ba gác, bến/cầu nhỏ, đường đất–gạch–bê tông và đồ điện cũ phải có công năng đời sống.
- Cây lớn hơn tỷ lệ thật một chút, quả rõ và màu chín nổi bật để nhìn vui mắt.
- Tránh “châu Á chung chung”; mỗi vùng mở rộng có cây, kiến trúc và vật liệu Việt Nam cụ thể.
- Palette gợi ý: xanh ruộng `#78B83F`, xanh non `#A8D85F`, vàng rơm `#D7A84A`, nâu đất `#9A5D2E`, xanh ao `#55B9C5`, xanh trời `#BFE8F5`, kem giấy `#FFF4CF`, mực nâu `#4B3A2A`.
- UI lấy metaphor từ vở/sổ, thẻ chợ, tem/phiếu, biển sơn và vật liệu gỗ–kim loại–men theo đúng chức năng; icon cùng pixel density/nét vẽ, không trộn emoji, icon phẳng hiện đại và nút skeuomorphic ngẫu nhiên.
- Be Vietnam Pro/Noto Sans cho text nhỏ dễ đọc; biển gỗ có thể dùng display font viết tay được cấp phép.
- Hoài niệm đến từ vật thể, âm thanh và hành vi xã hội; cấm dùng sepia/CRT/scanline phủ toàn game hoặc nón lá/tre như tín hiệu Việt Nam duy nhất.

### 11.10 Phản hồi “đã tay”

- Cây nảy nhẹ và quả bay về kho khi thu hoạch.
- Vệt nước chạy theo đường kéo khi tưới hàng loạt.
- Haptic nhẹ khi nhổ cây/thu sản phẩm; haptic mạnh hơn khi rơi giống hiếm, không rung ở mọi tap.
- Âm thanh chất liệu riêng: cuốc đất, nước, lá, tiếng gà/vịt, tiếng đồng xu.
- Giống hiếm có silhouette/glow tiết chế và thẻ khám phá; không che cây bằng VFX quá mạnh.

### 11.11 Kỹ thuật farm bất đồng bộ

Farm không cần dedicated realtime server. Mỗi plot lưu `cropId`, `plantedAt`, `lastWateredAt`, `growthModifiers`, `harvestCount` và `version`; stage hiện tại được tính từ thời gian server khi load.

- Bản solo/local chạy movement, tương tác, animation và preview farm hoàn toàn trong client; khi chưa bật economy online có thể dùng local save versioned và dữ liệu test.
- Cloud Code xác thực gieo, thu hoạch, bán và Hái Ké.
- Thăm farm tải một snapshot public; các hành động giúp/hái là transaction server, không sửa save trực tiếp ở client.
- Thăm farm mặc định là bất đồng bộ, không cần chủ và khách cùng online hoặc đồng bộ mọi con vật/cây theo thời gian thực. Chỉ mở shared realtime visit bằng feature spec riêng nếu playtest chứng minh có giá trị xã hội đủ lớn.
- Dùng optimistic UI nhưng rollback và thông báo rõ nếu sản phẩm đã bị người khác hái trước.
- Cache asset cây/con bằng Addressables; preload icon của giống đang có trong kho.
- Save schema có version và migration; không lưu GameObject/prefab trực tiếp.

### 11.12 Đánh quái/PvE ngoài đồng — khóa architecture, implementation chưa xếp phase

Đánh quái có thể bổ sung nhịp chủ động giữa lúc chờ cây/cá và tận dụng character/creature asset, nhưng không được biến farm thành MMO realtime hoặc làm loãng combat 1v1 trước khi loop local đã vui.

- Bản thử đầu tiên nếu được scheduling là **solo/local instanced zone** tách khỏi farm chính: map Trạm Tiếp Sóng Bờ Kênh, ba archetype quái thường, không boss/miniboss, drop material/cosmetic có trần và một quest NPC 5–8 phút.
- Quái, projectile, hit và reward dùng simulation/state machine độc lập presentation; Animator/sprite không quyết định damage hoặc drop.
- Không đồng bộ quái ở farm của mọi người, không giữ một world server luôn chạy và không cần dedicated server cho prototype local.
- Co-op 2–4 người chỉ mở sau solo gate. Khi đó một activity server sở hữu enemy state/reward, client gửi intent và chỉ replicate entity trong zone; farm snapshot, hub và PvE không bị buộc vào cùng tick/process.
- PvE không là yêu cầu soft launch hiện tại. Architecture/content proof đã được khóa tại [solo PvE common-monster zone](docs/features/combat/solo-pve-common-monster-zone.md); chỉ scheduling runtime sau local combat gate và chỉ mở co-op khi solo prototype chứng minh combat khác biệt, asset throughput đủ và không kéo lùi farm/fishing/combat marketing slice.

### 11.13 Pet, quan hệ và Crew

Pet bắt đầu từ **trứng có kết quả biết trước**: nhận trứng → đặt Khay Ấp ở nhà → trusted time chuyển Ready → người chơi chủ động mở khoảnh khắc nở → đặt tên → chọn đi theo. First slice có một starter egg/species, vài biến thể cosmetic và pet hiện trong hub/home/farm; không paid random egg, đói chết, streak hoặc chỉ số rank.

Backend quyết định egg ownership, incubation, hatch, pet identity/growth và active loadout. Pet đi theo chỉ là Presentation follower: mỗi client mô phỏng từ breadcrumb của owner, không stream pet transform mỗi tick, không collision/hitbox/loot; ranked combat ẩn pet. Pet có ổ/bát/đồ chơi/khay ấp trong nhà, photo/emote và friend xin vuốt theo privacy. Canonical spec: [pet từ trứng và đi theo](docs/features/companions/egg-hatching-and-following-pet.md); authority: [ADR-0013](docs/adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md).

Không nên làm kết hôn ở launch. Trước tiên làm **Tri Kỷ/Cặp Bài Trùng** trung tính giới tính, cần hai bên đồng ý, có nhiệm vụ chung, pose, khung hồ sơ, album kỷ niệm và đồ trang trí đôi; không có sức mạnh độc quyền, không mua closeness bằng IAP, không streak ép đăng nhập và hủy được ngay. Block luôn khả dụng; hủy không thu hồi reward đã nhận hoặc xóa kỷ niệm cá nhân.

Crew là tính năng mở rộng đáng ưu tiên hơn kết hôn: 10–30 thành viên, bảng tin, huy hiệu, nhiệm vụ tuần, phòng sinh hoạt, 2v2 Crew Clash và Hội Chợ Nông Sản theo nhóm.

---

## 12. Bài Hóng và ranh giới cờ bạc

Đánh bài là một trong bốn trụ cột economy, nhưng không được biến thành đặt cược. Hướng an toàn là **Bài Hóng** — game bài hư cấu 2–4 người, một ván 3–5 phút:

- Bộ chuẩn 40 lá gồm bốn Chủ Đề `Chợ/Vườn/Nước/Gió`, Nhịp `1..10`; player lấy từ chồng kín hoặc Mâm Hóng ba lá công khai rồi bỏ lại một lá.
- Mục tiêu công bố hai `Mẩu Tin`: ba Nhịp liên tiếp cùng Chủ Đề hoặc cùng Nhịp ở ba Chủ Đề; v1 không wild/action card để giữ luật ngắn và test core decision.
- Bộ bài/rule chuẩn hóa; không bán lá mạnh hoặc deck power trả phí.
- Không ante, không cược Xu Hóng/Vé Sao, không chuyển tài sản giữa người chơi và không cash-out.
- Reward đến từ hoàn thành, performance, nhiệm vụ và giải tuần; server kiểm soát budget, AFK và collusion.
- Casual hỗ trợ party; ranked chỉ mở sau khi reconnect, rule set và anti-collusion đạt gate.
- Shuffle/seed và kết quả do server xác thực; lưu lịch sử ván ngắn để điều tra.

Bài Hóng là nguồn Xu Hóng chính vì cần kỹ năng/thời gian chủ động. Social minigame ở mục 8 chỉ cho tiền nhỏ và reward thiên về giao lưu/cosmetic.

Luật turn/hidden state/reconnect/bot practice/AFK/collusion và rollout nằm trong [Bài Hóng vertical slice](docs/features/card-game/bai-hong-vertical-slice.md). Quest onboarding chỉ yêu cầu công bố một Mẩu Tin hoặc hoàn thành ván hợp lệ, không yêu cầu thắng.

Không phát hành casino theo nghĩa đặt cược bằng tiền/premium currency. Nếu sau này có vòng quay sự kiện, chỉ dùng lượt miễn phí cố định, công bố reward, không mua lượt, không tăng cược và không cash-out. Trước phát hành vẫn cần kiểm tra luật/age rating tại thị trường mục tiêu.

### 12.1 Lô Tô Hội Làng không phải xổ số

Lô Tô Hội Làng thuộc `SocialActivities`, không thuộc Bài Hóng/CardGame và không là nguồn Xu Hóng chính. Entry luôn miễn phí, mỗi người có cơ hội ngang nhau, không bán card/lượt/reroll; chance chỉ tạo nhịp hồi hộp và celebration. Reward có giá trị phải chance-neutral: hoàn thành round hợp lệ hoặc đạt mốc tham gia cố định, không dựa vào số rút, card, thắng duy nhất hoặc claim nhanh.

Không dùng kết quả/tên/brand/vé/tỷ lệ thật, “sổ mơ”, ads/affiliate cờ bạc, prize vật thật, cash-out hoặc chuyển tài sản. Trước public rollout cần legal counsel + Apple/Google/IARC/market review và kill switch. Feature giữ `Exploring`, chỉ scheduling sau khi một deterministic social minigame đã chứng minh fun/safety/cost; chi tiết tại [spec](docs/features/social-activities/lo-to-hoi-lang.md) và [ADR-0014](docs/adr/ADR-0014-no-stake-chance-based-social-activities.md).

---

## 13. Tiến trình, economy và monetization

### 13.1 Ba lớp giá trị

- **Hào Quang:** XP tài khoản, không tiêu được; mở mốc tính năng, badge và phần thưởng.
- **Xu Hóng:** tiền mềm từ bốn trụ cột combat, Bài Hóng, câu cá và nông trại; dùng cho nhân vật, nội thất, emote và nâng nhà.
- **Vé Sao:** tiền premium từ IAP/season pass; dùng cho cosmetic và mở nhanh, không đổi thành sức mạnh rank.

Không tạo quá nhiều loại tiền. Mỗi loại phải có nguồn và nơi tiêu rõ ràng.

### 13.2 Nguồn và sink

**Nguồn Xu Hóng chính:** combat hợp lệ, Bài Hóng, bán cá/đơn câu và bán nông sản/đơn farm.  
**Nguồn phụ:** nhiệm vụ, thành tựu và first-play social minigame có ngân sách nhỏ.  
**Sink Xu Hóng:** mở nhân vật, nội thất, nâng phòng, craft, phí đổi màu/appearance nhỏ, event shop.

Theo dõi tỷ lệ tổng currency tạo ra/tiêu đi mỗi ngày và theo mode. Không nguồn cốt lõi nào nên vượt khoảng 40% ở nhóm người chơi sử dụng nhiều mode; social minigame mục tiêu dưới 5–10%. Nếu farm/fishing/card/combat cùng in tiền không giới hạn, lạm phát sẽ phá shop và bảng xếp hạng.

### 13.3 Nhân vật

- Một starter miễn phí + lựa chọn một trong ba nhân vật đầu.
- Nhân vật còn lại mua trực tiếp bằng Xu Hóng hoặc Vé Sao.
- Không gacha nhân vật.
- Training mở toàn roster; free rotation hàng tuần.
- Nhân vật mới không được cố ý mạnh rồi nerf sau khi bán.

### 13.4 Doanh thu chính

- Skin trực tiếp, có preview animation.
- Emote, victory pose, KO effect, profile frame.
- Nội thất và theme nhà.
- Pet cosmetic.
- Season pass thiên về cosmetic, có đường miễn phí.
- Gói founder cosmetic ở giai đoạn test.

### 13.5 Không giao dịch giữa người chơi trong MVP

Trading mở ra RMT, bot, scam, dupe và support ticket. Nếu về sau cần chợ, bắt đầu bằng marketplace có giá sàn/trần, phí giao dịch và item không mua bằng premium currency — chỉ sau khi backend và anti-fraud trưởng thành.

---

## 14. Social safety, moderation và quyền riêng tư

Game cộng đồng không thể để moderation làm sau cùng.

- Player ID ổn định; tên hiển thị có kiểm duyệt và cooldown đổi tên.
- Block thực thi đối xứng, chặn chat, invite, presence và ghép social khi có thể.
- Block cũng chặn direct message, Đến bên bạn, thăm nhà/farm và paired emote.
- Report theo loại: chat, tên, hành vi, gian lận; đính kèm context tối thiểu cần thiết.
- Chat filter tiếng Việt; chống spam; chặn link ở launch.
- Parental/privacy setting; mặc định DM, teleport và lời mời nhà ở mức Bạn bè.
- Không hiện vị trí chính xác ngoài game hoặc thông tin cá nhân.
- Không có public voice chat ở launch; paired interaction tác động avatar cần chấp thuận.
- Có mute tạm, chat ban, game ban và quy trình appeal.
- Lưu log theo thời gian giới hạn và công bố chính sách riêng tư rõ ràng.

Unity Vivox Safe Text hiện hỗ trợ lọc chat, thu thập bằng chứng, report và moderation action; tài liệu chính thức liệt kê tiếng Việt trong nhóm ngôn ngữ hỗ trợ.

---

## 15. Art direction và pipeline AI sprite

### 15.1 Hai ngôn ngữ hình ảnh cùng một thế giới

- **Combat:** HD 2D “pixel-inspired”, silhouette lớn, màu phẳng, outline có chủ đích và VFX có pixel breakup để gợi game Flash/anime fighter cũ.
- **Hub/Farm/Home:** medium-resolution 3/4 top-down pixel-inspired, dùng cụm pixel/cạnh sắc có chủ đích nhưng giữ composition, ánh sáng và material richness; khóa bản sắc xóm chợ ven kênh Việt Nam, Nam Bộ-inspired, ký ức `1998–2010` thay vì fantasy/Japanese/“Asian cozy” chung chung.
- **Dialogue portrait:** pixel-inspired bust riêng, chi tiết hơn overworld sprite nhưng bắt buộc dùng chung face/hair/costume identity markers.
- Hai mode dùng chung palette, gương mặt, trang phục và motif, nhưng không ép cùng một góc camera.
- Không làm pixel art thuần nếu chưa có pixel artist; AI tạo từng frame độc lập thường thiếu consistency.
- Chất dân gian chỉ dùng có nguồn và có chọn lọc trong color block, pattern, illustration/UI accent; không ghép biểu tượng/trang phục/kiến trúc vùng miền vào cùng một kit.
- Balatro/Hades/Stardew Valley/Play Together/Avatar/Chef RPG chỉ là nguồn rút nguyên lý feel, hierarchy, loop hoặc camera. Không copy layout, UI skin, choreography, map, asset, economy hoặc recognizable art treatment.

Quy tắc chi tiết về camera, pixel density, building/material, lighting, character proportion/identity và animation nằm trong [Visual Style Bible](docs/product/visual-style-bible.md).

### 15.2 Hai presentation rig, một dữ liệu nhân vật

Một side-view fighter rig không thể tái sử dụng nguyên xi cho farm 3/4 mà vẫn đẹp. Giải pháp thực tế là hai template:

- `CombatRig`: nhìn ngang, chi tiết cao, dùng trong trận đấu.
- `OverworldRig`: chibi 3/4, tối thiểu 4 hướng, dùng chung cho Hub/Farm/Home.

Cả hai dùng cùng `CharacterDefinition`, màu, costume ID và slot phụ kiện. Mỗi costume cần phần art tương ứng cho hai rig, nhưng skeleton/animation được tái sử dụng trong từng nhóm. Đây là chi phí cần thiết để không hy sinh chất lượng farm hoặc combat.

**Danh sách part tối thiểu:** đầu, tóc trước/sau, thân, hông, tay trên/dưới trái-phải, bàn tay, đùi/cẳng chân/bàn chân trái-phải, mắt/miệng, phụ kiện, vũ khí.

Chỉ cần vẽ nhân vật quay phải; khi quay trái dùng flip ở runtime, trừ chi tiết chữ/logo cần biến thể riêng.

### 15.3 AI dùng để concept và biến thể, không dùng để tự sinh toàn bộ frame animation

Quy trình đề xuất:

1. Viết style bible: tỷ lệ, palette, outline, ánh sáng, mức chi tiết, góc camera, danh sách điều cấm.
2. Khóa một mannequin/character sheet chuẩn làm ảnh tham chiếu.
3. Dùng image editing với input fidelity cao để tạo trang phục, tóc và phụ kiện trên mannequin.
4. Xuất PNG nền trong suốt; kiểm tra tay, mặt, layer overlap và silhouette bằng người thật.
5. Tách layer theo chuẩn trong PSB/Krita/Photoshop.
6. Import bằng Unity 2D PSD Importer.
7. Rig bằng Unity 2D Animation/Skinning Editor; dùng cùng skeleton và weight template.
8. Dùng Sprite Library + Sprite Resolver để swap bộ phận/trang phục mà giữ animation.
9. Dùng animation dùng chung cho locomotion; chỉ làm animation riêng cho kỹ năng đặc trưng.
10. VFX tách khỏi body, tạo bằng Particle System/VFX sprite sheet và chỉnh tay.
11. Kiểm tra trong gameplay ở kích thước thật trước khi làm thêm chi tiết.

Flow riêng cho skill bundle — gameplay timeline → visual storyboard → body/FX/projectile/impact tách lớp → human cleanup → cue prefab/QC — nằm tại [AI-assisted pipeline §13](docs/engineering/ai-assisted-2d-art-pipeline.md#13-combat-skillvfx-generation-pipeline).

OpenAI Image API hỗ trợ image editing, độ trung thành với ảnh đầu vào và nền trong suốt; phù hợp để tạo biến thể từ mannequin đã khóa. Unity PSD Importer được thiết kế để đưa file PSB nhiều sprite vào pipeline 2D Animation.

### 15.4 Bộ animation tối thiểu mỗi nhân vật

- Idle, run, jump, fall, land.
- Basic attack 1/2/3.
- Air attack/launcher.
- Skill 1, Skill 2, ultimate.
- Dodge, guard, guard break.
- Hit light/heavy, knockdown, get-up.
- Win, lose, emote.

Khoảng 65–75% clip có thể dùng chung; 25–35% tạo bản sắc riêng. Hitbox/hurtbox là data độc lập, không lấy trực tiếp từ hình sprite.

### 15.5 Prompt template

“2D side-view mobile arena fighter character, facing right, same body proportions and camera as reference mannequin, [character archetype], separated readable body parts, bold Vietnamese internet-culture color palette, clean controlled outline, flat cel shading, no text, no logo, transparent background, production concept sheet, consistent hands and footwear.”

**Prompt farm:** không dùng prompt một dòng để tạo asset production. Brief phải trỏ style profile hiện hành, nêu xóm chợ ven kênh Nam Bộ-inspired/ký ức `1998–2010`, công năng, vật liệu/cấu tạo, projection, logical size, pivot/footprint/state layer và negative cultural list; raw dùng nền `#FF00FF`, không chữ/logo/baked floor và chỉ được tạo sau rights gate. Flow canonical nằm tại [AI-assisted pipeline §16](docs/engineering/ai-assisted-2d-art-pipeline.md#16-vietnamization-lane-cho-environment-tree-crop-và-market-prop).

Sau mỗi lần gen phải lưu: prompt, seed/reference set, model/version, ngày tạo và người duyệt để có thể tái tạo pipeline.

### 15.6 Pipeline cây trồng và vật nuôi

- Khóa grid, camera, nguồn sáng và anchor trước khi tạo asset.
- Mỗi cây có một concept sheet chứa toàn bộ 5–7 growth stage trong cùng ảnh tham chiếu.
- AI chỉ tạo concept/biến thể; artist dọn silhouette, palette, bóng đổ và kích thước từng stage.
- Crop sprite và ground tile tách riêng; cùng một pivot để không “nhảy vị trí” khi lớn.
- Test tất cả cây cạnh nhau ở zoom gameplay; loại cây nào nhìn giống nhau phải sửa silhouette/quả.
- Animal dùng skeletal rig riêng theo species, dùng lại animation cho biến thể màu.
- Atlas theo vùng/mùa; Addressables chỉ tải nhóm asset cần cho farm hiện tại.

---

## 16. Kiến trúc kỹ thuật đề xuất

### 16.1 Client

- Unity `6000.5.7f1` Universal 2D cho foundation hiện tại; đây là Supported Update, phải review lại Editor line trước production lock.
- URP 2D Renderer.
- Unity Input System.
- Addressables cho nhân vật, skin, stage, cây trồng, vật nuôi farm, pet companion, trứng và nội thất.
- 2D Animation + 2D PSD Importer cho skeletal sprite.
- Cinemachine cho camera combat/hub.
- Localization ngay từ đầu, dù launch tiếng Việt.
- ScriptableObject làm catalog thiết kế; dữ liệu live được versioned remote configuration/trusted backend kiểm soát.
- Runtime UI dùng uGUI prefab + TextMeshPro. Hierarchy, anchor, layout, transition và serialized reference phải được author trong Unity Editor; runtime chỉ instantiate prefab và bind state, không dựng Canvas/panel/button bằng code.

### 16.2 Kiến trúc module và tầng

- Dùng **modular monolith** theo domain: `Identity`, `Characters`, `Combat`, `Social`, `Activities`, `CardGame`, `Farming`, `Fishing`, `Narrative`, `Housing`, `Companions`, `Economy`, `Sessions` và `SharedKernel` tối thiểu.
- Bên trong mỗi module tách `Domain`, `Application`, `Contracts`, `Infrastructure` và `Presentation`/`ServerHost`.
- Dependency hướng vào trong; Domain không tham chiếu Unity, PlayFab, Azure, FishNet, Photon, database hoặc clock hệ thống.
- SDK/provider chỉ tồn tại ở adapter và composition root. Gameplay không gọi thẳng PlayFab/Azure/FishNet API.
- Server build không tham chiếu UI, animation, audio, camera hoặc rendering asset.
- Mỗi module có assembly definition, README, public contract nhỏ, data owner và test riêng; cấm circular dependency và “Manager” toàn năng.
- Repository dùng monorepo gồm `game/`, `backend/`, `contracts/`, `config/`, `deploy/`, `tools/`, `tests/`, `docs/` và `references/`. Một Unity project build cả mobile client lẫn Linux Dedicated Server để không nhân đôi simulation.
- Trong Unity, mỗi domain có `Domain/Application/Contracts/Infrastructure/Presentation/Server/Tests`; `.asmdef` + CI chặn Server tham chiếu Presentation.

`Bootstrap` là scene built-in nhỏ và bền vững; `Login`, public district, `Hometown`, `Combat`, `Fishing`, `CardGame`, `SocialMiniGames`, `Farm`, `Home` và PvE activity là zone scene additive theo Addressables. Scene chỉ là presentation/content boundary, không sở hữu business rule. Client map typed `ZoneId` tới AssetReference; Linux server dùng ruleset/zone manifest không chứa presentation content. Load destination, resolve typed spawn, rồi mới unload zone cũ; topology và rollback do [ADR-0009](docs/adr/ADR-0009-zone-scene-addressables-and-server-topology.md) sở hữu.

### 16.3 PlayFab/Azure backend/meta

- PlayFab Identity: tài khoản người chơi và token cho project-owned identity contract.
- PlayFab Economy v2: catalog, currency, inventory, purchase và transaction history.
- Player/Entity data: profile, collection, loadout, farm/home/progression aggregate phù hợp giới hạn dịch vụ.
- Leaderboards/Statistics: rank mùa, câu cá, hội chợ nông sản và archive mùa khi feature cần.
- Azure Functions C# qua PlayFab CloudScript: gieo/thu hoạch/Hái Ké, reward, economy transaction, result verification và daily/season logic.
- Lobby/Matchmaking/Party chỉ bật theo feature; party sản phẩm tồn tại độc lập với một match session.
- Party/Shard Router qua application ports: party state, affinity placement, reservation token và chuyển khu.
- Chat/voice/moderation chọn riêng theo consent, retention, cost và feature gate; không mặc định bật toàn bộ suite.

Backend C# không tham chiếu `UnityEngine`; PlayFab/Azure SDK chỉ nằm trong adapter/host. Client không chứa developer secret và không được authoritative write Economy/profile/rank. Mọi thay đổi về tiền, item, rank, farm timer và reward đi qua trusted C# function hoặc dedicated server identity; client chỉ gửi ý định có idempotency key. Canonical decision: `docs/adr/ADR-0008-playfab-managed-meta-backend.md`.

### 16.4 Realtime multiplayer

**Baseline có điều kiện trong Phase 0:** FishNet + Tugboat UDP + Linux Dedicated Server. FishNet có prediction/reconciliation và không tính phí CCU, nhưng chỉ được chốt sau benchmark thực tế.

- Combat simulation là pure C# và không phụ thuộc framework mạng.
- Client dự đoán local; server quyết định hit/damage/cooldown/result; client reconcile state.
- Photon Fusion Server Mode là challenger bắt buộc trong spike. Nếu FishNet không đạt gate correction, latency, soak, CPU/bandwidth hoặc timebox triển khai, chuyển sớm sang Fusion.
- Không dùng NGO làm baseline combat vì client anticipation không thay thế full prediction + rollback/replay.
- Project-owned session/matchmaker ports quản lý session/placement metadata; realtime packet không đi qua meta function.
- PlayFab MPS và Edgegap là challenger cho public alpha. Mọi provider đi qua `IServerAllocator`/adapter để có thể đổi MPS, Edgegap, GameLift hoặc private fleet.
- Không bắt đầu dự án mới dựa vào Unity Multiplay Hosting cũ; hỗ trợ trực tiếp đã kết thúc ngày 31/03/2026.

Public community chia nhiều shard 20–30 người, sync bắt đầu ở 10–15 Hz và điều chỉnh bằng profiler. Party/Presence nằm ngoài shard process. Bài Hóng, fishing reward và social activity reward đều server-authoritative; không nhận kết quả do host client tự khai.

### 16.5 Mô phỏng combat network-ready

- Combat simulation chạy fixed tick 60 Hz, tách khỏi presentation/Animator.
- Input được biểu diễn thành command theo tick.
- Server có quyền quyết định hit, damage, cooldown, Hào Quang và kết quả.
- Client dự đoán chuyển động local và reconcile snapshot.
- Lưu ring buffer ngắn của input/state để hỗ trợ rollback/replay debug.
- Hitbox dạng data theo frame/tick; tránh phụ thuộc Dynamic Rigidbody2D cho logic cốt lõi.
- Render 60 FPS; hub có thể đồng bộ 10–15 Hz, combat snapshot 20–30 Hz tùy thử nghiệm băng thông.
- Tick/snapshot/rate/timeout là config có validate, không phải magic number rải trong MonoBehaviour.
- Animator, VFX, Rigidbody và UI chỉ phản ánh state; không sở hữu combat truth.

### 16.6 Data model tối thiểu

`PlayerProfile`: playerId, displayName, accountLevel, currencies, selectedCharacter, selectedSkin, titles.  
`CharacterDefinition`: id, role, baseStats, moveSetId, cosmeticSlots.  
`MoveDefinition`: startup, active, recovery, damage, hitstun, blockstun, meterGain, hitboxes.  
`InventoryItem`: itemId, type, quantity/instanceData, source.  
`HomeLayout`: templateId, version, placedItems[].  
`FarmState`: farmLevel, plots[], animals[], buildings[], visitPolicy, version.  
`FarmPlot`: plotId, cropId, plantedAt, lastWateredAt, modifiers[], harvestCount, version.  
`NeighborAction`: transactionId, actorId, ownerId, actionType, targetId, quantity, createdAt.  
`RankSeason`: seasonId, MMR, visibleRank, wins, losses, rewardsClaimed.  
`FishRecord`: speciesId, bestSize, bestQuality, caughtAtBand.  
`PresenceActivity`: availability, zoneType, activityType, joinable, partyId.  
`PartyState`: partyId, leaderId, members[], joinPolicy, targetActivity, readyState, reservationToken.  
`ZoneShard`: shardId, zoneType, region, capacity, population, rulesetVersion.  
`ActivitySession`: sessionId, activityId, partySlots, joinPolicy, networkState, rewardState.  
`SocialRelationship`: ownerId, targetId, friend/block/closeFriend, privacyOverrides.  
`EggIncubation`: incubationId, eggInstanceId, definitionVersion, state, startedAt, readyAt, revision.  
`PetProfile`: petId, ownerId, speciesId, variantId, growthStage, name, activeLoadoutRevision.  
`CardMatch`: matchId, rulesetVersion, players[], seedCommitment, turnState, rewardState.  

Thêm version vào save schema và viết migration từ ngày đầu.

### 16.7 Bảo mật/anti-cheat

- Không tin currency, inventory, leaderboard score hoặc match result từ client.
- Server kiểm tra tốc độ, cooldown, input rate và state transition.
- Idempotency key cho giao dịch/reward để chống nhận hai lần.
- Transaction log cho economy.
- Server time cho tăng trưởng; transaction atomic và version check cho thu hoạch/Hái Ké.
- Rate limit chat, invite, friend request và Cloud Code.
- Join/teleport cần signed reservation token, privacy check và capacity check; client không tự chọn shardId để vượt quyền.
- Bài Hóng kiểm tra AFK, multi-account/collusion signal, seed/result và daily reward budget.
- Build hash/version gate để ngăn client cũ vào ranked.
- Replay input ngắn cho trận rank để hỗ trợ điều tra.

### 16.8 Luật engineering và tài liệu sống

- `AGENTS.md` là luật bắt buộc trước mọi thay đổi: architecture-before-code, không hardcode, đúng layer, server authority và prefab-authored UI.
- Mỗi feature có spec ghi mục tiêu, non-goal, authority, data/config, failure/reconnect, telemetry/cost, acceptance test và rollout.
- Mỗi module có README; boundary/vendor/protocol khó đảo ngược có ADR.
- PR đổi API/save/event/packet phải có version, migration/compatibility và rollback.
- Definition of Done gồm unit/integration/headless test, profile 20/80/150 ms, thiết bị Android mục tiêu, telemetry và docs.
- CI build client và Linux Dedicated Server riêng, kiểm tra forbidden dependency để server không kéo UI/render/audio.
- Tài liệu chi tiết nằm trong `docs/architecture/`, `docs/engineering/`, `docs/product/`, `docs/adr/` và `docs/templates/`.

### 16.9 Các gói multiplayer/backend/database để đánh giá

Kiến trúc logic luôn tách ba plane: realtime input/snapshot, control plane auth/matchmaking/allocation và meta/persistence. Database không nằm trong tick loop 60 Hz; dedicated server chỉ phát `MatchResultEnvelope`, backend xác minh rồi grant reward idempotent.

| Gói | Realtime/Hosting | Meta/Persistence | Phù hợp |
|---|---|---|---|
| A — Lean Managed (historical challenger) | FishNet + Unity DGS + Edgegap | UGS | phương án rollback, không còn baseline sau ADR-0008 |
| B — Networking-first | Photon Fusion Server Mode + hosting | provider-managed meta | ưu tiên giảm rủi ro prediction/rollback |
| C — Nakama Hybrid | FishNet/Fusion + Unity DGS | Nakama + DB được hỗ trợ | muốn sở hữu social/meta hơn |
| D — PlayFab managed meta | FishNet/Fusion + MPS/Edgegap adapter | PlayFab Economy/Entities + Azure Functions C# | **Selected cho meta**; hosting vẫn benchmark |
| E — Custom Control | FishNet/Fusion + Edgegap/GameLift/Agones | .NET 10 + PostgreSQL + Redis tùy nhu cầu | có backend engineer và requirement riêng |

Phase 0 so sánh FishNet và Fusion bằng cùng combat slice; meta backend đã chọn PlayFab theo ADR-0008. Không làm DB riêng ngày đầu nếu chưa có transaction/query/compliance hoặc cost trigger đo được. Nếu chuyển sang PostgreSQL, dùng append-only economy ledger, idempotency receipt, optimistic revision và transactional outbox; Redis chỉ giữ presence/cache/TTL, không giữ tiền hoặc inventory truth.

Chi tiết: `docs/architecture/multiplayer-backend-options.md` và `docs/architecture/database-and-persistence-design.md`.

### 16.10 Tổ chức Google Docs

Tài liệu đã đủ dài để chia tab. Phương án đề xuất là một Google Doc với 6 top-level tabs, tối đa hai cấp:

1. `00 — Bắt đầu & Quyết định`;
2. `01 — Game Design`;
3. `02 — Art, UI & Content`;
4. `03 — Technical Architecture`;
5. `04 — Roadmap & Go-to-market`;
6. `05 — Research, ADR & References`.

Chưa di chuyển vật lý trước khi backup và duyệt mapping. Khi thực hiện, migration từng nhóm section và kiểm heading/link/comment/sentinel sau mỗi tab; không dán lại toàn bộ tài liệu cho một thay đổi nhỏ.

### 16.11 Agent context và chống phân mảnh tài liệu

Mỗi coding agent phải đọc theo một đường cố định thay vì quét repo hoặc dựa vào chat cũ:

1. `AGENTS.md` — rule bắt buộc;
2. `docs/START_HERE.md` — source-of-truth map và đường đọc theo loại task;
3. `docs/status/CURRENT.md` — phase, decision đang hiệu lực, lựa chọn mở, next gate và Google Docs sync state;
4. feature/module/ADR liên quan.

Nguyên tắc **one fact, one canonical owner**: GDD sở hữu product intent/scope, ADR sở hữu quyết định kiến trúc, feature spec sở hữu behavior/acceptance, module README sở hữu API/dependency, CURRENT sở hữu current status và CHANGELOG sở hữu lịch sử. File khác dùng link/summary, không copy nguyên rule/table.

Task chưa hoàn tất nếu thiếu mandatory closeout: cập nhật canonical Markdown trong cùng change set, cập nhật CURRENT khi status/gate đổi, append CHANGELOG cho thay đổi material, sửa index nếu file graph đổi, chạy `tools/validation/validate-docs.ps1`, rồi sync Google Docs hoặc ghi `SYNC PENDING` có owner/next action.

---

## 17. Lộ trình thực tế

### Phase 0 — Foundation, local gameplay và local DGS setup

- Khóa fantasy/audience/legal direction; tạo module/layer/assembly và CI rule.
- 2 character kit dạng data, 1 graybox stage, pure simulation 60 Hz.
- Local training/versus chạy cùng pure simulation; presentation không sở hữu hit/damage/result.
- Prefab UI shell, input mobile, art/content pipeline và target-device profiling tối thiểu.
- Cài Linux Dedicated Server Build Support, build DGS local và audit artifact không kéo Presentation/UI; chưa deploy cloud.
- Giữ FishNet/Fusion sau adapter boundary; khóa package/version và chạy network benchmark theo manual gate, không để vendor API lọt vào gameplay.

**Cổng quyết định:** 60 FPS trên thiết bị mục tiêu; local input/feedback ổn định; rematch loop vui khi art còn graybox; Linux DGS local build và no-Presentation audit pass. Cloud deployment/paid capacity vẫn `DEFERRED`; network benchmark giữ `PENDING USER-RUN` cho tới khi package/version/threshold được khóa và người dùng cho phép chạy.

### Phase 1 — Combat Marketing Slice (8–12 tuần)

- 2 nhân vật production-ready có silhouette/kit đối lập; 1 stage Việt Nam dễ nhận diện.
- Movement, hitbox, block/dodge, Hào Quang, KO, rematch, training/dummy và local versus.
- Online private/casual authoritative, room/join code và reconnect là follow-up sau local gate; chưa phải điều kiện để quay clip hoặc test gameplay solo.
- Combat HUD author bằng prefab; onboarding dưới 2 phút.
- Replay event timeline và clip marker cho KO/comeback/perfect để hỗ trợ TikTok/Shorts.
- Waitlist/creator funnel và analytics: tutorial, first rematch, completion, correction, disconnect.

Content theo nhịp build thật: reveal silhouette → breakdown move/counterplay → dev challenge → creator duel → alpha clip. Không hứa lịch cho feature chưa qua gate.

**Cổng quyết định local/marketing:** tester hiểu control dưới 2 phút; tỷ lệ rematch đạt mục tiêu đặt trước; người chơi tự tạo được khoảnh khắc muốn chia sẻ, không chỉ trailer dựng. **Cổng online riêng:** p95 latency/correction, reconnect và cost chỉ đánh giá khi bắt đầu private online test.

### Phase 1.5 — Creator Alpha (4–6 tuần)

- Cohort/mã mời và giờ test có lịch; autoscale PAYG với hard budget cap.
- Report/block và chat party/room hoặc preset trước khi mở zone chat.
- Remote balance/config không cần client update; soak/chaos test và reward nhỏ không thể giao dịch.
- Weekly changelog công khai: đã nghe gì, đổi gì, chưa đổi gì và lý do.

**Cổng quyết định:** crash-free, join success, reconnect, server cost/session-minute và moderation load nằm trong SLO/budget.

### Phase 2 — Social foundation (8–10 tuần)

- Graybox Quảng Trường–Chợ; nhiều shard 20–30 người, router tối thiểu.
- Profile, Friends/Recent Players, block/report/privacy, party 4 người và duel invite.
- Chat party/phòng/online friend DM, zone chat có filter; Kênh Làng read-only/preset cohort là proof kế, free text + Loa Làng chỉ percentage rollout sau moderation/cost gate.
- Emote wheel, quick ping, paired emote, Đến bên bạn và Follow Party.
- Một social minigame chứng minh gặp → rủ → party → chơi → rematch.
- Direct **Mời về nhà/Thăm nhà** contract + JoinGrant/HomeGate chạy với một home test snapshot; chưa public Showcase hoặc full editor.

### Phase 3 — Farm + meta economy vertical slice (8–12 tuần)

- Currency/inventory/Cloud Save/Cloud Code và transaction audit.
- Farm 8–12 ô, 6–8 cây Việt Nam, 2 vật nuôi, chợ/đơn hàng nhỏ.
- Thăm farm, giúp đỡ và Hái Ké giới hạn server-side.
- Home một phòng: edit/undo/batch commit, placement budget/reachability, migration/recovery inventory, friend invite + async Showcase opt-in và một cụm tương tác `Seat/PhotoSpot/MusicPreset`.
- Một starter egg → Khay Ấp → hatch transaction → một pet species đi theo ở Hub/Home/Farm; remote pet dùng loadout event + client follower, không transform stream hoặc gameplay power.

### Phase 4 — Fishing + Bài Hóng + activity economy (8–12 tuần)

- Fishing vertical slice: 1–3 biome, onboarding/fail-soft, mastery, Fishdex, social fishing; mở từ 8 loài/1 legendary theo gate UX.
- Bài Hóng 2–4 người server-authoritative, không đặt cược tiền thật hoặc tài sản chuyển đổi.
- Reward budget phụ trợ; social minigame không trở thành faucet kinh tế chính.
- Lô Tô Hội Làng chỉ là rotation candidate `Exploring`: không tính vào cam kết phase/soft launch nếu chưa pass zero-reward fun proof, legal/store/age-rating và chance-neutral economy gate.
- Hoàn thiện art pipeline cây/con/cá và content mùa đầu theo capacity thật.

### Phase 5 — Ranked soft launch có kiểm soát (8–12 tuần)

- Matchmaker, MMR/rank mùa, 4 nhân vật và 2 stage.
- Farm 12–24 ô, 12 cây, 4 vật nuôi; fishing/Bài Hóng đủ sâu theo gate.
- Leaderboard, analytics, balance tool, safety dashboard và kill switch.
- Store/season pass chỉ cosmetic; rollout theo region/cohort.

### Phase 6 — Mở rộng sau dữ liệu thật

Ưu tiên theo retention, safety, cost và phản hồi đã kiểm chứng:

1. Vùng farm Miệt Vườn/Cao Nguyên + cây đặc sản.
2. 2 nhân vật + stage mới.
3. Lai giống chuyên sâu và hội chợ nông sản.
4. Mở rộng roster/growth/pet furniture và Crew/crew chat sau starter-pet proof.
5. 2v2/co-op boss.
6. Hometown mở rộng.
7. Tri Kỷ/shared-memory quest sau safety gate; lễ cưới chỉ cân nhắc sau dữ liệu thật.
8. Rotation social minigame thứ tư trở đi.

**Ước lượng thô:** một người làm full-time nhưng còn học networking/2D animation có thể cần khoảng 18–30 tháng hoặc hơn để đạt soft launch có chất lượng; đội 4–6 người có kinh nghiệm có thể hướng tới khoảng 10–16 tháng. Đây là live-service social multiplayer nhiều mode và content-heavy farming, không phải dự án nhỏ chỉ vì đồ họa 2D. Mỗi phase chỉ bắt đầu khi phase trước đạt gate, không chạy theo ngày marketing đã công bố.

---

## 18. MVP bắt buộc và danh sách cắt

### Bắt buộc cho soft launch

- 4 nhân vật, 2 stage.
- Combat 1v1 casual/ranked/private.
- Farm 12–24 ô, 12 cây Việt Nam, 4 vật nuôi, kho, đơn hàng và Chợ Phiên.
- Thăm farm bạn bè, giúp đỡ, nhật ký hàng xóm và Hái Ké có giới hạn server-side.
- Community gồm Quảng Trường–Chợ, Bến–Khu Vui Chơi và Hometown instanced; mỗi public shard mục tiêu 20–30 người.
- Friends/Recent Players, party 4 người xuyên hoạt động, block/report, chat khu vực/party/phòng/friend DM có lọc; Kênh Làng cohort + Loa Làng có read-only/kill-switch fallback nếu safety gate fail.
- Emote wheel, quick ping, ít nhất một paired emote, Đến bên bạn và Follow Party.
- Ba social minigame 60–180 giây với reward phụ; Bài Hóng casual 2–4 người là nguồn economy chính không đặt cược.
- Fishing 3 water biome sản xuất trong một vùng gọn, 24 loài thường/hiếm + 4 legendary, Fishdex và profile Thư Giãn/Tiêu Chuẩn.
- Home một phòng có trang trí, friend invite/offline snapshot và ít nhất một cụm nội thất dùng chung; visitor mặc định không được sửa.
- Một starter egg, hatch an toàn và một pet cosmetic đi theo Hub/Home/Farm; không power, hunger punishment hoặc paid random egg.
- Economy 2 currency + Hào Quang.
- Season rank, daily/weekly, analytics.

### Không đưa vào soft launch

- PK tự do trong hub.
- Trading/marketplace.
- Nhiều vùng farm, lai giống phức tạp và marketplace giữa người chơi.
- Kết hôn.
- Casino/gacha.
- Mega world-chat firehose, stranger DM và voice chat công khai; Kênh Làng bounded cohort/Loa Làng gated không thuộc mục cắt này.
- Bài Hóng ranked/giải tiền lớn trước khi anti-collusion đạt gate.
- Guild war.
- 2v2 và boss raid.
- Open world liền mạch.

Danh sách cắt này là điều kiện để game có cơ hội hoàn thành với chất lượng.

---

## 19. Chỉ số và tiêu chí kiểm chứng

### Combat

- Tỷ lệ hoàn thành trận.
- Tỷ lệ bấm rematch.
- Thời gian chờ và ping p50/p95.
- Win rate theo character, rank và matchup.
- Tần suất dùng từng move, tỷ lệ spam, tỷ lệ disconnect.

### Social/lifestyle

- Số tương tác tích cực mỗi phiên: emote, friend, party, visit home.
- Tỷ lệ thấy người → tương tác trong 60 giây; invite sent → accepted → activity started.
- Party rematch/continue rate và số người chơi lại với cùng người trong bảy ngày.
- Tỷ lệ Đến bên bạn thành công; lỗi full/private/busy/cooldown và reconnect sau chuyển khu.
- Friend co-location rate; population shard p50/p95 và tỷ lệ shard tạo cảm giác vắng.
- Chat participation, quick-ping adoption, unread overload và DM opt-out.
- Kênh Làng/Loa: message → reply/invite/activity, slow-mode hit, dismiss/mute/report, moderation SLA và cost/accepted message.
- Tỷ lệ người chơi vào farm/fishing/home sau combat và ngược lại.
- Số nhà được chỉnh mỗi tuần.
- Home edit → publish/invite → visit conversion; meaningful furniture interactions/visit, repeat visitor và cost/visit-minute.
- Report rate, mute/block rate và thời gian xử lý.
- Egg acquired → incubated → hatched → active pet; pet interaction/photo, catch-up/stuck rate, remote-pet hide setting, frame/network cost.

### Farming

- Tỷ lệ người chơi hoàn thành gieo → thu hoạch đầu tiên.
- Số crop cycle/ngày và tỷ lệ quay lại trước/sau cây chín.
- Số lượt thăm, tưới giúp và Hái Ké trên mỗi người chơi hoạt động.
- Tỷ lệ chủ farm khó chịu/ẩn farm/block sau khi bị Hái Ké.
- Độ phân tán cây được trồng; không để một cây chiếm gần toàn economy.
- Lượng nông sản sinh ra, bán, dùng cho đơn hàng và tồn trong kho.

### Economy/retention

- D1/D7/D30 retention.
- Nguồn/sink Xu Hóng mỗi ngày.
- Tỷ trọng Xu Hóng từ farm/fishing/combat/Bài Hóng; social minigame dưới 5–10% và không trụ cột nào vượt khoảng 40% ở nhóm chơi đa mode.
- Thời gian để mở nhân vật đầu tiên bằng chơi game.
- Conversion cosmetic, không đo sức mạnh mua được.
- Tỷ lệ hoàn thành nhiệm vụ mà không cần chơi mode người dùng ghét.

### Mốc go/no-go trước khi mở rộng

- Combat graybox khiến tester tự nguyện đấu lại.
- Farm graybox khiến tester muốn quay lại thu hoạch và hiểu cây nào đang cần chăm chỉ bằng hình ảnh.
- Hai nhân vật có matchup khác nhau nhưng không tạo cảm giác thua từ màn chọn.
- Pipeline sản xuất nhân vật có thời gian dự đoán được.
- Online test ở latency mục tiêu vẫn điều khiển được.
- Economy không cho client tự cấp reward.
- Chat đã có block/report/filter trước khi tăng số người trong hub.
- Party giữ được qua chuyển khu/reconnect; teleport luôn qua privacy + capacity + reservation check.
- Social graybox khiến tester tự rủ người khác, chơi lại hoặc kết bạn mà không cần người hướng dẫn nhắc.

---

## 20. Rủi ro lớn và cách giảm

### Scope quá lớn

Giảm bằng phase gate và danh sách cắt; chỉ mở lifestyle system mới khi combat + social loop đạt chỉ số.

### AI art thiếu consistency

Dùng mannequin + rig + Sprite Library; AI tạo concept/part, người chỉnh cuối; không gen từng frame độc lập.

### Online combat không “đã tay”

Tách simulation từ đầu; latency simulation trong editor; dedicated server cho rank; không dùng transform sync ngây thơ cho hit logic.

### Pay-to-win

Chuẩn hóa ranked stats, direct purchase, free rotation, mọi character mở được bằng chơi, top reward chỉ cosmetic.

### Toxicity và quấy rối

Đấu cần đồng thuận; Safe Text; block/report một chạm; không mega world-chat firehose; Kênh Làng/Loa Làng chỉ percentage rollout sau moderation workflow, SLA và cost gate.

### IP/người thật

Dùng nhân vật hư cấu; xin license nếu collab; legal review trước marketing.

### Lạm phát economy

Cloud Code/server-authoritative transaction, daily caps mềm, sink hấp dẫn, dashboard theo dõi source/sink.

### Hái Ké biến thành griefing

Bảo hộ 15 phút, mất tối đa 10%, friend-only, daily cap, privacy setting, block và phần bù Điểm Hàng Xóm cho chủ farm.

### Khối lượng asset cây/con quá lớn

Khóa crop stage template, camera/pivot/palette; AI dùng cho concept, artist cleanup; soft launch chỉ 12 cây/4 con trước khi mở vùng mới.

### Chính sách casino/loot box

Không cash-out/real-money wager; không gacha character; nếu bán randomized virtual item phải công bố odds theo chính sách store và cần legal review.

---

## 21. Tên game đề xuất

**Đề xuất chính:** Làng Hóng: Đại Chiến Viral  
Ngắn gọn để gọi hằng ngày: **Làng Hóng**.

Phương án khác:

- Khu Phố Viral
- Hội Quán Hóng
- Đại Chiến Content
- Hào Quang Online
- Phố Nổi

Trước khi chốt cần kiểm tra nhãn hiệu, tên miền, store listing và khả năng đọc ở thị trường quốc tế.

---

## 22. Kết luận sản phẩm

Phiên bản mạnh nhất của ý tưởng này không phải tập hợp minigame rời rạc. Nó là:

> **Một social world Việt Nam nơi nông trại tạo nhịp sống hằng ngày, combat 1v1 tạo cao trào và bạn bè tạo ra những câu chuyện đáng nhớ.**

Thứ tự ưu tiên không được đảo:

1. Farm gieo/chăm/thu hoạch đẹp và gây mong chờ.
2. Social loop giúp gặp → rủ → party → chơi → giữ liên lạc trong rất ít thao tác.
3. Combat vui, dễ vào nhưng có chiều sâu.
4. Fishing Kéo–Nhả và Bài Hóng tạo tiền chủ động, collection và mastery.
5. Nhân vật, cây/con/cá và art pipeline sản xuất được đều đặn.
6. Backend bất đồng bộ, sharding/presence và online combat ổn định.
7. Economy công bằng; home, pet, Crew và event mở rộng theo dữ liệu thật.

Nếu giữ đúng trật tự này, Làng Hóng có thể vừa tạo thói quen quay lại nhờ farm, vừa tạo clip viral nhờ combat, đồng thời xây cộng đồng bền nhờ hàng xóm, nhà cửa, sưu tầm và quan hệ xã hội.

---

## 23. Tài liệu kỹ thuật đã đối chiếu

- Unity 6.3 LTS và thời hạn hỗ trợ: https://unity.com/releases/unity-6/support
- Unity Multiplayer Services SDK: https://docs.unity.com/en-us/mps-sdk/get-started
- Matchmaker và nhà cung cấp dedicated hosting: https://docs.unity.com/en-us/matchmaker/multiplay-hosting-migration
- PlayFab pricing/Development Mode: https://developer.microsoft.com/en-us/games/products/playfab/pricing/
- PlayFab pricing meters: https://learn.microsoft.com/en-us/gaming/playfab/pricing/meters/meters
- PlayFab CloudScript dùng Azure Functions C#: https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/service-gateway/automation/cloudscript-af/
- PlayFab secret key management: https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/gamemanager/secret-key-management
- Unity Multiplayer Services session lifecycle/access: https://docs.unity.com/en-us/mps-sdk/manage-sessions-toc
- Vivox directed/group text và message history: https://docs.unity.com/en-us/vivox-unity
- Vivox/Safe Text: https://docs.unity.com/en-us/safe-text
- FishNet prediction: https://fish-networking.gitbook.io/docs/guides/features/prediction
- FishNet scene stacking: https://fish-networking.gitbook.io/docs/guides/features/scene-management/scene-stacking
- NGO client anticipation và giới hạn rollback: https://mp-docs.dl.it.unity3d.com/netcode/2.2.0/advanced-topics/client-anticipation/
- Photon Fusion network topology: https://doc.photonengine.com/fusion/current/manual/network-topologies
- Photon pricing: https://doc.photonengine.com/photon/current/pricing
- Edgegap PAYG/Matchmaker pricing: https://edgegap.com/resources/pricing
- PlayFab Multiplayer Servers billing: https://learn.microsoft.com/en-us/gaming/playfab/multiplayer/servers/billing-for-thunderhead
- Amazon GameLift Servers pricing: https://aws.amazon.com/gamelift/servers/pricing/
- .NET LTS support policy cho custom backend escape hatch: https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core
- Google Docs tabs/subtabs: https://support.google.com/docs/answer/15499791
- Nakama multiplayer/session architecture: https://heroiclabs.com/docs/nakama/concepts/multiplayer/
- Nakama authoritative storage: https://heroiclabs.com/docs/nakama/client-libraries/snippets/authoritative-write/
- PlayFab Economy V2 inventory/transaction: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/inventory/items-and-inventory-overview
- PlayFab Economy V2 limits: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/limits
- PostgreSQL transaction isolation: https://www.postgresql.org/docs/current/transaction-iso.html
- PostgreSQL partitioning: https://www.postgresql.org/docs/current/ddl-partitioning.html
- DynamoDB partition key design: https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/bp-partition-key-design.html
- Neon pricing: https://neon.com/pricing
- Supabase pricing: https://supabase.com/pricing
- CockroachDB pricing: https://www.cockroachlabs.com/pricing/
- Unity 2D PSD Importer: https://docs.unity3d.com/Manual/com.unity.2d.psdimporter.html
- OpenAI image generation/editing: https://developers.openai.com/api/docs/models/gpt-image-2
- Google Play gambling policy: https://support.google.com/googleplay/android-developer/answer/9877032
- Apple App Review Guidelines: https://developer.apple.com/app-store/review/guidelines/
- Chính phủ Việt Nam, Nghị định 30/2007/NĐ-CP về kinh doanh xổ số: https://vanban.chinhphu.vn/default.aspx?docid=20861&pageid=27160
- Chính phủ Việt Nam/Bộ Công an, giải thích Điều 321 về đánh bạc trái phép: https://xaydungchinhsach.chinhphu.vn/khi-nao-danh-bac-se-bi-xu-ly-hinh-su-che-giau-viec-danh-bac-se-bi-phat-bao-nhieu-tien-119240207153645943.htm
