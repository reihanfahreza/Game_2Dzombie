namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Interface / Abstraction — Materi Minggu 7 TP304]
    /// Kontrak kemampuan untuk semua objek di dalam game yang memiliki HP (darah)
    /// dan dapat menerima serangan/damage (contoh: PlayerSurvivor dan semua jenis ZombieEnemy).
    /// </summary>
    public interface IDamageable
    {
        /// <summary>Jumlah darah (HP) saat ini.</summary>
        float CurrentHp { get; }

        /// <summary>Jumlah darah (HP) maksimal.</summary>
        int MaxHp { get; }

        /// <summary>Bernilai true jika objek masih hidup (HP &gt; 0 dan belum mati).</summary>
        bool IsAlive { get; }

        /// <summary>
        /// Fungsi untuk menerima damage (mengurangi HP sesuai jumlah serangan).
        /// </summary>
        /// <param name="damage">Besar damage yang diterima (harus lebih dari 0).</param>
        void TakeDamage(int damage);
    }
}
