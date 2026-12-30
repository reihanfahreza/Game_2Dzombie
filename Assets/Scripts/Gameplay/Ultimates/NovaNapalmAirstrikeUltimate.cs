using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #5: NOVA — NAPALM AIRSTRIKE]
    /// Nova meluncurkan hujan 5 Roket Napalm bergambar hiu dari langit beruntun
    /// yang meledak menjadi bola api komik AoE (-220 BURN)!
    /// </summary>
    public sealed class NovaNapalmAirstrikeUltimate : HeroUltimateBase
    {
        private sealed class FallingRocket
        {
            public Image Visual;
            public float StartX, StartY, TargetX, TargetY;
            public float SpawnTime, FallDuration;
            public bool Spawned, Detonated;
        }

        private readonly List<FallingRocket> _rockets = new List<FallingRocket>(5);

        public override int HeroIndex => 5;
        public override string UltimateName => "NAPALM AIRSTRIKE";
        public override string ShortDescription => "Rains 5 shark-tooth Napalm Rockets from the sky dealing massive comic fire AoE (-220 BURN)!";
        public override Color ThemeColor => new Color(1.00f, 0.49f, 0.15f, 1f);
        public override float DurationSeconds => 2.15f;

        protected override void OnActivate()
        {
            _rockets.Clear();
            float[] offsets = { 250f, 430f, 610f, 790f, 520f };
            float[] laneOffsets = { -45f, 35f, -30f, 40f, 0f };
            for (int i = 0; i < 5; i++)
            {
                float tx = Mathf.Clamp(_originX + _facingDir * offsets[i], 180f, 1780f);
                float ty = Mathf.Clamp(_originY + laneOffsets[i], 720f, 910f);
                _rockets.Add(new FallingRocket
                {
                    StartX = tx - _facingDir * 140f,
                    StartY = 60f,
                    TargetX = tx,
                    TargetY = ty,
                    SpawnTime = 0.16f + i * 0.22f,
                    FallDuration = 0.34f
                });
            }
            _ctx.Audio?.PlayShootSfx(6);
        }

        protected override void OnTick(float deltaTime)
        {
            if (_elapsed > 0.95f) _ctx.Player.SetUltimatePoseOverride(null);

            for (int i = 0; i < _rockets.Count; i++)
            {
                FallingRocket r = _rockets[i];
                if (r.Detonated) continue;
                if (_elapsed < r.SpawnTime) continue;

                if (!r.Spawned)
                {
                    r.Spawned = true;
                    r.Visual = TrackSprite(_ctx.Visuals.NapalmMissile, r.StartX, r.StartY, 74f, 110f, Color.white);
                }

                float p = Mathf.Clamp01((_elapsed - r.SpawnTime) / r.FallDuration);
                float cx = Mathf.Lerp(r.StartX, r.TargetX, p);
                float cy = Mathf.Lerp(r.StartY, r.TargetY, p);
                float rot = _facingDir > 0f ? -148f : 148f;
                PlaceSprite(r.Visual, cx, cy, 74f, 110f, rot, 1f);

                if (p >= 1f)
                {
                    r.Detonated = true;
                    PlaceSprite(r.Visual, r.TargetX, r.TargetY, 1f, 1f, 0f, 0f);
                    DetonateRocket(r.TargetX, r.TargetY);
                }
            }
        }

        private void DetonateRocket(float x, float y)
        {
            _ctx.SpawnBurst?.Invoke(_ctx.Visuals.NapalmBoom, new Vector2(x, y - 46f), new Vector2(285f, 255f), 0.72f, 0.45f, 1.24f, Color.white);
            _ctx.Vfx?.TriggerScreenShake(0.18f, 10.5f);
            _ctx.Audio?.PlayShootSfx(6);

            int dmg = ScaledDamage(220);
            IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
            for (int i = 0; i < zombies.Count; i++)
            {
                ZombieEnemy z = zombies[i];
                if (!z.IsAlive) continue;
                if (Vector2.Distance(new Vector2(z.X, z.Y), new Vector2(x, y)) <= 235f)
                {
                    z.TakeDamage(dmg, _facingDir);
                    _ctx.SpawnPopup?.Invoke(z.X, z.Y - 92f, $"-{dmg} BURN!", new Color(1f, 0.80f, 0.24f, 1f));
                }
            }
        }
    }
}
