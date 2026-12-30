using System;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ConsumableItemBase]
    /// Item Medkit (Tombol E / H): memulihkan +25 HP darah player dengan cooldown 1.5 detik
    /// dan otomatis terkunci pada misi "No Medkit" (Misi 4 Toxic Fog).
    /// </summary>
    public sealed class MedkitItem : ConsumableItemBase
    {
        public const int HealAmount = 25;
        private const float MissionCooldownSeconds = 1.5f;
        private const float TrainingCooldownSeconds = 0.6f;

        private readonly PlayerSurvivor _player;
        private readonly Func<bool> _isMatchEnded;
        private readonly Func<bool> _isTrainingMode;
        private readonly Func<bool> _isNoMedkitMode;
        private readonly Func<int> _getOwnedMedkits;
        private readonly Func<bool> _consumeMedkitFromInventory;
        private readonly Func<IAudioService> _getAudio;
        private readonly Action<int> _onUsed;

        private float _cooldownTimer;

        public override string ItemName => "MEDKIT";
        public override string HotkeyLabel => "E";
        public float CooldownRemaining => _cooldownTimer;

        public MedkitItem(
            PlayerSurvivor player,
            Func<bool> isMatchEnded,
            Func<bool> isTrainingMode,
            Func<bool> isNoMedkitMode,
            Func<int> getOwnedMedkits,
            Func<bool> consumeMedkitFromInventory,
            Func<IAudioService> getAudio,
            Action<int> onUsed)
        {
            _player = player;
            _isMatchEnded = isMatchEnded;
            _isTrainingMode = isTrainingMode;
            _isNoMedkitMode = isNoMedkitMode;
            _getOwnedMedkits = getOwnedMedkits;
            _consumeMedkitFromInventory = consumeMedkitFromInventory;
            _getAudio = getAudio;
            _onUsed = onUsed;
        }

        public void ResetCooldown() => _cooldownTimer = 0f;

        public void TickCooldown(float deltaTime)
        {
            if (_cooldownTimer > 0f) _cooldownTimer -= deltaTime;
        }

        public override bool CanUse()
        {
            if (_player == null || _player.IsDead || _isMatchEnded() || _isNoMedkitMode() || _cooldownTimer > 0f)
                return false;

            if (_isTrainingMode()) return true;
            return _getOwnedMedkits() > 0 && _player.CurrentHp < _player.MaxHp;
        }

        /// <summary>Fungsi memakai Medkit untuk memulihkan +25 HP player.</summary>
        public override bool Use()
        {
            if (!CanUse()) return false;

            if (_isTrainingMode())
            {
                _player.PrepareHpIfFullForTrainingHeal(HealAmount);
                _player.Heal(HealAmount);
                _cooldownTimer = TrainingCooldownSeconds;
                _getAudio?.Invoke()?.PlayHealSfx();
                _onUsed?.Invoke(HealAmount);
                return true;
            }

            if (!_consumeMedkitFromInventory()) return false;

            _player.Heal(HealAmount);
            _cooldownTimer = MissionCooldownSeconds;
            _getAudio?.Invoke()?.PlayHealSfx();
            _onUsed?.Invoke(HealAmount);
            return true;
        }
    }
}
