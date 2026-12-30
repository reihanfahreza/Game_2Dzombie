using System;
using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Runtime Polymorphism — Materi Minggu 5 &amp; 6 TP304]
    /// Zombie beracun (Toxic): membawa tangki asam biohazard yang pecah saat mati!
    /// Meng-override <see cref="OnDeath"/> untuk memicu ledakan racun area (radius 115px, damage 10).
    /// </summary>
    public sealed class ToxicZombie : ZombieEnemy
    {
        public const float ExplosionRadius = 115f;
        public const int ExplosionDamage = 10;

        public override ZombieKind Kind => ZombieKind.Toxic;

        /// <summary>Event khusus ketika ToxicZombie meledak mengeluarkan cairan asam saat mati.</summary>
        public event Action<float, float, float, int> ToxicExploded;

        public ToxicZombie(int missionNumber, float spawnX, float spawnY)
            : base(
                maxHp: 55 + missionNumber * 15,
                moveSpeed: UnityEngine.Random.Range(132f, 168f),
                attackDamage: 13,
                knockbackPx: 16f,
                defaultFacesRight: false,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }

        /// <summary>Override perilaku kematian: selain mati normal, memicu ledakan racun area!</summary>
        protected override void OnDeath()
        {
            base.OnDeath();
            ToxicExploded?.Invoke(_posX, _posY, ExplosionRadius, ExplosionDamage);
        }
    }
}
