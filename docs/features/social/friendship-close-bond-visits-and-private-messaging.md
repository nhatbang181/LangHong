# Bạn bè, Tri Kỷ, lời mời thăm nhà và nhắn riêng

**Owner:** SocialPartyShard; IdentityProfile sở hữu profile; Moderation sở hữu safety action/evidence  
**Trạng thái:** Review — staged social contract, chưa implement  
**Phase:** Phase 2 friends/DM/invite; Tri Kỷ và shared-memory expansion sau safety/retention gate  
**Module:** SocialPartyShard, Moderation, IdentityProfile  
**ADR liên quan:** [ADR-0008](../../adr/ADR-0008-playfab-managed-meta-backend.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0012](../../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)  
**Canonical owner cho:** social relationship lifecycle, friend request/unfriend/block, Tri Kỷ, invite/visit policy, private-message boundary  
**Last reviewed:** 2026-08-13

End-to-end information architecture, action priority, ≤2-action goal, ReturnContext và notification/error grammar thuộc [Social–Home UX orchestration](social-home-ux-orchestration.md); spec này sở hữu relationship/policy/authority.

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần cho người chơi đi từ “vừa gặp một người vui” tới “chơi lại, ghé nhà và tạo kỷ niệm” mà không biến social thành spam, theo dõi vị trí hoặc áp lực quan hệ. Slice đầu thành công khi:

- kết bạn từ recent player/profile/radial rõ và có consent;
- bạn bè online rủ nhau vào activity/nhà trong tối đa hai thao tác;
- unfriend/block/DND luôn tìm được và có hiệu lực ngay;
- DM không mở cửa cho người lạ quấy rối;
- Tri Kỷ tạo biểu đạt và nhiệm vụ chung, không tạo power, paywall hoặc hình phạt khi hủy.

## 2. Non-goals

- Không mega world-chat firehose, public voice chat, dating/marriage, player trading hoặc location sharing ngoài game ở launch; bounded Kênh Làng/Loa Làng thuộc chat spec và rollout riêng.
- Không cho người lạ DM theo mặc định; không dùng số điện thoại/email để tìm người.
- Không streak bắt đăng nhập, quà IAP tăng “độ thân”, leaderboard tình bạn hoặc reward độc quyền ảnh hưởng gameplay.
- Không cấm block/unfriend vì đang là Tri Kỷ; safety luôn thắng relationship fantasy.
- Không xóa mọi kỷ niệm cá nhân khi hủy quan hệ; shared capability đóng, mỗi bên giữ bản kỷ niệm mình đã sở hữu theo content policy.
- Không implement full graph/DM trong Phase 0; chỉ giữ typed contract seam.

### 2.1 Bản đồ social capability — tránh bỏ sót

| Nhóm | Capability target | Owner/spec | Thứ tự rollout |
|---|---|---|---|
| Identity | profile, avatar/cosmetic, intro preset, favorite/private nickname | IdentityProfile | Phase 2 |
| Discovery | nearby/recent players, shared-activity context, safe profile lookup | SocialPartyShard | Phase 2 |
| Relationship | request/accept/decline/expire, Friends, unfriend, favorite | spec này | Phase 2 |
| Safety | mute, block/unblock, report, DND/Busy/Invisible, parental/privacy | Moderation + spec này | trước public chat |
| Presence | online/zone category/joinable, không exact coordinate | SocialPartyShard | Phase 2 |
| Party | create/invite/join/leave/leader/ready/follow/reconnect | SocialPartyShard | Phase 2 |
| Co-location | Đến bên bạn, rally point, reservation, return context | spec này + ADR-0012 | Phase 2 |
| Chat | Zone/Party/Room/DM/System, Kênh Làng/Loa Làng staged | [chat spec](chat-and-emotes.md) | Phase 2 → gated |
| Expression | quick ping, emote wheel, paired consent, prop/audio mute | chat/emote spec | Phase 2 |
| Home social | invite, visit, offline snapshot, Mở Cửa Nhà, visitor role | [Housing spec](../housing/personal-home-and-interactive-furniture.md) | Phase 2 seam → Phase 3 |
| Close bond | Tri Kỷ mutual, paired pose, shared memory/quest, end safely | spec này | sau safety gate |
| Companion social | pet profile, xin vuốt, photo pose, privacy | [Companions spec](../companions/egg-hatching-and-following-pet.md) | Phase 3 gated |
| Community later | Crew, crew chat/room/quest, scheduled home event | separate future spec | sau soft-launch data |

