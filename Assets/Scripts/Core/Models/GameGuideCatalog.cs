using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// Menyimpan informasi ensiklopedia satu jenis Zombie untuk Survival Guide.
    /// </summary>
    public sealed class ZombieGuideEntry
    {
        public string Name { get; }
        public string RoleLabel { get; }
        public string MissionRange { get; }
        public Color ThemeColor { get; }
        public int HpValue { get; }
        public string HpLabel { get; }
        public int DamageValue { get; }
        public int SpeedValue { get; }
        public string AboutText { get; }
        public int CounterGunIndex { get; }
        public string CounterTitle { get; }
        public string CounterDescription { get; }

        public ZombieGuideEntry(
            string name, string roleLabel, string missionRange, Color themeColor,
            int hpValue, string hpLabel, int damageValue, int speedValue,
            string aboutText, int counterGunIndex, string counterTitle, string counterDesc)
        {
            Name = name;
            RoleLabel = roleLabel;
            MissionRange = missionRange;
            ThemeColor = themeColor;
            HpValue = hpValue;
            HpLabel = hpLabel;
            DamageValue = damageValue;
            SpeedValue = speedValue;
            AboutText = aboutText;
            CounterGunIndex = counterGunIndex;
            CounterTitle = counterTitle;
            CounterDescription = counterDesc;
        }
    }

    /// <summary>
    /// Menyimpan data profil anggota tim pengembang (Tim RRBY) untuk halaman Profile → About.
    /// </summary>
    public sealed class TeamMemberProfile
    {
        public string FullName { get; }
        public string[] Roles { get; }
        public Color[] RoleColors { get; }
        public string[] Jobdesks { get; }

        public TeamMemberProfile(string fullName, string[] roles, Color[] roleColors, string[] jobdesks)
        {
            FullName = fullName;
            Roles = roles;
            RoleColors = roleColors;
            Jobdesks = jobdesks;
        }
    }

    /// <summary>
    /// [OOP: Single Responsibility — Pemisahan Data Katalog dari Controller UI]
    /// Menyimpan seluruh data statis Survival Guide (6 Zombie), Anggota Tim RRBY, dan syarat bintang Background Profil.
    /// </summary>
    public static class GameGuideCatalog
    {
        public static readonly int[] ProfileBgStarsRequired = { 0, 3, 6, 9, 12, 15 };

        public static readonly ZombieGuideEntry[] Zombies =
        {
            new ZombieGuideEntry(
                "WALKER", "NORMAL", "M1 – M5", new Color(0.58f, 0.80f, 0.34f, 1f),
                90, "25–90", 7, 155,
                "Basic infected shambler found in every zone. Weak alone, but dangerous when crowding your lane in large packs.",
                0, "PIERCING THROW • CRIMSON AXE",
                "Hurl ALEKK's spinning Fire Axe through packed Walkers and save [F] Crimson Axe Storm for swarms!"),

            new ZombieGuideEntry(
                "RUNNER", "FAST", "M2 – M5", new Color(1.00f, 0.54f, 0.14f, 1f),
                66, "34–66", 8, 245,
                "Hyper-aggressive sprinter that charges across the street at 245 SPD! Prioritize them first before they close the gap.",
                3, "3X CLEAVE • CYBER KATANA",
                "ERIKA's rapid cyan katana waves slice 3 charging Runners at once — trigger [F] Katana Blitz to wipe lanes!"),

            new ZombieGuideEntry(
                "HEAVY", "TANK", "M1 – M5", new Color(0.95f, 0.75f, 0.16f, 1f),
                180, "50–180", 12, 114,
                "Massive construction brute with high HP and strong knockback resistance. Slow, but his heavy slams drain health fast.",
                2, "HIGH BURST • BUTCHER SHOTGUN",
                "Close-mid range 7-pellet blasts shred Heavy brutes before they reach melee distance."),

            new ZombieGuideEntry(
                "RIOT", "ARMORED", "M3 – M5", new Color(0.28f, 0.70f, 1.00f, 1f),
                235, "131–235", 15, 100,
                "SWAT-armored infected wearing ballistic riot gear. Absorbs standard pistol fire — bring heavy firepower to crack him.",
                1, "ARMOR MELT • HAZMAT RIFLE",
                "Sustained rifle bursts tear through SWAT armor reliably without burning all your time limit."),

            new ZombieGuideEntry(
                "TOXIC", "HAZARD", "M4 – M5", new Color(0.46f, 0.94f, 0.20f, 1f),
                130, "70–130", 13, 150,
                "Biohazard unit carrying a ruptured acid tank. Explodes into a toxic splash on death — keep clear when finishing him!",
                1, "LONG RANGE • HAZMAT RIFLE",
                "Keep full distance when landing the killing shot so the acid death explosion misses you."),

            new ZombieGuideEntry(
                "MUTANT BOSS", "BOSS", "M5 BOSS", new Color(0.94f, 0.20f, 0.22f, 1f),
                900, "900", 22, 92,
                "The apex nightmare tyrant of Mission 5 Red Zone. Boasts 900 HP and enters an ENRAGED state below 50% HP with rapid strikes!",
                4, "MAX FIREPOWER • VULCAN LMG",
                "Unleash VULCAN's 80-round rotary drum & pack Medkits (E), Ammo (Q), and 1 Revive for his 50% enrage!")
        };

        public static readonly TeamMemberProfile[] TeamMembers =
        {
            new TeamMemberProfile(
                "M. Reihan Fahreza",
                new[] { "UI/UX & FLOW", "PROJECT MANAGER", "ALL-ROUND HELPER" },
                new[] { new Color(0.78f, 0.12f, 0.12f, 1f), new Color(0.95f, 0.76f, 0f, 1f), new Color(0.35f, 0.63f, 0f, 1f) },
                new[] { "Designs UI/UX, menus, and overall game flow", "Leads the team, GitHub workflow, and PR reviews", "Supports every division (Unity, SFX, and polish)" }),

            new TeamMemberProfile(
                "M. Arroyan",
                new[] { "2D ARTIST  •  HERO" },
                new[] { new Color(0.78f, 0.12f, 0.12f, 1f) },
                new[] { "Draws playable hero characters & combat animations", "Creates per-weapon hero sprites and full-body art", "Keeps 2D hero visual style consistent in gameplay" }),

            new TeamMemberProfile(
                "Zahara Febriani Ahmad",
                new[] { "2D ARTIST  •  ZOMBIE" },
                new[] { new Color(0.35f, 0.63f, 0f, 1f) },
                new[] { "Draws zombie enemies (Walker, Runner, Heavy) & Boss", "Creates zombie walk, attack, and death animations", "Polishes enemy visuals to match every mission map" }),

            new TeamMemberProfile(
                "Bintang Raffi Pasha Islami",
                new[] { "SOUND DESIGNER", "SFX & BGM" },
                new[] { new Color(0.95f, 0.76f, 0f, 1f), new Color(0.78f, 0.12f, 0.12f, 1f) },
                new[] { "Designs weapon, zombie, item, and UI sound effects", "Produces background music (BGM) and win/lose jingles", "Balances audio loudness and combat feedback in Unity" })
        };
    }
}
