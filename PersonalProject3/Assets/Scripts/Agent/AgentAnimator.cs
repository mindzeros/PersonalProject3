using UnityEngine;

namespace Agent
{
    [RequireComponent(typeof(Animator))]
    public class AgentAnimator : MonoBehaviour
    {
        private readonly int _hashIdle = Animator.StringToHash("Idle");
        private readonly int _hashRun = Animator.StringToHash("Run");
        private readonly int _hashVelocityY = Animator.StringToHash("VelocityY");
        private readonly int _hashIsGround = Animator.StringToHash("IsGround");
        private Animator _animCompo;

        private void Awake()
        {
            _animCompo = GetComponent<Animator>();
        }

        public void SetMovementState(bool isIdle, bool isRun, bool isGround, float velocityY)
        {
            SetIdle(isIdle);
            SetAnimRun(isRun);
            SetAnimIsGround(isGround);
            SetAnimVelocityY(velocityY);
        }

        public void SetIdle(bool value)
        {
            _animCompo?.SetBool(_hashIdle, value);
        }

        public void SetAnimRun(bool value)
        {
            _animCompo?.SetBool(_hashRun, value);
        }

        public void SetAnimVelocityY(float value)
        {
            _animCompo?.SetFloat(_hashVelocityY, value);
        }

        public void SetAnimIsGround(bool value)
        {
            _animCompo?.SetBool(_hashIsGround, value);
        }
    }
}
