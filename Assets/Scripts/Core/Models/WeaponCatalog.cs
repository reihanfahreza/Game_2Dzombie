using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Encapsulation &amp; Data Model — Materi Minggu 3 &amp; 4 TP304]
    /// Menyimpan spesifikasi data satu senjata khas untuk tampilan Arsenal / Survival Guide.
    /// Setiap senjata kini menyatu permanen dengan Hero pemiliknya (<see cref="RecommendedHeroIndex"/>).
    /// </summary>
    public sealed class WeaponInfo
    {
        public int Index { get; }
        public string Name { get; }
        public string DamageLabel { get; }
        public int DamageDisplayValue { get; }
        public int MagSize { get; }
        public int FireRateRpm { get; }
        public string WeaponType { get; }
        public string GuideTypeFilter { get; }
        public string Callsign { get; }
        public string RoleDescription { get; }
        public string PerkTitle { get; }
        public string PerkDescription { get; }
        public int RecommendedHeroIndex { get; }
        public string BestHeroNote { get; }
        public string PurchaseSummary { get; }
        public string GuideAboutText { get; }
        public Color ThemeColor { get; }
        public Color GuideColor { get; }

        public WeaponInfo(
            int index, string name, string dmgLabel, int dmgVal, int magSize, int fireRateRpm,
            string weaponType, string guideTypeFilter, string callsign, string roleDesc,
            string perkTitle, string perkDesc, int ownerHeroIdx, string ownerHeroNote,
            string purchaseSummary, string guideAboutText, Color themeColor, Color guideColor)
        {
            Index = index;
            Name = name;
            DamageLabel = dmgLabel;
            DamageDisplayValue = dmgVal;
            MagSize = magSize;
            FireRateRpm = fireRateRpm;
            WeaponType = weaponType;
            GuideTypeFilter = guideTypeFilter;
            Callsign = callsign;
            RoleDescription = roleDesc;
            PerkTitle = perkTitle;
            PerkDescription = perkDesc;
            RecommendedHeroIndex = ownerHeroIdx;
            BestHeroNote = ownerHeroNote;
            PurchaseSummary = purchaseSummary;
            GuideAboutText = guideAboutText;
            ThemeColor = themeColor;
            GuideColor = guideColor;
        }
    }

    /// <summary>
    /// Katalog terpusat berisi metadata seluruh 7 senjata khas di game OUTBREAK:
    /// 0 = LUCKY (ALEKK), 1 = HAZMAT (VEX), 2 = BUTCHER (REX), 3 = VIPER (ERIKA),
    /// 4 = VULCAN (HANK), 5 = PHANTOM (LUNA), 6 = INFERNO (NOVA).
    /// </summary>
    public static class WeaponCatalog
    {
        public const int Count = 7;
        public static readonly int[] StatMaxValues = { 120, 120, 800 }; // DMG, AMMO (incl. Lv5), F.RATE

        private static readonly WeaponInfo[] Items =
        {
            new WeaponInfo(
                0, "CRIMSON AXE", "38", 38, 24, 260,
                "TACTICAL FIRE AXE", "MELEE", "ALEKK'S\nFIRE AXE",
                "Signature Fire & Rescue Axe of ALEKK — throws spinning crimson axes piercing 2 zombies!",
                "PIERCING AXE THROW", "38 base DMG · pierces 2 zombies · pairs with Crimson Axe Storm [F].",
                0, "Signature Hero: ALEKK · Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  ALEKK",
                "ALEKK's weathered crimson Fire & Rescue Axe! Throws spinning piercing axes mid-range & unleashes Crimson Axe Storm [F]!",
                new Color(0.88f, 0.20f, 0.23f, 1f),
                new Color(1f, 0.32f, 0.24f, 1f)),

            new WeaponInfo(
                1, "HAZMAT", "42", 42, 45, 420,
                "BIO-RIFLE", "RIFLE", "VEX'S\nBIO-RIFLE",
                "Signature biohazard assault rifle of VEX — rapid automatic bursts for toxic zones.",
                "RAPID VELOCITY", "42 base DMG · 45 mag · unlocked with VEX (Day 7).",
                3, "Signature Hero: VEX · Unlock via Day 7 Chest >>",
                "SIGNATURE WEAPON  •  VEX (DAY 7)",
                "VEX's automatic quarantine bio-rifle (45-round mag, 42 DMG).\nAutomatically unlocked when you claim VEX from the Day 7 Daily Chest!",
                new Color(0.95f, 0.79f, 0.15f, 1f),
                new Color(1f, 0.824f, 0.102f, 1f)),

            new WeaponInfo(
                2, "BUTCHER", "16x7", 112, 8, 110,
                "COMBAT SHOTGUN", "SHOTGUN", "REX'S\nBREACHER",
                "Signature bayonet pump-shotgun of REX — 7-pellet fan spread with brutal knockback.",
                "7-PELLET BLAST", "16x7 spread DMG · shreds Riot armored zombies.",
                2, "Signature Hero: REX · Unlock & Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  REX",
                "REX's bayonet combat shotgun firing 7 pellets per blast.\nAutomatically comes with REX (1.000 Cash) and scales up with REX's Level!",
                new Color(0.23f, 0.62f, 0.97f, 1f),
                new Color(0.23f, 0.62f, 0.97f, 1f)),

            new WeaponInfo(
                3, "CYBER KATANA", "34", 34, 36, 400,
                "CYBER BLADE", "MELEE", "ERIKA'S\nCYBER BLADE",
                "Signature electric-cyan katana of ERIKA — unleashes rapid sweeping energy slashes through 3 zombies!",
                "3X CYAN CLEAVE", "34 base DMG · 3x piercing energy slash · pairs with Katana Blitz [F].",
                1, "Signature Hero: ERIKA · Unlock & Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  ERIKA",
                "ERIKA's matte-black Tactical Cyber Katana with glowing cyan edge!\nSlices up to 3 Runners per slash & unlocks Cyber Katana Blitz [F]!",
                new Color(0.14f, 0.80f, 0.96f, 1f),
                new Color(0.14f, 0.84f, 1.00f, 1f)),

            new WeaponInfo(
                4, "VULCAN", "34", 34, 80, 600,
                "HEAVY LMG", "LMG", "HANK'S\nMINIGUN",
                "Signature belt-fed rotary minigun of HANK — 80-round drum built to melt Mutant Boss.",
                "ROTARY OVERDRIVE", "34 base DMG · 80-round drum · unstoppable boss DPS.",
                6, "Signature Hero: HANK · Unlock & Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  HANK",
                "HANK's heavy rotary minigun packing an 80-round drum (600 RPM).\nAutomatically comes with HANK (2.800 Cash) and scales with HANK's Level!",
                new Color(0.46f, 0.73f, 0.31f, 1f),
                new Color(0.486f, 0.776f, 0.231f, 1f)),

            new WeaponInfo(
                5, "PHANTOM", "75", 75, 10, 120,
                "MARKSMAN SNIPER", "SNIPER", "LUNA'S\nRAIL SNIPER",
                "Signature marksman sniper rifle of LUNA — high-velocity violet rounds pierce 3 zombies!",
                "3X PIERCING SHOT", "75 base DMG · punches through up to 3 zombies in a row!",
                4, "Signature Hero: LUNA · Unlock & Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  LUNA",
                "LUNA's royal-violet anti-materiel sniper rifle (75 DMG, 10-round mag).\nEach round pierces up to 3 zombies in a straight line! Comes with LUNA (1.600 Cash).",
                new Color(0.66f, 0.38f, 1.00f, 1f),
                new Color(0.66f, 0.38f, 1.00f, 1f)),

            new WeaponInfo(
                6, "INFERNO", "52 AoE", 92, 16, 190,
                "INCENDIARY CANNON", "PYRO", "NOVA'S\nFLAME CANNON",
                "Signature dragon-breath launcher of NOVA — fiery shells explode on impact to scorch swarms!",
                "INCENDIARY BLAST", "52 base DMG + 115px explosive flame splash AoE!",
                5, "Signature Hero: NOVA · Unlock & Upgrade in HEROES >>",
                "SIGNATURE WEAPON  •  NOVA",
                "NOVA's pressurized dragon-breath incendiary launcher (16-round fuel tank).\nShots detonate in a 115px fire splash damaging whole zombie packs! Comes with NOVA (2.200 Cash).",
                new Color(1.00f, 0.49f, 0.15f, 1f),
                new Color(1.00f, 0.49f, 0.15f, 1f))
        };

        /// <summary>Mengambil data informasi senjata berdasarkan indeks (0..6).</summary>
        public static WeaponInfo Get(int index)
        {
            return Items[Mathf.Clamp(index, 0, Items.Length - 1)];
        }
    }
}
