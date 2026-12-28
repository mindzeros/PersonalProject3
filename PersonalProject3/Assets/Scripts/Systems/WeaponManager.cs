using Combat.Weapon;
using System.Collections.Generic;
using UnityEngine;

namespace System
{
    public class WeaponManager : MonoBehaviour
    {
        private List<WeaponSO> _weaponList = new List<WeaponSO>();

        [SerializeField] private WeaponSOList weaponListData;

        public IReadOnlyList<WeaponSO> WeaponList => _weaponList;

        public void InitalizeWeaponList()
        {
            _weaponList = new List<WeaponSO>(weaponListData.list);
        }

        public void ShuffleWeapon()
        {
            Random rand = new Random();

            for (int i = _weaponList.Count - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                (_weaponList[i], _weaponList[j]) = (_weaponList[j], _weaponList[i]);
            }
        }
    }
}
