namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Interface / Abstraction — Materi Minggu 7 TP304]
    /// Kontrak kemampuan untuk item konsumsi yang bisa dipakai player di dalam misi
    /// (contoh: MedkitItem untuk heal [E], AmmoBoxItem untuk peluru [Q], dan ReviveItem untuk bangkit lagi).
    /// </summary>
    public interface IUsableItem
    {
        /// <summary>Nama item yang ditampilkan.</summary>
        string ItemName { get; }

        /// <summary>Tombol pintas (hotkey) untuk memakai item di gameplay.</summary>
        string HotkeyLabel { get; }

        /// <summary>
        /// Mengecek apakah item sedang boleh dipakai pada kondisi gameplay saat ini.
        /// </summary>
        bool CanUse();

        /// <summary>
        /// Fungsi untuk menggunakan item. Mengembalikan true jika berhasil dipakai.
        /// </summary>
        bool Use();
    }
}
