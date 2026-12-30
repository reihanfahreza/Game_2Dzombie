using System.Collections.Generic;
using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari WeaponBase]
    /// Senjata 3: CYBER KATANA (Pedang Katana Taktis milik Hero ERIKA).
    /// Melepaskan gelombang tebasan energi cyan cepat yang menembus hingga 3 zombie sekaligus!
    /// </summary>
    public sealed class CyberKatanaWeapon : WeaponBase
    {
        public const int MaxCleaveTargets = 3;
        public const float SlashRangePx = 540f;

        public CyberKatanaWeapon(float heroDamageScale)
            : base(gunIndex: 3, weaponName: "CYBER KATANA", maxMagSize: 36, baseDamage: 34, fireInterval: 0.15f, pelletsPerShot: 1, heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(0.22f, 0.94f, 1f, 1f);
        public override float RecoilShakeDuration => 0.06f;
        public override float RecoilShakeIntensity => 3.8f;

        public override void CreateProjectiles(
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX,
            List<BulletProjectile> outputList)
        {
            var slash = new BulletProjectile(
                worldParent,
                muzzleX,
                muzzleY,
                directionSignX * 1240f,
                0f,
                AttackDamage,
                SlashRangePx,
                false,
                TracerColor,
                maxPierceHits: MaxCleaveTargets,
                splashRadius: 0f,
                customLength: 112f,
                customThickness: 108f,
                customSprite: WeaponFactory.KatanaSlashProjectileSprite,
                spinDegreesPerSec: 0f);
            outputList.Add(slash);
        }
    }
}
