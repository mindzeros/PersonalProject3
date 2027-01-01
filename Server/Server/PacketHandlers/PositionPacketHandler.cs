using LiteNetLib;

namespace Server
{
    public class PositionPacketHandler : IServerReciver<PositionPacket>
    {
        private PlayerManager _playerManager;
        private PacketBroadcaster _broadcaster;

        public PositionPacketHandler(PlayerManager playerManager, PacketBroadcaster broadcaster)
        {
            _playerManager = playerManager;
            _broadcaster = broadcaster;
        }

        public void OnRecv(NetPeer peer, PositionPacket data)
        {
            if (!_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            target.SetPosition(data.X, data.Y, data.Z);

            PositionPacket packet = new PositionPacket
            {
                PlayerId = target.PlayerId,
                X = target.Position.X,
                Y = target.Position.Y,
                Z = target.Position.Z
            };

            _broadcaster.Broadcast(peer, packet, PacketId.Position, DeliveryMethod.Unreliable);

            //Console.WriteLine($"Player {target.PlayerId} : " + $"X={data.X}, Y={data.Y}, Z={data.Z}");
        }
    }
}