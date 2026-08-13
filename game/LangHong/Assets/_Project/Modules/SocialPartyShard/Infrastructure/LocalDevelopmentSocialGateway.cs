#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.Foundation.DomainPrimitives;
using LangHong.SocialPartyShard.Application;
using LangHong.SocialPartyShard.Contracts;

namespace LangHong.SocialPartyShard.Infrastructure
{
    public sealed class LocalDevelopmentSocialGateway :
        ISocialAuthorizationPort,
        IChatModerationPort,
        IEmoteCatalogPort,
        ISocialEventDeliveryPort,
        IUtcClock,
        IIdentifierGenerator
    {
        private readonly HashSet<EmoteId> allowedEmotes;
        private readonly Dictionary<string, ChatMessageV1> chatReceipts =
            new Dictionary<string, ChatMessageV1>(StringComparer.Ordinal);
        private readonly Dictionary<string, EmoteEventV1> emoteReceipts =
            new Dictionary<string, EmoteEventV1>(StringComparer.Ordinal);
        private readonly List<ChatMessageV1> deliveredChat = new List<ChatMessageV1>();
        private readonly List<EmoteEventV1> deliveredEmotes = new List<EmoteEventV1>();

        public LocalDevelopmentSocialGateway(IEnumerable<EmoteId> allowedEmotes)
        {
            this.allowedEmotes = new HashSet<EmoteId>(
                allowedEmotes ?? throw new ArgumentNullException(nameof(allowedEmotes)));
        }

        public IReadOnlyList<ChatMessageV1> DeliveredChat => deliveredChat;

        public IReadOnlyList<EmoteEventV1> DeliveredEmotes => deliveredEmotes;

        public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

        public Task<Result<bool>> AuthorizeAsync(
            SocialActorId actorId,
            SocialChannelId channelId,
            SocialActionKind actionKind,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Result<bool>.Success(true));
        }

        public Task<Result<ChatModerationDecision>> EvaluateAsync(
            SocialActorId actorId,
            string normalizedText,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(Result<ChatModerationDecision>.Success(
                ChatModerationDecision.Allowed()));
        }

        public bool Contains(EmoteId emoteId)
        {
            return allowedEmotes.Contains(emoteId);
        }

        public Task<Result<ChatMessageV1>> DeliverChatAsync(
            ChatMessageV1 message,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (chatReceipts.TryGetValue(idempotencyKey, out var existing))
            {
                return Task.FromResult(Result<ChatMessageV1>.Success(existing));
            }

            chatReceipts.Add(idempotencyKey, message);
            deliveredChat.Add(message);
            return Task.FromResult(Result<ChatMessageV1>.Success(message));
        }

        public Task<Result<EmoteEventV1>> DeliverEmoteAsync(
            EmoteEventV1 emoteEvent,
            string idempotencyKey,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (emoteReceipts.TryGetValue(idempotencyKey, out var existing))
            {
                return Task.FromResult(Result<EmoteEventV1>.Success(existing));
            }

            emoteReceipts.Add(idempotencyKey, emoteEvent);
            deliveredEmotes.Add(emoteEvent);
            return Task.FromResult(Result<EmoteEventV1>.Success(emoteEvent));
        }

        public string NewId()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}
#endif
