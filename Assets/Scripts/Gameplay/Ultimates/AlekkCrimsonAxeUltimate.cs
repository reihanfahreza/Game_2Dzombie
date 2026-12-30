using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #0: ALEKK — CRIMSON AXE STORM]
    /// Melemparkan Kapak Pemadam raksasa berputar dalam pusaran api boomerang bolak-balik
    /// menembus semua zombie di jalur (-240 CRIT tiap lintas) dengan hit-stop &amp; starburst!
    /// </summary>
    public sealed class AlekkCrimsonAxeUltimate : HeroUltimateBase
    {
        private Image _vortexImg;
        private Image _axeImg;
        private readonly HashSet<ZombieEnemy> _hitOut = new HashSet<ZombieEnemy>();
        private readonly HashSet<ZombieEnemy> _hitReturn = new HashSet<ZombieEnemy>();

        public override int HeroIndex => 0;
        public override string UltimateName => "CRIMSON AXE STORM";
        public override string ShortDescription => "Hurls a blazing boomerang Fire Axe vortex piercing zombies both ways (-240 CRIT)!";
        public override Color ThemeColor => new Color(1.00f, 0.28f, 0.22f, 1f);
        public override float DurationSeconds => 1.75f;

        protected override void OnActivate()
        {
            _hitOut.Clear();
            _hitReturn.Clear();
            _vortexImg = TrackSprite(_ctx.Visuals.AxeVortex, _originX, _originY - 22f, 250f, 240f, Color.white);
            _axeImg = TrackSprite(_ctx.Visuals.FireAxe, _originX, _originY - 22f, 132f, 132f, Color.white);
            _ctx.Vfx?.TriggerScreenShake(0.24f, 8f);
        }

        protected override void OnTick(float deltaTime)
        {
            float p = Mathf.Clamp01(_elapsed / DurationSeconds);
            float travel = Mathf.Sin(p * Mathf.PI); // 0 -> 1 -> 0 (boomerang!)
            float ax = Mathf.Clamp(_originX + _facingDir * (70f + travel * 840f), 90f, 1840f);
            float ay = _originY - 26f - Mathf.Sin(p * Mathf.PI * 2f) * 32f;
            float spin = -_elapsed * 960f * _facingDir;

            PlaceSprite(_vortexImg, ax, ay, 265f, 255f, spin * 0.45f, 0.96f);
            PlaceSprite(_axeImg, ax, ay, 138f, 138f, spin, 1f);

            bool returning = p >= 0.50f;
            HashSet<ZombieEnemy> hitSet = returning ? _hitReturn : _hitOut;
            IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
            int dmg = ScaledDamage(240);

            for (int i = 0; i < zombies.Count; i++)
            {
                ZombieEnemy z = zombies[i];
                if (!z.IsAlive || hitSet.Contains(z)) continue;
                if (Mathf.Abs(z.X - ax) <= 105f && Mathf.Abs(z.Y - _originY) <= 135f)
                {
                    hitSet.Add(z);
                    z.TakeDamage(dmg, returning ? -_facingDir : _facingDir);
                    SpawnImpactBurst(z.X, z.Y - 24f, 165f);
                    _ctx.SpawnPopup?.Invoke(z.X, z.Y - 96f, returning ? $"-{dmg} RETURN!" : $"-{dmg} CRIT!", new Color(1f, 0.86f, 0.20f, 1f));
                    _ctx.RequestHitStop?.Invoke(0.055f);
                    _ctx.Vfx?.TriggerScreenShake(0.14f, 8.5f);
                    _ctx.Audio?.PlayHitZombieSfx();
                }
            }
        }
    }
}
