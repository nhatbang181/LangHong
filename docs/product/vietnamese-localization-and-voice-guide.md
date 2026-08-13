# Làng Hóng — Vietnamese Localization & Voice Guide v0.1

**Trạng thái:** Accepted direction; runtime/editor evidence `PENDING USER-RUN`  
**Owner:** Narrative Design + Localization + Cultural Review  
**Canonical owner cho:** Vietnamese-first wording, localization key/variable syntax, map/speaker voice metadata, regional-language budget, humor grammar và localization QA  
**NPC identity/arc owner:** [World & Narrative Bible](world-narrative-bible.md)  
**Runtime owner:** [Dialogue and story runtime](../features/narrative/dialogue-and-story-runtime.md)  
**Cultural evidence/content pool:** [Vietnam material-culture and content atlas](../../references/culture/vietnam-material-culture-and-asset-system.md)  
**Last reviewed:** 2026-08-13

## 1. Lời hứa ngôn ngữ

Làng Hóng phải nghe như một game **được nghĩ bằng tiếng Việt**, không phải câu tiếng Anh dịch sang tiếng Việt. Mỗi câu cần đúng người, đúng nơi, đúng quan hệ và đúng việc đang xảy ra. Chất hài đến từ quan sát đời sống, nhịp câu và tính cách; không đến từ viết sai chính tả để giả giọng, nhét meme hoặc biến vùng miền thành trò cười.

Ba lớp không được trộn owner:

1. `Meaning`: thông tin/ngụ ý bắt buộc người chơi hiểu.
2. `Voice`: cách một NPC cụ thể nói điều đó theo tuổi, nghề, quan hệ, map gốc và cảm xúc.
3. `Locale rendering`: key, biến, font, line break, audio/asset và bản dịch sang ngôn ngữ khác.

Nếu bỏ hết từ địa phương mà vẫn nhận ra NPC qua nhịp, ẩn dụ và ưu tiên của họ thì voice mới đủ mạnh.

## 2. Một locale Việt, nhiều voice profile

- Base locale là `vi-VN`. Không tạo `vi-NamBo`, `vi-Hue` hoặc `vi-BacBo` như locale dịch độc lập chỉ để đổi vài từ.
- Vùng miền là metadata `MapLanguageProfileId` và `SpeakerVoiceProfileId`; quan hệ là `RelationshipRegisterId`.
- NPC đi sang map khác vẫn giữ voice gốc, nhưng có thể đổi register hoặc giải thích từ lạ theo ngữ cảnh.
- Audio accent về sau có thể dùng Asset Table/voice pack riêng, nhưng text fallback và meaning không được phụ thuộc audio.
- Community language ngoài tiếng Việt phổ thông cần writer/reviewer của cộng đồng và locale/asset plan riêng; không gộp thành “giọng dân tộc”.

Unity Localization hỗ trợ String/Asset Table, Smart String, named variable, pseudo-localization và import/export. Dự án chỉ dùng các khả năng đó qua adapter/prefab authoring; không để Domain/NPC prefab tự chọn câu theo string hoặc nối text runtime.

## 3. Chính tả và mức độ phương ngữ

### 3.1 Luật chung

- Giữ chính tả Quốc ngữ đầy đủ dấu; không phiên âm cách phát âm vùng miền thành lỗi chính tả hàng loạt.
- Được dùng từ/ngữ khí địa phương thật như `mô`, `tê`, `răng`, `bển`, `hen`, `nghen`, `ngộ`, `má`, `bậu` khi đúng người/thời kỳ/quan hệ và đã review.
- Từ ít quen phải hiểu được qua hành động, đồ vật, câu kế hoặc tooltip `Sổ Hóng`; không biến thoại chính thành bài kiểm tra phương ngữ.
- Không dùng một từ cho cả vùng rộng nếu nó chỉ thuộc một tỉnh, thế hệ hoặc cộng đồng.
- Không tự suy giọng từ địa chỉ hiện tại. `Origin`, `livedExperience`, `age`, `profession` và `relationship` cùng quyết định voice.

### 3.2 Regional-token budget

