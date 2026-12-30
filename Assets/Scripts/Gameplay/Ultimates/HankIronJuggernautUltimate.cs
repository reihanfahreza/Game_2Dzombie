using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Polymorphism — Subclass Ultimate #6: HANK — IRON JUGGERNAUT]
    /// Menyelimuti Hank dengan Perisai Kubah Heksagonal (-60% damage masuk) + Aura Overdrive
    /// sekaligus mengaktifkan Unlimited Ammo &amp; 2x Fire Rate selama 5 detik!
    /// </summary>
    public sealed class HankIronJuggernautUltimate : HeroUltimateBase
    {
        private Image _auraImg;
        private Image _shieldImg;
        private float _muzzleFxTimer;

        public override int HeroIndex => 6;
        public override string UltimateName => "IRON JUGGERNAUT";
        public override string ShortDescription => "Hex Energy Shield (-60% incoming DMG) + 5s Unlimited Ammo & 2x Vulcan Fire Rate!";
        public override Color ThemeColor => new Color(1.00f, 0.78f, 0.18f, 1f);
        public override float DurationSeconds => 5.0f;

        protected override void OnActivate()
        {
            _muzzleFxTimer = 0f;
            _ctx.Player.SetDamageReduction(0.60f);
            _ctx.WeaponCtrl?.SetOverdrive(DurationSeconds, 2.0f, unlimitedAmmo: true);

            _auraImg = TrackSprite(_ctx.Visuals.OverdriveAura, _originX, _originY - 22f, 255f, 255f, Color.white);
            _shieldImg = TrackSprite(_ctx.Visuals.HexShield, _originX, _originY - 12f, 260f, 260f, new Color(1f, 1f, 1f, 0.82f));

            _ctx.SpawnPopup?.Invoke(_originX, _originY - 115f, "SHIELD -60% • 2x ROF!", new Color(0.45f, 0.92f, 1f, 1f));
            _ctx.Vfx?.TriggerScreenShake(0.24f, 8.5f);
        }

        protected override void OnTick(float deltaTime)
        {
            float px = _ctx.Player.X;
            float py = _ctx.Player.Y;
            float dir = _ctx.Player.FacingRight ? 1f : -1f;

            float enter = OutbreakEase.OutBack(Mathf.Clamp01(_elapsed / 0.28f));
            float exit = _elapsed > DurationSeconds - 0.45f ? Mathf.Clamp01((DurationSeconds - _elapsed) / 0.45f) : 1f;
            float pulse = 1f + Mathf.Sin(_elapsed * 7f) * 0.03f;

            PlaceSprite(_auraImg, px, py - 18f, 250f * pulse, 250f * pulse, 0f, exit * 0.86f);
            PlaceSprite(_shieldImg, px, py - 12f, 265f * enter * pulse, 265f * enter * pulse, Mathf.Sin(_elapsed * 2.5f) * 4f, exit * 0.80f);

            // Munculkan kilatan komik Muzzle Flash saat Hank menembak dalam mode Overdrive!
            _muzzleFxTimer -= deltaTime;
            if (_ctx.WeaponCtrl != null && _ctx.WeaponCtrl.IsPlayingShootAnim && _muzzleFxTimer <= 0f)
            {
                _muzzleFxTimer = 0.11f;
                Vector2 m = _ctx.Player.GetWorldMuzzlePosition();
                _ctx.SpawnBurst?.Invoke(_ctx.Visuals.MuzzleFlash, new Vector2(m.x + dir * 48f, m.y), new Vector2(165f * dir, 140f), 0.11f, 0.90f, 1.12f, Color.white);
            }
        }

        protected override void OnComplete()
        {
            if (_ctx?.Player != null) _ctx.Player.SetDamageReduction(0f);
            _ctx?.WeaponCtrl?.SetOverdrive(0f, 1f, unlimitedAmmo: false);
        }
    }
}
