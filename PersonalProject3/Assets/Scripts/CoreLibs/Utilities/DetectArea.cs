using CoreLib;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utilities
{
    [RequireComponent(typeof(BoxCollider2D))]
    public class DetectArea : MonoBehaviour
    {
        public NotifyValue<bool> IsDetected = new NotifyValue<bool>();
        public event Action OnDetected;
        private readonly HashSet<Collider2D> _contacts = new();
        private Rigidbody2D _body;

        private void Awake()
        {
            _body = GetComponentInParent<Rigidbody2D>();
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.isTrigger || (_body != null && collision.attachedRigidbody == _body))
                return;

            bool wasDetected = _contacts.Count > 0;
            _contacts.Add(collision);
            IsDetected.Value = _contacts.Count > 0;
            if (!wasDetected && IsDetected.Value)
                OnDetected?.Invoke();
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            _contacts.Remove(collision);
            IsDetected.Value = _contacts.Count > 0;
        }

        private void OnDisable()
        {
            _contacts.Clear();
            IsDetected.Value = false;
        }
    }
}