| Surface | Mức regional token | Rule |
|---|---:|---|
| System UI, setting, accessibility, lỗi, mua bán thật | `0` | tiếng Việt rõ, nhất quán; không đùa ở lỗi nghiêm trọng |
| Objective/quest summary/tutorial | `0–1` từ quen | intent và động từ hành động phải đọc ngay |
| Main dialogue bubble | tối đa `1` từ ít quen | có context/fallback; không lặp mọi câu |
| NPC bark/social emote text | `1–2` | được đậm voice hơn vì không chặn tiến độ |
| Letter/diary/local collectible | linh hoạt | có glossary/meaning note và cultural review |
| Voice audio | accent tự nhiên | actor/native coach; text không respell phát âm |

`Regional token` là từ/cấu trúc có khả năng khó hiểu ngoài vùng, không phải mọi từ khẩu ngữ.

## 4. Voice profile — người nói trước, map sau

Mỗi NPC có:

| Field | Ý nghĩa |
|---|---|
| `SpeakerVoiceProfileId` | stable ID, ví dụ `voice.di_bay_mam.v1` |
| `OriginRegionKitId` | vùng trưởng thành/ngôn ngữ gốc |
| `CurrentMapLanguageProfileId` | ngữ cảnh hiện tại |
| `AgeBand` | trẻ em/thanh niên/trung niên/cao tuổi |
| `ProfessionMetaphorPool` | nhóm hình ảnh NPC thật sự hay dùng |
| `SentenceRhythm` | ngắn/dồn/chậm/ngắt/ba nhịp |
| `AddressDefaults` | cách tự xưng/gọi theo relationship band |
| `RegionalLexiconAllowlist` | từ được dùng + meaning + phạm vi |
| `NeverUse` | từ/cách đùa trái nhân vật hoặc nhạy cảm |
| `HumorDevices` | 2–3 device chính; không dùng mọi loại |
| `EmotionLeak` | dấu hiệu voice đổi khi lo/vui/xúc động |

Map profile chỉ đặt **khí hậu giao tiếp**, không ép mọi người cùng giọng:

| Candidate profile | Nhịp chung | Hình ảnh/âm thanh hợp | Tránh |
|---|---|---|---|
| `voice_map.delta_freshwater_orchard` | ấm, ngắn, mở; trêu bằng việc đang làm | nước, đất, ghe, cây, chợ, bếp, hàng xóm | ai cũng `Dì/Chú + số`, ai cũng nói một kiểu Nam Bộ sân khấu |
| `voice_map.delta_floodseason` | quan sát, đổi theo con nước, bình thản trước biến động | nước lên, lưới, xuồng, chim/cá mùa | lãng mạn hóa thiên tai hoặc nghèo khó |
| `voice_map.central_lagoon_coast` | tiết chế, bền, nhịp theo gió/biển/chợ sớm | đầm, cát, mưa, ghe thúng, muối/cá | viết méo phát âm, nhồi `mô/tê/răng/rứa` mỗi câu |
| `voice_map.north_river_dyke` | gọn, khô, understatement và quan sát việc chung | bờ bãi, mùa, sân, chợ, nghề | coi nói thẳng là lạnh lùng hoặc ai cũng lễ phép một mẫu |
| `voice_map.highlands_community_specific` | **chưa được tự định nghĩa** | cần community brief/writer/reviewer riêng | “giọng Tây Nguyên” generic, tên người/pattern nghi lễ tự bịa |
| `voice_map.urban_fringe_2008_2010` | nhanh, tuyến/điện/máy/tiệm; slang có hạn dùng | xe, điện, net, sửa máy, bảng tin | meme Internet hiện tại hoặc tiếng Anh vô cớ |

## 5. Hệ xưng hô và quan hệ

Tiếng Việt dùng thân tộc/xưng hô để biểu hiện tuổi, vị thế, độ thân và ngữ cảnh. Vì vậy không thay đại từ bằng một biến đơn lẻ rồi hy vọng câu vẫn tự nhiên.

- NPC dossier khóa cách tự xưng/gọi người chơi ở từng relationship band.
- Câu có xưng hô đổi cấu trúc phải author thành variant đầy đủ: `first_meet`, `known`, `trusted`, `close`; không nối `Dì + lineBody`.
- `playerName` chỉ chèn ở vị trí đã test; không dùng tên để né toàn bộ bài toán xưng hô.
- Unknown-age multiplayer/player-generated content dùng câu trung tính có chủ ý, không đoán giới tính từ avatar/tên.
- Một NPC có thể đổi từ `cô–bạn` sang `cô–con` hoặc `tôi–bạn` sang nickname chỉ sau fact/relationship beat được author; không tăng thân mật bằng grind số.
- Sarcasm, gọi trống không hoặc biệt danh cần consent/ngữ cảnh; không dùng để làm người chơi thấy bị hạ thấp.

