using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

namespace Combat.Weapon
{
    public class Weapon : MonoBehaviour
    {
        private CancellationTokenSource _cts;

        [Header("Settings")]
        [field: SerializeField] public WeaponSO CurrentWeapon { get; private set; }

        [Header("Components")]
        [SerializeField] private WeaponHolder weaponHolder;
        [SerializeField] private WeaponAttackModule AttackModule;

        public bool HasSwapCompleted { get; private set; }
        public event Action<WeaponSO> OnChangeWeapon;

        private void Awake()
        {
            _cts = new CancellationTokenSource();
        }

        private void Start()
        {
            if (CurrentWeapon != null)
            {
                OnChangeWeapon += AttackModule.Init;
            }

            ChangeWeapon(CurrentWeapon);
        }

        private void OnDestroy()
        {
            _cts?.Cancel();
            _cts?.Dispose();

            if (CurrentWeapon != null)
            {
                OnChangeWeapon -= AttackModule.Init;
            }
        }

        public void ChangeWeapon(WeaponSO data)
        {
            CurrentWeapon = data;
            weaponHolder.ChangeVisual(data);

            OnChangeWeapon?.Invoke(data);
            AttackModule.SwapWeaponAsync(_cts.Token).Forget();
        }
    }
}
