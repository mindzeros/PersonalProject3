using LiteNetLib;
using Server.Packet;

namespace Server
{
    public class GameServer
    {
        private NetManager _server;
        private EventBasedNetListener _listener;
        private PlayerManager _playerManager;
        private PacketBroadcaster _broadcaster;
        private readonly Dictionary<NetPeer, ClientSession> _sessions = new();
        private PositionPacketHandler _positionHandler;
        private PlayerSpawnPacketHandler _playerSpawnHandler;
        private PlayerDespawnPacketHandler _playerDespawnHandler;

        public IReadOnlyDictionary<NetPeer, ClientSession> Sessions => _sessions;

        public void Init()
        {
            _listener = new EventBasedNetListener();
            _server = new NetManager(_listener);
            _broadcaster = new PacketBroadcaster(this);
            _playerManager = new PlayerManager();

            _positionHandler = new PositionPacketHandler(_playerManager, _broadcaster);
            _playerSpawnHandler = new PlayerSpawnPacketHandler(_playerManager, _broadcaster);
            _playerDespawnHandler = new PlayerDespawnPacketHandler(_playerManager, _broadcaster);

            // 접속 요청
            _listener.ConnectionRequestEvent += request =>
            {
                if (_server.ConnectedPeersCount < 10)
                    request.AcceptIfKey("SomeConnectionKey");
                else
                    request.Reject();
            };

            // 패킷 수신
            _listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    PacketId packetId = (PacketId)reader.GetByte();

                    switch (packetId)
                    {
                        case PacketId.Position:
                            {
                                PositionPacket packet = new PositionPacket
                                {
                                    PlayerId = reader.GetInt(),
                                    X = reader.GetFloat(),
                                    Y = reader.GetFloat(),
                                    Z = reader.GetFloat()
                                };
                                _positionHandler.OnRecv(peer, packet);
                                
                                break;
                            }
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"패킷 수신 오류: {e.Message}");
                }
                finally
                {
                    reader.Recycle();
                }
            };

            // 접속 성공
            _listener.PeerConnectedEvent += OnPeerConnected;

            // 연결 종료
            _listener.PeerDisconnectedEvent += OnPeerDisconnected;
        }

        private void OnPeerConnected(NetPeer peer)
        {
            Console.WriteLine($"접속 성공: {peer.Address}");

            Player newPlayer = _playerManager.Add();

            ClientSession newSession = new ClientSession(peer, newPlayer, _playerManager);
            _sessions.Add(peer, newSession);

            foreach (var session in _sessions.Values)
            {
                if (session.Player.PlayerId == newPlayer.PlayerId)
                    continue;

                PacketSender.Send( // 새 클라에 남은 클라 정보 넘기기
                    peer,
                    new PlayerSpawnPacket
                    {
                        PlayerId = session.Player.PlayerId,
                        X = session.Player.Position.X,
                        Y = session.Player.Position.Y,
                        Z = session.Player.Position.Z,
                        IsLocalPlayer = false
                    },
                    PacketId.PlayerSpawn,
                    DeliveryMethod.ReliableOrdered
                );
            }

            _broadcaster.Broadcast( // 이미 있는 클라에 새로 온 클라 정보 넘기기
                peer,
                new PlayerSpawnPacket
                {
                    PlayerId = newPlayer.PlayerId,
                    X = newPlayer.Position.X,
                    Y = newPlayer.Position.Y,
                    Z = newPlayer.Position.Z,
                    IsLocalPlayer = false
                },
                PacketId.PlayerSpawn,
                DeliveryMethod.ReliableOrdered
            );

            PacketSender.Send( // 새 클라에 자기자신을 넘기기
                peer,
                new PlayerSpawnPacket
                {
                    PlayerId = newPlayer.PlayerId,
                    X = newPlayer.Position.X,
                    Y = newPlayer.Position.Y,
                    Z = newPlayer.Position.Z,
                    IsLocalPlayer = true
                },
                PacketId.PlayerSpawn,
                DeliveryMethod.ReliableOrdered
            );
        }

        private void OnPeerDisconnected(NetPeer peer, DisconnectInfo info)
        {
            Console.WriteLine($"접속 종료: {peer.Address}");

            if (!_sessions.TryGetValue(peer, out ClientSession session))
                return;

            int playerId = session.Player.PlayerId;

            _broadcaster.Broadcast(
                peer,
                new PlayerDespawnPacket
                {
                    PlayerId = playerId
                },
                PacketId.PlayerDespawn,
                DeliveryMethod.ReliableOrdered
            );

            session.Destroy();
            _sessions.Remove(peer);
        }

        public void Start()
        {
            if (!_server.Start(9050))
            {
                Console.WriteLine("서버 시작 실패!");
                return;
            }

            Console.WriteLine("서버 시작 완료!");
        }

        public void Update()
        {
            _server?.PollEvents();
        }

        public void Stop()
        {
            _server?.Stop();
        }
    }
}
