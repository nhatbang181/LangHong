# Chat đa kênh, Loa Làng và emote social

**Owner:** SocialPartyShard + Moderation; InventoryEconomy sở hữu vật phẩm Loa nếu có  
**Trạng thái:** Accepted — Phase 0 contract/policy foundation; production channels chưa implement  
**Phase:** Phase 0 boundary; Phase 2 Zone/Party/Room/online Friend DM; World/Loa sau safety–cost gate  
**Module:** SocialPartyShard, Moderation  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0008](../../adr/ADR-0008-playfab-managed-meta-backend.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0012](../../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)  
**Canonical owner cho:** channel taxonomy, chat/emote intent, membership/audience, moderation/delivery/history, World cohort và Loa Làng rules  
**Last reviewed:** 2026-08-13

Relationship lifecycle, friend-only DM eligibility, invite/visit và Tri Kỷ thuộc [social relationship spec](friendship-close-bond-visits-and-private-messaging.md). Information architecture, feedback/error/notification và deep-link từ DM sang activity/home thuộc [Social–Home UX orchestration](social-home-ux-orchestration.md).
Delivery status/task order và các flavor hook `EXPLORING` được gom tại [backlog CHƯA LÀM](../../product/social-home-companion-not-implemented-backlog.md); file đó không thay channel rule trong spec này.

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần nhiều lớp trò chuyện để người chơi thấy thế giới sống, tìm người chơi cùng và giữ liên lạc, nhưng một “world chat” bắn mọi message tới mọi client sẽ nhanh chóng thành spam, độc hại và tốn fan-out/moderation. Hệ thống cần:

- chat đúng context: cùng khu, party, phòng hoạt động, bạn bè riêng;
- một Kênh Làng rộng hơn shard để tuyển party, hỏi đáp và hóng sự kiện;
- một cơ chế **Loa Làng** nổi bật nhưng không biến tiền thành quyền làm phiền;
- emote/quick ping cho người không muốn gõ;
- block/mute/report, privacy, history và delivery semantics nhất quán;
- rollout từng kênh độc lập, đo safety/cost trước khi tăng reach.

North-star không phải message/DAU tối đa mà là **message → positive response/invite/activity started**, với guardrail spam, mute/block/report, unread overload và moderation latency.

## 2. Trạng thái implementation hiện tại

Đã có trong code Phase 0:

- `SocialChannelKind`: `Zone`, `Party`, `Room`, `FriendDirect`, `System`;
- `SendChatIntentV1`, `ChatMessageV1`, emote intent/event và typed ID;
- Unicode NFC/trim/length/control-character policy;
- Application handler theo flow authorization → moderation → authoritative ID/time → idempotent delivery;
- Editor/Development-only local gateway và EditMode test source.

Chưa có:

- prefab/UI chat, keyboard/safe-area/accessibility;
- identity/session membership thật, friend/block/privacy/rate/reputation policy;
- online transport, pub/sub, persistence/history/cursor/unread;
- moderation provider/operations, evidence/report/appeal/retention;
- production Zone/Party/Room/DM delivery;
- `WorldCohort`/`WorldBroadcast` contract, Kênh Làng hoặc Loa Làng inventory transaction.

Vì vậy không được mô tả chat là “đã implement”; hiện chỉ là bounded foundation. Unity/runtime/network/backend evidence là `PENDING USER-RUN/CI`.

## 3. Non-goals

- Không có một mega-feed thật sự gửi toàn bộ message tới mọi người chơi toàn cầu.
- Không public voice chat, gửi ảnh/video/file, link clickable hoặc giao dịch qua chat ở launch.
- Không stranger DM mặc định; không offline free-text inbox trước privacy/retention/moderation gate.
- Không cho người chơi tự tạo channel public/free-text title ở launch.
- Không cho vật phẩm trả phí bỏ qua moderation, block, cooldown hoặc account-safety gate.
- Không lưu chat vô hạn; evidence/history/analytics có mục đích và retention riêng.
- Không dùng DGS Community làm source of truth cho cross-zone DM/World; DGS chỉ xuất membership/presence signal đáng tin.

