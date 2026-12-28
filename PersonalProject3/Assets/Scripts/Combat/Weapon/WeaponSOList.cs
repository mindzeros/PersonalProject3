using System.Collections.Generic;
using UnityEngine;

namespace Combat.Weapon
{
    [CreateAssetMenu(fileName = "WeaponSOList", menuName = "SO/Combat/WeaponSOList")]
    public class WeaponSOList : ScriptableObject
    {
        public List<WeaponSO> list = new List<WeaponSO>();
    }
}
