using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Factory Pattern — Memisahkan Pembuatan Objek Senjata]
    /// Membuat instance subclass <see cref="WeaponBase"/> yang sesuai untuk seluruh 7 senjata khas (0..6)
    /// sekaligus menerapkan bonus ukuran magasin dari level upgrade Hero (Lv 1–5).
    /// </summary>
    public static class WeaponFactory
    {
        /// <summary>Sprite proyektil Kapak Pemadam untuk <see cref="CrimsonAxeWeapon"/> (diisi dari runtime visual bank).</summary>
        public static Sprite FireAxeProjectileSprite { get; set; }

        /// <summary>Sprite gelombang tebasan Katana untuk <see cref="CyberKatanaWeapon"/> (diisi dari runtime visual bank).</summary>
        public static Sprite KatanaSlashProjectileSprite { get; set; }

        /// <summary>
        /// Fungsi untuk membuat objek senjata khas milik Hero aktif sesuai indeks senjata (0..6).
        /// </summary>
        public static WeaponBase CreateWeapon(int gunIndex, float heroDamageScale, float magScale = 1f)
        {
            WeaponBase w;
            switch (gunIndex)
            {
                case 1: w = new HazmatRifle(heroDamageScale); break;
                case 2: w = new ButcherShotgun(heroDamageScale); break;
                case 3: w = new CyberKatanaWeapon(heroDamageScale); break;
                case 4: w = new VulcanLmg(heroDamageScale); break;
                case 5: w = new PhantomSniper(heroDamageScale, magScale); return w;
                case 6: w = new InfernoLauncher(heroDamageScale, magScale); return w;
                default: w = new CrimsonAxeWeapon(heroDamageScale); break;
            }
            if (!Mathf.Approximately(magScale, 1f))
            {
                w.ApplyUpgradeMagScale(magScale);
            }
            return w;
        }
    }
}
