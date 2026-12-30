using System;
using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// Paket seluruh sprite 2D Comic Ultimate (27 aset PNG transparan dari 22_ultimates_vfx)
    /// yang disuntikkan ke sistem Ultimate tanpa ketergantungan ke UnityEditor.
    /// </summary>
    [Serializable]
    public struct UltimateVisualBank
    {
        // 5 Props
        public Sprite FireAxe;
        public Sprite CyberKatana;
        public Sprite BreachCharge;
        public Sprite BioCanister;
        public Sprite NapalmMissile;

        // 12 Comic 2D VFX
        public Sprite AxeVortex;
        public Sprite KatanaSlash;
        public Sprite CrossSlash;
        public Sprite MuzzleFlash;
        public Sprite KineticHit;
        public Sprite SlamShockwave;
        public Sprite ToxicSkull;
        public Sprite NapalmBoom;
        public Sprite RailgunBeam;
        public Sprite RailgunRing;
        public Sprite HexShield;
        public Sprite OverdriveAura;

        // 3 HUD / Cut-In UI
        public Sprite CutInBanner;
        public Sprite UltBtnFrame;
        public Sprite UltReadyRing;

        // 7 Hero Ultimate Action Poses (urutan HeroCatalog 0..6)
        public Sprite[] HeroUltimatePoses;

        public Sprite GetHeroPose(int heroIndex)
        {
            if (HeroUltimatePoses == null || HeroUltimatePoses.Length == 0) return null;
            return HeroUltimatePoses[Mathf.Clamp(heroIndex, 0, HeroUltimatePoses.Length - 1)];
        }

        public Sprite GetHeroButtonIcon(int heroIndex)
        {
            switch (heroIndex)
            {
                case 0: return FireAxe;
                case 1: return CyberKatana;
                case 2: return BreachCharge;
                case 3: return BioCanister;
                case 4: return RailgunRing;
                case 5: return NapalmMissile;
                case 6: return HexShield;
                default: return FireAxe;
            }
        }
    }

    /// <summary>
    /// [OOP: Interface &amp; Polymorphism — Materi Minggu 6 &amp; 7 TP304]
    /// Kontrak dasar untuk seluruh 7 Skill Ultimate Hero di game OUTBREAK:
    /// 0 ALEKK (Crimson Axe Storm), 1 ERIKA (Cyber Katana Blitz), 2 REX (Breach Shockwave),
    /// 3 VEX (Bio-Purge Nova), 4 LUNA (Orbital Railgun), 5 NOVA (Napalm Airstrike), 6 HANK (Iron Juggernaut).
    /// </summary>
    public interface IHeroUltimate
    {
        int HeroIndex { get; }
        string UltimateName { get; }
        string ShortDescription { get; }
        Color ThemeColor { get; }
        float DurationSeconds { get; }
        bool IsActive { get; }
        float ElapsedSeconds { get; }
    }
}
