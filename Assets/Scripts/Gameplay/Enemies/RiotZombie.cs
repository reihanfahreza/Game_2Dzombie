using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ZombieEnemy]
    /// Zombie SWAT berlapis zirah (Riot): HP sangat tebal, knockback sangat kecil (6px),
    /// dan meng-override <see cref="HurtDuration"/> menjadi sangat singkat (0.10 detik) karena memakai armor!
    /// </summary>
    public sealed class RiotZombie : ZombieEnemy
    {
        public override ZombieKind Kind => ZombieKind.Riot;
        public override bool IsHeavy => true;
        public override float HurtDuration => 0.10f;

        public RiotZombie(int missionNumber, float spawnX, float spawnY)
            : base(
                maxHp: 105 + missionNumber * 26,
                moveSpeed: Random.Range(86f, 114f),
                attackDamage: 15,
                knockbackPx: 6f,
                defaultFacesRight: false,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }
    }
}
