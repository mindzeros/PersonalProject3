using CoreLib;
using UnityEngine;
using UnityEngine.InputSystem;

namespace System
{
    public class HealthSystem : MonoBehaviour, IDamageable
    {
        [SerializeField, Range(0, 100)] private int defualtHealth = 100;

        public bool IsDead { get; private set; }
        public NotifyValue<int> Health = new NotifyValue<int>();
        public event Action OnDead;
        public event Action OnHealed;

        private void Awake()
        {
            Health.Value = defualtHealth;
        }

        public void TakeDamage(int damage)
        {
            if (IsDead)
            {
                return;
            }

            Health.Value -= damage;

            if (Health.Value <= 0)
            {
                IsDead = true;
                OnDead?.Invoke();
            }
        }

        public void TakeHeal(int heal)
        {
            if (IsDead)
            {
                return;
            }

            Health.Value += heal;
            OnHealed?.Invoke();
        }
    }
}
