namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Interface &amp; Loose Coupling / Dependency — Materi Minggu 7 &amp; 10 TP304]
    /// Kontrak layanan audio (Sound Effect &amp; Background Music).
    /// Class gameplay cukup bergantung pada interface IAudioService, bukan langsung ke UI Manager,
    /// sehingga hubungan antar-objek tetap longgar (Loose Coupling).
    /// </summary>
    public interface IAudioService
    {
        bool IsSoundOn { get; }
        bool IsMusicOn { get; }
        int SfxVolumeLevel { get; }
        int MusicVolumeLevel { get; }

        /// <summary>Memutar suara tembakan sesuai jenis senjata (0..4).</summary>
        void PlayShootSfx(int gunIndex);

        /// <summary>Memutar suara isi ulang peluru (reload).</summary>
        void PlayReloadSfx();

        /// <summary>Memutar suara membuka kotak peluru (ammo box).</summary>
        void PlayAmmoPickupSfx();

        /// <summary>Memutar suara pelatuk kosong saat peluru habis.</summary>
        void PlayDryFireSfx();

        /// <summary>Memutar suara peluru mengenai tubuh zombie.</summary>
        void PlayHitZombieSfx();

        /// <summary>Memutar suara zombie mati.</summary>
        void PlayZombieDeathSfx();

        /// <summary>Memutar suara zombie menyerang player.</summary>
        void PlayZombieAttackSfx();

        /// <summary>Memutar suara player kesakitan terkena serangan.</summary>
        void PlayPlayerHurtSfx();

        /// <summary>Memutar suara menyembuhkan darah (medkit / revive).</summary>
        void PlayHealSfx();

        /// <summary>Memutar suara klik tombol UI.</summary>
        void PlayClickSfx();

        /// <summary>Memutar suara transaksi beli / klaim hadiah berhasil.</summary>
        void PlayPurchaseSfx();

        /// <summary>Memutar musik kemenangan misi.</summary>
        void PlayWinSfx();

        /// <summary>Memutar musik kekalahan misi.</summary>
        void PlayLoseSfx();

        /// <summary>Memutar bunyi peringatan saat aksi tidak diizinkan (uang kurang, dll.).</summary>
        void PlayErrorSfx();

        /// <summary>Memutar suara efek dramatis saat mengaktifkan Skill Ultimate [F].</summary>
        void PlayUltimateSfx();
    }
}
