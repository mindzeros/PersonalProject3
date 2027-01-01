using UnityEngine;

namespace Utilities
{
    public class FlipRenderer : MonoBehaviour
    {
        [SerializeField] private bool isX;
        [SerializeField] private bool isY;
        [SerializeField] private Transform pivotTrm;
        [SerializeField] private Transform scaleTarget;

        public void SetFacing(bool faceLeft)
        {
            if (scaleTarget == null) return;

            Vector3 scale = scaleTarget.localScale;
            scale.x = faceLeft ? -Mathf.Abs(scale.x) : Mathf.Abs(scale.x);
            scaleTarget.localScale = scale;
        }

        public void FlipXScale(Vector2 mouseWorldPos)
        {
            if (scaleTarget == null) return;

            if (isX)
            {
                if (mouseWorldPos.x < pivotTrm.position.x)
                {
                    scaleTarget.localScale = new Vector3(-1, 1, 1);
                }
                else if (mouseWorldPos.x > pivotTrm.position.x)
                {
                    scaleTarget.localScale = new Vector3(1, 1, 1);
                }
            }
            if (isY)
            {
                if (mouseWorldPos.x < pivotTrm.position.x)
                {
                    scaleTarget.localScale = new Vector3(1, -1, 1);
                }
                else if (mouseWorldPos.x > pivotTrm.position.x)
                {
                    scaleTarget.localScale = new Vector3(1, 1, 1);
                }
            }
        }

        public void FlipYScale(Vector2 mouseWorldPos)
        {
            if (scaleTarget == null) return;

            if (isX)
            {
                if (mouseWorldPos.y < pivotTrm.position.y)
                {
                    scaleTarget.localScale = new Vector3(-1, 1, 1);
                }
                else if (mouseWorldPos.y > pivotTrm.position.y)
                {
                    scaleTarget.localScale = new Vector3(1, 1, 1);
                }
            }
            if (isY)
            {
                if (mouseWorldPos.y < pivotTrm.position.y)
                {
                    scaleTarget.localScale = new Vector3(1, -1, 1);
                }
                else if (mouseWorldPos.y > pivotTrm.position.y)
                {
                    scaleTarget.localScale = new Vector3(1, 1, 1);
                }
            }
        }
    }
}
