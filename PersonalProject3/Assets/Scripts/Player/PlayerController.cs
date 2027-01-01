using Agent;
using Combat.Weapon;
using CoreLibs.Utilities;
using DG.Tweening;
using LiteNetLib;
using Server;
using Server.Packet;
using System;
using UnityEngine;
using Utilities;

namespace Player
{
    public class PlayerController : MonoBehaviour, IServerSender
    {
        private bool _initalized;
        private Client _client;
        private PeriodicPacketSender _packetSender;
        private VisualPacket _visualState;
        private SpriteRenderer _weaponSprite;
        private int _lastWeaponVisualId = int.MinValue;
        private Tween _swapVisualTween;
        private Quaternion _weaponVisualRestRotation;
        private Vector3 _weaponVisualRestScale;

        public bool FaceLeft { get; private set; }
        public bool IsLocalPlayer { get; private set; }
        public int PlayerId { get; private set; } = -1;
        public Weapon Weapon { get; private set; }

        [SerializeField] private DetectArea detectGrounder;
        [SerializeField] private Transform visualPivot;
        [SerializeField] private WeaponSOList visualCatalog;
        [field: SerializeField] public Rigidbody2D RbCompo { get; private set; }
        [field: SerializeField] public AgentInputReader InputReader { get; private set; }
        [field: SerializeField] public AgentMovement MoveCompo { get; private set; }
        [field: SerializeField] public WeaponAttackModule AttackModule { get; private set; }
        [field: SerializeField] public HealthSystem HealthCompo { get; private set; }
        [field: SerializeField] public FlipRenderer FlipRenderer { get; private set; }
        [field: SerializeField] public AgentAnimator AnimCompo { get; private set; }

        private void Awake()
        {
            Weapon = GetComponentInChildren<Weapon>(true);
            WeaponHolder holder = GetComponentInChildren<WeaponHolder>(true);
            _weaponSprite = holder != null ? holder.rendererCompo : null;
            if (_weaponSprite != null)
            {
                _weaponVisualRestRotation = _weaponSprite.transform.localRotation;
                _weaponVisualRestScale = _weaponSprite.transform.localScale;
            }
        }

        private void Start()
        {
            if (!IsLocalPlayer)
                return;


            InputReader.Initalize();

            InputReader.MoveEvent += MoveCompo.SetDirX;
            InputReader.JumpEvent += MoveCompo.Jump;
            InputReader.AttackEvent += AttackModule.Shoot;
            InputReader.ReloadEvent += AttackModule.Reload;

            _initalized = true;

            _client = FindAnyObjectByType<Client>();
            AttackModule.GetClient(_client);

            _packetSender = new PeriodicPacketSender();
            _packetSender.Start(50, OnSend);
        }

        private void Update()
        {
            if (IsLocalPlayer)
            {
                Camera cam = Camera.main;
                if (cam != null && Application.isFocused)
                {
                    Vector3 mouse = Utilites.GetMovePosition();
                    mouse.z = cam.WorldToScreenPoint(transform.position).z;
                    FaceLeft = cam.ScreenToWorldPoint(mouse).x < transform.position.x;
                    FlipRenderer?.SetFacing(FaceLeft);
                }
            }
            else if (_visualState != null && visualPivot != null)
            {
                float angle = Mathf.LerpAngle(visualPivot.eulerAngles.z,
                    _visualState.VisualAngle, Time.deltaTime * 15f);
                visualPivot.rotation = Quaternion.Euler(0f, 0f, angle);

                if (_weaponSprite != null)
                {
                    Vector3 scale = _weaponVisualRestScale;
                    scale.y = visualPivot.right.x < 0f
                        ? -Mathf.Abs(scale.y)
                        : Mathf.Abs(scale.y);
                    _weaponSprite.transform.localScale = scale;
                }
            }

            if (IsLocalPlayer)
                SetAnimation();
            else if (_visualState != null)
            {
                AnimCompo.SetMovementState(_visualState.IsIdle, _visualState.IsRun,
                    _visualState.IsGround, _visualState.VelocityY);
            }
        }

