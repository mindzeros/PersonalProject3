namespace Server
{
    public static class ServerPacketRoutes
    {
        public static void Register(PacketDispatcher dispatcher, PlayerManager players, PacketBroadcaster broadcaster)
        {
            var position = new PositionPacketHandler(players, broadcaster);
            var visual = new VisualPacketHandler(players, broadcaster);
            var health = new PlayerHealthPacketHandler(players, broadcaster);

            dispatcher.Register<PositionPacket>(PacketId.Position, position.OnRecv);
            dispatcher.Register<VisualPacket>(PacketId.Visual, visual.OnRecv);
            dispatcher.Register<PlayerDamagePacket>(PacketId.PlayerDamage, health.OnRecv);
            dispatcher.Register<PlayerHealPacket>(PacketId.PlayerHeal, health.OnRecv);
        }
    }
}