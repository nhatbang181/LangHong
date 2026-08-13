using System;

namespace LangHong.SocialPartyShard.Contracts
{
    public readonly struct SendChatIntentV1
    {
        public SendChatIntentV1(
            SocialActorId actorId,
            SocialChannelId channelId,
            SocialChannelKind channelKind,
            string text,
            string idempotencyKey,
            uint sequence)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                throw new ArgumentException("Chat intent requires an idempotency key.", nameof(idempotencyKey));
            }

            ActorId = actorId;
            ChannelId = channelId;
            ChannelKind = channelKind;
            Text = text;
            IdempotencyKey = idempotencyKey;
            Sequence = sequence;
        }

        public SocialActorId ActorId { get; }

        public SocialChannelId ChannelId { get; }

        public SocialChannelKind ChannelKind { get; }

        public string Text { get; }

        public string IdempotencyKey { get; }

        public uint Sequence { get; }
    }
}