## 4. Channel taxonomy

| Product channel | Contract direction | Audience authoritative | History/unread | Rollout |
|---|---|---|---|---|
| **Gần đây** | view filter của `Zone`, không phải channel mutation riêng | người trong interest area/cùng shard | ephemeral, không unread | Phase 2 |
| **Khu Hiện Tại** | `Zone` | member cùng `ZoneShardId`; bubble chỉ hiện theo interest distance | short window/cursor; reset khi rời khu | Phase 2 |
| **Party** | `Party` | current party membership xuyên zone | bounded history + unread | Phase 2 |
| **Phòng** | `Room` | current activity/home/private-room membership | bounded theo session; kết thúc/archive policy | Phase 2 |
| **Bạn bè 1:1** | `FriendDirect` | đúng pair, Friends + mutual DM setting + block/privacy | online first; offline inbox later | Phase 2 staged |
| **Kênh Làng** | future `WorldCohort` | cohort theo build/region/language/safety/capacity; không toàn cầu thật | small rolling feed, no full archive client | sau creator safety gate |
| **Loa Làng** | future `WorldBroadcast` | một hoặc vài World cohort được server chọn | highlighted card + short rolling history | sau World proof |
| **Hệ thống** | `System` read-only | server/operations/typed event | bounded by category | theo feature |

### 4.1 Kênh Khu Hiện Tại

- Người gửi phải là member của đúng community/home/activity shard tại thời điểm accept.
- `Gần đây` chỉ lọc presentation theo interest cell/distance; không tin client cung cấp recipient list hoặc tọa độ.
- Khi rời shard, player mất quyền gửi/nhận history mới; composer draft có thể giữ nhưng channel disabled rõ.
- Khu đông áp dụng slow mode/adaptive sampling bằng config; không tăng reach bằng cách spam bubble.

### 4.2 Kênh Làng — world feel có bounded fan-out

Kênh Làng tạo cảm giác trò chuyện rộng hơn khu hiện tại nhưng được partition theo:

`environment/build compatibility → moderation/safety cohort → language → region/latency → capacity/topic window`.

- Người chơi không chọn “server chat 1/2/3”; UI chỉ thấy `Kênh Làng` và có thể đổi topic preset như `Tìm nhóm`, `Hỏi đáp`, `Hội chợ` khi rollout cho phép.
- Sender publish một lần vào cohort; service fan-out qua cursor/delta, không N direct push đến toàn bộ MAU.
- Chỉ giữ rolling window nhỏ; reconnect fetch từ cursor theo retention policy, không tải lịch sử vô hạn.
- Mỗi message phải qua account eligibility, channel slow mode, duplicate/spam/link filter, moderation và block projection trước delivery.
- Kênh Làng có thể read-only trong sự kiện hoặc khi moderation queue quá tải; kill switch không ảnh hưởng Party/DM.

### 4.3 Loa Làng — broadcast nổi bật nhưng không pay-to-annoy

**Loa Làng** là typed broadcast intent, không phải style flag do client gửi.

- Entry point: composer `Dùng Loa` hoặc activity/recruitment card; preview chính xác cohort/topic, thời lượng highlight và cooldown.
- Mục đích launch: tuyển party, mở cửa nhà/sự kiện cộng đồng, rao hội chợ bằng preset category; không mua bán tài khoản/vật phẩm người chơi.
- Server kiểm `BroadcastEligibility`: account standing/age gate theo policy, verified channel membership, block/privacy, per-actor/per-cohort cooldown, outstanding broadcast và inventory entitlement.
- Nội dung qua moderation nghiêm hơn Kênh Làng; link, contact info, repeated ad, impersonation, hate/sexual/personal data bị deny/quarantine.
- Nếu dùng vật phẩm `Loa Làng`, Economy chỉ consume bằng transaction idempotent **sau moderation allow và broadcast reservation thành công**. Reject/timeout trước commit không mất Loa; delivery retry không consume lần hai.
- Loa có đường kiếm bằng chơi/sự kiện và cap sở hữu/gửi; premium có thể bán cosmetic skin/animation của card, không bán quyền bypass cooldown/reach/safety.
- Mỗi client chỉ có một broadcast card active theo priority; card mới xếp hàng/coalesce. Người nhận có Mute Loa/ẩn topic/report; Block loại sender khỏi future projection.
- Không reward dựa trên số broadcast/like để tránh bot và popularity pressure.

