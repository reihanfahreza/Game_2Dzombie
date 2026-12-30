using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #4: LUNA — ORBITAL RAILGUN]
    /// Cincin plasma ungu mengunci selama 0.30 detik → tembakan laser Railgun menembus 100% layar
    /// langsung melubangi semua zombie &amp; Mutant Boss (-450 BOSS CRIT)!
    /// </summary>
    public sealed class LunaOrbitalRailgunUltimate : HeroUltimateBase
    {
        private Image _ringImg;
        private Image _beamImg;
        private bool _fired;

        public override int HeroIndex => 4;
        public override string UltimateName => "ORBITAL RAILGUN";
        public override string ShortDescription => "0.3s plasma lock-on -> full-screen purple Railgun piercing every zombie & Boss (-450 CRIT)!";
        public override Color ThemeColor => new Color(0.81f, 0.41f, 1.00f, 1f);
        public override float DurationSeconds => 1.35f;

        protected override void OnActivate()
        {
            _fired = false;
            float mx = _originX + _facingDir * 95f;
            float my = _originY - 22f;
            _ringImg = TrackSprite(_ctx.Visuals.RailgunRing, mx, my, 150f, 150f, Color.white);
            _beamImg = TrackSprite(_ctx.Visuals.RailgunBeam, mx + _facingDir * 680f, my, 1380f, 240f, new Color(1f, 1f, 1f, 0f));
        }

        protected override void OnTick(float deltaTime)
        {
            const float fireAt = 0.30f;
            float mx = _ctx.Player.X + _facingDir * 95f;
            float my = _ctx.Player.Y - 22f;

            float ringA = _elapsed < fireAt
                ? OutbreakEase.OutCubic(_elapsed / fireAt)
                : Mathf.Clamp01(1f - (_elapsed - fireAt) / 0.70f);
            float ringSize = 115f + ringA * 65f;
            PlaceSprite(_ringImg, mx, my, ringSize, ringSize, _elapsed * 320f, ringA);

            if (!_fired && _elapsed >= fireAt)
            {
                FireRailgunBeam(mx, my);
            }

            if (_fired)
            {
                float bt = _elapsed - fireAt;
                float ba = bt < 0.12f ? OutbreakEase.OutCubic(bt / 0.12f) : Mathf.Clamp01(1f - (bt - 0.12f) / 0.85f);
                float bh = 250f * (0.45f + 0.55f * ba);
                PlaceSprite(_beamImg, mx + _facingDir * 680f, my, 1380f, bh, 0f, ba, _facingDir);
            }
        }

        private void FireRailgunBeam(float mx, float my)
        {
            _fired = true;
            _ctx.RequestHitStop?.Invoke(0.08f);
            _ctx.Vfx?.TriggerScreenShake(0.36f, 15f);
            _ctx.Audio?.PlayShootSfx(5);
            _ctx.Player.SetPositionClamped(_ctx.Player.X - _facingDir * 32f, _ctx.Player.Y);

            int normDmg = ScaledDamage(360);
            int bossDmg = ScaledDamage(450);
            IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
            for (int i = 0; i < zombies.Count; i++)
            {
                ZombieEnemy z = zombies[i];
                if (!z.IsAlive) continue;
                bool inFront = (_facingDir > 0f && z.X >= _ctx.Player.X - 40f) || (_facingDir < 0f && z.X <= _ctx.Player.X + 40f);
                if (inFront && Mathf.Abs(z.Y - _ctx.Player.Y) <= 165f)
                {
                    int dmg = z.IsBoss ? bossDmg : normDmg;
                    z.TakeDamage(dmg, _facingDir);
                    SpawnImpactBurst(z.X, z.Y - 22f, z.IsBoss ? 220f : 165f);
                    _ctx.SpawnPopup?.Invoke(z.X, z.Y - 102f, z.IsBoss ? $"-{dmg} BOSS CRIT!" : $"-{dmg} PIERCE!", new Color(0.90f, 0.58f, 1f, 1f));
                }
            }
        }
    }
}
