using System.Collections.Generic;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Abstract Parent Class, Inheritance, Polymorphism &amp; Interface — Materi Minggu 5, 6, 7 TP304]
    /// Kelas induk abstrak untuk semua 5 jenis senjata di game OUTBREAK:
    /// - <c>LuckyRevolver</c> (Revolver starter)
    /// - <c>HazmatRifle</c> (Assault Rifle biohazard)
    /// - <c>ButcherShotgun</c> (Shotgun 7 pellet menyebar)
    /// - <c>ViperSmg</c> (SMG cepat 720 RPM)
    /// - <c>VulcanLmg</c> (Heavy Minigun 80 peluru)
    ///
    /// Mengimplementasikan <see cref="IAttacker"/> dan menyediakan method virtual <see cref="CreateProjectiles"/>
    /// agar setiap jenis senjata bisa mengatur pola tembakannya sendiri (Polymorphism).
    /// </summary>
    public abstract class WeaponBase : IAttacker
    {
        protected const float DefaultBulletSpeed = 1350f;

        private readonly int _gunIndex;
        private readonly string _weaponName;
        private int _maxMagSize;
        private readonly int _baseDamage;
        private readonly float _fireInterval;
        private readonly int _pelletsPerShot;
        private readonly int _scaledDamage;

        public int GunIndex => _gunIndex;
        public string WeaponName => _weaponName;
        public int MaxMagSize => _maxMagSize;
        public int BaseDamage => _baseDamage;
        public float FireInterval => _fireInterval;
        public int PelletsPerShot => _pelletsPerShot;

        /// <summary>Menerapkan pengali kapasitas magasin dari level Upgrade Hero (Lv 1–5).</summary>
        public void ApplyUpgradeMagScale(float magScale)
        {
            _maxMagSize = Mathf.Max(1, Mathf.RoundToInt(_maxMagSize * Mathf.Max(1f, magScale)));
        }

        /// <summary>Damage akhir per peluru setelah dikalikan skala ATK milik Hero yang dipakai.</summary>
        public int AttackDamage => _scaledDamage;

        /// <summary>Warna lintasan peluru (tracer) — dapat di-override oleh masing-masing subclass senjata.</summary>
        public virtual Color TracerColor => new Color(1f, 0.88f, 0.25f, 1f);

        /// <summary>Durasi getaran kamera saat menembak.</summary>
        public virtual float RecoilShakeDuration => 0.06f;

        /// <summary>Intensitas getaran kamera saat menembak.</summary>
        public virtual float RecoilShakeIntensity => 3.5f;

        /// <summary>Konstruktor senjata yang dipanggil oleh subclass melalui <c>base(...)</c>.</summary>
        protected WeaponBase(
            int gunIndex,
            string weaponName,
            int maxMagSize,
            int baseDamage,
            float fireInterval,
            int pelletsPerShot,
            float heroDamageScale)
        {
            _gunIndex = gunIndex;
            _weaponName = weaponName;
            _maxMagSize = Mathf.Max(1, maxMagSize);
            _baseDamage = Mathf.Max(1, baseDamage);
            _fireInterval = Mathf.Max(0.02f, fireInterval);
            _pelletsPerShot = Mathf.Max(1, pelletsPerShot);
            _scaledDamage = Mathf.Max(1, Mathf.RoundToInt(_baseDamage * heroDamageScale));
        }

        /// <summary>
        /// Implementasi kontrak <see cref="IAttacker"/>: memberikan damage langsung ke target IDamageable.
        /// </summary>
        public virtual void Attack(IDamageable target)
        {
            if (target == null || !target.IsAlive) return;
            target.TakeDamage(AttackDamage);
        }

        /// <summary>
        /// [OOP: Polymorphism — Virtual Method]
        /// Fungsi untuk menciptakan peluru saat tombol tembak ditekan.
        /// Default-nya menembakkan 1 peluru lurus; <see cref="ButcherShotgun"/> meng-override method ini
        /// untuk menembakkan 7 pellet menyebar membentuk kipas.
        /// </summary>
        public virtual void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            float jitterY = Random.Range(-5f, 5f);
            var bullet = new BulletProjectile(
                worldParent,
                muzzleX,
                muzzleY + jitterY,
                directionSignX * DefaultBulletSpeed,
                0f,
                AttackDamage,
                0f,
                false,
                TracerColor);
            outputList.Add(bullet);
        }
    }
}
