using System;
using System.Text;
using LangHong.Foundation.DomainPrimitives;

namespace LangHong.SocialPartyShard.Domain
{
    public sealed class ChatPolicy
    {
        private readonly ChatPolicyConfig config;

        public ChatPolicy(ChatPolicyConfig config)
        {
            this.config = config;
        }

        public Result<string> Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Result<string>.Failure("social.chat.text_empty");
            }

            string normalized;
            try
            {
                normalized = text.Normalize(NormalizationForm.FormC).Trim();
            }
            catch (ArgumentException)
            {
                return Result<string>.Failure("social.chat.text_invalid_unicode");
            }
            if (normalized.Length == 0)
            {
                return Result<string>.Failure("social.chat.text_empty");
            }

            if (normalized.Length > config.MaximumTextCodeUnits)
            {
                return Result<string>.Failure("social.chat.text_too_long");
            }

            foreach (var character in normalized)
            {
                if (!char.IsControl(character))
                {
                    continue;
                }

                var isLineBreak = character == '\r' || character == '\n';
                if (!config.AllowLineBreaks || !isLineBreak)
                {
                    return Result<string>.Failure("social.chat.control_character_not_allowed");
                }
            }

            return Result<string>.Success(normalized);
        }
    }
}
