using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Abstract Class &amp; Interface — Materi Minggu 5 &amp; 7 TP304]
    /// Kelas induk abstrak untuk semua item konsumsi di dalam gameplay (Medkit, Ammo Box, Revive).
    /// Mengimplementasikan kontrak <see cref="IUsableItem"/>.
    /// </summary>
    public abstract class ConsumableItemBase : IUsableItem
    {
        public abstract string ItemName { get; }
        public abstract string HotkeyLabel { get; }

        /// <summary>Mengecek apakah item boleh digunakan pada saat ini.</summary>
        public abstract bool CanUse();

        /// <summary>Menjalankan efek penggunaan item. Mengembalikan true jika berhasil dipakai.</summary>
        public abstract bool Use();
    }
}
