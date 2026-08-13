using System;

namespace LangHong.SocialPartyShard.Domain
{
    public readonly struct ChatPolicyConfig
    {
        public ChatPolicyConfig(int maximumTextCodeUnits, bool allowLineBreaks)
        {
            if (maximumTextCodeUnits <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumTextCodeUnits));
            }

            MaximumTextCodeUnits = maximumTextCodeUnits;
            AllowLineBreaks = allowLineBreaks;
        }

        public int MaximumTextCodeUnits { get; }

        public bool AllowLineBreaks { get; }
    }
}