## 6. Humor grammar — hài Việt nhưng sống lâu

### 6.1 Bảy device ưu tiên

1. **Nói thật quá cụ thể:** nhân vật cố nghiêm túc về một chuyện nhỏ.
2. **Đảo ở nhịp cuối:** câu đầu dựng kỳ vọng, 3–7 từ cuối đổi nghĩa nhẹ.
3. **Ẩn dụ đúng nghề:** người trồng nói bằng đất/mùa; thợ máy nói bằng tiếng kêu; người bán nói bằng mớ/cân/chuyến.
4. **Understatement:** chuyện hơi lớn được thừa nhận bằng một câu bình thản, không phủ nhận cảm xúc.
5. **Callback:** nhắc lại lựa chọn, con cá, luống cây hoặc đồ đã sửa của player.
6. **Trêu có quan hệ:** NPC trêu một hành động người chơi vừa làm, không trêu vùng, cơ thể, nghèo/giàu hoặc khả năng.
7. **Vật dụng có thái độ:** đồ vật được nhân hóa vừa đủ từ dấu hiệu thật, không biến thành mascot nói liên tục.

### 6.2 Công thức authoring

```text
Intent rõ
  -> hình ảnh đúng nghề/map
  -> một lệch nhỏ hoặc callback
  -> dừng trước khi giải thích câu đùa
```

Ví dụ đúng hướng, chưa phải production line:

- Dì Bảy: `Cây chưa giận đâu. Nó chỉ đang chờ người nhớ cầm gáo.`
- Chú Tư: `Phao đứng im. Người ngồi cạnh thì không.`
- Thợ máy: `Máy hết ho. Giờ tới chủ máy nghỉ thở gấp.`
- Người bán: `Mớ này không bớt. Nhưng tôi lựa cho trái biết điều.`
- Objective rõ nhưng có voice: `Mang rổ ổi sang quầy Dì Bảy — đừng thử “kiểm hàng” hết dọc đường.`

### 6.3 Cấm

- meme/catchphrase chép nguyên, joke cần biết drama/người thật;
- nhại accent bằng sai chính tả, lặp âm hoặc kéo chữ;
- lấy nghèo, nghề chân tay, tuổi, giới, dân tộc, tôn giáo, khuyết tật hoặc địa phương làm punchline;
- cho mọi NPC “cà khịa” giống nhau;
- joke trong lỗi thanh toán, mất dữ liệu, moderation, consent hoặc safety;
- line chỉ buồn cười một lần nhưng phải đọc hàng trăm lần; bark lặp cần variant/cooldown.

## 7. Localization key contract

Key mô tả **semantic owner và content identity**, không chứa bản dịch hoặc thứ tự dòng dễ đổi.

```text
dialogue.{mapId}.{speakerId}.{sceneId}.{beatId}.{variantId}
bark.{speakerId}.{contextId}.{variantId}
quest.{questId}.title
quest.{questId}.summary
quest.{questId}.objective.{objectiveId}
quest.{questId}.hint.{hintId}
quest.{questId}.turnin
item.{itemId}.name
item.{itemId}.short
item.{itemId}.flavor
crop.{cropId}.name
crop.{cropId}.inspect.{stateId}
fish.{fishId}.name
fish.{fishId}.hint.{hintId}
fish.{fishId}.catch.{resultId}
animal.{animalId}.name
map.{mapId}.landmark.{landmarkId}.name
map.{mapId}.ambient.{contextId}.{variantId}
ui.{surfaceId}.{controlId}
error.{domainId}.{reasonId}
```

Rules:

- key là stable ID; rename cần alias/migration, không remote rename âm thầm;
- shared `common.continue/accept/close` chỉ dùng cho UI thật sự trung tính; choice có thái độ phải có key riêng;
- không reuse một line key cho hai speaker chỉ vì text hiện giống nhau;
- không encode vùng bằng cách copy toàn bộ table; metadata giữ region/voice;
- text không nằm trong C#, prefab, scene, JSON graph hoặc sprite.

## 8. Biến, số lượng và danh từ chỉ loại

### 8.1 Named variables cho phép

```text
{playerName}
{count}
{itemName}
{measureWord}
{locationName}
{timeBandName}
{recordDelta}
{npcDisplayName}
```

