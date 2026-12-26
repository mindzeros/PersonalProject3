using Agent;
using Cysharp.Threading.Tasks;
using LiteNetLib;
using Server;
using Server.Packet;
using System.Threading;
using UnityEngine;

namespace Player
{
    public class PlayerController : MonoBehaviour, IServerSender
    {
        public NetPeer _peer;
        private CancellationTokenSource _cts;
        private DummyClient _client;

        public bool IsLocalPlayer { get; private set; }
        
        [field: SerializeField] public AgentReader InputReader { get; private set; }
        [field: SerializeField] public AgentMovement MoveCompo { get; private set; }

        private bool _initalized;

        private void Start()
        {
            if (!IsLocalPlayer)
                return;

            InputReader.Initalize();

            InputReader.MoveEvent += MoveCompo.SetDirX;
            InputReader.JumpEvent += MoveCompo.Jump;

            _initalized = true;

            _client = FindAnyObjectByType<DummyClient>();
            _client.Listener.PeerConnectedEvent += OnPeerConnected;

            _cts = new CancellationTokenSource();
            SendPacketRoutine(_cts.Token).Forget();
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();

            if (_initalized)
            {
                InputReader.MoveEvent -= MoveCompo.SetDirX;
                InputReader.JumpEvent -= MoveCompo.Jump;

                _initalized = false;
            }

            if (_client != null && _client.Listener != null)
                _client.Listener.PeerConnectedEvent -= OnPeerConnected;
        }

        public void SetLocalPlayer(bool isLocal)
        {
            IsLocalPlayer = isLocal;
        }

        private void OnPeerConnected(NetPeer peer)
        {
            _peer = peer;
        }

        public void OnSend()
        {
            if (_peer == null)
                return;

            if (_peer.ConnectionState != ConnectionState.Connected)
                return;

            PacketSender.Send(
                _peer,
                new PositionPacket
                {
                    PlayerId = 0,
                    X = transform.position.x,
                    Y = transform.position.y,
                    Z = transform.position.z
                },
                PacketId.Position,
                DeliveryMethod.Unreliable
                );
        }

        private async UniTask SendPacketRoutine(CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                await UniTask.Delay(50);
                OnSend();
            }
        }
    }
}
