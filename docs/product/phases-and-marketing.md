# Phase phát triển và chiến lược đi cùng khán giả

**Owner:** Product Lead  
**Review cadence:** cuối mỗi phase hoặc khi scope/capacity thay đổi material  
**Mục tiêu:** dùng các build solo/local thật — ưu tiên combat 1v1, sau đó farm/fishing proof nhỏ — để tạo clip và thu hút người xem; đồng thời setup local Dedicated Server foundation từ đầu để code gameplay không phải đổi kiến trúc khi nâng lên online production.

## Nguyên tắc

- Mỗi phase có một câu hỏi cần chứng minh, một build chơi được và một cổng go/no-go.
- Mỗi loop gameplay phải vui ở solo/local trước. Linux DGS local build, authority boundary và network contract được setup song song; thuê cloud, autoscale, public matchmaking và persistent online services chỉ bật khi có nhu cầu thật.
- Không quảng bá promise chưa có prototype đáng tin.
- Content marketing đi sau hook gameplay thật; không che vấn đề retention bằng lượt xem.
- Feedback công khai là input, không phải vote tự động quyết định roadmap.
- Feature ngoài phase vào backlog; chỉ chen nếu sửa rủi ro nền tảng hoặc tạo learning lớn với chi phí nhỏ.

## Phase 0 — Foundation, local gameplay và local DGS setup

**Câu hỏi:** cùng một simulation thuần có thể phục vụ local play và Linux DGS authority mà vẫn phản hồi tốt, đạt 60 FPS trên thiết bị mục tiêu và không kéo Presentation vào server không?

Deliverable:

- repo/module/assembly/layer và CI rule;
- 2 character kit dạng data, 1 graybox stage;
- 60 Hz pure simulation, input command, deterministic-enough replay;
- local training/versus dùng cùng simulation và không để Animator/UI sở hữu gameplay truth;
- typed overworld movement + day–night clock, Bootstrap → Addressable test zone additive, typed spawn và rollback; foundation theo [spec](../features/world/overworld-foundation.md), chưa phải full farm/hub;
- chat/emote intent/policy/idempotent local gateway theo [spec](../features/social/chat-and-emotes.md); chưa mở public channel hoặc provider tính phí;
- server composition root, contract/config versioned, Linux DGS local build và dependency audit;
- FishNet/Fusion nằm sau adapter; package/version/benchmark chỉ chạy theo manual gate;
- prefab UI shell và design token nền;
- target-device capture/profile cơ bản.

**Không làm:** shop, battle pass, farm thật, community hub, hàng chục nhân vật.

**Gate:** 60 FPS client mục tiêu; input/feedback local ổn định; Bootstrap/zone/movement/day–night smoke và World/Social tests pass; rematch loop đáng chơi dù art graybox; có footage gameplay thật; Linux DGS local build không kéo Presentation. Cloud hosting vẫn deferred và không phát sinh chi phí cố định; FishNet/Fusion benchmark chưa chạy phải ghi `PENDING USER-RUN`.

## Phase 1 — Combat Marketing Slice (8–12 tuần)

**Câu hỏi:** 2 nhân vật có tạo được khoảnh khắc dễ hiểu, dễ chia sẻ và khiến người xem muốn tự chơi không?

Deliverable:

- 2 nhân vật production-ready, silhouette/kit đối lập;
- 1 stage Việt Nam có landmark rõ;
- training/dummy, local versus và instant rematch;
- online private/casual authoritative, room/join code và reconnect chỉ bắt đầu sau khi local gate đạt và có nhu cầu tester từ xa;
- combat HUD prefab, onboarding dưới 2 phút;
- replay event timeline, instant-rematch và “clip marker” cho KO/comeback/perfect;
- landing/waitlist, Discord hoặc kênh cộng đồng phù hợp;
- analytics: tutorial complete, first rematch, match completion, correction/disconnect.

### Nhịp TikTok/Shorts

- Tuần 1: fantasy + 2 silhouette, hỏi người xem đọc được vai trò gì.
- Tuần 2–4: breakdown move, before/after hit feedback, dev challenge.
- Tuần 5–8: matchup, combo có counterplay, creator duel.
- Khi build ổn: mã mời nhỏ; clip người chơi thật và patch note phản hồi.

Không đăng lịch content cứng theo số tuần nếu build chưa đạt gate. Một video tốt phải dẫn về waitlist/playtest có mục tiêu đo.

**Gate local/marketing:** tester hiểu control <2 phút; tỷ lệ rematch và “thêm một trận” đạt mục tiêu đặt trước; ít nhất một hook clip lặp lại từ người chơi, không chỉ từ trailer dựng. Network SLO/cost là gate riêng của private-online follow-up.

### Solo activity proof lane — bounded, không phải full production

Sau khi input/overworld foundation đủ dùng, được phép làm các proof nhỏ phục vụ học gameplay và marketing mà chưa nối backend:

