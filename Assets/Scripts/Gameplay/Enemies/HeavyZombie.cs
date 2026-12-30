using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ZombieEnemy]
    /// Zombie tank berbadan besar (Heavy): HP tinggi, daya tahan knockback kuat, dan pukulan berat.
    /// </summary>
    public sealed class HeavyZombie : ZombieEnemy
    {
        public override ZombieKind Kind => ZombieKind.Heavy;
        public override bool IsHeavy => true;

        public HeavyZombie(int missionNumber, float spawnX, float spawnY)
            : base(
                maxHp: missionNumber == 1 ? 50 : (80 + missionNumber * 20),
                moveSpeed: Random.Range(95f, 132f),
                attackDamage: 12,
                knockbackPx: 12f,
                defaultFacesRight: true,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }
    }
}
