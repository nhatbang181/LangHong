# Social–Home UX orchestration — nhanh, rõ và có cảm xúc

**Owner:** Product UX + Presentation; SocialPartyShard/Housing cung cấp capability projection  
**Trạng thái:** Review — UX contract, chưa implement  
**Phase:** Phase 2 social shell; Phase 3 home editor/visit; mở rộng theo gate  
**Module:** Presentation orchestration qua public contract của SocialPartyShard, Housing, World và Moderation  
**ADR liên quan:** [ADR-0004](../../adr/ADR-0004-prefab-authored-ui.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0012](../../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)  
**Canonical owner cho:** social/home information architecture, action hierarchy, interaction budget, feedback/error/notification grammar và end-to-end UX acceptance  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Friends, DM, invite, về nhà, thăm nhà, trang trí và furniture interaction có thể đúng kỹ thuật nhưng vẫn khó dùng nếu mỗi nơi có menu/action/state riêng. “UX level max” của Làng Hóng nghĩa là:

- người chơi luôn biết **mình đang ở đâu, ai đang ở cùng, làm gì được và bước tiếp theo là gì**;
- từ khi nhìn thấy một người/bạn tới khi gửi đúng lời mời không quá hai thao tác có chủ đích;
- thao tác local phản hồi ngay, thao tác server không giả thành công và luôn có trạng thái chờ/hủy/thử lại;
- lỗi không đẩy người chơi vào ngõ cụt; luôn giữ context/draft và đưa một CTA cứu luồng;
- safety action dễ tìm ngang với social action, không bị giấu;
- UI mang chất Việt vui, ấm và duyên nhưng câu đùa không che lý do hoặc hành động cần làm.

North-star: **thời gian từ ý định social/home tới hoạt động chung bắt đầu**, kèm guardrail report/block, cancel, error và notification fatigue.

## 2. Non-goals

- Không sở hữu friendship/privacy/layout/economy rule; các rule đó nằm ở [Social relationship spec](friendship-close-bond-visits-and-private-messaging.md) và [Housing spec](../housing/personal-home-and-interactive-furniture.md).
- Không biến mọi feature thành một màn hình “Điện thoại” khổng lồ hoặc một radial quá nhiều nút.
- Không dùng animation dài, confetti, red dot hoặc haptic để che latency hay ép engagement.
- Không runtime-build hierarchy/style; toàn bộ screen/sheet/card/prompt là prefab/scene author trong Editor.
- Không dùng text hài hước thay cho typed error, countdown, privacy state hoặc destructive confirmation.
- Không yêu cầu online/community để hoàn thành onboarding cốt lõi.

## 3. Information architecture và player flow

### 3.1 Ba entry point, một capability model

1. **Trong world:** chạm avatar → `Player Action Sheet` ngắn.
2. **Điện thoại Làng:** Friends/Recent/Inbox/Party/Home là các destination; deep link mở đúng tab/card, không về trang đầu.
3. **Context hiện tại:** Party tray, DM header, Home visitor tray và furniture prompt chỉ hiện action liên quan phiên đang chơi.

Tất cả đọc cùng `SocialActionCapabilities`/`HomeActionCapabilities` projection từ Application. Presentation không tự suy luận “đang là bạn chắc vào nhà được”. Mỗi action có:

`actionId`, `availability`, `reasonCode`, `primary/secondary/destructive`, `requiresConfirmation`, `targetContext`, `expiry`, `localizedLabelKey`.

### 3.2 Action hierarchy thích ứng

| Context | Primary | Secondary | Overflow/safety |
|---|---|---|---|
| Người lạ vừa gặp | Kết bạn hoặc Rủ chơi nếu allowed | Xem hồ sơ | Mute/Block/Report |
| Bạn online, joinable | Đến bên bạn hoặc Rủ chơi | Nhắn tin/Mời về nhà | Hủy kết bạn/Block/Report |
| Bạn đang ở cùng zone | Rủ chơi | Emote/Thăm nhà | Mute/Block/Report |
| Thành viên party | Sẵn sàng/Đi cùng | Nhắn/Mời về nhà | Rời party/Block/Report |
| Tri Kỷ | action theo context hiện tại, không mặc định “romance” | Album/Nhiệm vụ chung | Hủy Tri Kỷ/Block/Report |
| Khách trong nhà | Dùng đồ/Chụp ảnh | Xem chủ nhà/Rời nhà | Mute/Block/Report |

Chỉ một primary CTA. Action unavailable quan trọng vẫn có thể hiện disabled kèm lý do và CTA cứu luồng; action không liên quan bị ẩn để giảm tải.

### 3.3 Golden flows

#### Gặp người → chơi cùng