## 5. Player flow

### 5.1 Send/receive chung

`Mở drawer → chọn tab/channel → nhập hoặc quick ping → Send → LocalAcknowledged → Pending moderation/delivery → Sent/Rejected/Retry`.

Server flow:

`Authenticate → Resolve canonical channel descriptor → Membership/privacy/block → Rate/reputation/entitlement → Normalize → Moderate → Reserve audience/order → Persist evidence/history policy → Deliver → Receipt`.

Không lấy `ChannelKind`, sender display name, audience hoặc timestamp từ client làm truth. Contract production phải resolve `ChannelId → canonical kind/audience/policyVersion`; code V1 hiện còn client mang `ChannelKind`, nên cần V2/migration trước online rollout.

### 5.2 DM

`Friends/Profile/DM deep link → conversation → Send → friend/privacy/block recheck → moderation → delivery`.

- Phase 2 online friend-only; target offline trả state rõ và có thể dùng preset postcard khi feature bật.
- Offline free-text inbox chỉ sau retention/unread/parental/support-cost gate.
- Unfriend đóng quyền gửi mới; block ẩn/suppress ngay và invalidate queued delivery.

### 5.3 Report/mute/block

Message long-press/action → `Reply / Copy nếu policy cho phép / Mute / Block / Report`.

- Report gửi message ID + bounded context/evidence reference, không để client sửa nội dung evidence.
- Mute là preference cá nhân theo channel/sender/topic; Block là enforced relationship safety state.
- Block/Report đạt trong tối đa hai action theo UX contract.

## 6. Rule và edge case

| Tình huống | Rule | UX |
|---|---|---|
| Text rỗng/invalid/quá dài | NFC, trim, code-unit/grapheme policy theo channel version | inline error, giữ draft |
| Client giả `WorldBroadcast` trên Zone ID | canonical descriptor mismatch → reject/protocol telemetry | refresh channel, không gửi |
| Duplicate retry | idempotency trả canonical receipt, không delivery/consume hai lần | một message/card |
| User rời zone khi pending | membership recheck tại commit; reject typed stale membership | giữ draft, chuyển tab phù hợp |
| DM vừa unfriend/block | delivery-time policy thắng cache | generic unavailable, không leak block |
| World quá tải | adaptive slow/read-only mode; no silent drop accepted message | banner + countdown/retry |
| Moderation timeout | fail closed với World/Loa; configurable quarantine với private channel | pending/retry, không public echo |
| Broadcast reject | không consume entitlement; audit rejection | reason an toàn + edit draft |
| Broadcast reserve rồi client disconnect | server hoàn tất hoặc rollback transaction theo state; receipt query được | trạng thái trong Outbox |
| Recipient mute/block | loại tại projection/delivery, không báo sender | không xuất hiện |
| Reorder cross-channel | ordering chỉ đảm bảo theo channel partition; UI không trộn theo client time | tab có cursor riêng |
| Protocol/catalog mismatch | deny mutation, refresh config | update/retry state |

## 7. Authority và trust boundary

- Client gửi: authenticated intent reference, channel ID, text/emote/broadcast request, idempotency key, sequence và UX correlation.
- Social service/DGS signal xác minh: canonical channel kind, membership, presence/session, relationship/privacy/block, rate/reputation/entitlement.
- Moderation quyết định: allow/transform/quarantine/deny + evidence reference theo policy; transform phải hiển thị rõ nếu được dùng.
- Delivery service quyết định: accepted message ID/time/order, cohort/recipient projection, cursor/history và receipt.
- InventoryEconomy quyết định: Loa ownership/reservation/consume/refund qua ledger; Social không sửa inventory trực tiếp.
- Client được predict: button feedback, local draft, emote anticipation cosmetic; không public echo hoặc tự consume Loa.
- Không tin từ client: sender identity/display, channel kind/audience, friend/member status, moderation, accepted time/order, Loa balance hoặc recipient count.

