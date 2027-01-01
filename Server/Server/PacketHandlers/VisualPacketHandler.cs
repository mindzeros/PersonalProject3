using LiteNetLib;

namespace Server
{
    public class VisualPacketHandler : IServerReciver<VisualPacket>
    {
        private readonly PlayerManager _players;
        private readonly PacketBroadcaster _broadcaster;

        public VisualPacketHandler(PlayerManager players, PacketBroadcaster broadcaster)
        {
            _players = players;
            _broadcaster = broadcaster;
        }

        public void OnRecv(NetPeer peer, VisualPacket data)
        {
            if (!_players.PlayerDict.TryGetValue(data.PlayerId, out var player))
                return;

            player.Visual.FaceLeft = data.FaceLeft;
            player.Visual.VisualAngle = data.VisualAngle;
            player.Visual.IsIdle = data.IsIdle;
            player.Visual.IsRun = data.IsRun;
            player.Visual.IsGround = data.IsGround;
            player.Visual.VelocityY = data.VelocityY;
            player.Visual.WeaponVisualId = data.WeaponVisualId;

            _broadcaster.Broadcast(peer, player.Visual, PacketId.Visual, DeliveryMethod.Unreliable);
        }
    }
}