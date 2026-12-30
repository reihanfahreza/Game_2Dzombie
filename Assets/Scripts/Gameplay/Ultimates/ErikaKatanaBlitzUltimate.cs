using System.Collections.Generic;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #1: ERIKA — CYBER KATANA BLITZ]
    /// Erika melesat zig-zag kebal damage (1.65s) meninggalkan klona cyan &amp; menebas 3 titik
    /// dengan busur Katana + X-Cross Slash (-310 SLASH)!
    /// </summary>
    public sealed class ErikaKatanaBlitzUltimate : HeroUltimateBase
    {
        private readonly Vector2[] _waypoints = new Vector2[5];
        private readonly bool[] _slashed = new bool[3];
        private float _ghostCooldown;

        public override int HeroIndex => 1;
        public override string UltimateName => "CYBER KATANA BLITZ";
        public override string ShortDescription => "Invulnerable lightning dash + cyan clones & 3x X-Cross Katana Slashes (-310 DMG)!";
        public override Color ThemeColor => new Color(0.22f, 0.88f, 1.00f, 1f);
        public override float DurationSeconds => 1.55f;

        protected override void OnActivate()
        {
            for (int i = 0; i < _slashed.Length; i++) _slashed[i] = false;
            _ghostCooldown = 0f;
            _ctx.Player.SetInvulnerableTimer(1.75f);

            // Pilih hingga 3 zombie hidup sebagai target dash (atau titik jalan di depan jika arena kosong)
            var targets = new List<ZombieEnemy>();
            IReadOnlyList<ZombieEnemy> active = _ctx.Spawner.ActiveZombies;
            for (int i = 0; i < active.Count && targets.Count < 3; i++)
            {
                if (active[i].IsAlive) targets.Add(active[i]);
            }

            _waypoints[0] = new Vector2(_originX, _originY);
            for (int k = 0; k < 3; k++)
            {
                if (k < targets.Count)
                {
                    _waypoints[k + 1] = new Vector2(Mathf.Clamp(targets[k].X - _facingDir * 40f, 120f, 1800f), targets[k].Y);
                }
                else
                {
                    float stepX = Mathf.Clamp(_originX + _facingDir * (260f + k * 240f), 140f, 1780f);
                    float stepY = Mathf.Clamp(_originY + (k % 2 == 0 ? -42f : 42f), 715f, 910f);
                    _waypoints[k + 1] = new Vector2(stepX, stepY);
                }
            }
            _waypoints[4] = new Vector2(_originX, _originY);
            _ctx.Vfx?.TriggerScreenShake(0.20f, 7f);
        }

        protected override void OnTick(float deltaTime)
        {
            float p = Mathf.Clamp01(_elapsed / (DurationSeconds * 0.90f));
            float segF = p * 4f;
            int seg = Mathf.Clamp(Mathf.FloorToInt(segF), 0, 3);
            float local = OutbreakEase.OutCubic(segF - seg);

            Vector2 from = _waypoints[seg];
            Vector2 to = _waypoints[seg + 1];
            Vector2 cur = Vector2.Lerp(from, to, local);
            _ctx.Player.SetFacingRight(to.x >= from.x);
            _ctx.Player.SetPositionClamped(cur.x, cur.y);

            // Tinggalkan bayangan klona cyan Erika!
            _ghostCooldown -= deltaTime;
            if (_ghostCooldown <= 0f)
            {
                _ghostCooldown = 0.08f;
                Sprite pose = _ctx.Visuals.GetHeroPose(1);
                if (pose != null)
                {
                    _ctx.SpawnBurst?.Invoke(pose, new Vector2(cur.x, cur.y - 12f), new Vector2(185f, 172f), 0.32f, 1.0f, 1.04f, new Color(0.24f, 0.92f, 1f, 0.62f));
                }
            }

            if (seg < 3 && !_slashed[seg] && local >= 0.55f)
            {
                _slashed[seg] = true;
                ExecuteCrossSlashAt(to.x + _facingDir * 30f, to.y);
            }
        }

        private void ExecuteCrossSlashAt(float sx, float sy)
        {
            _ctx.SpawnBurst?.Invoke(_ctx.Visuals.KatanaSlash, new Vector2(sx, sy - 20f), new Vector2(260f, 245f), 0.34f, 0.78f, 1.25f, Color.white);
            _ctx.SpawnBurst?.Invoke(_ctx.Visuals.CrossSlash, new Vector2(sx + 16f, sy - 20f), new Vector2(215f, 215f), 0.40f, 0.65f, 1.22f, Color.white);
            _ctx.RequestHitStop?.Invoke(0.06f);
            _ctx.Vfx?.TriggerScreenShake(0.16f, 9f);
            _ctx.Audio?.PlayShootSfx(3);

            int dmg = ScaledDamage(310);
            IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
            for (int i = 0; i < zombies.Count; i++)
            {
                ZombieEnemy z = zombies[i];
                if (!z.IsAlive) continue;
                if (Vector2.Distance(new Vector2(z.X, z.Y), new Vector2(sx, sy)) <= 195f)
                {
                    z.TakeDamage(dmg, _facingDir);
                    _ctx.SpawnPopup?.Invoke(z.X, z.Y - 96f, $"-{dmg} SLASH!", new Color(0.45f, 0.96f, 1f, 1f));
                }
            }
        }
    }
}
