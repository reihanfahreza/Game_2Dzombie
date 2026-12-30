using UnityEngine;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Encapsulation &amp; Single Responsibility — Materi Minggu 4 &amp; 10 TP304]
    /// Mengelola seluruh progresi kampanye 5 misi dan statistik sesi pemain:
    /// status kunci/buka misi 1..5, status selesai, bintang terbaik (1–3 bintang per misi),
    /// rekor waktu tercepat, jumlah penyelesaian, total zombie terbunuh, dan total waktu bermain.
    /// </summary>
    public sealed class MissionProgressionManager
    {
        public const int TotalMissions = 5;

        private readonly bool[] _cleared = new bool[TotalMissions + 1];
        private readonly int[] _stars = new int[TotalMissions + 1];
        private readonly float[] _bestTimes = new float[TotalMissions + 1];
        private readonly int[] _clearCounts = new int[TotalMissions + 1];

        private int _maxUnlockedMission = 1;
        private int _selectedMission = 1;
        private int _totalZombiesKilled;
        private float _totalPlaySeconds;

        public int MaxUnlockedMission => _maxUnlockedMission;
        public int SelectedMission => _selectedMission;
        public int TotalZombiesKilled => _totalZombiesKilled;
        public float TotalPlaySeconds => _totalPlaySeconds;

        public int TotalStarsEarned
        {
            get
            {
                int sum = 0;
                for (int i = 1; i <= TotalMissions; i++) sum += _stars[i];
                return sum;
            }
        }

        public int TotalMissionsCleared
        {
            get
            {
                int count = 0;
                for (int i = 1; i <= TotalMissions; i++)
                    if (_cleared[i]) count++;
                return count;
            }
        }

        public void SetInitialMaxUnlocked(int maxUnlocked)
        {
            _maxUnlockedMission = Mathf.Clamp(maxUnlocked, 1, TotalMissions);
        }

        public void SelectMission(int missionNumber)
        {
            _selectedMission = Mathf.Clamp(missionNumber, 1, TotalMissions);
        }

        public bool IsMissionUnlocked(int missionNumber) => missionNumber >= 1 && missionNumber <= _maxUnlockedMission;
        public bool IsMissionCleared(int missionNumber) => missionNumber >= 1 && missionNumber <= TotalMissions && _cleared[missionNumber];
        public int GetMissionStars(int missionNumber) => (missionNumber >= 1 && missionNumber <= TotalMissions) ? _stars[missionNumber] : 0;
        public float GetMissionBestTime(int missionNumber) => (missionNumber >= 1 && missionNumber <= TotalMissions) ? _bestTimes[missionNumber] : 0f;
        public int GetMissionClears(int missionNumber) => (missionNumber >= 1 && missionNumber <= TotalMissions) ? _clearCounts[missionNumber] : 0;

        public void RecordZombieKill() => _totalZombiesKilled++;
        public void RecordPlayTime(float deltaTime) { if (deltaTime > 0f) _totalPlaySeconds += deltaTime; }

        /// <summary>Menghitung hadiah uang misi (100% saat pertama kali selesai, persentase replay jika diulang).</summary>
        public int CalculateReward(int missionNumber, int baseRewardCash, float replayRewardRate)
        {
            return IsMissionCleared(missionNumber)
                ? Mathf.RoundToInt(baseRewardCash * replayRewardRate)
                : baseRewardCash;
        }

        /// <summary>
        /// Menghitung jumlah bintang kemenangan (1..3):
        /// 1 = menang, 2 = menang dengan HP &gt; 50% MaxHp Hero, 3 = ditambah sisa waktu &gt; 30 detik (atau misi survival).
        /// </summary>
        public int CalculateEarnedStars(int hpLeft, int heroMaxHp, float secondsLeft, bool isSurvivalMission)
        {
            if (hpLeft * 2 > heroMaxHp)
            {
                return (isSurvivalMission || secondsLeft > 30f) ? 3 : 2;
            }
            return 1;
        }

        /// <summary>
        /// Mencatat kemenangan misi, memperbarui rekor bintang/waktu, dan membuka misi berikutnya secara berurutan.
        /// Mengembalikan true jika misi baru berhasil terbuka.
        /// </summary>
        public bool RecordMissionVictory(int missionNumber, int starsEarned, float secondsUsed)
        {
            if (missionNumber >= 1 && missionNumber <= TotalMissions)
            {
                _cleared[missionNumber] = true;
                _stars[missionNumber] = Mathf.Max(_stars[missionNumber], starsEarned);
                _clearCounts[missionNumber]++;
                if (secondsUsed > 0.01f && (_bestTimes[missionNumber] <= 0.01f || secondsUsed < _bestTimes[missionNumber]))
                {
                    _bestTimes[missionNumber] = secondsUsed;
                }
            }

            if (missionNumber >= _maxUnlockedMission && _maxUnlockedMission < TotalMissions)
            {
                _maxUnlockedMission = missionNumber + 1;
                return true;
            }
            return false;
        }

        public void UnlockUpTo(int missionNumber)
        {
            _maxUnlockedMission = Mathf.Clamp(Mathf.Max(_maxUnlockedMission, missionNumber), 1, TotalMissions);
        }
    }
}