Exact implementation status vẫn thuộc [CURRENT](../../status/CURRENT.md). Capability nằm trong bảng không đồng nghĩa đã code/ship.

## 3. Player flow

### 3.1 Kết bạn và hủy kết bạn

`Gặp gần đây/Chạm avatar/Profile → Kết bạn → người nhận Accept/Decline/Ignore → Friends`.

- Request card nêu nguồn gặp (`same shard/activity/invite code`) nhưng không lộ tọa độ.
- Decline không gửi thông báo gây áp lực; Ignore/auto-expire không cho requester phân biệt chi tiết.
- `Profile → Quản lý → Hủy kết bạn` cần xác nhận ngắn, đóng friend-only presence/DM/invite nhưng không tự block.
- `Block` luôn là hành động riêng, khả dụng từ profile, message và recent player.

### 3.2 Rủ chơi, đến bên bạn và về nhà

`Friends/Profile → Rủ chơi/Mời về nhà/Đến bên bạn → typed offer → Accept → JoinGrant/reservation → cổng/điểm tập kết`.

- Offer ghi activity/home, thời lượng dự kiến, join policy, số chỗ và thời điểm hết hạn.
- Không kéo người chơi bất ngờ; Follow Party là opt-in từng lần hoặc setting rõ ràng.
- **Mời về nhà** vào HomeGate, không tọa độ trong phòng. **Thăm nhà** khi chủ vắng chỉ mở snapshot được publish theo Housing spec.
- Invite group fan-out có cap/rate limit; không có “mời toàn bộ friend list” ở launch.

### 3.3 Nhắn riêng

`Friends → Chọn bạn → Nhắn riêng → conversation drawer → send/reply/report/block`.

- Phase 2 chỉ friend-to-friend, hai bên bật DM và đang online; message đi qua moderation/rate limit trước delivery.
- Offline inbox/“Thư Hàng Xóm” là phase sau: retention, parental control, unread budget và moderation cost phải qua gate. Có thể dùng preset postcard/sticker trước free text.
- Unfriend đóng quyền gửi mới. Lịch sử hiển thị/retention theo privacy policy; block ẩn conversation và ngăn delivery ngay.

### 3.4 Kết Tri Kỷ

`Friend profile → Mời kết Tri Kỷ → người kia xem quyền lợi/không có power/điều kiện hủy → Accept → CloseBondActive`.

Tri Kỷ là quan hệ đồng thuận, trung tính giới tính và không bắt buộc lãng mạn. Giá trị gồm paired pose/emote, khung hồ sơ, một góc trang trí đôi, shared quest/memory album và ưu tiên co-location; không buff tiền, combat, loot hoặc slot queue.

`Quản lý Tri Kỷ → Hủy` có hiệu lực ngay. Re-invite cooldown chỉ chống spam, là config và không ngăn block. Shared quest dừng nhận contribution; reward đã nhận không bị thu hồi.

## 4. Rule và edge case

### 4.1 Relationship model

Friend request là directed state; friendship/Tri Kỷ là mutual relation; block là safety edge có precedence cao nhất.

```text
None -> RequestPending -> Friends -> CloseBondPending -> CloseBondActive
  ^          |             |               |                 |
  +----------+-------------+---------------+-----------------+  Unfriend/Cancel

Any state --Block--> BlockedForActor (mọi bề mặt thực thi policy đối xứng)
```

Không dùng một enum duy nhất để ép block, mute, favorite, privacy override và relationship vào cùng aggregate. `Mute` là local/account preference; `Block` là enforced safety state; `Favorite` là private organization; `Tri Kỷ` là mutual product relation.

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Request trùng/cross-request | idempotent; cross-request có thể thành mutual accept flow rõ | một card, không duplicate |
| Request bị decline/expire | không cho spam resend trong cooldown config | trạng thái chung “chưa thể gửi” |
| Unfriend khi đang party/home | không kick khỏi party hiện tại nếu không block; quyền friend-only mới bị đóng | toast cập nhật quyền |
| Block khi cùng party/home | remove/kick an toàn, invalidate invite/reservation/presence/DM cả hai chiều | về safe zone; không nêu chi tiết nhạy cảm |
| Invisible/DND | ẩn joinable/presence chi tiết; DND từ chối hoặc gom invite | badge/auto-response preset |
| DM đến khi vừa unfriend/block | server policy tại delivery, không dựa cache cũ | message không gửi, typed reason an toàn |
| Tri Kỷ request bị từ chối | không công khai, cooldown chống lặp | requester chỉ thấy request kết thúc |
| Một bên hủy Tri Kỷ | đóng paired capability/shared quest ngay; giữ personal memories/reward | màn xác nhận trung tính |
| Account delete/ban | tombstone relation/read model, revoke sessions; retention theo policy | generic unavailable state |

