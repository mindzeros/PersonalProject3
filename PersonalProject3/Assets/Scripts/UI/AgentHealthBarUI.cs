using DG.Tweening;
using System;
using UnityEngine;

namespace UI
{
    public class AgentHealthBarUI : MonoBehaviour
    {
        [SerializeField] private float duration;
        [SerializeField] private Ease easeMode;
        [SerializeField] private Transform targetUI;
        [SerializeField] private HealthSystem healthSystem;

        private void Start()
        {
            if (healthSystem != null)
                healthSystem.Health.OnValueChanged += UpdateUI;
        }

        private void OnDestroy()
        {
            if (healthSystem != null)
                healthSystem.Health.OnValueChanged -= UpdateUI;
        }

        public void UpdateUI(int prev, int next)
        {
            targetUI.transform.DOScaleX(next / 50, duration).SetEase(easeMode);
        }
    }
}
