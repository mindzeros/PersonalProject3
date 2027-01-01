using Combat.Weapon;
using Player;
using Server;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class WeaponUI : MonoBehaviour
    {
        private Weapon _weapon;
        private WeaponAttackModule _attackModule;
        private PlayerController _player;

        [SerializeField] private ClientPlayerManager clientManager;
        [SerializeField] private Image icon;
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private TextMeshProUGUI ammoAmountText;

        private IEnumerator Start()
        {
            yield return null;

            foreach (var player in clientManager.PlayerDict.Values)
            {
                if (player.IsLocalPlayer)
                {
                    _player = player;
                    break;
                }
            }

            _weapon = _player.Weapon;
            _attackModule = _player.AttackModule;

            _player.AttackModule.OnShot += UpdateUI;
            _player.AttackModule.OnReloaded += UpdateUI;
            _weapon.OnChangeWeapon += UpdateUI;

            UpdateUI(_weapon.CurrentWeapon);
        }

        private void OnDestroy()
        {
            if (_player != null)
            {
                _player.AttackModule.OnShot -= UpdateUI;
                _player.AttackModule.OnReloaded -= UpdateUI;
            }
                if (_weapon != null)
            {
                _weapon.OnChangeWeapon -= UpdateUI;
            }
        }

        public void UpdateUI(WeaponSO data)
        {
            if (_weapon == null) return;

            icon.sprite = data.weaponSprite;
            weaponNameText.text = data.weaponName;
            ammoAmountText.text = $"{_attackModule.CurrentAmmo}/{_attackModule.ReserveAmmo}";
        }
    }
}
