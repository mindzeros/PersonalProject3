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
        private bool _initalized;
        private Client _client;
        private CancellationTokenSource _cts;

        public bool IsLocalPlayer { get; private set; }
        
        [field: SerializeField] public AgentReader InputReader { get; private set; }
        [field: SerializeField] public AgentMovement MoveCompo { get; private set; }

        private void Start()
        {
            if (!IsLocalPlayer)
                return;

            InputReader.Initalize();

            InputReader.MoveEvent += MoveCompo.SetDirX;
            InputReader.JumpEvent += MoveCompo.Jump;

            _initalized = true;

            _client = FindAnyObjectByType<Client>();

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
        }

        public void SetLocalPlayer(bool isLocal)
        {
            IsLocalPlayer = isLocal;
        }

        public void OnSend()
        {
            NetPeer peer = _client != null ? _client.ServerPeer : null;
            if (peer == null || peer.ConnectionState != ConnectionState.Connected || _client.MyPlayerId < 0)
                return;

            PacketSender.Send(
                peer,
                new PositionPacket
                {
                    PlayerId = _client.MyPlayerId,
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
