using System.Collections.Generic;
using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Runtime Polymorphism — Materi Minggu 5 &amp; 6 TP304]
    /// Senjata 5: PHANTOM (Marksman Sniper Rifle milik Hero LUNA).
    /// Meng-override <see cref="CreateProjectiles"/> untuk menembakkan peluru rail ungu super cepat
    /// yang mampu MENEMBUS hingga 3 zombie sekaligus dalam satu garis lurus!
    /// </summary>
    public sealed class PhantomSniper : WeaponBase
    {
        private const float SniperBulletSpeed = 2050f;
        public const int MaxPierceTargets = 3;

        public PhantomSniper(float heroDamageScale, float magScale = 1f)
            : base(
                gunIndex: 5,
                weaponName: "PHANTOM",
                maxMagSize: Mathf.Max(1, Mathf.RoundToInt(10 * magScale)),
                baseDamage: 75,
                fireInterval: 0.50f,
                pelletsPerShot: 1,
                heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(0.76f, 0.42f, 1.00f, 1f);
        public override float RecoilShakeDuration => 0.11f;
        public override float RecoilShakeIntensity => 6.2f;

        /// <summary>Override pola tembakan: 1 peluru sniper rail ungu berkecepatan tinggi yang menembus 3 zombie!</summary>
        public override void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            var railShot = new BulletProjectile(
                worldParent,
                muzzleX,
                muzzleY,
                directionSignX * SniperBulletSpeed,
                0f,
                AttackDamage,
                0f,
                isPellet: false,
                tracerColor: TracerColor,
                maxPierceHits: MaxPierceTargets,
                splashRadius: 0f,
                customLength: 52f,
                customThickness: 7f);
            outputList.Add(railShot);
        }
    }
}
