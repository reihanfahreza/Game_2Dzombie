using UnityEngine;
using Outbreak.Core;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>Hasil pengecekan timer misi setiap frame.</summary>
    public enum MissionTimerStatus
    {
        Running,
        VictoryTimeSurvived,
        DefeatTimeUp
    }

    /// <summary>
    /// [OOP: Encapsulation &amp; Single Responsibility — Materi Minggu 4 &amp; 10 TP304]
    /// Mengelola seluruh aturan sesi misi yang sedang berlangsung:
    /// konfigurasi misi 1..5 (<see cref="MissionRuleConfig"/>), hitungan mundur waktu,
    /// wave saat ini, jumlah zombie terbunuh, status Boss, serta kondisi menang/kalah.
    /// </summary>
    public sealed class MissionSessionManager
    {
        private MissionRuleConfig _rule = MissionRuleConfig.ForMission(1);
        private int _currentKills;
        private int _currentWave = 1;
        private float _timeRemaining = 90f;
        private bool _bossKilled;
        private bool _matchEnded;

        public MissionRuleConfig Rule => _rule;
        public int MissionNumber => _rule.MissionNumber;
        public int CurrentKills => _currentKills;
        public int CurrentWave => _currentWave;
        public float TimeRemaining => _timeRemaining;
        public float ElapsedSeconds => Mathf.Max(0f, _rule.TotalDurationSeconds - _timeRemaining);
        public bool BossKilled => _bossKilled;
        public bool MatchEnded => _matchEnded;

        /// <summary>Memulai sesi misi baru dengan aturan resmi sesuai nomor misi 1..5.</summary>
        public void BeginMission(int missionNumber)
        {
            _rule = MissionRuleConfig.ForMission(missionNumber);
            _currentKills = 0;
            _currentWave = 1;
            _timeRemaining = _rule.TotalDurationSeconds;
            _bossKilled = false;
            _matchEnded = false;
        }

        /// <summary>Menyiapkan state aman selama mode latihan tempur pemula.</summary>
        public void BeginTrainingPlaceholder(int targetKills)
        {
            _rule = new MissionRuleConfig(
                1, false, false, false, false, false,
                targetKills, 1, 999f, "HIGHWAY", "MAP 1", "MAP 1 • CITY", Color.white);
            _currentKills = 0;
            _currentWave = 1;
            _timeRemaining = 999f;
            _bossKilled = false;
            _matchEnded = false;
        }

        /// <summary>Menandai pertandingan telah berakhir (menang atau kalah) agar tidak terpicu ganda.</summary>
        public bool TryMarkMatchEnded()
        {
            if (_matchEnded) return false;
            _matchEnded = true;
            return true;
        }

        /// <summary>
        /// Memperbarui hitungan mundur waktu dan nomor wave misi setiap frame.
        /// Mengembalikan status apakah misi masih berjalan, menang bertahan, atau kalah habis waktu.
        /// </summary>
        public MissionTimerStatus TickTimer(float deltaTime, bool isPlayerDead)
        {
            _timeRemaining -= deltaTime;
            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                return (_rule.IsSurvivalTimeMode && !isPlayerDead)
                    ? MissionTimerStatus.VictoryTimeSurvived
                    : MissionTimerStatus.DefeatTimeUp;
            }

            float elapsedRatio = 1f - (_timeRemaining / Mathf.Max(1f, _rule.TotalDurationSeconds));
            _currentWave = Mathf.Clamp(1 + Mathf.FloorToInt(elapsedRatio * _rule.TotalWaves), 1, _rule.TotalWaves);
            return MissionTimerStatus.Running;
        }

        /// <summary>
        /// Mencatat 1 zombie yang berhasil dibunuh dan mengecek apakah syarat kemenangan misi sudah tercapai.
        /// </summary>
        public bool RecordKillAndCheckVictory(ZombieEnemy killedZombie)
        {
            _currentKills++;

            if (killedZombie != null && killedZombie.IsBoss)
            {
                _bossKilled = true;
                return true;
            }

            return !_rule.IsSurvivalTimeMode && !_rule.IsBossMode && _currentKills >= _rule.TargetKills;
        }

        /// <summary>
        /// Mengecek apakah HP player sudah mencapai batas kalah
        /// (HP &lt;= 0 di semua misi, atau HP &lt; 50% MaxHp khusus di Misi 3 Defend Barricade).
        /// </summary>
        public bool IsFatalHpThreshold(float currentHp, int maxHp)
        {
            return currentHp <= 0f || (_rule.FailIfHpBelowHalf && currentHp < maxHp * 0.5f);
        }

        /// <summary>Menghitung rasio kemajuan objektif misi (0.0 sampai 1.0) untuk progress bar HUD.</summary>
        public float CalculateObjectiveProgress(bool bossSpawned)
        {
            if (_rule.IsBossMode)
                return _bossKilled ? 1f : (bossSpawned ? 0.75f : Mathf.Clamp01(_currentKills / 8f) * 0.5f);
            if (_rule.IsSurvivalTimeMode)
                return Mathf.Clamp01(1f - (_timeRemaining / Mathf.Max(1f, _rule.TotalDurationSeconds)));
            return Mathf.Clamp01((float)_currentKills / Mathf.Max(1, _rule.TargetKills));
        }

        /// <summary>Memformat teks progress objektif untuk chip ENEMY di bagian tengah atas HUD.</summary>
        public string FormatHudObjectiveText(bool bossSpawned)
        {
            if (_rule.IsBossMode)
                return _bossKilled ? OutbreakLocalization.Tr("SLAIN") : (bossSpawned ? OutbreakLocalization.Tr("BOSS!") : $"{_currentKills} / 8");
            if (_rule.IsSurvivalTimeMode)
                return _currentKills.ToString();
            return $"{_currentKills} / {_rule.TargetKills}";
        }

        /// <summary>Memformat teks wave saat ini untuk chip WAVE di bagian tengah atas HUD.</summary>
        public string FormatHudWaveText()
        {
            return $"{_currentWave} / {_rule.TotalWaves}";
        }

        /// <summary>Memformat teks jumlah kill untuk layar Victory Modal.</summary>
        public string FormatVictoryKillsText()
        {
            return _rule.IsSurvivalTimeMode || _rule.IsBossMode
                ? _currentKills.ToString()
                : $"{_currentKills}/{_rule.TargetKills}";
        }
    }
}
