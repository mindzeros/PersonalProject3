namespace Server
{
    public class PlayerManager
    {
        private Dictionary<int, Player> _playerDict = new Dictionary<int, Player>();
        public IReadOnlyDictionary<int, Player> PlayerDict => _playerDict;

        private int _playerId = 0;

        public Player Add()
        {
            Player player = new Player(_playerId);

            _playerDict.Add(_playerId, player);

            _playerId++;

            Console.WriteLine($"플레이어 생성 Id: {player.PlayerId}");

            return player;
        }

        public void Remove(int playerId)
        {
            if (_playerDict.Remove(playerId))
                Console.WriteLine($"플레이어 삭제 Id: {playerId}");
        }
    }
}