`Chạm avatar → Rủ chơi → chọn từ 3 recent/suggested activity card → Send → người kia Accept → reservation/loading → spawn tại rally point → activity`.

- Nếu activity hiện tại đủ rõ, bỏ bước chọn và gửi ngay typed invite.
- Sau activity: `Chơi lại` là primary; `Kết bạn`, `Đổi trò`, `Về cùng party` là secondary.

#### Friend list → đến bên bạn

`Điện thoại → Friends → friend card → Đến bên bạn → preview nơi đến/điều gì sẽ rời → Accept → transition`.

- Nếu không phải rời state quan trọng, confirmation được bỏ.
- Nếu target full/private/busy, sheet giữ nguyên và đề xuất `Rủ sang khu khác`, `Nhắn tin`, hoặc `Thử lại` phù hợp reason code.

#### Mời về nhà

`Player sheet/Friend card/DM header → Mời về nhà → send card → Accept → HomeGate`.

- Card hiển thị chủ nhà, `Ghé chơi/Mở Cửa Nhà`, số chỗ, trạng thái chủ online/offline và thời hạn.
- Không hỏi lại join policy đã biết hoặc bắt chọn nhà nếu chỉ có một home active.
- Host thấy visitor count/entry nhẹ; join/leave liên tiếp được gom, không phủ màn hình.

#### DM → hoạt động chung

`Conversation header/+ → Rủ chơi/Mời về nhà → typed invite inline → Accept → transition; conversation được giữ khi quay lại`.

Invite là card có trạng thái, không phải chuỗi text mơ hồ. Expired/declined/cancelled được cập nhật cùng card, không gửi thêm spam message.

#### Trang trí một phòng

`Home HUD → Chỉnh Nhà → palette gần nhất/đang sở hữu → kéo/tap đặt ghost → nudge/rotate → Undo/Redo → Xong → commit summary`.

- Tap món đã đặt mở mini inspector tại chỗ; drag là shortcut, không là cách duy nhất.
- Bottom palette giữ category/search/filter; auto-scroll/auto-pan có vùng chết và tốc độ theo config.
- Validity hiển thị bằng footprint + icon/text, không chỉ xanh/đỏ.
- `Xong` hiển thị summary món thêm/cất/xung đột; commit nền nếu an toàn nhưng không báo “Đã lưu” trước server receipt.
- Thoát khi có draft: `Lưu`, `Giữ bản nháp`, `Bỏ thay đổi`; mặc định không làm mất công.

#### Dùng furniture cùng nhau

`Tới vùng affordance → prompt động từ rõ → tap → approach/slot pending → animation/shared state → CTA tiếp theo hoặc exit`.

- Paired pose/interaction tác động avatar người khác gửi consent chip nhỏ, có timeout và decline im lặng.
- Slot bận hiển thị ngay trên object và gợi ý slot khác; không để avatar chạy tới rồi fail không lý do.
- Portal activity preview trò, thời lượng và số chỗ trước khi rời Home.

## 4. State, edge case và recovery UX

### 4.1 Async action grammar

Mọi mutation dùng cùng state presentation:

`Ready → LocalAcknowledged → PendingServer → Succeeded` hoặc `RecoverableError/Blocked/Cancelled`.

- `LocalAcknowledged`: button press, selection, ghost placement phản hồi trong frame; không hiển thị kết quả giả.
- `PendingServer`: spinner/skeleton chỉ tại vùng bị ảnh hưởng; CTA có `Hủy` nếu operation cho phép.
- `Succeeded`: chuyển state trực tiếp; toast chỉ khi kết quả không tự nhìn thấy.
- `RecoverableError`: giữ sheet/context/draft, giải thích và đưa một primary recovery CTA.
- `Blocked`: nói điều kiện hiện tại theo ngôn ngữ an toàn; không tiết lộ người khác đã block/invisible hay vị trí riêng tư.

| Tình huống | UX level max | Không được làm |
|---|---|---|
| Invite hết hạn | cập nhật card tại chỗ + `Mời lại` khi cooldown cho phép | toast mới chồng lên card cũ |
| Target full/private | lý do an toàn + đề xuất khu/hoạt động khác | “Error 403” hoặc silent fail |
| Transition lâu | progress theo bước `Giữ chỗ → Chuẩn bị nhà → Vào cổng`, cho cancel đúng lúc | spinner vô hạn |
| Reconnect | giữ destination/return context, nói đang khôi phục gì | spawn ngẫu nhiên không giải thích |
| Layout stale | giữ draft, highlight diff, chọn reload/reapply | xóa toàn bộ thay đổi |
| Asset thiếu | placeholder không chặn lối + retry content | xóa placed record |
| Block/report | hiệu lực UI ngay, sync nền có pending state; safe exit nếu cùng session | bắt người chơi tiếp tục nhìn đối tượng |
| Hủy bạn/Tri Kỷ | preview capability bị đóng; xác nhận trung tính | đếm ngược, phí hoặc shame copy |

