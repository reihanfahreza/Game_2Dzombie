using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari WeaponBase]
    /// Senjata 4: VULCAN (Heavy Rotary LMG / Minigun).
    /// Magasin raksasa 80 peluru, damage dasar 34, tracer oranye menyala untuk menghancurkan Boss &amp; gerombolan.
    /// </summary>
    public sealed class VulcanLmg : WeaponBase
    {
        public VulcanLmg(float heroDamageScale)
            : base(gunIndex: 4, weaponName: "VULCAN", maxMagSize: 80, baseDamage: 34, fireInterval: 0.10f, pelletsPerShot: 1, heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(1f, 0.48f, 0.14f, 1f);
    }
}
