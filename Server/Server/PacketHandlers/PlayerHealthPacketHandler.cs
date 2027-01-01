using LiteNetLib;

namespace Server
{
    public class PlayerHealthPacketHandler : IServerReciver<PlayerDamagePacket>, IServerReciver<PlayerHealPacket>
    {
        private readonly PlayerManager _playerManager;
        private readonly PacketBroadcaster _broadcaster;

        public PlayerHealthPacketHandler(PlayerManager playerManager, PacketBroadcaster broadcaster)
        {
            _playerManager = playerManager;
            _broadcaster = broadcaster;
        }

        public void OnRecv(NetPeer sender, PlayerDamagePacket data)
        {
            if (data.Damage <= 0 || !_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            int previous = target.HealthSystem.Health;
            target.TakeDamage(data.Damage);
            if (previous != target.HealthSystem.Health)
                Publish(sender, target);

            Console.WriteLine(data.PlayerId + ": " + target.HealthSystem.Health);
        }

        public void OnRecv(NetPeer sender, PlayerHealPacket data)
        {
            if (data.Heal <= 0 || !_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target) || target.HealthSystem.Health <= 0)
                return;

            int previous = target.HealthSystem.Health;
            target.TakeHeal(data.Heal);
            if (previous != target.HealthSystem.Health)
                Publish(sender, target);
        }

        private void Publish(NetPeer sender, Player target)
        {
            var packet = new PlayerHealthPacket
            {
                PlayerId = target.PlayerId,
                Health = target.HealthSystem.Health
            };

            PacketSender.Send(sender, packet, PacketId.PlayerHealth, DeliveryMethod.ReliableOrdered);
            _broadcaster.Broadcast(sender, packet, PacketId.PlayerHealth, DeliveryMethod.ReliableOrdered);
        }
    }
}