using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #3: VEX — BIO-PURGE NOVA]
    /// Melempar Tabung Bio-Acid → awan racun tengkorak hijau neon 4.6 detik (-50% Slow + DoT Asam)
    /// sekaligus menyembuhkan darah Vex (+25 HP HEAL)!
    /// </summary>
    public sealed class VexBioPurgeUltimate : HeroUltimateBase
    {
        private Image _canisterImg;
        private Image _cloudImg;
        private float _cloudX;
        private float _cloudY;
        private bool _erupted;
        private float _tickTimer;

        public override int HeroIndex => 3;
        public override string UltimateName => "BIO-PURGE NOVA";
        public override string ShortDescription => "Acid skull cloud slows (-50%) & melts zombies for 4.6s while healing Vex +25 HP!";
        public override Color ThemeColor => new Color(0.46f, 1.00f, 0.28f, 1f);
        public override float DurationSeconds => 5.0f;

        protected override void OnActivate()
        {
            _erupted = false;
            _tickTimer = 0f;
            _cloudX = Mathf.Clamp(_originX + _facingDir * 420f, 200f, 1720f);
            _cloudY = _originY;
            _canisterImg = TrackSprite(_ctx.Visuals.BioCanister, _originX, _originY - 30f, 52f, 96f, Color.white);
        }

        protected override void OnTick(float deltaTime)
        {
            const float throwDur = 0.40f;
            if (_elapsed < throwDur)
            {
                float p = _elapsed / throwDur;
                float cx = Mathf.Lerp(_originX + _facingDir * 45f, _cloudX, p);
                float cy = _cloudY - 22f - Mathf.Sin(p * Mathf.PI) * 155f;
                PlaceSprite(_canisterImg, cx, cy, 52f, 96f, -p * 420f * _facingDir, 1f);
                return;
            }

            if (!_erupted)
            {
                _erupted = true;
                if (_canisterImg != null) PlaceSprite(_canisterImg, _cloudX, _cloudY, 1f, 1f, 0f, 0f);
                _cloudImg = TrackSprite(_ctx.Visuals.ToxicSkull, _cloudX, _cloudY - 40f, 340f, 340f, Color.white);

                // Heal Vex +25 HP!
                _ctx.Player.Heal(25);
                _ctx.Audio?.PlayHealSfx();
                _ctx.SpawnPopup?.Invoke(_ctx.Player.X, _ctx.Player.Y - 105f, "+25 HP HEAL!", new Color(0.52f, 1f, 0.44f, 1f));
                _ctx.Vfx?.TriggerScreenShake(0.20f, 7f);
            }

            // Lepaskan pose lempar setelah 0.85s supaya Vex bisa bergerak bebas sambil asap terus bekerja!
            if (_elapsed > 0.85f) _ctx.Player.SetUltimatePoseOverride(null);

            float cloudAge = _elapsed - throwDur;
            float fadeIn = OutbreakEase.OutCubic(Mathf.Clamp01(cloudAge / 0.25f));
            float fadeOut = _elapsed > DurationSeconds - 0.5f ? Mathf.Clamp01((DurationSeconds - _elapsed) / 0.5f) : 1f;
            float pulse = 1f + Mathf.Sin(_elapsed * 6.5f) * 0.045f;
            PlaceSprite(_cloudImg, _cloudX, _cloudY - 42f, 350f * pulse * (0.65f + 0.35f * fadeIn), 350f * pulse * (0.65f + 0.35f * fadeIn), Mathf.Sin(_elapsed * 2f) * 4f, fadeIn * fadeOut * 0.92f);

            _tickTimer -= deltaTime;
            if (_tickTimer <= 0f)
            {
                _tickTimer = 0.55f;
                int dot = ScaledDamage(65);
                IReadOnlyList<ZombieEnemy> zombies = _ctx.Spawner.ActiveZombies;
                for (int i = 0; i < zombies.Count; i++)
                {
                    ZombieEnemy z = zombies[i];
                    if (!z.IsAlive) continue;
                    if (Vector2.Distance(new Vector2(z.X, z.Y), new Vector2(_cloudX, _cloudY)) <= 315f)
                    {
                        z.ApplySlow(0.50f, 0.9f);
                        z.TakeDamage(dot, 0f);
                        _ctx.SpawnPopup?.Invoke(z.X, z.Y - 88f, $"-{dot} ACID", new Color(0.76f, 1f, 0.28f, 1f));
                    }
                }
            }
        }
    }
}
