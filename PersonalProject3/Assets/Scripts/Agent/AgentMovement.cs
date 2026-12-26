using UnityEngine;
using Utilities;

namespace Agent
{
    public class AgentMovement : MonoBehaviour
    {
        private float _timeAir;
        private Vector2 _moveDir;

        [Header("Settings")]
        [SerializeField] private float speed;
        [SerializeField] private float jumpForce;
        [SerializeField] private float extraGravity;
        [SerializeField] private float gravityDelay;

        [Header("Components")]
        [SerializeField] private Rigidbody2D rbCompo;
        [SerializeField] private DetectArea detectArea;

        private void FixedUpdate()
        {
            if (rbCompo != null)
            {
                rbCompo.linearVelocityX = _moveDir.x * speed;
            }

            AddGravityToRb();
            ApplyVelocity();
        }

        public void SetDirX(Vector2 dir)
        {
            _moveDir = dir;
        }

        public void Jump()
        {
            if (rbCompo == null) return;

            if (detectArea.IsDetected.Value)
                rbCompo.AddForceY(jumpForce, ForceMode2D.Impulse);
        }

        private void AddGravityToRb()
        {
            _timeAir = detectArea.IsDetected.Value ? 10 : _timeAir += Time.fixedDeltaTime;
        }

        private void ApplyVelocity()
        {
            if (_timeAir > gravityDelay)
            {
                Vector2 gravityDir = -transform.up;
                rbCompo.AddForceY(gravityDir.y * (extraGravity * Time.fixedDeltaTime));
            }
        }
    }
}
