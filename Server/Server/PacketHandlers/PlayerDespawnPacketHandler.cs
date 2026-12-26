using LiteNetLib;

namespace Server
{
    public class PlayerDespawnPacketHandler : IServerReciver<PlayerDespawnPacket>
    {
        private PlayerManager _playerManager;
        private PacketBroadcaster _broadcaster;

        public PlayerDespawnPacketHandler(PlayerManager playerManager, PacketBroadcaster broadcaster)
        {
            _playerManager = playerManager;
            _broadcaster = broadcaster;
        }

        public void OnRecv(NetPeer serverPeer, PlayerDespawnPacket data)
        {
            if (!_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            PlayerDespawnPacket packet = new PlayerDespawnPacket
            {
                PlayerId = target.PlayerId
            };
            _playerManager.Remove(data.PlayerId);
            _broadcaster.Broadcast(serverPeer, packet, PacketId.PlayerDespawn, DeliveryMethod.Unreliable);

            Console.WriteLine($"PlayerDespawn {data.PlayerId}");
        }
    }
}
