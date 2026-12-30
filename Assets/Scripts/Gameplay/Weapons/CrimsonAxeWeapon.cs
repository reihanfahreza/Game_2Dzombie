using System.Collections.Generic;
using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari WeaponBase]
    /// Senjata 0: CRIMSON AXE (Kapak Pemadam Taktis milik Hero ALEKK).
    /// Melemparkan kapak berputar (spinning thrown Fire Axe) yang menembus 2 zombie sekaligus pada jarak menengah (740px)!
    /// </summary>
    public sealed class CrimsonAxeWeapon : WeaponBase
    {
        public const int MaxPierceTargets = 2;
        public const float ThrowRangePx = 740f;

        public CrimsonAxeWeapon(float heroDamageScale)
            : base(gunIndex: 0, weaponName: "CRIMSON AXE", maxMagSize: 24, baseDamage: 38, fireInterval: 0.23f, pelletsPerShot: 1, heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(1f, 0.34f, 0.20f, 1f);
        public override float RecoilShakeDuration => 0.08f;
        public override float RecoilShakeIntensity => 4.2f;

        public override void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            var proj = new BulletProjectile(
                worldParent,
                muzzleX,
                muzzleY,
                directionSignX * 1080f,
                0f,
                AttackDamage,
                ThrowRangePx,
                false,
                TracerColor,
                maxPierceHits: MaxPierceTargets,
                splashRadius: 0f,
                customLength: 74f,
                customThickness: 74f,
                customSprite: WeaponFactory.FireAxeProjectileSprite,
                spinDegreesPerSec: 980f);
            outputList.Add(proj);
        }
    }
}
