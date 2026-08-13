# SocialPartyShard module

**Trạng thái:** Phase 0 contract/policy foundation; product rollout Phase 2  
**Owner:** SocialPartyShard module  
**Canonical specs:** [Chat đa kênh, Loa Làng và emote](../../../../../../docs/features/social/chat-and-emotes.md), [Friends/DM/Tri Kỷ/invite](../../../../../../docs/features/social/friendship-close-bond-visits-and-private-messaging.md)

## Trách nhiệm và non-goals

- `Domain`: normalize/validate text theo typed config; không biết Unity hoặc vendor moderation.
- `Contracts`: versioned chat/emote intent và accepted event với typed actor/channel/message/emote ID.
- `Application`: authorization → moderation/catalog → authoritative event → idempotent delivery.
- `Infrastructure`: local development gateway chỉ tồn tại trong Editor/Development Build; provider adapter thêm sau ADR/benchmark.

Foundation chưa ship Zone/Party/Room/DM online, Kênh Làng/Loa Làng, voice chat, retention policy, party router, UI prefab hoặc vendor SDK. Moderation production không được thay bằng local pass-through gateway. World/Loa cần protocol V2 resolve canonical `ChannelId → kind/audience/policy`; không được tin `ChannelKind` client-supplied trong V1.

## Public API, authority và dependency

- `SendChatMessageHandler` dùng `ISocialAuthorizationPort`, `IChatModerationPort`, `ISocialEventDeliveryPort`, `IUtcClock` và `IIdentifierGenerator`.
- `SendEmoteHandler` dùng authorization, versioned `IEmoteCatalogPort` và cùng delivery/clock/ID boundary.
- Trusted host quyết định sender/channel membership, rate/block/privacy, message/event ID, timestamp và recipients. Client chỉ gửi intent + idempotency key.
- Presentation sau này chỉ bind prefab-authored chat drawer/emote wheel và phát intent; không tự lọc/echo authoritative message.

## Config, failure và reconnect

- `ChatPolicyConfig` sở hữu maximum code units và line-break policy; server config phải pin version.
- Emote ID đến từ catalog/ruleset, không hard-code trong View/Animator.
- Handler trả stable error code cho empty/over-limit/control character, deny, moderation, catalog và delivery failure.
- CancellationToken đi qua mọi async port. Retry phải giữ idempotency key; delivery adapter trả canonical receipt để không nhân đôi.
- Kênh Làng dùng bounded cohort/rolling cursor, không mega global fan-out. Loa entitlement chỉ consume bằng Economy transaction sau moderation + broadcast reservation; cả hai hiện spec-only.

## Test và telemetry

- normalize Unicode Form C, trim, empty/length/control character;
- authorization và moderation chạy trước delivery; reject không phát event;
- duplicate idempotency trả cùng receipt; invalid emote bị reject;
- provider, retention/privacy, prefab/UI, load/rate/abuse và network evidence đều `PENDING USER-RUN`.

Telemetry production dự kiến: accepted/rejected/moderated/rate-limited, delivery latency, byte/message, mute/block/report và positive emote/session. Không gọi dịch vụ tính phí trong local foundation.
