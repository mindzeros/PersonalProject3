using CoreLib;
using UnityEngine;

namespace System
{
    public class HealthSystem : MonoBehaviour, IDamageable
    {
        [SerializeField, Range(0, 100)] private int maxHealth = 100;

        public bool IsDead { get; private set; }
        public bool IsServerAuthoritative { get; private set; }
        public int MaxHealth => maxHealth;
        public NotifyValue<int> Health = new NotifyValue<int>();
        public event Action OnDead;
        public event Action OnHealed;

        private void Awake()
        {
            Health.Value = maxHealth;
        }

        public void UseServerHealth()
        {
            IsServerAuthoritative = true;
        }

        public void ApplyHealth(int health)
        {
            if (IsDead) return;

            int previous = Health.Value;
            Health.Value = Mathf.Clamp(health, 0, maxHealth);

            if (!IsDead && Health.Value == 0)
            {
                IsDead = true;
                OnDead?.Invoke();
            }
            else if (Health.Value > previous && !IsDead)
            {
                OnHealed?.Invoke();
            }
        }

        public void TakeDamage(int damage)
        {
            if (IsServerAuthoritative || IsDead || damage <= 0)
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
            if (IsServerAuthoritative || IsDead || heal <= 0 || Health.Value >= maxHealth)
            {
                return;
            }

            Health.Value += heal;
            OnHealed?.Invoke();
        }
    }
}
