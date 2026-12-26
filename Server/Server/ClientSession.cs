using LiteNetLib;

namespace Server
{
    public class ClientSession
    {
        private PlayerManager _playerManager;

        public NetPeer Client { get; private set; }
        public Player Player { get; private set; }

        public ClientSession(NetPeer netPeer, Player player, PlayerManager playerManager)
        {
            Client = netPeer;
            Player = player;
            _playerManager = playerManager;
        }

        public void Destroy()
        {
            _playerManager.Remove(Player.PlayerId);
        }
    }
}
