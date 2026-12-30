using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #2: REX — BREACH SHOCKWAVE]
    /// Melempar SWAT Breach Charge ke tengah horde → ledakan gelombang kejut biru raksasa
    /// yang mendorong mundur + STUN 2.5 detik (-260 DMG)!
    /// </summary>
    public sealed class RexBreachShockwaveUltimate : HeroUltimateBase
    {
        private Image _mineImg;
        private float _targetX;
        private float _targetY;
        private bool _detonated;

        public override int HeroIndex => 2;
        public override string UltimateName => "BREACH SHOCKWAVE";
        public override string ShortDescription => "Hurls a SWAT Breach Charge detonating a massive shockwave + 2.5s STUN!";
        public override Color ThemeColor => new Color(0.34f, 0.70f, 1.00f, 1f);
        public override float DurationSeconds => 1.45f;

        protected override void OnActivate()
        {
            _detonated = false;
            _targetX = Mathf.Clamp(_originX + _facingDir * 390f, 180f, 1740f);
            _targetY = _originY;
            _mineImg = TrackSprite(_ctx.Visuals.BreachCharge, _originX, _originY - 30f, 78f, 78f, Color.white);
        }

        protected override void OnTick(float deltaTime)
        {
            const float throwDur = 0.44f;
            const float detonateAt = 0.62f;

            if (_elapsed < throwDur)
            {
                float p = _elapsed / throwDur;
                float mx = Mathf.Lerp(_originX + _facingDir * 45f, _targetX, p);
                float my = _targetY - 22f - Mathf.Sin(p * Mathf.PI) * 165f;
                PlaceSprite(_mineImg, mx, my, 80f, 80f, -p * 540f * _facingDir, 1f);
            }
            else if (!_detonated)
            {
                float blink = 0.85f + 0.15f * Mathf.Sin(_elapsed * 45f);
                PlaceSprite(_mineImg, _targetX, _targetY + 12f, 84f * blink, 84f * blink, 0f, 1f);
                if (_elapsed >= detonateAt)
                {
                    DetonateShockwave();
                }
            }
        }

        private void DetonateShockwave()
        {
            _detonated = true;
            if (_mineImg != null) PlaceSprite(_mineImg, _targetX, _targetY, 1f, 1f, 0f, 0f);

            _ctx.SpawnBurst?.Invoke(_ctx.Visuals.SlamShockwave, new Vector2(_targetX, _targetY - 22f), new Vector2(460f, 365f), 0.74f, 0.42f, 1.28f, Color.white);
            SpawnImpactBurst(_targetX, _targetY - 30f, 220f);
            _ctx.RequestHitStop?.Invoke(0.07f);
            _ctx.Vfx?.TriggerScreenShake(0.32f, 13f);
            _ctx.Audio?.PlayShootSfx(2);

            int dmg = ScaledDamage(260);
            IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
            for (int i = 0; i < zombies.Count; i++)
            {
                ZombieEnemy z = zombies[i];
                if (!z.IsAlive) continue;
                float dist = Vector2.Distance(new Vector2(z.X, z.Y), new Vector2(_targetX, _targetY));
                if (dist <= 440f)
                {
                    float pushDir = z.X >= _originX ? 1f : -1f;
                    z.TakeDamage(dmg, pushDir);
                    if (z.IsAlive) z.PushBack(pushDir * (z.IsBoss ? 90f : 260f), 2.5f);
                    _ctx.SpawnPopup?.Invoke(z.X, z.Y - 96f, "STUN 2.5s!", new Color(0.52f, 0.84f, 1f, 1f));
                }
            }
        }
    }
}
