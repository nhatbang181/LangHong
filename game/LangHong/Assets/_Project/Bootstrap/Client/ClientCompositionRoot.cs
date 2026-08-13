using LangHong.Combat.Application;
using LangHong.Combat.Domain;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.SocialPartyShard.Application;
using LangHong.SocialPartyShard.Domain;
using LangHong.World.Application;
using LangHong.World.Domain;

namespace LangHong.Bootstrap.Client
{
    public sealed class ClientCompositionRoot
    {
        public AdvanceCombatTickHandler CreateCombatTickHandler(CombatSimulationConfig config)
        {
            var simulation = new CombatSimulation(config);
            return new AdvanceCombatTickHandler(simulation);
        }

        public AdvanceWorldTickHandler CreateWorldTickHandler(
            WorldMovementConfig movementConfig,
            WorldTimeConfig timeConfig)
        {
            var simulation = new WorldSimulation(movementConfig, timeConfig);
            return new AdvanceWorldTickHandler(simulation, timeConfig);
        }

        public ZoneTransitionCoordinator CreateZoneTransitionCoordinator(
            IZoneContentLoader loader,
            IZoneSpawnPointResolver spawnPointResolver)
        {
            return new ZoneTransitionCoordinator(loader, spawnPointResolver);
        }

        public SendChatMessageHandler CreateChatMessageHandler(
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

        public SendEmoteHandler CreateEmoteHandler(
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
