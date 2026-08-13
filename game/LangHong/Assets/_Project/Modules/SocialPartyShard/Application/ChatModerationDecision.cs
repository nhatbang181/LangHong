using System;

namespace LangHong.SocialPartyShard.Application
{
    public readonly struct ChatModerationDecision
    {
        private ChatModerationDecision(bool isAllowed, string rejectionCode)
        {
            IsAllowed = isAllowed;
            RejectionCode = rejectionCode;
        }

        public bool IsAllowed { get; }

        public string RejectionCode { get; }

        public static ChatModerationDecision Allowed()
        {
            return new ChatModerationDecision(true, string.Empty);
        }

        public static ChatModerationDecision Rejected(string rejectionCode)
        {
            if (string.IsNullOrWhiteSpace(rejectionCode))
            {
                throw new ArgumentException("Rejected moderation decisions require a stable code.", nameof(rejectionCode));
            }

            return new ChatModerationDecision(false, rejectionCode);
        }
    }
}
