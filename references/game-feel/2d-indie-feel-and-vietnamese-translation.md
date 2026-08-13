# 2D indie game feel — nghiên cứu và cách dịch sang Làng Hóng

**Trạng thái:** Research input; không phải requirement  
**Owner:** Product Design + Art Direction  
**Last reviewed:** 2026-08-13  
**Canonical for:** bằng chứng game-feel/case study 2D indie, độ tin cậy nguồn và cách diễn giải clean-room  
**Requirement owner:** [GDD](../../GAME_DESIGN_DOCUMENT.md), [Visual Style Bible](../../docs/product/visual-style-bible.md) và feature spec tương ứng

## 1. Kết luận

Các game tham chiếu không mạnh vì có cùng một art style. Chúng mạnh vì hình ảnh, thao tác, âm thanh, nhịp thưởng và fantasy cùng kể một câu chuyện thống nhất:

- `Balatro`: thông tin phức tạp vẫn rõ; vật thể UI có cảm giác cầm, chọn và kích hoạt được; luật palette/resolution/UI nhất quán.
- `Hades`: combat nhanh nhưng silhouette, telegraph, contact và phản ứng vẫn đọc được; tiến trình cốt truyện biến thất bại thành một phần của hành trình.
- `Stardew Valley`: nhiều hoạt động dùng chung một thế giới, lịch, NPC, item và mục tiêu khôi phục nơi chốn; người chơi được chọn nhịp sống.
- `Play Together`: địa điểm chung, avatar, nhà, hoạt động ngắn và thành tích trưng bày biến content thành câu chuyện xã hội.
- `Avatar`: ký ức game Việt đến từ farm không trừng phạt, hàng xóm, thời trang, câu cá, minigame và quest trong cùng một không gian giao lưu.

Làng Hóng nên học **cấu trúc feel**, không ghép giao diện Balatro, combat Hades và map Stardew thành một collage. Bản sắc thống nhất phải là: `xóm chợ ven kênh Việt Nam + ký ức tuổi thơ 1998–2010 + pixel-inspired rõ ở mobile + dí dỏm nhưng có đời sống`.

## 2. Ma trận reference → nguyên lý → bằng chứng cần chứng minh

| Reference | Nguyên lý nên học | Dịch sang Làng Hóng | Không sao chép | Proof nhỏ nhất |
|---|---|---|---|---|
| Balatro | Hạn chế palette/resolution và chuẩn hóa UI để giữ cohesive; một đối tượng tương tác có anticipation, selection, commit và payoff rõ | Bài Hóng, inventory/reward và quest card dùng giấy sổ, tem, dấu mộc, thẻ chợ; số thay đổi có đường đi thị giác và âm thanh riêng | CRT/casino/neon, layout bàn bài, joker/card art, score presentation cụ thể | Một card/panel dùng được bằng touch, controller và mouse; hiểu primary action trong 1 giây; reduced-motion vẫn rõ |
| Hades | Fast action nhưng attack phải đọc theo `anticipation → release → contact → recovery`; impact là tổng hợp animation, hit-stop, âm thanh và camera | Combat Làng Hóng giữ silhouette sạch, telegraph hình học, target reaction và effect tách lớp; camera/hit-stop chỉ nhấn sự kiện có trọng lượng | Thần thoại Hy Lạp, boon UI, portrait frame, icon, palette và choreography cụ thể | Một đòn light, một đòn heavy, một block trên ba background; người xem phân biệt kết quả khi tắt màu |
| Stardew Valley | Hoạt động mở kết nối qua skill, NPC, khu vực, item, discovery và thay đổi thế giới | Farm, câu, combat và quest cùng đóng góp vào việc khôi phục làng; ngày/mùa tạo ưu tiên mềm, không phạt vắng | Map, crop grid, calendar, thanh câu, nhân vật, festival, UI cụ thể | Một quest có ba đường hoàn thành và một thay đổi nhìn thấy được ở làng/farm |
| Play Together | Social destination + avatar expression + hoạt động ngắn + collection/showcase | Bến/chợ là shared hub; emote/chat/ping dẫn tới câu cá, farm visit hoặc activity; thành tích có vật trưng bày | Khối lượng MMO, mascot/chibi 3D, economy/live-event cadence và minigame cụ thể | Hai người gặp nhau, emote, party vào một hoạt động, trở lại hub và khoe reward |
| Avatar | Low-punishment farm, hàng xóm, fashion, quest và minigame tạo hoài niệm xã hội Việt | Cây không chết; Hái Ké có giới hạn và bù chủ; trang phục/đồ nhà/câu cá tạo chuyện để kể | Asset/UI/economy/time gate, tên item, map và minigame cụ thể | Farm visit bất đồng bộ có giúp đỡ + Hái Ké + nhật ký vui, không làm chủ farm mất công sức |
| Chef RPG local packs | Mid-resolution pixel, camera ổn định, actor/environment value separation, local-light pools và portrait riêng | Chỉ lấy camera/density/layering; thay toàn bộ kiến trúc, biển hiệu, cây, thức ăn và vật liệu bằng brief Việt Nam | Kiến trúc/biển hiệu Nhật, palette/layout/asset cụ thể, conditioning từ pack rights-pending | Một góc chợ ven kênh noon/night/rain có cùng projection và actor vẫn nổi bật |

