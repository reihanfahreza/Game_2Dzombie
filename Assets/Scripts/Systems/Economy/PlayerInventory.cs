using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Encapsulation, Composition &amp; Single Responsibility — Materi Minggu 4, 9, 10 TP304]
    /// Mengelola seluruh aset ekonomi dan inventaris pemain secara aman dengan validasi:
    /// - Uang (Cash), Medkit, Peluru cadangan (Ammo), Kotak Peluru (Ammo Box), Revive
    /// - Kepemilikan 7 Hero (0 ALEKK gratis starter, 3 VEX hadiah Day 7, lainnya dibuka dengan Cash)
    /// - Level Upgrade tiap Hero (Lv 1–5) melalui komposisi array <see cref="HeroUpgradeSlot"/> (<see cref="IUpgradeable"/>)
    /// - Senjata aktif otomatis menyatu dengan Hero yang dipilih (<see cref="HeroProfile.SignatureWeaponIndex"/>)!
    /// </summary>
    public sealed class PlayerInventory
    {
        public const int AmmoBoxRounds = 30;

        private int _cash = 100;
        private int _totalCashEarned;
        private int _medkits = 2;
        private int _reserveAmmo = 30;
        private int _ammoBoxes = 1;
        private int _revives;
        private int _eventTokens = 2;

        private readonly bool[] _unlockedHeroes = new bool[HeroCatalog.Count];
        private readonly HeroUpgradeSlot[] _heroUpgrades = new HeroUpgradeSlot[HeroCatalog.Count];
        private int _selectedHeroIndex;

        // --- Read-Only Properties (Encapsulation) ---
        public int Cash => _cash;
        public int TotalCashEarned => _totalCashEarned;
        public int OwnedMedkits => _medkits;
        public int OwnedAmmo => _reserveAmmo;
        public int OwnedAmmoBoxes => _ammoBoxes;
        public int OwnedRevives => _revives;
        public int EventTokens => _eventTokens;
        public int SelectedHeroIndex => _selectedHeroIndex;

        /// <summary>Senjata aktif otomatis menyatu mengikuti senjata khas milik Hero yang sedang dipakai!</summary>
        public int ActiveGunIndex => HeroCatalog.Get(_selectedHeroIndex).SignatureWeaponIndex;

        /// <summary>Alias kompatibilitas UI — sama dengan <see cref="ActiveGunIndex"/>.</summary>
        public int EquippedGunIndex => ActiveGunIndex;

        // Properti kompatibilitas dengan UI lama (mengikuti status kepemilikan Hero pemilik senjata)
        public bool UnlockedDailyGun => IsHeroUnlocked(3); // VEX (HAZMAT — Day 7)
        public bool OwnsButcher => IsHeroUnlocked(2);      // REX (BUTCHER)
        public bool OwnsViper => IsHeroUnlocked(1);        // ERIKA (VIPER)
        public bool OwnsVulcan => IsHeroUnlocked(6);       // HANK (VULCAN)

        public PlayerInventory()
        {
            _unlockedHeroes[0] = true; // ALEKK (Starter) selalu terbuka sejak awal!
            for (int i = 0; i < HeroCatalog.Count; i++)
            {
                int heroIdx = i;
                _heroUpgrades[i] = new HeroUpgradeSlot(heroIdx, () => IsHeroUnlocked(heroIdx), TrySpendCash);
            }
        }

        // ==================== EKONOMI & ITEM KONSUMSI ====================

        /// <summary>Menambah uang pemain (dengan validasi agar tidak jatuh di bawah 0).</summary>
        public void AddCash(int amount)
        {
            if (amount == 0) return;
            _cash = Mathf.Max(0, _cash + amount);
            if (amount > 0) _totalCashEarned += amount;
        }

        /// <summary>Mencoba memotong uang untuk pembelian/upgrade. Mengembalikan false jika uang tidak cukup atau negatif.</summary>
        public bool TrySpendCash(int cost)
        {
            if (cost < 0 || _cash < cost) return false;
            _cash -= cost;
            return true;
        }

        public void AddMedkits(int amount) { if (amount > 0) _medkits += amount; }

        public bool TryConsumeMedkit()
        {
            if (_medkits <= 0) return false;
            _medkits--;
            return true;
        }

        public void AddAmmoBoxes(int boxes) { if (boxes > 0) _ammoBoxes += boxes; }

        public bool TryOpenAmmoBox()
        {
            if (_ammoBoxes <= 0) return false;
            _ammoBoxes--;
            _reserveAmmo += AmmoBoxRounds;
            return true;
        }

        public int ConsumeReserveAmmo(int requested)
        {
            if (_reserveAmmo <= 0 || requested <= 0) return 0;
            int taken = Mathf.Min(_reserveAmmo, requested);
            _reserveAmmo -= taken;
            return taken;
        }

        public void EnsureStarterAmmo(int starterAmount = 30)
        {
            if (_reserveAmmo < starterAmount) _reserveAmmo = starterAmount;
        }

        public void RefundUnusedMagAmmo(int unusedMagBullets)
        {
            if (unusedMagBullets > 0) _reserveAmmo += unusedMagBullets;
        }

        public void AddRevives(int amount) { if (amount > 0) _revives += amount; }

        public bool TryConsumeRevive()
        {
            if (_revives <= 0) return false;
            _revives--;
            return true;
        }

        public void AddEventTokens(int amount) { if (amount > 0) _eventTokens += amount; }

        public bool TrySpendEventTokens(int cost)
        {
            if (cost < 0 || _eventTokens < cost) return false;
            _eventTokens -= cost;
            return true;
        }

        // ==================== 7 HERO & SISTEM UPGRADE LV 1–5 ====================

        /// <summary>Mengecek apakah Hero dengan indeks 0..6 sudah terbuka.</summary>
        public bool IsHeroUnlocked(int heroIndex)
        {
            if (heroIndex < 0 || heroIndex >= _unlockedHeroes.Length) return false;
            return _unlockedHeroes[heroIndex];
        }

        /// <summary>Membuka Hero secara permanen (dipakai saat pembelian berhasil atau klaim Hadiah Day 7 VEX).</summary>
        public void UnlockHero(int heroIndex)
        {
            if (heroIndex >= 0 && heroIndex < _unlockedHeroes.Length)
            {
                _unlockedHeroes[heroIndex] = true;
            }
        }

        /// <summary>Mencoba membeli Hero berbayar dengan Cash.</summary>
        public bool TryBuyHero(int heroIndex)
        {
            HeroProfile profile = HeroCatalog.Get(heroIndex);
            if (IsHeroUnlocked(profile.Index)) return true;
            if (profile.IsDay7Exclusive || profile.UnlockPrice <= 0) return false;
            if (!TrySpendCash(profile.UnlockPrice)) return false;

            _unlockedHeroes[profile.Index] = true;
            return true;
        }

        /// <summary>Memilih karakter Hero aktif (0..6). Hanya mengizinkan Hero yang sudah terbuka.</summary>
        public bool TrySelectHero(int heroIndex)
        {
            heroIndex = Mathf.Clamp(heroIndex, 0, HeroCatalog.Count - 1);
            if (!_unlockedHeroes[heroIndex]) return false;
            _selectedHeroIndex = heroIndex;
            return true;
        }

        /// <summary>Memilih karakter Hero aktif (otomatis membuka jika dipanggil dari automated test / editor preview).</summary>
        public void SelectHero(int heroIndex)
        {
            heroIndex = Mathf.Clamp(heroIndex, 0, HeroCatalog.Count - 1);
            _unlockedHeroes[heroIndex] = true;
            _selectedHeroIndex = heroIndex;
        }

        /// <summary>Mengambil objek <see cref="IUpgradeable"/> untuk Hero tertentu (Lv 1–5).</summary>
        public IUpgradeable GetHeroUpgradeSlot(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)];
        }

        /// <summary>Mengambil level upgrade Hero saat ini (1..5).</summary>
        public int GetHeroLevel(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)].CurrentLevel;
        }

        /// <summary>Level upgrade milik Hero yang sedang aktif dipakai.</summary>
        public int SelectedHeroLevel => GetHeroLevel(_selectedHeroIndex);

        /// <summary>Biaya Cash untuk menaikkan level Hero tertentu ke level selanjutnya (0 jika sudah Lv 5).</summary>
        public int GetNextHeroUpgradeCost(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)].NextUpgradeCost;
        }

        /// <summary>Mengecek apakah Hero tertentu sudah mencapai level maksimal (Lv 5).</summary>
        public bool IsHeroMaxLevel(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)].IsMaxLevel;
        }

        /// <summary>Mencoba menaikkan level Hero (+1) memakai Cash melalui kontrak <see cref="IUpgradeable"/>.</summary>
        public bool TryUpgradeHero(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)].TryUpgrade();
        }

        /// <summary>Mencoba menaikkan level Hero (+1) gratis tanpa Cash (hadiah Event Shop: Hero Upgrade Core).</summary>
        public bool TryUpgradeHeroFree(int heroIndex)
        {
            return _heroUpgrades[Mathf.Clamp(heroIndex, 0, _heroUpgrades.Length - 1)].TryUpgradeFree();
        }

        // ==================== SINKRONISASI SENJATA KHAS (SIGNATURE WEAPON) ====================

        /// <summary>Senjata terbuka otomatis jika Hero pemiliknya sudah terbuka.</summary>
        public bool IsGunUnlocked(int gunIndex)
        {
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gunIndex);
            return IsHeroUnlocked(owner.Index);
        }

        /// <summary>Membuka senjata = membuka Hero pemilik senjata khas tersebut.</summary>
        public void UnlockGun(int gunIndex)
        {
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gunIndex);
            UnlockHero(owner.Index);
        }

        /// <summary>Memasang senjata = otomatis memilih Hero pemilik senjata khas tersebut jika sudah terbuka.</summary>
        public bool TryEquipGun(int gunIndex)
        {
            HeroProfile owner = HeroCatalog.GetOwnerOfWeapon(gunIndex);
            return TrySelectHero(owner.Index);
        }

        /// <summary>Membuka seluruh 7 Hero &amp; stok melimpah untuk profil demo/presentasi AllUnlocked.</summary>
        public void ApplyDemoAllUnlockedProfile()
        {
            _cash = 50000;
            _medkits = 10;
            _reserveAmmo = 500;
            _ammoBoxes = 10;
            _revives = 3;
            _eventTokens = 15;
            for (int i = 0; i < _unlockedHeroes.Length; i++)
            {
                _unlockedHeroes[i] = true;
                _heroUpgrades[i].SetLevelClamped(1);
            }
        }
    }
}
