namespace LangHong.SocialPartyShard.Contracts
{
    public readonly struct EmoteEventV1
    {
        public EmoteEventV1(
            SocialMessageId eventId,
            SocialActorId actorId,
            SocialChannelId channelId,
            EmoteId emoteId,
            long acceptedAtUnixMilliseconds,
            uint clientSequence)
        {
            EventId = eventId;
            ActorId = actorId;
            ChannelId = channelId;
            EmoteId = emoteId;
            AcceptedAtUnixMilliseconds = acceptedAtUnixMilliseconds;
            ClientSequence = clientSequence;
        }

        public SocialMessageId EventId { get; }

        public SocialActorId ActorId { get; }

        public SocialChannelId ChannelId { get; }

        public EmoteId EmoteId { get; }

        public long AcceptedAtUnixMilliseconds { get; }

        public uint ClientSequence { get; }
    }
}
