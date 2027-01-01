using Server.Packet;
using System;

namespace Server
{
    public static class ClientPacketRoutes
    {
        public static void Register(PacketDispatcher dispatcher, ClientPlayerManager players, Client client, Action<int> setLocalPlayerId)
        {
            var position = new PositionPacketHandler(players);
            var visual = new VisualPacketHandler(players);
            var spawn = new PlayerSpawnPacketHandler(players, client);
            var despawn = new PlayerDespawnPacketHandler(players);
            var health = new PlayerHealthPacketHandler(players);

            dispatcher.Register<PositionPacket>(PacketId.Position, position.OnRecv);
            dispatcher.Register<VisualPacket>(PacketId.Visual, visual.OnRecv);
            dispatcher.Register<PlayerSpawnPacket>(PacketId.PlayerSpawn, (peer, packet) =>
            {
                if (packet.IsLocalPlayer)
                    setLocalPlayerId(packet.PlayerId);
                spawn.OnRecv(peer, packet);
            });
            dispatcher.Register<PlayerDespawnPacket>(PacketId.PlayerDespawn, despawn.OnRecv);
            dispatcher.Register<PlayerHealthPacket>(PacketId.PlayerHealth, health.OnRecv);
        }
    }
}
