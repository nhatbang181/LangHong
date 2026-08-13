using System;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.Foundation.DomainPrimitives;
using LangHong.SocialPartyShard.Contracts;
using LangHong.SocialPartyShard.Domain;

namespace LangHong.SocialPartyShard.Application
{
    public sealed class SendChatMessageHandler
    {
        private readonly ChatPolicy chatPolicy;
        private readonly ISocialAuthorizationPort authorization;
        private readonly IChatModerationPort moderation;
        private readonly ISocialEventDeliveryPort delivery;
        private readonly IUtcClock clock;
        private readonly IIdentifierGenerator identifierGenerator;

        public SendChatMessageHandler(
            ChatPolicy chatPolicy,
            ISocialAuthorizationPort authorization,
            IChatModerationPort moderation,
            ISocialEventDeliveryPort delivery,
            IUtcClock clock,
            IIdentifierGenerator identifierGenerator)
        {
            this.chatPolicy = chatPolicy ?? throw new ArgumentNullException(nameof(chatPolicy));
            this.authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
            this.moderation = moderation ?? throw new ArgumentNullException(nameof(moderation));
            this.delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
            this.identifierGenerator = identifierGenerator ??
                                       throw new ArgumentNullException(nameof(identifierGenerator));
        }

        public async Task<Result<ChatMessageV1>> HandleAsync(
            SendChatIntentV1 intent,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (intent.ChannelKind == SocialChannelKind.System)
            {
                return Result<ChatMessageV1>.Failure("social.chat.system_channel_read_only");
            }

            var normalized = chatPolicy.Normalize(intent.Text);
            if (normalized.IsFailure)
            {
                return Result<ChatMessageV1>.Failure(normalized.ErrorCode);
            }

            var authorized = await authorization.AuthorizeAsync(
                intent.ActorId,
                intent.ChannelId,
                SocialActionKind.SendChat,
                intent.IdempotencyKey,
                cancellationToken).ConfigureAwait(false);
            if (authorized.IsFailure)
            {
                return Result<ChatMessageV1>.Failure(authorized.ErrorCode);
            }

            if (!authorized.Value)
            {
                return Result<ChatMessageV1>.Failure("social.authorization_denied");
            }

            var moderationResult = await moderation
                .EvaluateAsync(intent.ActorId, normalized.Value, cancellationToken)
                .ConfigureAwait(false);
            if (moderationResult.IsFailure)
            {
                return Result<ChatMessageV1>.Failure(moderationResult.ErrorCode);
            }

            var moderationDecision = moderationResult.Value;
            if (!moderationDecision.IsAllowed)
            {
                return Result<ChatMessageV1>.Failure(moderationDecision.RejectionCode);
            }

            var message = new ChatMessageV1(
                new SocialMessageId(identifierGenerator.NewId()),
                intent.ActorId,
                intent.ChannelId,
                intent.ChannelKind,
                normalized.Value,
                clock.UtcNow.ToUnixTimeMilliseconds(),
                intent.Sequence);
            return await delivery
                .DeliverChatAsync(message, intent.IdempotencyKey, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
