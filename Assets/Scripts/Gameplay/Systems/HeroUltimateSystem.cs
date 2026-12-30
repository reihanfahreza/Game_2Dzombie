using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Composition &amp; Polymorphism Coordinator — Materi Minggu 6, 7 &amp; 10 TP304]
    /// Mengelola aturan inti Skill Ultimate Hero (Energy 0–100, aktivasi tombol [F], Hit-Stop 50–80ms)
    /// dan mengoordinasikan 3 komponen terpisah agar tiap kelas fokus pada 1 tugas:
    /// - 7 subclass polimorfik <see cref="HeroUltimateBase"/> (diciptakan lewat <see cref="HeroUltimateFactory"/>)
    /// - <see cref="UltimateVfxPool"/> untuk pooling sprite VFX &amp; angka damage komik
    /// - <see cref="UltimateHudPresenter"/> untuk bar ENERGY, tombol [F], dan Persona Cut-In Banner
    /// </summary>
    public sealed class HeroUltimateSystem
    {
        public const float MaxCharge = 100f;
        public const float PassiveChargePerSec = 0f; // Energy terisi murni dari kill zombie & hit Boss
        public const float NormalKillCharge = 15f;
        public const float EliteKillCharge = 25f;
        public const float BossHitCharge = 4f;

        private readonly UltimateVfxPool _vfxPool = new UltimateVfxPool();
        private readonly UltimateHudPresenter _hudPresenter = new UltimateHudPresenter();

        private RectTransform _worldParent;
        private UltimateVisualBank _visuals;
        private HeroUltimateBase _activeUltimate;
        private HeroUltimateContext _context;

        private int _heroIndex;
        private float _charge;
        private float _hitStopTimer;

        public float Charge => _charge;
        public float ChargeRatio => Mathf.Clamp01(_charge / MaxCharge);
        public bool IsReady => _charge >= MaxCharge && (_activeUltimate == null || !_activeUltimate.IsActive);
        public bool IsUltimateActive => _activeUltimate != null && _activeUltimate.IsActive;
        public bool IsInHitStop => _hitStopTimer > 0f;
        public IHeroUltimate CurrentUltimate => _activeUltimate;

        public void ConfigureVisuals(RectTransform worldParent, UltimateVisualBank visuals)
        {
            _worldParent = worldParent;
            _visuals = visuals;
            WeaponFactory.FireAxeProjectileSprite = visuals.FireAxe;
            WeaponFactory.KatanaSlashProjectileSprite = visuals.KatanaSlash;
            _vfxPool.Configure(worldParent);
        }

        public void BindHud(
            Button ultButton,
            Image iconImg,
            Image readyRingImg,
            Image chargeFillImg,
            TextMeshProUGUI statusTxt,
            RectTransform cutInRoot,
            Image cutInBannerImg,
            Image cutInPortraitImg,
            TextMeshProUGUI cutInSubTxt,
            TextMeshProUGUI cutInTitleTxt,
            Image energyBarFillImg = null,
            TextMeshProUGUI energyValueTxt = null,
            Image statusBorderImg = null)
        {
            _hudPresenter.BindHud(
                ultButton, iconImg, readyRingImg, chargeFillImg, statusTxt,
                cutInRoot, cutInBannerImg, cutInPortraitImg, cutInSubTxt, cutInTitleTxt,
                energyBarFillImg, energyValueTxt, statusBorderImg);
        }

        public void SetupForHero(
            int heroIndex,
            PlayerSurvivor player,
            PlayerWeaponController weaponCtrl,
            ZombieSpawner spawner,
            CombatVfxSystem vfx,
            IAudioService audio,
            float initialCharge = 0f)
        {
            ClearAll();
            _heroIndex = Mathf.Clamp(heroIndex, 0, HeroCatalog.Count - 1);
            _activeUltimate = HeroUltimateFactory.CreateForHero(_heroIndex);
            _charge = Mathf.Clamp(initialCharge, 0f, MaxCharge);
            _hitStopTimer = 0f;

            _context = new HeroUltimateContext
            {
                WorldParent = _worldParent,
                Player = player,
                WeaponCtrl = weaponCtrl,
                Spawner = spawner,
                Vfx = vfx,
                Audio = audio,
                Visuals = _visuals,
                RequestHitStop = TriggerHitStop,
                AcquireSprite = _vfxPool.AcquireSprite,
                ReleaseSprite = _vfxPool.ReleaseSprite,
                SpawnBurst = _vfxPool.SpawnBurst,
                SpawnPopup = _vfxPool.SpawnFloatingPopup
            };

            _hudPresenter.SetHeroButtonIcon(_visuals.GetHeroButtonIcon(_heroIndex));
            _hudPresenter.RefreshHud(0f, _charge, ChargeRatio, IsReady, IsUltimateActive, _activeUltimate);
        }

        public void AddCharge(float amount)
        {
            if (amount <= 0f || IsUltimateActive) return;
            _charge = Mathf.Min(MaxCharge, _charge + amount);
        }

        public void OnZombieKilled(ZombieEnemy zombie)
        {
            if (zombie == null) return;
            AddCharge((zombie.IsHeavy || zombie.IsBoss) ? EliteKillCharge : NormalKillCharge);
        }

        public void OnZombieHit(ZombieEnemy zombie)
        {
            if (zombie == null || !zombie.IsBoss) return;
            AddCharge(BossHitCharge);
        }

        /// <summary>Memicu Skill Ultimate aktif jika Energy sudah 100% READY (atau paksa saat automated test).</summary>
        public bool TryActivate(bool forceForTest = false)
        {
            if (_activeUltimate == null || _context == null || _context.Player == null || _context.Player.IsDead)
                return false;
            if (!forceForTest && !IsReady)
                return false;

            _charge = 0f;
            _activeUltimate.Activate(_context);
            _context.Audio?.PlayUltimateSfx();
            _hudPresenter.ShowCutInBanner(_heroIndex, _activeUltimate, _visuals);
            _hudPresenter.RefreshHud(0f, _charge, ChargeRatio, IsReady, IsUltimateActive, _activeUltimate);
            return true;
        }

        /// <summary>Mengembalikan faktor skala deltaTime (0.05 saat Hit-Stop agar terasa impact berat).</summary>
        public float TickHitStopAndGetSimDt(float rawDt)
        {
            if (_hitStopTimer > 0f)
            {
                _hitStopTimer = Mathf.Max(0f, _hitStopTimer - rawDt);
                return rawDt * 0.05f;
            }
            return rawDt;
        }

        public void UpdateSystem(float simDt, float unscaledDt)
        {
            if (_activeUltimate != null)
            {
                if (_activeUltimate.IsActive)
                {
                    _activeUltimate.Tick(simDt);
                }
                else if (PassiveChargePerSec > 0f && _context?.Player != null && !_context.Player.IsDead)
                {
                    AddCharge(PassiveChargePerSec * simDt);
                }
            }

            _vfxPool.Tick(simDt, unscaledDt);
            _hudPresenter.TickCutIn(unscaledDt);
            _hudPresenter.RefreshHud(unscaledDt, _charge, ChargeRatio, IsReady, IsUltimateActive, _activeUltimate);
        }

        /// <summary>Menjaga VFX aktif (perisai, pusaran, laser, angka damage) tetap tampil di atas zombie.</summary>
        public void BringActiveVfxToFront() => _vfxPool.BringActiveToFront();

        public void ClearAll()
        {
            _activeUltimate?.ForceStop();
            _vfxPool.ClearAll();
            _hitStopTimer = 0f;
            _hudPresenter.HideCutIn();
        }

        private void TriggerHitStop(float seconds)
        {
            _hitStopTimer = Mathf.Max(_hitStopTimer, Mathf.Clamp(seconds, 0.02f, 0.09f));
        }
    }
}
