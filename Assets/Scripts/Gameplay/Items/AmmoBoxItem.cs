using System;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ConsumableItemBase]
    /// Item Kotak Peluru / Ammo Box (Tombol Q): membuka 1 kotak berisi +30 peluru cadangan
    /// dan langsung memulai reload otomatis jika magasin senjata sedang kosong.
    /// </summary>
    public sealed class AmmoBoxItem : ConsumableItemBase
    {
        public const int RoundsPerBox = 30;

        private readonly PlayerSurvivor _player;
        private readonly PlayerWeaponController _weaponController;
        private readonly Func<bool> _isMatchEnded;
        private readonly Func<bool> _isTrainingMode;
        private readonly Func<bool> _openAmmoBoxFromInventory;
        private readonly Func<IAudioService> _getAudio;
        private readonly Action<int> _onUsed;

        public override string ItemName => "AMMO BOX";
        public override string HotkeyLabel => "Q";

        public AmmoBoxItem(
            PlayerSurvivor player,
            PlayerWeaponController weaponController,
            Func<bool> isMatchEnded,
            Func<bool> isTrainingMode,
            Func<bool> openAmmoBoxFromInventory,
            Func<IAudioService> getAudio,
            Action<int> onUsed)
        {
            _player = player;
            _weaponController = weaponController;
            _isMatchEnded = isMatchEnded;
            _isTrainingMode = isTrainingMode;
            _openAmmoBoxFromInventory = openAmmoBoxFromInventory;
            _getAudio = getAudio;
            _onUsed = onUsed;
        }

        public override bool CanUse()
        {
            return _player != null && !_player.IsDead && !_isMatchEnded();
        }

        /// <summary>Fungsi membuka kotak peluru (+30 peluru cadangan).</summary>
        public override bool Use()
        {
            if (!CanUse()) return false;
            IAudioService audio = _getAudio?.Invoke();

            if (_isTrainingMode())
            {
                _weaponController.AddTrainingReserveAmmo(RoundsPerBox);
                audio?.PlayAmmoPickupSfx();
                _onUsed?.Invoke(RoundsPerBox);
                return true;
            }

            if (!_openAmmoBoxFromInventory()) return false;

            if (_weaponController.CurrentMag <= 0 && !_weaponController.IsReloading)
            {
                _weaponController.StartReload(audio);
            }
            else
            {
                audio?.PlayAmmoPickupSfx();
            }

            _onUsed?.Invoke(RoundsPerBox);
            return true;
        }
    }
}