## 3. Feel budget dùng chung

Các giá trị dưới đây là **candidate để benchmark**, không hard-code trong View:

| Lớp phản hồi | Mục tiêu | Ví dụ |
|---|---:|---|
| Acknowledge input | trong `80–120 ms` | nút đổi state, card nhấc nhẹ, tool hiện hướng tác động |
| Commit | khoảng `120–240 ms` | card snap vào slot, cuốc chạm đất, cần câu khóa lực |
| Payoff thường | khoảng `240–600 ms` | số cộng chạy, cây nảy, item về kho, hit light kết thúc |
| Payoff hiếm/quan trọng | `600–1200 ms`, có skip/reduced-motion | giống hiếm, fish record, quest/world-change reveal |

Mọi phản hồi quan trọng cần ít nhất hai kênh trong `visual / audio / haptic`, nhưng không spam cả ba cho hành động nền. UI motion không được làm trì hoãn authority hoặc che trạng thái thất bại/rollback.

## 4. Combat feel — phần nên học từ Hades nhưng phù hợp scope solo

1. **Input rõ trước combo dài:** mỗi command có hướng/range/commitment đọc được; không thêm nhiều skill khi basic movement, contact và recovery chưa vui.
2. **Contact có nguyên nhân:** force line nối tay/vũ khí → effect → target; hit spark không nổ trước confirmed/predicted contact policy.
3. **Phân cấp impact:** light, heavy, block và guard break khác shape, cadence, sound và target reaction; không chỉ đổi màu.
4. **Camera có liều:** shake/zoom chỉ cho peak, có reduced-motion và không làm người chơi mất tracking.
5. **Narrative trả công cho thất bại:** nếu activity fail, NPC/world có phản ứng hoặc gợi ý; không bắt replay im lặng.

Nghiên cứu về impact feedback xác định hit-stop, sound coherence và camera control là ba yếu tố có ảnh hưởng lớn; nghiên cứu cũng cảnh báo quá nhiều “juice” có thể làm mờ ý nghĩa cơ học. Vì vậy acceptance của Làng Hóng là **đúng tín hiệu, đúng cấp**, không phải càng nhiều hiệu ứng càng tốt.

## 5. UI feel — phần nên học từ Balatro nhưng giữ chất Việt

- Mỗi screen chỉ có một primary action thắng rõ về value/shape; số liệu phụ lùi xuống.
- Object tương tác có bốn state author sẵn: `idle`, `hover/focus`, `pressed/held`, `commit/result`; không dựng style bằng code.
- Motion ưu tiên translate 1–3 logical px, snap, squash/settle ngắn và shadow shift; không blur/tween mềm làm vỡ pixel grid.
- Reward/score animation phải chỉ ra **giá trị đến từ đâu và đi về đâu**; không phun số/VFX rải màn hình.
- Nostalgia đến từ giấy vở, sổ nợ, tem, biển sơn, thẻ chợ và âm thanh vật liệu; không phủ CRT/scanline/vignette lên toàn game.
- Font nhỏ phải hỗ trợ đầy đủ dấu tiếng Việt. Display lettering chỉ dùng ở heading ngắn; không bake text vào AI background.

## 6. Social feel — phần nên học từ Play Together và Avatar

- Hub là nơi bắt đầu câu chuyện, không phải lobby đứng chờ: NPC, bến câu, chợ, bảng việc và cổng activity nằm trong walking distance hợp lý.
- Emote/ping phải gợi được hành động tiếp theo: `qua đây`, `câu cùng`, `xem farm`, `sẵn sàng`, không chỉ là sticker.
- Mỗi activity cho ra ít nhất một vật/record/cosmetic có thể khoe trong hub, farm, profile hoặc chat.
- Social presence được cảm nhận qua người thật và dấu vết bất đồng bộ; không cần đồng bộ realtime mọi farm, cây, cá và quái.
- Không dùng FOMO, push gây giận hoặc cơ chế “bị trộm” phá công sức để tạo tương tác.

