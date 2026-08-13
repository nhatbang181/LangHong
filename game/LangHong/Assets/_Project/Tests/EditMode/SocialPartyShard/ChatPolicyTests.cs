using LangHong.SocialPartyShard.Domain;
using NUnit.Framework;

namespace LangHong.SocialPartyShard.Tests
{
    public sealed class ChatPolicyTests
    {
        [Test]
        public void NormalizesUnicodeAndTrimsWhitespace()
        {
            var policy = new ChatPolicy(new ChatPolicyConfig(32, false));

            var result = policy.Normalize("  Cha\u0300o bạn  ");

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value, Is.EqualTo("Chào bạn"));
        }

        [Test]
        public void RejectsEmptyAndOverLimitText()
        {
            var policy = new ChatPolicy(new ChatPolicyConfig(4, false));

            Assert.That(policy.Normalize("   ").ErrorCode, Is.EqualTo("social.chat.text_empty"));
            Assert.That(policy.Normalize("12345").ErrorCode, Is.EqualTo("social.chat.text_too_long"));
        }

        [Test]
        public void RejectsControlCharactersNotAllowedByConfig()
        {
            var policy = new ChatPolicy(new ChatPolicyConfig(32, false));

            var result = policy.Normalize("xin\nchào");

            Assert.That(result.ErrorCode, Is.EqualTo("social.chat.control_character_not_allowed"));
        }
    }
}
