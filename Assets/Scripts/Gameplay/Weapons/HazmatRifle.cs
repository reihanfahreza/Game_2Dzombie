using UnityEngine;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance — Subclass dari WeaponBase]
    /// Senjata 1: HAZMAT (Bio-Rifle eksklusif hadiah Hari ke-7).
    /// Tembakan cepat, akurat jarak jauh, magasin 45 peluru, damage dasar 42.
    /// </summary>
    public sealed class HazmatRifle : WeaponBase
    {
        public HazmatRifle(float heroDamageScale)
            : base(gunIndex: 1, weaponName: "HAZMAT", maxMagSize: 45, baseDamage: 42, fireInterval: 0.11f, pelletsPerShot: 1, heroDamageScale: heroDamageScale)
        {
        }

        public override Color TracerColor => new Color(1f, 0.88f, 0.25f, 1f);
    }
}