## 7. Shortlist mở rộng — uy tín, có tài liệu và dùng được cho project

Đây không phải bảng xếp hạng “game hay nhất”. Thứ tự ưu tiên dựa trên ba tiêu chí: nguồn đủ gần đội ngũ làm game, bài học nối được tới module hiện có và phạm vi có thể kiểm chứng bằng một vertical slice nhỏ. `A` là nguồn trực tiếp/GDC/official devlog; `B` là phỏng vấn trực tiếp hoặc tài liệu product chính thức; `C` là developer AMA hay nguồn chỉ đủ làm tín hiệu bổ sung.

### Tier A — nên đưa vào benchmark gần nhất

| Game / độ mạnh nguồn | Gần nhất với Làng Hóng | Bài học có thể dùng | Proof nhỏ nhất cho project | Cảnh báo scope |
|---|---|---|---|---|
| `A Short Hike` — GDC postmortem + bài viết của tác giả | Overworld nhỏ, khám phá, NPC dí dỏm, câu cá | Một bản đồ nhỏ vẫn cho cảm giác rộng nếu landmark, đường tắt, hoạt động phụ và phần thưởng tò mò được đặt dày; thoại nên tự nhiên như nói với người quen; ambience có thể đổi theo vùng | Graybox một góc xóm có một đường chính, hai lối lệch, ba landmark và một micro-discovery; đi bộ không có đoạn chết kéo dài | Chỉ học **mật độ và nhịp khám phá**; không mở rộng map trước khi góc nhỏ này vui |
| `CrossCode` — official devlog | Combat top-down, input, tutorial trong thế giới | Chuỗi đánh có nhịp `regular → finisher → khoảng thoát/counter`, không phải mash vô hạn; tutorial có thể gắn vào NPC/tình huống; VFX phải chịu được nhìn lặp lại lâu | Basic chain có start/commit/finisher/recovery, target có ít nhất một cửa thoát hoặc phản ứng; test readability và visual comfort trên ba nền | Không học khối lượng dungeon/puzzle hoặc độ phức tạp build; chỉ benchmark một combat room |
| `Spiritfarer` — GDC + phỏng vấn đội ngũ | NPC, quest, chăm sóc và payoff cảm xúc | Cơ chế phải thể hiện quan hệ, không để “quan tâm NPC” chỉ là thanh điểm và thoại; mỗi NPC chính cần một hành động đặc trưng làm người chơi hiểu họ | Cô Mây có một hành động giúp đỡ/chăm sóc tạo phản ứng animation, thoại và một thay đổi nhỏ ở thế giới | Team 15 người, bảy platform; không dùng làm benchmark số NPC, animation hoặc lượng thoại |
| `Dave the Diver` — phỏng vấn trực tiếp game director | Câu cá, ngày–đêm, chợ/đơn hàng, side activity | Tách phase giúp mỗi fantasy có trọng tâm; đầu ra buổi sáng phải trở thành payoff nhìn thấy buổi tối; side activity chỉ tồn tại khi làm loop chính mới hơn hoặc mở cách chơi mới | `câu được cá → dùng cho đơn/chế biến/trưng bày → NPC/world phản hồi`; không thêm một minigame chỉ sinh currency riêng | Mật độ minigame là thành quả của team/content pipeline lớn; solo slice chỉ cần một cầu nối hoàn chỉnh |
| `Palia` — official game-design philosophy | Social cozy, nhà/farm, MMO feel nhẹ | `fun solo, better together`; hoạt động ở trong world thay vì full-screen UI; thành tích biến thành vật trưng bày; day–night không khóa người chơi theo lịch thật; cạnh tranh không xâm lấn cozy hub | Hai người gặp ở hub, emote/rủ hoạt động, chơi một activity và quay về thấy reward trưng bày; solo vẫn hoàn thành được | Không học mega-server, live cadence hoặc content volume; social presence không đồng nghĩa đồng bộ mọi state |
| `Mina the Hollower / Shovel Knight` — official art breakdown | Pixel nostalgia, mobile readability, control mượt | Hoài niệm là “ký ức đẹp hơn thực tế”, không phải mô phỏng cứng phần cứng cũ; tự đặt palette/resolution/shape constraints nhưng phá giới hạn khi smoothness và accessibility cần | Một scene noon/night giữ logical pixel grid, actor nổi hơn nền và control/render mượt; reduced motion vẫn rõ | Không bê palette Game Boy/NES, scanline hay tỉ lệ sprite; Làng Hóng cần bộ luật màu và vật liệu Việt riêng |

