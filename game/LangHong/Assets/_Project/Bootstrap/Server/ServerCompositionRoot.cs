using LangHong.Combat.Application;
using LangHong.Combat.Domain;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.SocialPartyShard.Application;
using LangHong.SocialPartyShard.Domain;
using LangHong.World.Application;
using LangHong.World.Domain;

namespace LangHong.Bootstrap.Server
{
    public sealed class ServerCompositionRoot
    {
        public AdvanceCombatTickHandler CreateAuthoritativeCombat(CombatSimulationConfig config)
        {
            var simulation = new CombatSimulation(config);
            return new AdvanceCombatTickHandler(simulation);
        }

        public AdvanceWorldTickHandler CreateAuthoritativeWorld(
            WorldMovementConfig movementConfig,
            WorldTimeConfig timeConfig)
        {
            var simulation = new WorldSimulation(movementConfig, timeConfig);
            return new AdvanceWorldTickHandler(simulation, timeConfig);
        }

        public SendChatMessageHandler CreateAuthoritativeChat(
            ChatPolicyConfig policyConfig,
            ISocialAuthorizationPort authorization,
            IChatModerationPort moderation,
            ISocialEventDeliveryPort delivery,
            IUtcClock clock,
            IIdentifierGenerator identifierGenerator)
        {
            return new SendChatMessageHandler(
                new ChatPolicy(policyConfig),
                authorization,
                moderation,
                delivery,
                clock,
                identifierGenerator);
        }

        public SendEmoteHandler CreateAuthoritativeEmotes(
            ISocialAuthorizationPort authorization,
            IEmoteCatalogPort emoteCatalog,
            ISocialEventDeliveryPort delivery,
            IUtcClock clock,
            IIdentifierGenerator identifierGenerator)
        {
            return new SendEmoteHandler(
                authorization,
                emoteCatalog,
                delivery,
                clock,
                identifierGenerator);
        }
    }
}
