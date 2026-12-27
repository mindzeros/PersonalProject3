using System;
using UnityEngine;

namespace Combat.Weapon
{
    public class Weapon : MonoBehaviour
    {
        public event Action OnChangeWeapon;
        
        [field: SerializeField] public WeaponSO CurrentWeapon { get; private set; }

        public void ChangeWeapon(WeaponSO data)
        {
            CurrentWeapon = data;
            OnChangeWeapon?.Invoke();
        }
    }
}
