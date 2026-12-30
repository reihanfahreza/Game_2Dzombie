using System;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ConsumableItemBase]
    /// Item Revive (maksimal 1x per misi): membangkitkan kembali player dengan HP penuh,
    /// status kebal 2.6 detik, serta melepaskan gelombang dorong (shockwave) yang memukul mundur zombie di sekitar!
    /// </summary>
    public sealed class ReviveItem : ConsumableItemBase
    {
        private const float InvulnerableDuration = 2.6f;
        private const float ShockwaveRadiusX = 320f;
        private const float ShockwavePushDistance = 190f;
        private const float ShockwaveStunSeconds = 0.45f;

        private readonly PlayerSurvivor _player;
        private readonly ZombieSpawner _zombieSpawner;
        private readonly CombatVfxSystem _vfxSystem;
        private readonly Func<int> _getOwnedRevives;
        private readonly Func<bool> _consumeReviveFromInventory;
        private readonly Func<IAudioService> _getAudio;
        private readonly Action _onUsed;

        private bool _usedThisMission;

        public override string ItemName => "REVIVE";
        public override string HotkeyLabel => "AUTO";
        public bool WasUsedThisMission => _usedThisMission;

        public ReviveItem(
            PlayerSurvivor player,
            ZombieSpawner zombieSpawner,
            CombatVfxSystem vfxSystem,
            Func<int> getOwnedRevives,
            Func<bool> consumeReviveFromInventory,
            Func<IAudioService> getAudio,
            Action onUsed)
        {
            _player = player;
            _zombieSpawner = zombieSpawner;
            _vfxSystem = vfxSystem;
            _getOwnedRevives = getOwnedRevives;
            _consumeReviveFromInventory = consumeReviveFromInventory;
            _getAudio = getAudio;
            _onUsed = onUsed;
        }

        public void ResetForNewMission() => _usedThisMission = false;

        /// <summary>Mengecek apakah player berhak mendapat tawaran popup Revive saat darah habis.</summary>
        public bool CanOfferRevive() => !_usedThisMission && _getOwnedRevives() > 0;

        /// <summary>Menandai jatah 1x revive per misi sudah ditawarkan.</summary>
        public void MarkOffered() => _usedThisMission = true;

        public override bool CanUse() => _getOwnedRevives() > 0;

        /// <summary>Fungsi mengeksekusi Revive: HP penuh + kebal 2.6 detik + shockwave dorong zombie.</summary>
        public override bool Use()
        {
            if (!_consumeReviveFromInventory()) return false;

            _player.ReviveWithFullHp(InvulnerableDuration);
            _getAudio?.Invoke()?.PlayHealSfx();
            _vfxSystem?.TriggerScreenShake(0.3f, 11f);
            _zombieSpawner?.PushNearbyZombiesAway(_player.X, ShockwaveRadiusX, ShockwavePushDistance, ShockwaveStunSeconds);
            _onUsed?.Invoke();
            return true;
        }
    }
}