## 8. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| channel/message/actor IDs | Contracts | typed protocol | V1→V2 compatibility; no ID reuse | không |
| canonical channel descriptor | SocialPartyShard | server directory/session | descriptor/policy version | có |
| max grapheme/code units, line break | Chat policy | channel ruleset | version pin | có |
| cooldown/burst/slow mode/duplicate window | Social policy | remote config | policy version | có |
| membership/privacy/block | Social/Moderation | trusted read model | revision/TTL | không live truth |
| World cohort/topic/capacity | Social directory | versioned routing config | cohort algorithm version | có |
| broadcast eligibility/highlight/queue | Social/Moderation | versioned ruleset | policy version | có |
| Loa item/ledger transaction | InventoryEconomy | catalog/ledger | economy version/idempotency | có |
| history/cursor/unread/retention | Social/Operations | storage policy | schema/retention migration | có |
| evidence/report/action | Moderation | evidence store | policy/retention | có |
| text/error/topic/preset | Localization | String Table | locale version | có |
| emote catalog/presentation | Content/Presentation | ruleset + Addressables | catalog/release version | có |

Không hard-code limit, cooldown, retention, cohort size, price, item ID, endpoint hoặc text.

## 9. Module/API/event

### Foundation hiện có

- `SendChatMessageHandler`, `SendEmoteHandler`, `ChatPolicy`, `ISocialAuthorizationPort`, `IChatModerationPort`, `ISocialEventDeliveryPort`.
- `SendChatIntentV1`/`ChatMessageV1`; local gateway chỉ development.

### Production contract cần bổ sung

- Query: `GetChannelDirectory`, `GetChannelCursorWindow`, `GetConversationSummaries`, `GetBroadcastEligibility`.
- Command: `SendChatMessageV2`, `SendWorldBroadcastV1`, `AcknowledgeChannelCursor`, `MuteChannel`, `ReportMessage`.
- Port: canonical channel resolver/membership, rate/reputation, history/cursor, broadcast reservation và Economy entitlement transaction.
- Event: `ChatMessageAcceptedV2`, `ChatMessageModeratedV1`, `WorldBroadcastCommittedV1`, `WorldBroadcastCancelledV1`, `ChatReportCreatedV1`.
- Protocol V2 bỏ niềm tin vào client-supplied `ChannelKind`; V1 chỉ development/backward adapter và bị feature flag khỏi World/Loa.
- Zone membership đến từ Community server/session directory; Party/DM/World delivery nằm ngoài scene/Presentation.

## 10. UI/UX

- Editor-authored: collapsed feed, drawer/tab, composer, quick ping, message bubble/item, invite/broadcast card, unread badge, pending/error/retry, report sheet, emote wheel.
- Tab mặc định theo context: Zone ở public shard, Party khi party có activity, Room trong private session, DM khi deep link; World không cướp focus.
- Collapsed feed chỉ 2–3 dòng theo priority; World/Loa không đẩy Party/DM critical khỏi màn.
- `Gần đây`/`Khu Hiện Tại` phân biệt rõ bằng label/filter; bubble trên đầu chỉ message trong interest range.
- Loa Làng là một card có sender/topic/time/report/mute; không fullscreen, không âm thanh bắt buộc, reduced motion và mute riêng.
- Khi bàn phím mở avatar safe idle, UI không che control; giữ draft theo channel/ReturnContext.
- Humor Việt ở flavor line, còn moderation/retry/cooldown/consume CTA phải chính xác theo localization guide.

## 11. Online, failure và reconnect

