using UnityEngine;
using Utilities;

namespace Agent
{
    public class AgentMovement : MonoBehaviour
    {
        private float _timeAir;
        private Vector2 _moveDir;
        private float _jumpRequestedUntil = float.NegativeInfinity;
        private const float JumpBufferSeconds = 0.1f;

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
                if (Time.time <= _jumpRequestedUntil && detectArea.IsDetected.Value)
                {
                    rbCompo.AddForceY(jumpForce, ForceMode2D.Impulse);
                    _jumpRequestedUntil = float.NegativeInfinity;
                }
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
            _jumpRequestedUntil = Time.time + JumpBufferSeconds;
        }

        private void AddGravityToRb()
        {
            _timeAir = detectArea.IsDetected.Value ? 0f : _timeAir + Time.fixedDeltaTime;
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
