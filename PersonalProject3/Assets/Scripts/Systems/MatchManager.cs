using UnityEngine;

namespace System
{
    public class MatchManager : MonoBehaviour
    {
        public event Action OnMatchStarted;
        public event Action OnMatchFinished;

        private void Start()
        {
            OnMatchStarted?.Invoke();
        }
    }
}
