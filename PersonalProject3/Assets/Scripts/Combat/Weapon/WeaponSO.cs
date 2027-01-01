using UnityEngine;

namespace Combat.Weapon
{
    public enum ShootType
    {
        Press = 0,
        Hold = 1
    }

    public enum AttackType
    {
        None = 0,
        Hitscan = 1,
        Projectile = 2,
        Sword = 3,
    }

    [CreateAssetMenu(fileName = "WeaponData", menuName = "SO/Combat/WeaponData")]
    public class WeaponSO : ScriptableObject
    {
        [Header("Infomation")]
        public string weaponName;
        public Sprite weaponSprite;
        public ShootType shootType;
        public AttackType attackType;
        public Vector3 firePos;

        [Header("Settings")]
        public int damage;
        public float attackLength;
        public int ammo;
        public int reserveAmmo;
        public int maxAmmo;
        public float velocity;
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
