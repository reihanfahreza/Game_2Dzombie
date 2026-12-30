using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance — Subclass dari ZombieEnemy]
    /// Zombie standar (Walker): kecepatan sedang, HP ringan, muncul di semua misi (M1–M5).
    /// </summary>
    public sealed class WalkerZombie : ZombieEnemy
    {
        public override ZombieKind Kind => ZombieKind.Walker;

        public WalkerZombie(int missionNumber, float spawnX, float spawnY)
            : base(
                maxHp: missionNumber == 1 ? 25 : (40 + missionNumber * 10),
                moveSpeed: Random.Range(128f, 182f + missionNumber * 10f),
                attackDamage: 7,
                knockbackPx: 22f,
                defaultFacesRight: false,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }
    }
}
