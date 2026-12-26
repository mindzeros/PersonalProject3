using CoreLib;
using System;
using UnityEngine;

namespace Utilities
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DetectArea : MonoBehaviour
    {
        public NotifyValue<bool> IsDetected = new NotifyValue<bool>();
        public event Action OnDetected;

        private void OnTriggerEnter2D(Collider2D collision)
        {
            IsDetected.Value = true;
            OnDetected?.Invoke();
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            IsDetected.Value = false;
        }
    }
}
