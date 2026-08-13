namespace LangHong.SocialPartyShard.Contracts
{
    public readonly struct ChatMessageV1
    {
        public ChatMessageV1(
            SocialMessageId messageId,
            SocialActorId actorId,
            SocialChannelId channelId,
            SocialChannelKind channelKind,
            string normalizedText,
            long acceptedAtUnixMilliseconds,
            uint clientSequence)
        {
            MessageId = messageId;
            ActorId = actorId;
            ChannelId = channelId;
            ChannelKind = channelKind;
            NormalizedText = normalizedText;
            AcceptedAtUnixMilliseconds = acceptedAtUnixMilliseconds;
            ClientSequence = clientSequence;
        }

        public SocialMessageId MessageId { get; }

        public SocialActorId ActorId { get; }

        public SocialChannelId ChannelId { get; }

        public SocialChannelKind ChannelKind { get; }

        public string NormalizedText { get; }

        public long AcceptedAtUnixMilliseconds { get; }

        public uint ClientSequence { get; }
    }
}