### 4.2 Return-context rule

Mọi deep link/transition ghi `ReturnContext {surface, tab, targetId, scrollAnchor, draftRef, zoneReturn}` ở Presentation/Application boundary. Khi quay lại:

- DM còn đúng conversation/draft;
- Friends giữ filter/scroll card;
- Home visit quay về Hometown/rally point hợp lệ;
- Editor giữ category/search/draft;
- context hết hạn dùng fallback rõ, không màn trắng hoặc reset bí ẩn.

## 5. Authority và trust boundary

- Client gửi intent và local UI context; không gửi capability truth hoặc recipient list.
- Application compose capability projection từ authenticated relationship/privacy/block/presence/home/session state.
- Server xác minh lại mọi mutation; projection chỉ giúp UI, không là authorization token.
- Client được phản hồi local cho selection/navigation/preview; không optimistic friend/visit/DM delivery hoặc layout commit thành công.
- Typed reason code tách khỏi localized copy. Presentation map code → title/body/primary/secondary action; không parse server string.
- Analytics không thu raw DM, draft, exact location hoặc text người dùng chỉ để đo funnel.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| action/capability/reason ID | Social/Housing contracts | versioned read model | additive protocol | không reuse |
| action priority/visibility | Product UX config | versioned client/server config | compatibility table | có |
| invite card/state/expiry | SocialPartyShard | session/meta projection | protocol/TTL | có |
| return context/draft ref | Presentation/Application | ephemeral/local save | schema/version/expiry | có |
| notification category/budget | UX/Operations | remote config | policy version | có |
| motion/haptic/audio cue | theme/presentation | authored asset/config | content version | có |
| error/title/body/CTA | Localization | String Table | locale version | có |
| accessibility preference | IdentityProfile/local platform | preference | migration | có |

Không hard-code thời gian, touch size, animation, retry, notification cap hoặc text. UX threshold được pin trong test/profile config trước rollout.

## 7. Module/API/event

- Query: `GetPlayerActionCapabilities`, `GetHomeActionCapabilities`, `GetSocialInboxProjection`, `GetTransitionStatus`, `GetPlacementUxProjection`.
- Presentation intent: `OpenPlayerActions`, `SendContextualInvite`, `AcceptInvite`, `OpenConversation`, `EnterHomeEdit`, `CommitHomeDraft`, `InteractFurniture`, `ReturnToContext`.
- View state là immutable projection; Presenter không đọc repository, ScriptableObject business data hoặc SDK.
- Event UX: `SocialActionStarted/Resolved`, `ContextualInviteViewed/Acted`, `HomeEditDraftRecovered`, `TransitionStepChanged`; payload không chứa message content.
- Không tạo `SocialUiManager` toàn năng. Screen presenter nhỏ dùng shared action/error/notification components qua constructor/serialized injection.

## 8. UI/UX craft contract

### 8.1 Prefab surface

- `PlayerActionSheet`, `FriendCard`, `RecentPlayerCard`, `SocialInbox`, `InviteCard`, `ConversationDrawer`, `PartyTray`, `HomeHud`, `HomeEditPalette`, `PlacementInspector`, `VisitorTray`, `FurniturePrompt`, `TransitionOverlay`, `TypedErrorSheet`.
- Dynamic list chỉ pool authored item prefab. Modal/sheet có focus order, back behavior, safe-area và keyboard state được test.

### 8.2 Feedback hierarchy

1. **Visual state** trên object/card/button là nguồn chính.
2. **Micro-motion/haptic/audio** xác nhận thao tác; không mang thông tin duy nhất.
3. **Toast** chỉ cho kết quả ngoài vùng nhìn hoặc hệ thống.
4. **Modal** chỉ cho destructive, permission, conflict hoặc action làm rời state giá trị.

Perceived responsiveness target được đo trên thiết bị mục tiêu:

- local press/selection/ghost phản hồi ở frame kế tiếp;
- nếu server ack chưa về sau threshold config, chuyển rõ sang pending;
- mọi operation có timeout/recovery state, không spinner vô hạn;
- transition báo bước thật, không fake progress phần trăm.

### 8.3 Notification budget

Priority: `Safety/SessionCritical > DirectInvite/DM > FriendActivity > Ambient/Showcase`.

- Critical có banner rõ và action; direct social có card/inbox + tối đa một heads-up phù hợp setting.
- Join/leave, reaction và ambient được gom theo cửa sổ config.
- Combat/minigame suppress ambient; kết thúc phiên mới phát digest.
- Badge đếm conversation/request có ý nghĩa, không đếm mọi event hoặc tạo red-dot vĩnh viễn.
- DND/Busy/Invisible có preview rõ “người khác sẽ thấy gì”.

