using System;
using Outbreak.Core;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Interface Implementation &amp; Encapsulation — Materi Minggu 4 &amp; 7 TP304]
    /// Mengimplementasikan kontrak <see cref="IUpgradeable"/> untuk satu Hero (Lv 1 hingga Lv 5).
    /// Setiap kenaikan level terenkapsulasi di sini dan divalidasi biayanya melalui delegate pembayaran Cash.
    /// </summary>
    public sealed class HeroUpgradeSlot : IUpgradeable
    {
        private readonly int _heroIndex;
        private readonly Func<bool> _isHeroUnlocked;
        private readonly Func<int, bool> _trySpendCash;
        private int _level = HeroUpgradeRules.MinLevel;

        public int HeroIndex => _heroIndex;
        public int CurrentLevel => _level;
        public int MaxLevel => HeroUpgradeRules.MaxLevel;
        public bool IsMaxLevel => _level >= MaxLevel;
        public int NextUpgradeCost => IsMaxLevel ? 0 : HeroUpgradeRules.GetCostForNextLevel(_level);

        public HeroUpgradeSlot(int heroIndex, Func<bool> isHeroUnlocked, Func<int, bool> trySpendCash)
        {
            _heroIndex = heroIndex;
            _isHeroUnlocked = isHeroUnlocked;
            _trySpendCash = trySpendCash;
        }

        /// <summary>Mencoba menaikkan level Hero sebesar +1 jika sudah terbuka, belum maksimal, dan Cash cukup.</summary>
        public bool TryUpgrade()
        {
            if (_isHeroUnlocked == null || !_isHeroUnlocked()) return false;
            if (IsMaxLevel) return false;

            int cost = NextUpgradeCost;
            if (_trySpendCash == null || !_trySpendCash(cost)) return false;

            _level++;
            return true;
        }

        /// <summary>Menaikkan level Hero sebesar +1 gratis tanpa memotong Cash (dipakai hadiah Hero Upgrade Core di Event Shop).</summary>
        public bool TryUpgradeFree()
        {
            if (_isHeroUnlocked == null || !_isHeroUnlocked()) return false;
            if (IsMaxLevel) return false;
            _level++;
            return true;
        }

        /// <summary>Mengatur level Hero secara aman (dipakai oleh profil demo AllUnlocked / reset).</summary>
        public void SetLevelClamped(int level)
        {
            _level = HeroUpgradeRules.ClampLevel(level);
        }
    }
}