### 4.2 Privacy defaults

| Bề mặt | Mặc định launch | Tùy chọn sau gate |
|---|---|---|
| friend request | recent/same-session/profile với rate limit | invite code/account search an toàn |
| presence | Friends: online + zone category, không tọa độ | Busy/DND/Invisible |
| DM | Friends + mutual opt-in + online | offline inbox sau safety gate |
| Đến bên bạn | Friends/Party + target joinable | allowlist riêng |
| thăm nhà live | Invite/Friends theo owner policy | public Mở Cửa Nhà |
| nhà offline | Private mặc định | Friends/Showcase opt-in |
| paired emote | mỗi lần tác động avatar cần accept | remembered consent chỉ với loại an toàn |

## 5. Authority và trust boundary

- Client gửi intent: friend request/respond/cancel, unfriend, block/unblock, privacy, invite/respond, DM send, Tri Kỷ request/respond/end.
- Backend xác minh: authenticated actor, target existence, current relationship revision, block/privacy/parental policy, shared-session evidence nếu cần, rate limit và idempotency.
- Backend quyết định: relation edge, allowed capabilities, delivery eligibility, presence projection, invite/join grant và moderation action.
- Realtime server quyết định: session membership, safe spawn/kick, paired interaction handshake và activity/home capacity.
- Client được predict: optimistic button disable, typing composition local và cosmetic anticipation sau consent pending.
- Không tin từ client: friend/close-bond state, target online/location, message moderation result, invite capacity, visit permission hoặc shared quest progress.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| relation pair, revision, friendship state | SocialPartyShard | meta persistence | schema/tombstone migration | không |
| directed request/expiry/source | SocialPartyShard | meta persistence | state/version | expiry/rate có |
| block edge + safety audit ref | Moderation/Social | safety store | retention policy | không |
| favorite/nickname/mute | IdentityProfile/account pref | private profile | per-owner migration | có |
| Tri Kỷ state/shared-memory ID | SocialPartyShard | meta persistence | explicit end/migration | limit/cooldown có |
| privacy/presence preference | IdentityProfile/Social | versioned preference | policy version/default migration | có |
| invite/JoinGrant/reservation | SocialPartyShard | ephemeral session store | protocol version/TTL | có |
| DM envelope/channel/evidence ref | Moderation/Social | delivery/retention store | message protocol + retention | có |
| display/system text | Localization | String Table | locale version | có |

Không lưu exact world coordinate trong social relationship/presence. Stable player ID không được hiển thị như secret hoặc dùng làm auth token.

## 7. Module/API/event

- Command: `SendFriendRequest`, `RespondFriendRequest`, `RemoveFriend`, `BlockPlayer`, `UnblockPlayer`, `UpdateSocialPrivacy`, `RequestCloseBond`, `RespondCloseBond`, `EndCloseBond`, `SendDirectMessage`, `CreateSocialInvite`, `RespondSocialInvite`.
- Query/read model: `FriendList`, `RecentPlayers`, `RelationshipCapabilities`, `PresenceActivity`, `ConversationSummary`, `JoinableHomeSummary`.
- Event: `FriendshipCreatedV1`, `FriendshipRemovedV1`, `PlayerBlockedV1`, `CloseBondStartedV1`, `CloseBondEndedV1`, `SocialInviteAcceptedV1`, `HomeVisitCompletedV1`, `DirectMessageModeratedV1`.
- Party/Housing/World/LiveOpsProgression chỉ consume public contract/event; không đọc relation table.
- Moderation adapter trả allow/transform/deny + evidence reference; provider không lọt vào Domain.

## 8. UI/UX

