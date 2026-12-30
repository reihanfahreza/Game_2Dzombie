using System;
using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Runtime Polymorphism — Materi Minggu 5 &amp; 6 TP304]
    /// Boss akhir Misi 5 (Mutant Boss Tyrant):
    /// - Mewarisi <see cref="ZombieEnemy"/> (jawaban langsung studi kasus Minggu 5 TP304: Boss mewarisi Enemy!)
    /// - Memiliki 900 HP, hitbox besar, jangkauan serang lebar, dan fase ENRAGE saat HP &lt;= 50%!
    /// </summary>
    public sealed class MutantBossZombie : ZombieEnemy
    {
        private bool _enraged;

        public override ZombieKind Kind => ZombieKind.Boss;
        public override bool IsHeavy => true;
        public override bool IsBoss => true;
        public override bool IsEnraged => _enraged;
        public override float HitRadiusX => 95f;
        public override float HitRadiusY => 105f;
        public override float AttackRangeX => 110f;
        public override float AttackRangeY => 75f;
        public override bool ShouldUseRunAnimation => _enraged;
        public override float MoveAnimationFps => _enraged ? 11f : 8f;

        /// <summary>Event saat Mutant Boss memasuki fase Enrage (&lt;= 50% HP) untuk memicu getaran layar.</summary>
        public event Action<MutantBossZombie> Enraged;

        public MutantBossZombie(float spawnX, float spawnY)
            : base(
                maxHp: 900,
                moveSpeed: 92f,
                attackDamage: 22,
                knockbackPx: 4f,
                defaultFacesRight: false,
                spawnX: spawnX,
                spawnY: spawnY)
        {
        }

        /// <summary>
        /// Override saat terkena damage: ketika HP turun sampai setengah (&lt;= 50%), Boss mengamuk (ENRAGE)
        /// dan kecepatan larinya meningkat drastis dari 92 menjadi 136!
        /// </summary>
        protected override void OnDamaged(int damage)
        {
            if (!_enraged && _currentHp > 0f && _currentHp <= _maxHp * 0.5f)
            {
                _enraged = true;
                _moveSpeed = 136f;
                Enraged?.Invoke(this);
            }
        }

        /// <summary>Override efek visual saat Enraged: tubuh Boss berdenyut hijau-kuning terang.</summary>
        protected override void UpdateVisualTint()
        {
            if (_enraged && _bodyImage != null)
            {
                float pulse = 0.85f + 0.15f * Mathf.Sin(_animTime * 10f);
                _bodyImage.color = new Color(pulse, 1f, pulse * 0.85f, 1f);
            }
        }
    }
}