### Tier B — dùng có chọn lọc, không lấy làm baseline sản xuất

| Game / nguồn | Chỉ nên học | Không nên học |
|---|---|---|
| `Eastward` — phỏng vấn trực tiếp developer | Environment storytelling, fixed-camera composition, elevation/layering để khu phố dày mà nhân vật không bị che, local light/weather tạo không khí | Mức chi tiết thủ công toàn world: dự án kéo dài hơn sáu năm và từng asset được xử lý riêng; chỉ benchmark một góc chợ/nhà/bến |
| `Sea of Stars` — official press kit | Retro aesthetics + traversal/lighting hiện đại; activity như câu cá, nấu ăn, quán và trò bàn nằm trong thế giới thay vì thành menu rời | Turn-based combat, fantasy lore, hệ traversal và custom render pipeline không phải requirement của Làng Hóng |
| `Roots of Pacha` — verified developer AMA | Một câu hỏi khác biệt có thể tổ chức cả game; hợp tác và tiến bộ cộng đồng; giới hạn người chơi vì multiplayer cutscene/testing tăng scope | Không coi online co-op là “thêm sau vài ngày”; AMA là nguồn `C`, mọi quyết định network vẫn phải qua spec/ADR/benchmark riêng |

### Tier C — bài học cảnh báo

`Owlboy` có GDC talk về quá trình art kéo dài khoảng mười năm. Giá trị với Làng Hóng không phải để đuổi theo mức polish đó, mà để khóa benchmark hình ảnh sớm, giữ provenance/source layer và cấm redraw toàn bộ asset pack mỗi khi reference mới trông đẹp hơn.

## 8. Pattern đã đủ mạnh để promote

| Pattern | Canonical owner | Quy tắc được promote |
|---|---|---|
| Tiny village density | GDD §5.6; Overworld spec sở hữu behavior | Phase 0 chứng minh một khu nhỏ, dày landmark/micro-discovery trước khi tăng diện tích |
| Signature NPC interaction | GDD §5.6; NPC interaction spec sở hữu behavior | NPC chính cần ít nhất một hành động quan hệ có phản ứng, không chỉ hộp thoại/quest marker |
| Output-to-world bridge | GDD §5.6; Farm/Fishing/Quest specs sở hữu behavior | Sản phẩm của activity phải quay lại NPC, đơn hàng, trưng bày hoặc world change; không sinh loop/currency cô lập |
| Safe social display | GDD §5.6; Social spec sở hữu policy | MMO feel đến từ presence, invitation, cùng làm và thành quả nhìn thấy; không cần seamless mega-server |
| Modern nostalgia | Visual Style Bible sở hữu art requirement | Tái hiện cảm giác tuổi thơ bằng luật hình ảnh/vật liệu/âm thanh riêng, giữ điều khiển và accessibility hiện đại |
| Combat comfort | Combat/VFX spec sở hữu acceptance | Nhịp đòn, recovery/counterplay và comfort khi xem lặp quan trọng ngang độ “nổ” của effect |

Không tự động biến một case study thành feature. Muốn implement vẫn phải đi qua phase hiện tại, feature spec, authority/failure/telemetry/test và proof nhỏ nhất. Research này chỉ giúp chọn **câu hỏi cần chứng minh**, không cấp scope để dựng sẵn full content.

## 9. Cách dùng source về sau

1. Ưu tiên `official devlog / GDC / postmortem / direct creator interview`; storefront và review chỉ dùng kiểm tra mô tả, không dùng suy ra quy trình nội bộ.
2. Mọi kết luận phải ghi rõ đó là fact từ nguồn hay inference cho Làng Hóng.
3. Một game chỉ vào Tier A khi có ít nhất một nguồn trực tiếp và một proof nhỏ nối tới module hiện có.
4. Nguồn có art/style không cấp quyền copy, trace, conditioning hay ship asset. Luật provenance trong AI-assisted art pipeline vẫn áp dụng tuyệt đối.
5. Nếu bài học đòi team/content/online operation lớn hơn khả năng solo, giữ nó ở research hoặc biến thành seam/feature flag; không đưa vào phase chỉ vì “sau này sẽ cần”.

## 10. Nguồn và giới hạn

