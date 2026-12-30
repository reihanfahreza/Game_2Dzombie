using System.Collections.Generic;
using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Runtime Polymorphism — Materi Minggu 5 &amp; 6 TP304]
    /// Senjata 2: BUTCHER (Combat Shotgun).
    /// Meng-override <see cref="CreateProjectiles"/> untuk menembakkan 7 pellet menyebar membentuk kipas
    /// dengan jarak tembak pendek (560px) dan hentakan kamera lebih kuat!
    /// </summary>
    public sealed class ButcherShotgun : WeaponBase
    {
        private const float PelletSpeed = 1500f;
        private const float PelletSpreadDeg = 9f;
        private const float PelletRange = 560f;

        public ButcherShotgun(float heroDamageScale)
            : base(gunIndex: 2, weaponName: "BUTCHER", maxMagSize: 8, baseDamage: 16, fireInterval: 0.55f, pelletsPerShot: 7, heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(1f, 0.72f, 0.25f, 1f);
        public override float RecoilShakeDuration => 0.12f;
        public override float RecoilShakeIntensity => 7f;

        /// <summary>
        /// Override pola tembakan: menyebarkan 7 pellet secara merata dari -9° hingga +9°
        /// agar dapat mengenai zombie di jalur atas dan bawah sekaligus.
        /// </summary>
        public override void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            for (int i = 0; i < PelletsPerShot; i++)
            {
                float angle = Mathf.Lerp(-PelletSpreadDeg, PelletSpreadDeg, (i + Random.Range(0.25f, 0.75f)) / PelletsPerShot);
                float rad = angle * Mathf.Deg2Rad;
                float spawnY = muzzleY + Random.Range(-5f, 5f);

                var pellet = new BulletProjectile(
                    worldParent,
                    muzzleX,
                    spawnY,
                    directionSignX * PelletSpeed * Mathf.Cos(rad),
                    PelletSpeed * Mathf.Sin(rad),
                    AttackDamage,
                    PelletRange,
                    true,
                    TracerColor);
                outputList.Add(pellet);
            }
        }
    }
}
