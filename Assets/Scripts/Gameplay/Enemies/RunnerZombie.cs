using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Polymorphism — Subclass dari ZombieEnemy]
    /// Zombie pelari cepat (Runner): selalu menggunakan animasi lari berkecepatan tinggi (13 fps)
    /// dan mengejar player jauh lebih agresif (M2–M5).
    /// </summary>
    public sealed class RunnerZombie : ZombieEnemy
    {
        public override ZombieKind Kind => ZombieKind.Runner;
        public override bool ShouldUseRunAnimation => true;
        public override float MoveAnimationFps => 13f;

        public RunnerZombie(int missionNumber, float spawnX, float spawnY)
            : base(
                maxHp: 26 + missionNumber * 8,
                moveSpeed: Random.Range(215f, 255f + missionNumber * 6f),
                attackDamage: 8,
                knockbackPx: 28f,
                defaultFacesRight: false,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }
    }
}
