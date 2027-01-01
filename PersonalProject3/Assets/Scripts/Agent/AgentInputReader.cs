using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Agent
{
    [CreateAssetMenu(fileName = "AgentInputReader", menuName = "SO/Input/AgentInputReader")]
    public class AgentInputReader : ScriptableObject, Controls.IPlayerActions
    {
        private Controls _controls;

        public event Action<Vector2> MoveEvent;
        public event Action JumpEvent;
        public event Action AttackEvent;
        public event Action ReloadEvent;

        public void Initalize()
        {
            if (_controls == null)
            {
                _controls = new Controls();

                _controls.Player.SetCallbacks(this);
            }

            _controls.Player.Enable();
        }

        private void OnEnable() // Edit -> ProjectSetting -> Editor -> When entering Play Mode -> Reload Domain and Scene 아니면 안 돼
        {
            Initalize();
        }

        private void OnDisable()
        {
            _controls.Player.Disable();
            _controls.Player.SetCallbacks(null);
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                Vector2 value = context.ReadValue<Vector2>();
                MoveEvent?.Invoke(value);
            }
            else if (context.canceled)
            {
                MoveEvent?.Invoke(Vector2.zero);
            }
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                JumpEvent?.Invoke();
            }
        }

        public void OnAttack(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                AttackEvent?.Invoke();
            }
        }

        public void OnReload(InputAction.CallbackContext context)
        {
            if (context.performed)
            {
                ReloadEvent?.Invoke();
            }
        }
    }
}