using UnityEngine;

namespace Combat.Weapon
{
    [CreateAssetMenu(fileName = "WeaponData", menuName = "SO/Combat/WeaponData")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Info")]
        public int weaponId;
        public string weaponName;
        public Sprite weaponSprite;

        [Header("Settings")]
        public int damage;
        public int ammo;
        public float swapDelay;
        public float attackDelay;
        public float reloadDelay;
        public GameObject bulletPrefab;

        private void OnValidate()
        {
            weaponName = name;
        }
    }
}
