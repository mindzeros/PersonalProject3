using DG.Tweening;
using UnityEngine;

namespace Combat.Weapon
{
    public class WeaponSwapMotion : MonoBehaviour
    {
        private Tween _rotationTween;

        public void RotateWeapon(Transform target, Vector2 dir, float completeTime, Ease mode)
        {
            if (target == null || completeTime <= 0f) return;
            if (_rotationTween != null && _rotationTween.IsActive()) return;

            Vector3 endVec = target.localEulerAngles;

            if (dir.x >= 1)
            {
                endVec.z -= 360f;
            }
            else
            {
                endVec.z += 360f;
            }

            _rotationTween = target.DOLocalRotate(endVec, completeTime, RotateMode.FastBeyond360).SetEase(mode);
        }

        private void OnDestroy()
        {
            _rotationTween?.Kill();
        }
    }
}