- At-least-once ingress + idempotent accept/delivery; channel ordering theo server sequence/cursor.
- Reconnect fetch bounded window từ last acknowledged cursor; gap/expired cursor trả snapshot window, không đoán message.
- Presence/membership/cache có TTL nhưng mutation revalidate; block invalidates queued projection nhanh.
- World partition/cohort có version và sticky TTL; chuyển cohort không merge history tùy tiện.
- Broadcast dùng saga/transaction state `Draft → Moderating → Reserved → EntitlementCommitted → Published` hoặc compensating rollback; no double spend.
- Rate limit per actor/channel/target/device/IP-risk signal; World/Loa stricter và có global/cohort circuit breaker.
- Provider outage: Party/DM/World flags tách riêng; System safety notice vẫn có fallback nếu architecture cho phép.

## 12. Telemetry và chi phí

- Product: message → reply/emote/invite/activity, healthy conversation pair, party formation, World topic usefulness.
- Safety: reject/quarantine, duplicate/spam/link, mute/block/report, repeat offender, moderation queue/SLA và appeal outcome.
- UX: delivery p50/p95, pending/retry, unread overload, tab mute, World/Loa dismiss và broadcast conversion.
- Cost: moderation request, pub/sub operations, recipient fan-out, cursor/history/evidence storage, egress, support review và Loa ledger mutation.
- Cost control: cohort partition, delta/cursor, bounded history, adaptive slow mode, online DM first, preset topics, no attachments/voice/world-global firehose.
- Dashboard tách bytes/message và cost/accepted message theo Zone/Party/DM/World/Loa; kill channel nếu safety cost hoặc report rate vượt gate.

## 13. Test và acceptance criteria

- [x] Pure foundation source cho normalization, system-channel read-only, authorization/moderation order, idempotent local receipt và invalid emote.
- [ ] V2 canonical descriptor test: client không thể đổi kind/audience bằng payload; V1 không gửi World/Loa.
- [ ] Membership/privacy/block race test cho Zone/Party/Room/DM; block policy đối xứng.
- [ ] History/cursor/reconnect/gap/ordering/duplicate test sống qua process restart.
- [ ] World partition/sticky cohort/slow-mode/circuit-breaker/load test và no-global-fan-out proof.
- [ ] Loa saga test: reject/timeout/retry/disconnect không mất hoặc double-consume entitlement.
- [ ] Moderation provider fail/timeout/quarantine/evidence/report/retention/appeal runbook pass.
- [ ] Prefab keyboard/safe-area/text scale/Unicode/reduced motion/mute/report QA.
- [ ] Network 20/80/150 ms, jitter/loss không duplicate/reorder UI sai; reconnect giữ draft/cursor.
- [ ] Creator cohort chứng minh World/Loa tạo party/visit nhiều hơn spam; report/mute và cost nằm trong threshold đã duyệt.

Production UI/backend/provider/load/network evidence hiện `PENDING USER-RUN/CI`.

## 14. Rollout

1. Phase 0 local preset/emote + typed Zone/Party/Room/FriendDirect/System foundation — hiện tại.
2. Internal Zone/Party/Room với fake/provider sandbox, no history long-term.
3. Creator alpha online friend DM + bounded history/report/evidence; no stranger/offline inbox.
4. Kênh Làng read-only event → preset topic → free-text percentage cohort khi moderation/cost pass.
5. Loa Làng internal earned entitlement → creator cohort → public percentage; premium chỉ cosmetic presentation.
6. Offline DM/postcard rồi mới cân nhắc offline free text; voice/attachment vẫn separate decision.

Kill switch theo từng channel/topic/free-text/broadcast/emote; rollback không xóa relationship hoặc message evidence đang trong retention.

## 15. Docs phải cập nhật khi merge

- [x] Social relationship/UX specs, GDD, architecture/plan/index/CURRENT/changelog
- [ ] Protocol V2/schema + module README khi code channel resolver/broadcast seam
- [ ] Provider/retention/moderation ADR/runbook trước creator alpha
- [ ] Economy catalog/ledger contract trước Loa entitlement implementation
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set
