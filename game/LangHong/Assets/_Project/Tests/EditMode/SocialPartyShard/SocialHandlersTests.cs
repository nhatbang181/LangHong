using System;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.SocialPartyShard.Application;
using LangHong.SocialPartyShard.Contracts;
using LangHong.SocialPartyShard.Domain;
using LangHong.SocialPartyShard.Infrastructure;
using NUnit.Framework;

namespace LangHong.SocialPartyShard.Tests
{
    public sealed class SocialHandlersTests
    {
        [Test]
        public async Task DuplicateChatIntentReturnsOriginalReceiptWithoutSecondDelivery()
        {
            var emote = new EmoteId("emote.wave");
            var gateway = new LocalDevelopmentSocialGateway(new[] { emote });
            var handler = new SendChatMessageHandler(
                new ChatPolicy(new ChatPolicyConfig(64, false)),
                gateway,
                gateway,
                gateway,
                gateway,
                gateway);
            var intent = ChatIntent("receipt.chat");

            var first = await handler.HandleAsync(intent, CancellationToken.None);
            var second = await handler.HandleAsync(intent, CancellationToken.None);

            Assert.That(first.IsSuccess, Is.True);
            Assert.That(second.IsSuccess, Is.True);
            Assert.That(second.Value.MessageId, Is.EqualTo(first.Value.MessageId));
            Assert.That(gateway.DeliveredChat.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task ModerationRejectionStopsDelivery()
        {
            var gateway = new LocalDevelopmentSocialGateway(Array.Empty<EmoteId>());
            var handler = new SendChatMessageHandler(
                new ChatPolicy(new ChatPolicyConfig(64, false)),
                gateway,
                new RejectingModeration(),
                gateway,
                gateway,
                gateway);

            var result = await handler.HandleAsync(ChatIntent("receipt.rejected"), CancellationToken.None);

            Assert.That(result.ErrorCode, Is.EqualTo("social.chat.moderated"));
            Assert.That(gateway.DeliveredChat, Is.Empty);
        }

        [Test]
        public async Task UnknownEmoteIsRejectedBeforeDelivery()
        {
            var gateway = new LocalDevelopmentSocialGateway(new[] { new EmoteId("emote.wave") });
            var handler = new SendEmoteHandler(gateway, gateway, gateway, gateway, gateway);
            var intent = new SendEmoteIntentV1(
                new SocialActorId("actor.local"),
                new SocialChannelId("channel.local"),
                new EmoteId("emote.unknown"),
                "receipt.emote",
                1);

            var result = await handler.HandleAsync(intent, CancellationToken.None);

            Assert.That(result.ErrorCode, Is.EqualTo("social.emote.catalog_entry_missing"));
            Assert.That(gateway.DeliveredEmotes, Is.Empty);
        }

        private static SendChatIntentV1 ChatIntent(string receipt)
        {
            return new SendChatIntentV1(
                new SocialActorId("actor.local"),
                new SocialChannelId("channel.local"),
                SocialChannelKind.Room,
                "xin chào",
                receipt,
                1);
        }

        private sealed class RejectingModeration : IChatModerationPort
        {
            public Task<Result<ChatModerationDecision>> EvaluateAsync(
                SocialActorId actorId,
                string normalizedText,
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                return Task.FromResult(Result<ChatModerationDecision>.Success(
                    ChatModerationDecision.Rejected("social.chat.moderated")));
            }
        }
    }
}