        private void OnDestroy()
        {
            _swapVisualTween?.Kill();
            _packetSender?.Dispose();

            if (_initalized)
            {
                InputReader.MoveEvent -= MoveCompo.SetDirX;
                InputReader.JumpEvent -= MoveCompo.Jump;
                InputReader.AttackEvent -= AttackModule.Shoot;
                InputReader.ReloadEvent -= AttackModule.Reload;

                _initalized = false;
            }
        }

        private void LateUpdate()
        {
            if (IsLocalPlayer || _visualState == null || _weaponSprite == null || visualCatalog == null)
                return;

            if (visualCatalog.list == null) return;
            int id = _visualState.WeaponVisualId;
            WeaponSO data = id >= 0 && id < visualCatalog.list.Count ? visualCatalog.list[id] : null;
            Sprite sprite = data != null ? data.weaponSprite : null;
            if (_weaponSprite.sprite != sprite)
                _weaponSprite.sprite = sprite;

            if (id == _lastWeaponVisualId) return;
            bool changed = _lastWeaponVisualId != int.MinValue;
            _lastWeaponVisualId = id;
            _swapVisualTween?.Kill();
            _weaponSprite.transform.localRotation = _weaponVisualRestRotation;
            if (!changed || data == null || data.swapDelay <= 0f) return;

            Transform visual = _weaponSprite.transform;
            Vector3 end = visual.localEulerAngles;
            end.z += FaceLeft ? -360f : 360f;
            _swapVisualTween = visual.DOLocalRotate(end, data.swapDelay, RotateMode.FastBeyond360)
                .SetEase(Ease.InOutCubic)
                .OnComplete(() => visual.localRotation = _weaponVisualRestRotation);
        }

        private int GetWeaponVisualId()
        {
            if (visualCatalog == null || visualCatalog.list == null || Weapon == null || Weapon.CurrentWeapon == null)
                return -1;

            return visualCatalog.list.IndexOf(Weapon.CurrentWeapon);
        }

        public void InitializeIdentity(int playerId, bool isLocal)
        {
            PlayerId = playerId;
            SetLocalPlayer(isLocal);
        }

        public void SetLocalPlayer(bool isLocal)
        {
            IsLocalPlayer = isLocal;
            foreach (WeaponHolder holder in GetComponentsInChildren<WeaponHolder>(true))
                holder.enabled = isLocal;
        }

        public void ApplyVisualState(VisualPacket state)
        {
            if (IsLocalPlayer || state == null) return;
            _visualState = state;
            FaceLeft = state.FaceLeft;
            FlipRenderer?.SetFacing(FaceLeft);
        }

        private void SetAnimation()
        {
            bool isRunning = MoveCompo.MoveDir.x != 0f;
            AnimCompo.SetMovementState(!isRunning, isRunning,
                detectGrounder.IsDetected.Value, RbCompo.linearVelocityY);
        }

        public void OnSend()
        {
            NetPeer peer = _client != null ? _client.ServerPeer : null;
            if (peer == null || peer.ConnectionState != ConnectionState.Connected || _client.MyPlayerId < 0)
                return;

            PlayerPositionSender.Send(peer, _client.MyPlayerId, transform.position);

            PacketSender.Send(peer, new VisualPacket
            {
                PlayerId = _client.MyPlayerId,
                FaceLeft = FaceLeft,
                VisualAngle = visualPivot != null ? visualPivot.eulerAngles.z : 0f,
                IsIdle = MoveCompo.MoveDir.x == 0,
                IsRun = MoveCompo.MoveDir.x != 0,
                IsGround = detectGrounder.IsDetected.Value,
                VelocityY = RbCompo.linearVelocityY,
                WeaponVisualId = GetWeaponVisualId()
            }, PacketId.Visual, DeliveryMethod.Unreliable);
        }

    }
}
