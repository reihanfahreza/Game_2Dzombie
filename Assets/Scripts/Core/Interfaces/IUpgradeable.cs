namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Interface &amp; Abstraction — Materi Minggu 7 TP304]
    /// Kontrak untuk objek/karakter yang dapat ditingkatkan levelnya (Upgrade System Lv 1–5).
    /// Memisahkan aturan kenaikan level, biaya Cash, dan batas maksimal agar rapi dan terenkapsulasi.
    /// </summary>
    public interface IUpgradeable
    {
        /// <summary>Level saat ini (dimulai dari 1 hingga <see cref="MaxLevel"/>).</summary>
        int CurrentLevel { get; }

        /// <summary>Batas level maksimal yang bisa dicapai.</summary>
        int MaxLevel { get; }

        /// <summary>Bernilai true jika sudah mencapai level maksimal.</summary>
        bool IsMaxLevel { get; }

        /// <summary>Biaya Cash untuk naik ke level berikutnya (0 jika sudah maksimal).</summary>
        int NextUpgradeCost { get; }

        /// <summary>Mencoba menaikkan level sebesar +1. Mengembalikan true jika berhasil.</summary>
        bool TryUpgrade();
    }
}
