using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.SocialPartyShard.Contracts;

namespace LangHong.SocialPartyShard.Application
{
    public interface ISocialAuthorizationPort
    {
        Task<Result<bool>> AuthorizeAsync(
            SocialActorId actorId,
            SocialChannelId channelId,
            SocialActionKind actionKind,
            string idempotencyKey,
            CancellationToken cancellationToken);
    }

    public interface IChatModerationPort
    {
        Task<Result<ChatModerationDecision>> EvaluateAsync(
            SocialActorId actorId,
            string normalizedText,
            CancellationToken cancellationToken);
    }

    public interface IEmoteCatalogPort
    {
        bool Contains(EmoteId emoteId);
    }

    public interface ISocialEventDeliveryPort
    {
        Task<Result<ChatMessageV1>> DeliverChatAsync(
            ChatMessageV1 message,
            string idempotencyKey,
            CancellationToken cancellationToken);

        Task<Result<EmoteEventV1>> DeliverEmoteAsync(
            EmoteEventV1 emoteEvent,
            string idempotencyKey,
            CancellationToken cancellationToken);
    }
}
