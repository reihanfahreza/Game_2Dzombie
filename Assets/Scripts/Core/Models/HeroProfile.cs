using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Encapsulation &amp; Single Source of Truth — Aturan Scaling Upgrade Hero Lv 1–5]
    /// Menentukan biaya Cash serta pengali statistik (HP, ATK, dan Kapasitas Magasin) setiap kali Hero di-upgrade.
    /// </summary>
    public static class HeroUpgradeRules
    {
        public const int MinLevel = 1;
        public const int MaxLevel = 5;

        // Biaya Cash untuk naik dari Lv 1->2, 2->3, 3->4, 4->5
        private static readonly int[] UpgradeCosts = { 250, 500, 900, 1400 };
        private static readonly float[] HpMultipliers  = { 1.00f, 1.15f, 1.32f, 1.52f, 1.75f };
        private static readonly float[] AtkMultipliers = { 1.00f, 1.15f, 1.32f, 1.52f, 1.75f };
        private static readonly float[] MagMultipliers = { 1.00f, 1.15f, 1.30f, 1.45f, 1.65f };

        public static int ClampLevel(int level) => Mathf.Clamp(level, MinLevel, MaxLevel);

        public static int GetCostForNextLevel(int currentLevel)
        {
            int lv = ClampLevel(currentLevel);
            if (lv >= MaxLevel) return 0;
            return UpgradeCosts[lv - 1];
        }

        public static float GetHpMultiplier(int level) => HpMultipliers[ClampLevel(level) - 1];
        public static float GetAtkMultiplier(int level) => AtkMultipliers[ClampLevel(level) - 1];
        public static float GetMagMultiplier(int level) => MagMultipliers[ClampLevel(level) - 1];
    }

    /// <summary>
    /// [OOP: Encapsulation &amp; Immutable Data Model — Materi Minggu 3 &amp; 4 TP304]
    /// Menyimpan seluruh atribut profil, statistik dasar, harga buka, dan senjata khas yang menyatu
    /// untuk satu karakter Hero (dari 7 Hero: ALEKK, ERIKA, REX, VEX, LUNA, NOVA, HANK).
    /// </summary>
    public sealed class HeroProfile
    {
        public int Index { get; }
        public string Name { get; }
        public int MaxHp { get; }
        public int AttackPower { get; }
        public int MoveSpeed { get; }
        public string Role { get; }
        public string RoleFilterLabel { get; }
        public string Callsign { get; }
        public string RoleDescription { get; }
        public string TraitTitle { get; }
        public string TraitDescription { get; }

        /// <summary>Indeks senjata khas yang menyatu permanen dengan Hero ini (0..6).</summary>
        public int SignatureWeaponIndex { get; }

        /// <summary>Alias kompatibilitas untuk UI lama — sama dengan <see cref="SignatureWeaponIndex"/>.</summary>
        public int RecommendedGunIndex => SignatureWeaponIndex;

        public string RecommendedGunLabel { get; }
        public string RecommendedGunNote { get; }
        public string GuideAboutText { get; }
        public Color ThemeColor { get; }
        public Color GuideColor { get; }

        /// <summary>Harga Cash untuk membuka Hero (0 jika gratis starter atau hadiah Day 7).</summary>
        public int UnlockPrice { get; }

        /// <summary>Bernilai true jika Hero terbuka otomatis dari Hadiah Harian Hari ke-7 (VEX).</summary>
        public bool IsDay7Exclusive { get; }

        /// <summary>Persentase ketahanan terhadap kabut racun Misi 4 (0..0.65).</summary>
        public float ToxicFogResistance { get; }

        /// <summary>Skala damage dasar relatif terhadap ALEKK (ATK 40 = 1.0x).</summary>
        public float DamageScale => (float)AttackPower / HeroCatalog.ReferenceAttack;

        /// <summary>Skala kecepatan jalan relatif terhadap ALEKK (SPD 235 = 1.0x).</summary>
        public float SpeedScale => (float)MoveSpeed / HeroCatalog.ReferenceSpeed;

        /// <summary>Menghitung Max HP Hero pada level upgrade tertentu (Lv 1–5).</summary>
        public int GetUpgradedMaxHp(int level) => Mathf.RoundToInt(MaxHp * HeroUpgradeRules.GetHpMultiplier(level));

        /// <summary>Menghitung stat ATK Hero pada level upgrade tertentu (Lv 1–5).</summary>
        public int GetUpgradedAttackPower(int level) => Mathf.RoundToInt(AttackPower * HeroUpgradeRules.GetAtkMultiplier(level));

        /// <summary>Menghitung skala damage akhir senjata Hero pada level upgrade tertentu.</summary>
        public float GetUpgradedDamageScale(int level) => DamageScale * HeroUpgradeRules.GetAtkMultiplier(level);

        public HeroProfile(
            int index, string name, int maxHp, int attackPower, int moveSpeed,
            string role, string roleFilterLabel, string callsign, string roleDesc,
            string traitTitle, string traitDesc, int signatureWeaponIndex,
            string weaponLabel, string weaponNote, string guideAboutText,
            Color themeColor, Color guideColor,
            int unlockPrice = 0, bool isDay7Exclusive = false, float toxicFogResistance = 0f)
        {
            Index = index;
            Name = name;
            MaxHp = maxHp;
            AttackPower = attackPower;
            MoveSpeed = moveSpeed;
            Role = role;
            RoleFilterLabel = roleFilterLabel;
            Callsign = callsign;
            RoleDescription = roleDesc;
            TraitTitle = traitTitle;
            TraitDescription = traitDesc;
            SignatureWeaponIndex = signatureWeaponIndex;
            RecommendedGunLabel = weaponLabel;
            RecommendedGunNote = weaponNote;
            GuideAboutText = guideAboutText;
            ThemeColor = themeColor;
            GuideColor = guideColor;
            UnlockPrice = unlockPrice;
            IsDay7Exclusive = isDay7Exclusive;
            ToxicFogResistance = Mathf.Clamp01(toxicFogResistance);
        }
    }

    /// <summary>
    /// Katalog terpusat (Single Source of Truth) berisi seluruh 7 Hero OUTBREAK yang menyatu dengan senjata khasnya:
    /// 0 = ALEKK (LUCKY), 1 = ERIKA (VIPER), 2 = REX (BUTCHER), 3 = VEX (HAZMAT — Day 7),
    /// 4 = LUNA (PHANTOM Sniper), 5 = NOVA (INFERNO Launcher), 6 = HANK (VULCAN Minigun).
    /// </summary>
    public static class HeroCatalog
    {
        public const int Count = 7;
        public const int ReferenceAttack = 40;
        public const int ReferenceSpeed = 235;
        public static readonly int[] StatMaxValues = { 300, 130, 300 }; // HP (up to Lv5 HANK), ATK (up to Lv5 LUNA), SPD

        private static readonly HeroProfile[] Profiles =
        {
            new HeroProfile(
                0, "ALEKK", 110, 44, 240,
                "AXE FIGHTER", "BALANCED", "CRIMSON\nAXEMAN",
                "Fearless starter survivor hurling his spinning CRIMSON FIRE AXE through zombie rows!",
                "CRIMSON AXE STORM [F]", "Hurls a blazing boomerang Fire Axe vortex (-240 CRIT both ways!).",
                0, "CRIMSON AXE", "Signature Fire Axe · 38 DMG · 2x Pierce Throw",
                "Balanced starter survivor armed with his signature CRIMSON Fire & Rescue Axe.\nThrows spinning piercing axes & unleashes Crimson Axe Storm [F]!",
                new Color(0.88f, 0.20f, 0.23f, 1f),
                new Color(0.898f, 0.224f, 0.208f, 1f),
                unlockPrice: 0),

            new HeroProfile(
                1, "ERIKA", 95, 52, 285,
                "KATANA ASSASSIN", "FAST", "CYBER\nBLADE",
                "Blistering cyber-blade assassin unleashing rapid electric-cyan katana waves against Runners!",
                "CYBER KATANA BLITZ [F]", "Invulnerable lightning dash + cyan clones & 3x X-Slash (-310 DMG).",
                3, "CYBER KATANA", "Signature Cyber Blade · 34 DMG · 3x Cleave Wave",
                "High-speed assassin wielding the glowing CYBER KATANA.\nUnleashes 3x piercing cyan slash waves & Cyber Katana Blitz [F]! Unlock with 600 Cash.",
                new Color(0.14f, 0.80f, 0.96f, 1f),
                new Color(0.14f, 0.84f, 1.00f, 1f),
                unlockPrice: 600),

            new HeroProfile(
                2, "REX", 125, 54, 220,
                "SWAT BREACHER", "BREACHER", "COBALT\nBREACHER",
                "Armored SWAT shock trooper wielding the 7-pellet BUTCHER Shotgun to shatter Riot zombies.",
                "BREACH SHOCKWAVE [F]", "Hurls a SWAT Breach Charge: massive knockback + 2.5s STUN!",
                2, "BUTCHER SHOTGUN", "Signature Shotgun · 16x7 Spread · Heavy Knockback",
                "Frontline SWAT breacher armed with the bayonet BUTCHER Combat Shotgun.\nBuilt for Mission 3's Riot Armor hordes! Unlock with 1.000 Cash.",
                new Color(0.23f, 0.62f, 0.97f, 1f),
                new Color(0.23f, 0.62f, 0.97f, 1f),
                unlockPrice: 1000),

            new HeroProfile(
                3, "VEX", 110, 50, 245,
                "BIO-HAZMAT", "HAZMAT", "TOXIC\nSPECIALIST",
                "Quarantine specialist sealed in a bio-suit — cuts Mission 4 Toxic Fog drain by 65%!",
                "BIO-PURGE NOVA [F]", "-65% Toxic Fog resist + Acid Skull Cloud DoT & +25 HP Heal!",
                1, "HAZMAT BIO-RIFLE", "Signature Bio-Rifle · 42 DMG · 45 Mag",
                "Bio-hazard specialist armed with the automatic HAZMAT Bio-Rifle and respirator suit.\nResists 65% of Toxic Fog drain! Unlocked FREE from the Day 7 Daily Chest.",
                new Color(0.95f, 0.79f, 0.15f, 1f),
                new Color(0.95f, 0.79f, 0.15f, 1f),
                unlockPrice: 0, isDay7Exclusive: true, toxicFogResistance: 0.65f),

            new HeroProfile(
                4, "LUNA", 90, 72, 240,
                "MARKSMAN SNIPER", "SNIPER", "VIOLET\nPHANTOM",
                "Precision marksman whose PHANTOM rail-sniper punches straight through 3 zombies in one shot!",
                "ORBITAL RAILGUN [F]", "Piercing 3x sniper + full-screen Purple Railgun Beam (-450 Boss Crit!).",
                5, "PHANTOM SNIPER", "Signature Sniper · 75 DMG · 3x Piercing",
                "Elite marksman carrying the royal-violet PHANTOM Marksman Sniper Rifle.\nEvery round pierces up to 3 zombies at once! Unlock with 1.600 Cash.",
                new Color(0.66f, 0.38f, 1.00f, 1f),
                new Color(0.66f, 0.38f, 1.00f, 1f),
                unlockPrice: 1600),

            new HeroProfile(
                5, "NOVA", 115, 62, 235,
                "PYRO-ENGINEER", "PYRO", "FLAME\nARCHITECT",
                "Fearless pyro-engineer blasting swarms with INFERNO dragon-breath incendiary shells!",
                "NAPALM AIRSTRIKE [F]", "Dragon-breath splash + 5 Shark-Tooth Napalm Rockets from above!",
                6, "INFERNO LAUNCHER", "Signature Pyro Cannon · 52 AoE Splash DMG",
                "Pyro-engineer wielding the pressurized INFERNO Dragon-Breath Launcher.\nEach shot detonates in a fiery 115px area burst! Unlock with 2.200 Cash.",
                new Color(1.00f, 0.49f, 0.15f, 1f),
                new Color(1.00f, 0.49f, 0.15f, 1f),
                unlockPrice: 2200),

            new HeroProfile(
                6, "HANK", 165, 60, 185,
                "HEAVY TANK", "TANK", "IRON\nJUGGERNAUT",
                "Armored juggernaut hauling an 80-round VULCAN Rotary Minigun built to melt Mutant Boss!",
                "IRON JUGGERNAUT [F]", "Hex Energy Shield (-60% DMG) + 5s Unlimited Ammo & 2x Fire Rate!",
                4, "VULCAN MINIGUN", "Signature Heavy LMG · 80 Drum · Boss Killer",
                "Heavy veteran tank with the highest base HP (165) and the 80-round VULCAN Rotary Minigun.\nUpgrade him to crush Mission 5's Mutant Boss! Unlock with 2.800 Cash.",
                new Color(0.46f, 0.73f, 0.31f, 1f),
                new Color(0.486f, 0.776f, 0.231f, 1f),
                unlockPrice: 2800)
        };

        /// <summary>Mengambil profil hero berdasarkan indeks (0..6, aman dengan Clamp).</summary>
        public static HeroProfile Get(int index)
        {
            return Profiles[Mathf.Clamp(index, 0, Profiles.Length - 1)];
        }

        /// <summary>Mencari Hero pemilik senjata khas tertentu.</summary>
        public static HeroProfile GetOwnerOfWeapon(int weaponIndex)
        {
            for (int i = 0; i < Profiles.Length; i++)
            {
                if (Profiles[i].SignatureWeaponIndex == weaponIndex) return Profiles[i];
            }
            return Profiles[0];
        }
    }
}
