namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Interface / Abstraction — Materi Minggu 7 TP304]
    /// Kontrak kemampuan untuk objek yang dapat melancarkan serangan ke target bertipe IDamageable
    /// (contoh: WeaponBase untuk serangan senjata player, dan ZombieEnemy untuk serangan cakaran/gigitan zombie).
    /// </summary>
    public interface IAttacker
    {
        /// <summary>Besar damage per serangan yang dihasilkan penyerang.</summary>
        int AttackDamage { get; }

        /// <summary>
        /// Fungsi untuk menyerang target yang bisa menerima damage (IDamageable).
        /// </summary>
        /// <param name="target">Objek target yang diserang.</param>
        void Attack(IDamageable target);
    }
}
