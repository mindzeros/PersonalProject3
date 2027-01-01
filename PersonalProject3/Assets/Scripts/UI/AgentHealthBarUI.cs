using DG.Tweening;
using System;
using UnityEngine;

namespace UI
{
    public class AgentHealthBarUI : MonoBehaviour
    {
        [SerializeField] private float duration = 0.2f;
        [SerializeField] private Ease easeMode = Ease.OutQuad;
        [SerializeField] private Transform targetUI;
        [SerializeField] private HealthSystem healthSystem;
        [SerializeField, Min(0f)] private float maxScaleX = 2f;

        private Tween _scaleTween;
        private HealthSystem _subscribedHealth;

        private void OnEnable()
        {
            if (healthSystem == null)
                healthSystem = GetComponentInParent<HealthSystem>();

            Subscribe();
        }

        public void Bind(HealthSystem ownerHealth)
        {
            Unsubscribe();
            healthSystem = ownerHealth;
            if (isActiveAndEnabled)
                Subscribe();
        }

        private void Subscribe()
        {
            if (healthSystem == null || _subscribedHealth == healthSystem) return;
            _subscribedHealth = healthSystem;
            _subscribedHealth.Health.OnValueChanged += UpdateUI;
            RefreshImmediate();
        }

        private void Unsubscribe()
        {
            if (_subscribedHealth != null)
                _subscribedHealth.Health.OnValueChanged -= UpdateUI;
            _subscribedHealth = null;
            _scaleTween?.Kill();
            _scaleTween = null;
        }

        private void Start() => RefreshImmediate();

        private void OnDisable()
        {
            Unsubscribe();
        }

        private float GetScaleX(int health)
        {
            if (healthSystem == null || healthSystem.MaxHealth <= 0) return 0f;
            return Mathf.Clamp01((float)health / healthSystem.MaxHealth) * maxScaleX;
        }

        private void RefreshImmediate()
        {
            if (healthSystem == null || targetUI == null) return;
            _scaleTween?.Kill();
            Vector3 scale = targetUI.localScale;
            scale.x = GetScaleX(healthSystem.Health.Value);
            targetUI.localScale = scale;
        }

        public void UpdateUI(int previous, int next)
        {
            if (targetUI == null) return;
            _scaleTween?.Kill();
            _scaleTween = targetUI.DOScaleX(GetScaleX(next), duration).SetEase(easeMode);
        }
    }
}
