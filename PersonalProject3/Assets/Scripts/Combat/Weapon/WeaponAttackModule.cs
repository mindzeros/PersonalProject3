using CoreLibs.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LiteNetLib;
using Player;
using Server;
using Server.Packet;
using System;
using System.Threading;
using UnityEngine;

namespace Combat.Weapon
{
    public class WeaponAttackModule : MonoBehaviour, IServerSender
    {
        private int _otherPlayerId;
        private Client _client;

        private float _timer;
        private int _damage;
        private float _attackLength;
        private float _swapDelay;
        private float _attackDelay;
        private float _reloadDelay;
        private float _bulletVelocity;
        private ShootType _shootType;
        private AttackType _attackType;
        private GameObject _bullet;
        private CancellationTokenSource _cts;

        [SerializeField] private Transform firePos;
        [SerializeField] private LayerMask hitLayer;
        [SerializeField] private SpriteRenderer weaponVisual;
        [SerializeField] private WeaponSwapMotion swapMotion;
        [SerializeField] private Weapon weapon;

        public int CurrentAmmo { get; private set; }
        public int ReserveAmmo { get; private set; }
        public int MaxAmmo { get; private set; }
        public bool HasSwapCompleted { get; private set; }
        public bool IsReloading { get; private set; }
        public bool HasShot { get; private set; }
        public event Action<WeaponSO> OnShot;
        public event Action<WeaponSO> OnReloaded;
        public event Action OnSwap;

        private void Start()
        {
            _cts = new CancellationTokenSource();
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();
        }

        private void Update()
        {
            if (_shootType == ShootType.Hold)
            {
                HasShot = false;

                _timer += Time.deltaTime;

                if (_timer >= _attackDelay)
                {
                    HasShot = true;
                }
            }
        }

        public void Init(WeaponSO data)
        {
            _shootType = data.shootType;
            _attackType = data.attackType;
            
            if (_attackType == AttackType.None)
            {
                return;
            }
            else if (_attackType == AttackType.Hitscan)
            {
                _damage = data.damage;
                _attackLength = data.attackLength;
                CurrentAmmo = data.ammo;
                ReserveAmmo = data.reserveAmmo;
                MaxAmmo = data.maxAmmo;
                _swapDelay = data.swapDelay;
                _attackDelay = data.attackDelay;
                _reloadDelay = data.reloadDelay;
            }
            else if (_attackType == AttackType.Projectile)
            {
                CurrentAmmo = data.ammo;
                ReserveAmmo = data.reserveAmmo;
                MaxAmmo = data.maxAmmo;
                _swapDelay = data.swapDelay;
                _attackDelay = data.attackDelay;
                _reloadDelay = data.reloadDelay;
                _bulletVelocity = data.velocity;
                _bullet = data.bulletPrefab;
            }
            else
            {
                _damage = data.damage;
                _attackLength = data.attackLength;
                _swapDelay = data.swapDelay;
                _attackDelay = data.attackDelay;
            }
        }

        public void GetClient(Client client)
        {
            _client = client;
        }

        public void Reload()
        {
            if (!IsReloading && HasShot && HasSwapCompleted && CurrentAmmo < MaxAmmo && ReserveAmmo > 0)
            {
                ReloadAsync(_cts.Token).Forget();
            }
        }

        private async UniTask ReloadAsync(CancellationToken token)
        {
            try
            {
                IsReloading = true;

                await UniTask.WaitForSeconds(_reloadDelay);

                if (IsReloading)
                {
                    int neededAmmo = MaxAmmo - CurrentAmmo;
                    int ammoToLoad = Mathf.Min(neededAmmo, ReserveAmmo);

                    CurrentAmmo += ammoToLoad;
                    ReserveAmmo -= ammoToLoad;
                }
            }
            catch (OperationCanceledException e)
            {
                Debug.Log("Error Message :" + e.Message);
            }
            finally
            {
                IsReloading = false;
                OnReloaded?.Invoke(weapon.CurrentWeapon);
            }
        }

        public async UniTask SwapWeaponAsync(CancellationToken token)
        {
            try
            {
                OnSwap?.Invoke();
                swapMotion.RotateWeapon(weaponVisual.transform, Camera.main.ScreenToWorldPoint(Utilites.GetMovePosition()), _swapDelay, Ease.InOutCubic);
                await UniTask.WaitForSeconds(_swapDelay);
                HasSwapCompleted = true;
            }
            catch (OperationCanceledException e)
            {
                Debug.Log("Error Message :" + e.Message);
            }
            finally
            {
                HasSwapCompleted = true;
            }
        }

        public void Shoot()
        {
            if (!IsReloading && HasShot && HasSwapCompleted && CurrentAmmo > 0)
            {
                _timer = 0;


                if (_attackType == AttackType.None)
                {
                    return;
                }
                else if (_attackType == AttackType.Hitscan)
                {
                    Vector3 start = transform.position;
                    Vector3 direction = weapon.transform.right.normalized;
                    Vector3 end = start + direction * _attackLength;
                    RaycastHit2D hit = Physics2D.Raycast(firePos.position, end, hitLayer);

                    if (hit.collider != null && hit.collider.TryGetComponent(out PlayerController playerController))
                    {
                        playerController.HealthCompo.TakeDamage(_damage);
                        _otherPlayerId = playerController.PlayerId;
                        OnSend();
                    }
                }
                else if (_attackType == AttackType.Projectile)
                {
                    GameObject bullet = Instantiate(_bullet, firePos.position, weapon.transform.localRotation); // 나중에 풀링으로 고치기
                    bullet.GetComponent<Rigidbody2D>().AddForce(bullet.transform.right.normalized * _bulletVelocity, ForceMode2D.Impulse);
                }

                CurrentAmmo = Mathf.Max(0, CurrentAmmo - 1);

#if UNITY_EDITOR
                Debug.Log($"Current Ammo: {CurrentAmmo}, Reserve Ammo: {ReserveAmmo}");
#endif

                OnShot?.Invoke(weapon.CurrentWeapon);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Vector3 start = transform.position;
            Vector3 direction = weapon.transform.right;
            Vector3 end = start + direction * _attackLength;
            Gizmos.DrawLine(firePos.position, end);
            Gizmos.color = Color.white;
        }

        public void OnSend()
        {
            NetPeer peer = _client != null ? _client.ServerPeer : null;
            if (peer == null || peer.ConnectionState != ConnectionState.Connected || _client.MyPlayerId < 0)
                return;

            PacketSender.Send(peer, new PlayerDamagePacket
                {
                    PlayerId = _otherPlayerId,
                    Damage = _damage
                },
                PacketId.PlayerDamage,
                DeliveryMethod.Unreliable
                );
        }
    }
}