- Dùng chung capability-driven `PlayerActionSheet`, invite card, ReturnContext và async-action grammar trong [Social–Home UX orchestration](social-home-ux-orchestration.md); UI không tự suy luận quyền từ nhãn “Friend/Tri Kỷ”.
- Editor-authored screens/prefabs: Friends/Recent, relationship profile sheet, request card, privacy matrix, invite card, DM drawer, report/block flow, Tri Kỷ consent/end flow.
- Một action surface nhất quán từ radial/profile/message; Block/Report không bị giấu sau nhiều menu.
- Không dùng dark pattern: decline không đỏ/nhục, hủy Tri Kỷ không đòi phí, không countdown “mất streak”, không mua quà để tăng điểm quan hệ.
- Tri Kỷ copy phải trung tính và Việt hóa theo map/NPC voice guide; tránh mặc định tình yêu/giới tính hoặc trêu người chơi khi từ chối.
- Unread được gom theo conversation; DND/safe idle khi bàn phím mở; text scale, Unicode tiếng Việt, screen reader label và reduced motion.
- Friend card/DM header/player sheet phải đưa primary action phù hợp context lên ngay; Block/Report/Hủy quan hệ luôn tới được trong tối đa hai thao tác.

## 9. Online, failure và reconnect

- Mọi mutation có idempotency + expected revision. Retry chỉ operation idempotent, bounded timeout.
- Presence là projection có TTL; unavailable không đồng nghĩa offline chính xác. Client không poll friend list vô hạn.
- Invite/JoinGrant có TTL, single-use, audience/target bind và server endpoint được ký; accept cũ không vượt privacy mới.
- DM policy được kiểm lại tại send và delivery. Evidence/retention tối thiểu theo policy; block invalidates queued delivery.
- Reconnect không tự kéo người chơi theo friend/leader nếu họ chưa opt-in; party/home session dùng reservation/grace riêng.
- Abuse: per-actor/per-target rate, duplicate content throttle, link block, report context, spam graph detection và kill switch theo channel.

## 10. Telemetry và chi phí

- Câu hỏi: người chơi có gặp lại người hợp gu, chơi chung và giữ quan hệ an toàn không?
- Funnel: seen → radial/profile → friend request → accepted → invite → accepted → activity/home started → repeat within seven days.
- Metric: request accept/decline/expire, unfriend/block/report, invite reason failure, friend co-location, DM opt-in/active/unread/report, Tri Kỷ consent/end, shared quest/interaction và safety action latency.
- Cost driver: presence fan-out/read, relation writes/index, invite routing, message moderation/storage/egress, evidence retention và support review.
- Cost control: coalesced presence, delta subscription theo friend subset, online friend-only DM first, bounded retention, preset postcard before offline free text, no mega global chat fan-out và no exact-location stream.
- Guardrail: growth metric không được tối ưu bằng spam requests/invites; block/report tăng phải dừng rollout trước khi tăng reach.

## 11. Test và acceptance criteria

- [ ] Relationship state/property test phủ duplicate/cross request, stale revision, unfriend, block precedence và unblock không tự kết bạn lại.
- [ ] Block áp dụng đối xứng cho DM/invite/presence/matchmaking/teleport/home/farm/paired emote trong cùng policy test suite.
- [ ] Invite token target-bound/single-use/expired/full/private/DND và replay attack bị từ chối.
- [ ] DM friend-only/mutual setting, moderation, rate, unfriend/block race và retention deletion pass.
- [ ] Tri Kỷ cần mutual consent, không power, hủy ngay được, block luôn được và reward không rollback/duplicate.
- [ ] 20/80/150 ms + jitter/loss test cho paired interaction/invite/session transition khi bắt đầu online slice.
- [ ] UX test chứng minh Block/Report/Unfriend/Privacy tìm được nhanh và decline không gây áp lực.
- [ ] Cost test presence/message fan-out trước offline DM hoặc public Mở Cửa Nhà.

Runtime/backend/UI/provider evidence hiện `PENDING USER-RUN/CI`; spec chưa làm feature thành Shipped.

## 12. Rollout

1. Dev local fake profiles + deterministic policy tests; không free text.
2. Internal Friends/Recent, block/privacy và typed invites.
3. Creator alpha party/room chat + online friend DM, direct home invite; strict cohort/rate/evidence.
4. Phase 2 Friends/party/DM/Đến bên bạn; Tri Kỷ chỉ internal flag.
5. Sau safety/retention proof: Tri Kỷ + shared quest/memory, preset offline postcards.
6. Sau moderation/cost proof: offline free-text inbox, public Mở Cửa Nhà/Showcase; không mặc định bật.

Kill switch độc lập cho friend request, DM, invite, teleport, offline inbox, Tri Kỷ contribution và public discovery.

## 13. Docs phải cập nhật khi merge

- [x] GDD, social research, Housing spec, ADR-0012, architecture/plan/index/CURRENT/changelog
- [ ] SocialPartyShard/Moderation/IdentityProfile README và protocol schema khi implement
- [ ] Privacy/retention/moderation runbook trước creator alpha
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set
