using UnityEngine;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Data Configuration — Materi Minggu 3 &amp; 10 TP304]
    /// Menyimpan aturan spesifik untuk tiap Misi (Misi 1 sampai Misi 5):
    /// target kill, jumlah wave, durasi waktu, mode survival/boss, larangan medkit, dan batas HP gagal.
    /// </summary>
    public sealed class MissionRuleConfig
    {
        public int MissionNumber { get; }
        public bool IsSurvivalTimeMode { get; }
        public bool IsBossMode { get; }
        public bool IsNoMedkitMode { get; }
        public bool HasToxicFogDrain { get; }
        public bool FailIfHpBelowHalf { get; }
        public int TargetKills { get; }
        public int TotalWaves { get; }
        public float TotalDurationSeconds { get; }
        public string ZoneName { get; }
        public string MapShortTag { get; }
        public string MapDetailTag { get; }
        public Color AccentColor { get; }

        public MissionRuleConfig(
            int missionNumber, bool survivalTime, bool bossMode, bool noMedkit,
            bool toxicFogDrain, bool failBelowHalfHp, int targetKills, int totalWaves,
            float totalDurationSeconds, string zoneName, string mapShortTag,
            string mapDetailTag, Color accentColor)
        {
            MissionNumber = missionNumber;
            IsSurvivalTimeMode = survivalTime;
            IsBossMode = bossMode;
            IsNoMedkitMode = noMedkit;
            HasToxicFogDrain = toxicFogDrain;
            FailIfHpBelowHalf = failBelowHalfHp;
            TargetKills = targetKills;
            TotalWaves = totalWaves;
            TotalDurationSeconds = totalDurationSeconds;
            ZoneName = zoneName;
            MapShortTag = mapShortTag;
            MapDetailTag = mapDetailTag;
            AccentColor = accentColor;
        }

        /// <summary>Mengambil konfigurasi aturan untuk nomor misi 1..5.</summary>
        public static MissionRuleConfig ForMission(int missionNumber)
        {
            switch (missionNumber)
            {
                case 1:
                    return new MissionRuleConfig(
                        1, false, false, false, false, false,
                        20, 3, 90f, "HIGHWAY", "MAP 1", "MAP 1 • CITY",
                        new Color(1f, 0.796f, 0.420f, 1f));
                case 2:
                    return new MissionRuleConfig(
                        2, true, false, false, false, false,
                        40, 4, 150f, "OLD BRIDGE", "MAP 2", "MAP 2 • DUSK",
                        new Color(0.659f, 0.902f, 0.204f, 1f));
                case 3:
                    return new MissionRuleConfig(
                        3, false, false, false, false, true,
                        65, 5, 180f, "TOXIC TOWER", "MAP 3", "MAP 3 • TOXIC",
                        new Color(0.698f, 0.400f, 0.949f, 1f));
                case 4:
                    return new MissionRuleConfig(
                        4, true, false, true, true, false,
                        80, 6, 240f, "DOWNTOWN", "MAP 4", "MAP 4 • RAIN",
                        new Color(0.435f, 0.776f, 1f, 1f));
                default:
                    return new MissionRuleConfig(
                        5, false, true, false, false, false,
                        30, 8, 300f, "RED ZONE", "MAP 5", "MAP 5 • RED ZONE",
                        new Color(1f, 0.353f, 0.353f, 1f));
            }
        }

        /// <summary>Menentukan apakah misi menggunakan tema map senja/gelap untuk fallback latar.</summary>
        public static bool IsDuskMission(int missionNumber)
        {
            return missionNumber == 2 || missionNumber == 4 || missionNumber == 5;
        }
    }
}