- Dùng named variable, không dùng `{0}`, `{1}` trong content authoring.
- Mỗi key khai báo type, owner, example min/max và fallback.
- `itemName`, `locationName`, `timeBandName` là nested localized entry; không chèn raw server string.
- User-generated `playerName` phải sanitize/escape và không được dùng để tạo markup.
- Không concatenate `count + itemName`, `NPC + suffix`, hay `prefix + reason`; author nguyên câu.

### 8.2 Measure-word catalog

Item/species data có `MeasureWordKey`, ví dụ:

| Family | Candidate | Lưu ý |
|---|---|---|
| động vật/cá | `con` | không áp cho mọi seafood/stock |
| cây đang sống | `cây` | khác `trái/quả` thu hoạch |
| trái/nông sản | `trái`, `quả`, `củ`, `bắp`, `nải`, `buồng` | chọn theo item + voice profile, không map vùng bằng replace |
| hàng chợ | `mớ`, `bó`, `rổ`, `sọt`, `thúng`, `ký` | quantity/packaging là gameplay data |
| đồ vật/phương tiện | `cái`, `chiếc`, `chuyến` | author theo sentence/context |
| sản phẩm/mẻ | `mẻ`, `nồi`, `hũ`, `chai`, `gói` | không suy từ icon |

Tiếng Việt thường không biến đổi danh từ theo số nhiều như tiếng Anh, nhưng câu vẫn đổi vì danh từ chỉ loại, `một/mấy/những`, đơn vị và ngữ cảnh. Chỉ dùng Smart String `plural/choose` khi **cả câu thực sự cần variant**; không dịch máy quy tắc plural tiếng Anh sang Việt.

Ví dụ source:

```text
Bạn vừa bắt được {count} {measureWord} {fishName}.
Quầy còn {count} {measureWord} {itemName}; đủ đơn thì đem qua, thiếu thì để mai.
```

## 9. Entry metadata bắt buộc

| Field | Mục đích |
|---|---|
| `MeaningNote` | fact/intent không được mất khi rewrite/translate |
| `Surface` | UI, objective, dialogue, bark, letter, item flavor… |
| `SpeakerVoiceProfileId` | nullable với system UI |
| `MapLanguageProfileId` | context, không tự override speaker |
| `RelationshipRegisterId` | first/known/trusted/close hoặc service/formal |
| `EmotionState` | neutral/worried/proud/tired… có allowlist |
| `HumorDevice` | `none` hoặc một device chính |
| `RegionalTokenIds` | từ địa phương + meaning + review status |
| `Variables` | name/type/sample/fallback/sanitization |
| `ContextNote` | ai nói với ai, trước/sau hành động gì |
| `ScreenshotOrLayoutTarget` | bubble/card/prompt và width target |
| `Sensitivity` | none/community/religion/grief/poverty/safety… |
| `TranslationNote` | chức năng câu đùa, không chỉ nghĩa đen |

Không ship entry thiếu `MeaningNote` khi có humor, regional token hoặc relationship variant.

## 10. Localize theo map mà không khóa người chơi ngoài vùng

Mỗi map có bốn lớp text:

1. **Clear layer:** UI, objective, biển chỉ dẫn cần hiểu ngay.
2. **Local layer:** bark, lời rao, tên món/đồ/nghề và hình ảnh ẩn dụ.
3. **Bridge layer:** NPC từ vùng khác, trẻ em hỏi nghĩa, Sổ Hóng hoặc hành động giải thích tự nhiên.
4. **Personal layer:** NPC giữ origin voice, relationship và callback riêng.

Không hiện popup “dịch phương ngữ” sau mỗi câu. `Sổ Hóng` chỉ lưu từ đáng nhớ, tên địa phương của cá/cây/đồ và câu chuyện ai đã dạy; người chơi hiểu trước bằng context, tra sau nếu thích.

## 11. Hệ thống đột phá có thể phát triển

### 11.1 Sổ Hóng — từ điển sống

Một entry nối:

`tên phổ thông ↔ tên địa phương ↔ map ↔ người kể ↔ vật/cá/cây ↔ câu chuyện nhỏ`

Nó không là wiki bắt buộc. Người chơi mở entry bằng gặp/nghe/dùng đúng vật; cùng loài có thể có nhiều tên nhưng stable content ID vẫn một. Entry mới có thể mở sticker, biển trưng bày hoặc bark, không mở sức mạnh.

