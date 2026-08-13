using System;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.Foundation.DomainPrimitives;
using LangHong.SocialPartyShard.Contracts;

namespace LangHong.SocialPartyShard.Application
{
    public sealed class SendEmoteHandler
    {
        private readonly ISocialAuthorizationPort authorization;
        private readonly IEmoteCatalogPort emoteCatalog;
        private readonly ISocialEventDeliveryPort delivery;
        private readonly IUtcClock clock;
        private readonly IIdentifierGenerator identifierGenerator;

        public SendEmoteHandler(
            ISocialAuthorizationPort authorization,
            IEmoteCatalogPort emoteCatalog,
            ISocialEventDeliveryPort delivery,
            IUtcClock clock,
            IIdentifierGenerator identifierGenerator)
        {
            this.authorization = authorization ?? throw new ArgumentNullException(nameof(authorization));
            this.emoteCatalog = emoteCatalog ?? throw new ArgumentNullException(nameof(emoteCatalog));
            this.delivery = delivery ?? throw new ArgumentNullException(nameof(delivery));
            this.clock = clock ?? throw new ArgumentNullException(nameof(clock));
            this.identifierGenerator = identifierGenerator ??
                                       throw new ArgumentNullException(nameof(identifierGenerator));
        }

        public async Task<Result<EmoteEventV1>> HandleAsync(
            SendEmoteIntentV1 intent,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!emoteCatalog.Contains(intent.EmoteId))
            {
                return Result<EmoteEventV1>.Failure("social.emote.catalog_entry_missing");
            }

            var authorized = await authorization.AuthorizeAsync(
                intent.ActorId,
                intent.ChannelId,
                SocialActionKind.SendEmote,
                intent.IdempotencyKey,
                cancellationToken).ConfigureAwait(false);
            if (authorized.IsFailure)
            {
                return Result<EmoteEventV1>.Failure(authorized.ErrorCode);
            }

            if (!authorized.Value)
            {
                return Result<EmoteEventV1>.Failure("social.authorization_denied");
            }

            var emoteEvent = new EmoteEventV1(
                new SocialMessageId(identifierGenerator.NewId()),
                intent.ActorId,
                intent.ChannelId,
                intent.EmoteId,
                clock.UtcNow.ToUnixTimeMilliseconds(),
                intent.Sequence);
            return await delivery
                .DeliverEmoteAsync(emoteEvent, intent.IdempotencyKey, cancellationToken)
                .ConfigureAwait(false);
        }
    }
}
