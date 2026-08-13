using System;

namespace LangHong.SocialPartyShard.Contracts
{
    public readonly struct SendEmoteIntentV1
    {
        public SendEmoteIntentV1(
            SocialActorId actorId,
            SocialChannelId channelId,
            EmoteId emoteId,
            string idempotencyKey,
            uint sequence)
        {
            if (string.IsNullOrWhiteSpace(idempotencyKey))
            {
                throw new ArgumentException("Emote intent requires an idempotency key.", nameof(idempotencyKey));
            }

            ActorId = actorId;
            ChannelId = channelId;
            EmoteId = emoteId;
            IdempotencyKey = idempotencyKey;
            Sequence = sequence;
        }

        public SocialActorId ActorId { get; }

        public SocialChannelId ChannelId { get; }

        public EmoteId EmoteId { get; }

        public string IdempotencyKey { get; }

        public uint Sequence { get; }
    }
}