### 8.4 Accessibility và Việt hóa

- touch target, contrast, text scale, focus order, screen-reader label, reduced motion, haptic/audio toggle và color-independent state theo platform QA;
- paired movement/pose luôn có consent; reduced motion thay camera/flash bằng state nhẹ;
- string dùng named variable, không nối tên/count/relationship; CTA bắt đầu bằng động từ rõ;
- humor nằm ở subtitle/flavor, còn title/lý do/CTA phải chính xác. Ví dụ: `Nhà đang đông vui quá` + `Đã đủ chỗ` + `Mời sang khu khác`, không chỉ “Hết chỗ hóng rồi nha!”.

## 9. Online, failure và reconnect

- UI giữ correlation/idempotency key cho retry; tap lặp không tạo nhiều request/invite/commit.
- Action sheet có thể dùng cached projection ngắn nhưng mutation luôn revalidate; stale result refresh đúng card/sheet.
- Transition overlay nhận typed phase từ coordinator; app background/foreground và reconnect giữ hoặc hủy operation theo state machine.
- Deep-link target bị block/deleted/private chuyển về safe parent surface, không để orphan screen.
- Offline mode disable action online có lý do; vẫn cho xem local home/draft nếu policy cho phép.

## 10. Telemetry và chi phí

- Funnel theo surface: entry → action sheet/card → primary action → pending → success/failure → activity/home started → return.
- UX metric: taps-to-goal, time-to-goal p50/p95, cancel/backtrack, duplicate tap, error recovery, draft recovery, notification dismiss/mute và failed transition return.
- Quality guardrail: block/report after invite/DM, DND adoption, declined-repeat attempt, accidental destructive confirm và accessibility setting completion.
- Cost: capability projection/read, presence update, card thumbnail/asset egress và analytics event. Coalesce/delta/cache; không telemetry theo drag frame hoặc raw text.
- A/B test chỉ presentation/order/copy khi safety/business rule giữ nguyên; không thử dark pattern lên block/decline/consent.

## 11. Test và acceptance criteria

- [ ] Từ visible avatar/friend card tới gửi đúng invite/home invite đạt ≤2 action có chủ đích trong usability test; activity selection thêm một bước chỉ khi context chưa rõ.
- [ ] Accept invite → HomeGate/activity không có confirmation thừa; destructive state mới bắt confirm.
- [ ] Mỗi unavailable/error state có reason an toàn và tối đa một primary recovery CTA; không spinner vô hạn/silent fail.
- [ ] ReturnContext giữ conversation draft, Friends scroll/filter, Home edit draft và zone return qua transition/reconnect phù hợp.
- [ ] Duplicate tap/retry không tạo duplicate friend request, DM, invite hoặc layout commit.
- [ ] Block/Report đạt từ player sheet/message/session trong tối đa hai thao tác và hiệu lực presentation ngay.
- [ ] Editor dùng được bằng tap+nudge không cần drag; undo/redo/draft recovery/stale diff không mất công người chơi.
- [ ] Notification budget không che combat/control, không phát join/leave spam và DND preview đúng.
- [ ] Device QA đạt touch/keyboard/safe-area/text-scale/Unicode/reduced-motion/screen-reader/focus requirements.
- [ ] Vietnamese usability test hiểu title/lý do/CTA ngay cả khi bỏ flavor joke; không nhầm invite, privacy hoặc hủy quan hệ.
- [ ] Target-device capture đo frame response, pending threshold, transition p95 và layout ceiling; mọi evidence chưa chạy ghi `PENDING USER-RUN/CI`.

## 12. Rollout

1. Clickable/wireframe flow + five-user task test trước prefab production.
2. Dev projection giả với đầy đủ success/pending/error/private/full/blocked/stale/offline.
3. Internal Friends/Recent/action sheet/invite; đo tap/time/recovery trước DM.
4. Creator alpha DM header → invite, HomeGate transition và notification budget.
5. Phase 3 Home editor/visitor/furniture flows; chỉ thêm Showcase/Tri Kỷ/offline inbox sau safety/cost gates của owner specs.

Kill switch theo surface/action/notification category; rollback UI không đổi relationship/layout schema.

## 13. Docs phải cập nhật khi merge

- [x] Social/Housing owner specs, GDD, production plan, indexes, CURRENT/changelog
- [ ] UI component README, prefab contract và screenshot matrix khi implement
- [ ] Localization keys/copy deck khi author UI
- [ ] Manual validation guide trước Unity prefab QA
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set