- [Balatro official](https://www.playbalatro.com/) mô tả trọng tâm combo thỏa mãn; [phỏng vấn LocalThunk về art constraints](https://playday.one/2024/03/09/there-is-a-lot-more-design-to-explore-within-balatro/) nêu palette, art resolution, UI standardization và strict card sets; [phỏng vấn mobile/iteration](https://toucharcade.com/?p=320511) nhấn mạnh demo/community iteration và UI cần đánh giá riêng trên điện thoại.
- [Hades official](https://www.supergiantgames.com/games/hades/) xác nhận hack-and-slash roguelike và sự kết hợp action nhanh với tiến trình story; nguyên lý impact dùng [nghiên cứu 19-feature impact-feedback framework](https://arxiv.org/abs/2208.06155).
- [Stardew Valley official](https://www.stardewvalley.net/about/) mô tả country-life RPG mở, năm skill, NPC theo lịch, farm, combat, fishing, customization và world restoration. Phân tích sâu hơn nằm tại [Stardew-inspired engagement research](../life-sim/stardew-inspired-engagement-research.md).
- [Play Together official listing](https://play.google.com/store/apps/details?id=com.haegin.playtogether) mô tả avatar, friendship, home party, minigames, fishing collection và display.
- [AvatarHD official listing](https://play.google.com/store/apps/details?id=com.TeaM.Avatar&hl=vi) mô tả farm không chết, giao dịch hàng xóm, thời trang, câu cá, minigame và quest.
- Local Chef RPG/reference packs đều `analysis_only`; xem [pack 001](../art-ai/style-packs/overworld-pixel-inspired-pack-001/README.md) và [pack 002](../art-ai/style-packs/chef-rpg-video-mwkZXDmEKq4-pack-002/README.md). Không nguồn nào ở trên cấp quyền copy/trace/conditioning cho asset Làng Hóng.
- `A Short Hike`: [GDC tiny-open-world postmortem](https://www.gdcvault.com/play/1026613/) và [developer article về crafting a tiny open world](https://blog.playstation.com/2021/08/05/crafting-a-tiny-open-world-a-look-behind-the-scenes-at-the-creation-of-a-short-hike/).
- `CrossCode`: [official combat devlog](https://www.radicalfishgames.com/?p=2061) giải thích thay đổi chuỗi đánh/finisher; [official VFX/contrast devlog](https://www.radicalfishgames.com/?p=1916) ghi nhận comfort issue khi effect tương phản cao xuất hiện lặp lại.
- `Spiritfarer`: [GDC Crafting Tenderness](https://www.gdcvault.com/play/1027409/-Spiritfarer-s-Journey-Crafting) và [direct design interview](https://www.gamedeveloper.com/design/inside-the-thoughtful-design-of-thunder-lotus-i-spiritfarer-i-).
- `Dave the Diver`: [direct interview với game director](https://www.gamedeveloper.com/design/dave-the-diver) về tách day/night, closed-but-changing environment và cách side activity phục vụ loop chính.
- `Palia`: [official Game Design Philosophy](https://support.palia.com/hc/en-us/articles/7474545281556-Game-Design-Philosophy) cho `fun solo, better together`, in-world activity, visible effort, safe competition và flexible day/night.
- `Mina the Hollower / Shovel Knight`: [official art breakdown](https://www.yachtclubgames.com/blog/the-art-of-the-game/) và [Breaking the NES](https://www.yachtclubgames.com/blog/breaking-the-nes/) về tự đặt constraint để giữ feel/readability nhưng dùng tiện nghi hiện đại.
- `Eastward`: [direct developer interview](https://www.gamedeveloper.com/art/eastward-s-creators-share-insights-on-making-pixel-art-adventures) về fixed perspective, elevation, occlusion, bespoke art và thời gian sản xuất hơn sáu năm.
- `Sea of Stars`: [official press kit](https://sabotagestudio.com/presskits/sea-of-stars/) mô tả retro + modern traversal/lighting và side activities nằm trong world.
- `Roots of Pacha`: [verified developer AMA](https://www.reddit.com/r/RootsOfPacha/comments/1k65zfi/were_soda_den_developers_of_roots_of_pacha_ask_us/) chỉ là nguồn bổ sung cấp `C` cho scope/co-op; không thay tài liệu network chính thức.
- `Owlboy`: [GDC Evolving Art Direction](https://www.gdcvault.com/play/1024144/-Owlboy-The-Evolving-Art) được dùng như cảnh báo production về redraw và polish kéo dài, không phải target scope.
