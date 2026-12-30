using System;
using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Systems
{
    /// <summary>
    /// [OOP: Encapsulation &amp; Single Responsibility — Materi Minggu 4 &amp; 10 TP304]
    /// Mengelola logika hadiah harian (Daily Reward 7 Hari):
    /// melacak streak hari 1..7, validasi 1 klaim per hari kalender (atau mode tes),
    /// reset siklus otomatis setelah Hari ke-7, dan teks hitungan mundur menuju tengah malam.
    /// </summary>
    public sealed class DailyRewardManager
    {
        public const int CycleDays = 7;

        private int _currentDay = 1; // 1..7 = hari yang akan diklaim, 8 = semua 7 hari sudah diklaim
        private DateTime _lastClaimDate = DateTime.MinValue;

        public int CurrentDay => _currentDay;
        public int ClaimedDaysCount => Mathf.Clamp(_currentDay - 1, 0, CycleDays);
        public bool IsCycleComplete => _currentDay > CycleDays;

        /// <summary>Mengecek apakah pemain sudah boleh mengklaim hadiah hari ini.</summary>
        public bool CanClaimNow(bool dailyTestMode)
        {
            if (dailyTestMode) return _currentDay <= CycleDays;
            return _lastClaimDate.Date < DateTime.Today;
        }

        /// <summary>Jika siklus 7 hari sudah selesai dan hari kalender berganti, mulai siklus baru dari Hari 1.</summary>
        public void RollCycleIfNeeded(bool dailyTestMode)
        {
            if (!dailyTestMode && _currentDay > CycleDays && _lastClaimDate.Date < DateTime.Today)
            {
                _currentDay = 1;
            }
        }

        /// <summary>Mengulang siklus dari Hari 1 khusus saat demo/test mode aktif.</summary>
        public void RestartCycleForTestMode()
        {
            _currentDay = 1;
        }

        /// <summary>Mencatat klaim berhasil hari ini dan memajukan streak ke hari berikutnya.</summary>
        public void MarkClaimedToday()
        {
            _currentDay++;
            _lastClaimDate = DateTime.Today;
        }

        /// <summary>Menerapkan status semua 7 hari sudah diklaim untuk profil demo AllUnlocked.</summary>
        public void ApplyDemoAllClaimed()
        {
            _currentDay = CycleDays + 1;
            _lastClaimDate = DateTime.Today;
        }

        /// <summary>Menentukan nomor hari yang sedang aktif disorot pada tampilan streak (1..7).</summary>
        public int GetHighlightedDay(bool dailyTestMode)
        {
            bool canClaim = CanClaimNow(dailyTestMode);
            return Mathf.Clamp(canClaim ? _currentDay : _currentDay - 1, 1, CycleDays);
        }

        /// <summary>Memformat teks hitungan mundur menuju klaim berikutnya (atau "READY!").</summary>
        public string FormatCountdownLabel(bool dailyTestMode)
        {
            if (CanClaimNow(dailyTestMode) || dailyTestMode)
            {
                return OutbreakLocalization.Tr("READY!");
            }
            TimeSpan left = DateTime.Today.AddDays(1) - DateTime.Now;
            return $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}";
        }
    }
}