### 11.2 Bản Tin Ba Cách Nói

Cùng một event có:

- headline rõ, trung tính cho toàn server;
- một local subline theo map;
- bark riêng của 2–3 NPC có bias/tính cách đã biết.

Người chơi thấy “nhiều giọng” mà truth/state vẫn một. Không dùng hệ này phát tin sai về người chơi thật.

### 11.3 Lời đồn có độ tin cậy

Rumor chỉ gợi vị trí/cue cá, thời tiết, hàng chợ hoặc chuyện NPC. Mỗi rumor có source, confidence và expiry; fail mở hint chứ không phạt. Cô Mây có thể “kiểm chứng” rumor thành Fishdex/map clue — biến humor/lore thành gameplay, không thành misinformation ngẫu nhiên.

### 11.4 Đồ vật có lý lịch

Một vật quest có `madeBy/repairedBy/usedAt/storyFact`. Description đổi từ “cái quạt cũ” thành câu nhớ ai đã vá/sửa/đem qua mùa nước nào. Đây là cách tăng chất Việt qua sử dụng và sửa chữa, không cần hàng trăm model mới.

### 11.5 NPC mang ngôn ngữ đi qua map

NPC di cư/giao thương mang một giống cây, món, công cụ hoặc từ quê cũ sang map mới. Quest giải thích đường đi của vật và sự thích nghi; không đặt cả vùng quê của họ vào một quầy “đặc sản”.

## 12. Translation sang ngôn ngữ khác

- Dịch **chức năng câu đùa** trước nghĩa đen: dry joke, callback, nghề, quan hệ hay surprise.
- Giữ tên riêng/địa danh project-owned; giải thích cultural object bằng context, không footnote giữa thoại.
- Regional Vietnamese không map cứng thành accent/stereotype của quốc gia khác.
- Nếu không có tương đương, giữ một từ Việt dễ hiểu + context, thêm glossary ngoài luồng chính.
- Translation không được làm NPC thân mật/lỗ mãng hơn bản Việt vì chọn đại từ sai.

## 13. QA và acceptance

Mỗi content batch phải pass:

- `missing key = 0`, `raw key visible = 0`, variable mismatch = 0;
- đủ dấu tiếng Việt, font glyph và line break ở mobile/target size;
- pseudo-localization/expansion/long-name/large-count test;
- che speaker/portrait: reviewer đoán đúng ít nhất `4/5` core NPC từ line set;
- người ngoài vùng hiểu intent của main dialogue ≥`90%`; từ lạ còn lại hiểu qua context hoặc Sổ Hóng;
- regional-token budget pass; không respell accent hoặc stereotype;
- humor reviewer xác định punchline đánh vào tình huống/tính cách, không đánh vào nhóm người;
- cùng key với named variables pass min/max/empty/sanitized user name;
- screen reader/reveal instant/reduced motion không làm mất meaning;
- community-specific language có writer/reviewer và approval record.

Unity table import, Smart String preview, pseudo-localization, font/overflow, audio Asset Table và device capture hiện `PENDING USER-RUN`.

## 14. Nguồn kỹ thuật và ngôn ngữ

- [Unity Localization manual](https://docs.unity3d.com/Manual/com.unity.localization.html) — String/Asset Table, Smart Strings, pseudo-localization và import/export.
- [Unity Smart Strings](https://docs.unity3d.com/Packages/com.unity.localization@1.4/manual/Smart/SmartStrings.html) và [Persistent Variables](https://docs.unity3d.com/Packages/com.unity.localization@1.4/manual/Smart/Persistent-Variables-Source.html) — named/nested variables và formatter; project pin vẫn được xác minh riêng trong repo.
- [VNU Journal — Vietnamese personal pronouns and communication culture](https://js.vnu.edu.vn/ER/article/view/4156) — xưng hô gắn với văn hóa giao tiếp, không phải token trung tính đơn giản.
- [Hue University Journal — phương ngữ Huế trong giao tiếp mua bán](https://jos.hueuni.edu.vn/index.php/hujos-ssh/article/view/7163) — khác biệt có cả từ vựng/cấu trúc và cần dạy bằng tình huống giao tiếp.

Các nguồn chứng minh ngôn ngữ có biến thể; chúng không thay native table-read. Mọi profile vùng/community trước production vẫn cần người nói thật review theo age/place/context cụ thể.
