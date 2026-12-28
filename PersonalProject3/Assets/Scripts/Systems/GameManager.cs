using Server;
using UnityEngine;

namespace System
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;

        [field: SerializeField] public MatchManager MatchManager;
        [field: SerializeField] public WeaponManager WeaponManager;
        [field: SerializeField] public ClientPlayerManager ClientPlayerManager;

        private void Awake()
        {
            #region Singleton
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            #endregion

            MatchManager.OnMatchStarted += WeaponManager.InitalizeWeaponList;
            MatchManager.OnMatchStarted += WeaponManager.ShuffleWeapon;
        }

        private void OnDestroy()
        {
            MatchManager.OnMatchStarted -= WeaponManager.InitalizeWeaponList;
            MatchManager.OnMatchStarted -= WeaponManager.ShuffleWeapon;
        }
    }
}
