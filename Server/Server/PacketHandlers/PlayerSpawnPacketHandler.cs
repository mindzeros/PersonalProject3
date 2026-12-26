using LiteNetLib;
using Server.Packet;

namespace Server
{
    public class PlayerSpawnPacketHandler : IServerReciver<PlayerSpawnPacket>
    {
        private PlayerManager _playerManager;
        private PacketBroadcaster _broadcaster;

        public PlayerSpawnPacketHandler(PlayerManager playerManager, PacketBroadcaster broadcaster)
        {
            _playerManager = playerManager;
            _broadcaster = broadcaster;
        }

        public void OnRecv(NetPeer serverPeer, PlayerSpawnPacket data)
        {
            if (!_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            PlayerSpawnPacket packet = new PlayerSpawnPacket
            {
                PlayerId = data.PlayerId,
                X = data.X,
                Y = data.Y,
                Z = data.Z,
                IsLocalPlayer = data.IsLocalPlayer
            };
            target.SetPosition(data.X, data.Y, data.Z);
            _broadcaster.Broadcast(serverPeer, packet, PacketId.PlayerSpawn, DeliveryMethod.Unreliable);
        }
    }
}