- farm 2D trực tiếp: một map nhỏ, nhân vật đi lại, 4–8 ô, 3 cây và một vòng gieo → chăm → thu hoạch bằng local save versioned;
- fishing: một spot, 3 loài và Kéo–Nhả cơ bản;
- PvE quái: architecture/content proof đã khóa cho solo instanced zone ba quái thường, không boss; implementation vẫn optional, không co-op/sync/economy production.
- NPC quest shell được phép nối Cô Mây → một activity → post-quest reaction, nhưng không dựng full relationship/campaign trong Phase 1.

Các proof này không tự promote thành full feature, không mở shop/economy thật và phải có feature spec trước implementation.

## Phase 1.5 — Creator Alpha (4–6 tuần)

**Câu hỏi:** traffic theo đợt, thiết bị thật và hành vi phá game có làm vỡ hệ thống không?

- alpha theo cohort/mã mời và lịch giờ chơi;
- autoscale PAYG có hard budget cap;
- report/block, chat giới hạn ở party/room hoặc preset trước khi mở rộng;
- balance/config không cần client update;
- soak/chaos test, economy reward nhỏ không thể giao dịch;
- weekly public changelog: điều nghe từ người chơi, điều thay đổi, điều chưa làm và lý do.

**Gate:** crash-free, join success, disconnect/reconnect, server cost/session-minute và moderation load trong SLO/budget.

## Phase 2 — Social foundation (8–10 tuần)

**Câu hỏi:** người chơi có thể gặp → rủ → party → chơi → giữ liên lạc trong ít thao tác không?

- shard nhỏ 20–30 người; Quảng Trường–Chợ graybox;
- profile, friend/recent/block/report/privacy;
- party 4 người tồn tại ngoài activity/shard;
- emote wheel, quick ping, paired emote, friend teleport và Follow Party;
- zone/party/room/online friend DM; Kênh Làng chỉ read-only/preset cohort proof, free text/Loa Làng sau moderation–cost gate;
- 1 social minigame low-stakes chứng minh invite → play → rematch.

**Gate:** thời gian từ gặp người tới cùng chơi, party continuation và report rate đạt ngưỡng; shard không cần mega-server.

## Phase 3 — Farming + meta economy vertical slice (8–12 tuần)

**Câu hỏi:** nông trại có tạo thói quen quay lại mà không biến thành việc nhà hoặc pay-to-win không?

- 8–12 ô, 6–8 cây Việt Nam, 2 vật nuôi;
- order board/chợ nhỏ, inventory/currency/Cloud Save/Cloud Code;
- thăm farm, giúp đỡ và Hái Ké giới hạn server-side;
- home một phòng, cosmetic thử nghiệm;
- economy source/sink dashboard và migration test.

## Phase 4 — Fishing + Bài Hóng + activity economy (8–12 tuần)

- fishing: 1–3 biome, onboarding/fail-soft, mastery, Fishdex, social fishing;
- Bài Hóng 2–4 người theo [vertical slice](../features/card-game/bai-hong-vertical-slice.md), server-authoritative, không cược tiền thật/soft currency chuyển đổi;
- reward budget phụ trợ; nông trại/câu cá/Bài Hóng/combat là các trụ cột, minigame social không thành faucet chính;
- [Lô Tô Hội Làng](../features/social-activities/lo-to-hoi-lang.md) chỉ là rotation candidate `Exploring`, không là phase/soft-launch commitment: phải pass deterministic-minigame proof trước, zero-reward fun test, legal/store/age-rating và [ADR-0014](../adr/ADR-0014-no-stake-chance-based-social-activities.md) chance-neutral economy gate;
- thử content mùa đầu và collection hiếm.

## Phase 5 — Soft launch có kiểm soát

- ranked dedicated server, MMR/season, 4 nhân vật/2 stage;
- 12–24 ô farm, 12 cây, 4 vật nuôi;
- community hoàn chỉnh tối thiểu, fishing/Bài Hóng đủ sâu theo gate;
- store cosmetic tối thiểu, không bán sức mạnh;
- rollout region/cohort, dashboard cost/retention/safety và kill switch.

## Cách quản lý feedback công khai

Mỗi feedback được gắn:

- vấn đề người chơi gặp, không chỉ giải pháp họ đề nghị;
- segment/thiết bị/latency/context;
- tần suất và mức ảnh hưởng;
- thuộc phase hiện tại hay backlog;
- metric/playtest để kiểm chứng.

Public roadmap chỉ dùng ba mức: `Now`, `Next`, `Exploring`. Không hứa ngày cho `Exploring`.

## Cổng cắt scope

Nếu Phase 1 combat chưa vui: không mở social/farm để “thêm content”.  
Nếu online chưa mượt: giữ local/training và tiếp tục spike; không cấp ranked reward.  
Nếu social safety chưa đủ: chỉ chat preset/party, không mở Zone free text hoặc Kênh Làng/Loa Làng.  
Nếu economy chưa audit được: không mở trading hoặc reward có giá trị cao.
