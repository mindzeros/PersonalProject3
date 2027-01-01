using CoreLibs.Utilities;
using UnityEngine;

namespace Combat.Weapon
{
    public class WeaponHolder : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float rotateSpeed = 10f;

        [Header("Components")]
        [field: SerializeField] public SpriteRenderer rendererCompo;

        private void Update()
        {
            if (!Application.isFocused) return;
            RotateVisual();
        }

        private void RotateVisual()
        {
            Transform pivot = transform.parent;

            Vector3 screen = Utilites.GetMovePosition();
            screen.z = Camera.main.WorldToScreenPoint(pivot.position).z;
            Vector3 distance = Camera.main.ScreenToWorldPoint(screen) - pivot.position;

            float angle = Mathf.Atan2(distance.y, distance.x) * Mathf.Rad2Deg;
            float z = Mathf.LerpAngle(pivot.eulerAngles.z, angle, Time.deltaTime * rotateSpeed);
            pivot.rotation = Quaternion.Euler(0f, 0f, z);

            if (rendererCompo == null) return;

            if (pivot.right.x < 0f)
            {
                rendererCompo.transform.localScale = new Vector3(1, -1, 1);
            }
            else
            {
                rendererCompo.transform.localScale = new Vector3(1, 1, 1);
            }
        }

        public void ChangeVisual(WeaponSO data)
        {
            rendererCompo.sprite = data.weaponSprite;
        }
    }
}
