using System.Collections.Generic;
using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Runtime Polymorphism — Materi Minggu 5 &amp; 6 TP304]
    /// Senjata 6: INFERNO (Dragon-Breath Incendiary Launcher milik Hero NOVA).
    /// Meng-override <see cref="CreateProjectiles"/> untuk menembakkan peluru api bertekanan
    /// yang meledak dalam radius 115px (Splash AoE) dan membakar sekelompok zombie di sekitarnya!
    /// </summary>
    public sealed class InfernoLauncher : WeaponBase
    {
        private const float FlameShellSpeed = 1120f;
        private const float FlameMaxRange = 760f;
        public const float FlameSplashRadius = 115f;

        public InfernoLauncher(float heroDamageScale, float magScale = 1f)
            : base(
                gunIndex: 6,
                weaponName: "INFERNO",
                maxMagSize: Mathf.Max(1, Mathf.RoundToInt(16 * magScale)),
                baseDamage: 52,
                fireInterval: 0.32f,
                pelletsPerShot: 1,
                heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(1.00f, 0.48f, 0.12f, 1f);
        public override float RecoilShakeDuration => 0.09f;
        public override float RecoilShakeIntensity => 5.4f;

        /// <summary>Override pola tembakan: bola api incendiary yang memicu ledakan splash AoE saat mengenai target.</summary>
        public override void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            float jitterY = Random.Range(-4f, 4f);
            var flameShell = new BulletProjectile(
                worldParent,
                muzzleX,
                muzzleY + jitterY,
                directionSignX * FlameShellSpeed,
                0f,
                AttackDamage,
                FlameMaxRange,
                isPellet: false,
                tracerColor: TracerColor,
                maxPierceHits: 1,
                splashRadius: FlameSplashRadius,
                customLength: 36f,
                customThickness: 13f);
            outputList.Add(flameShell);
        }
    }
}
