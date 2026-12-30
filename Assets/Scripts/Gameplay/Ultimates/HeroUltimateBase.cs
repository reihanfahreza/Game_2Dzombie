using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// Konteks runtime yang disuntikkan oleh <see cref="HeroUltimateSystem"/> ke setiap subclass Ultimate
    /// agar logika jurus terisolasi rapi (Loose Coupling) tanpa ketergantungan langsung ke UI Manager.
    /// </summary>
    public sealed class HeroUltimateContext
    {
        public RectTransform WorldParent;
        public PlayerSurvivor Player;
        public PlayerWeaponController WeaponCtrl;
        public ZombieSpawner Spawner;
        public CombatVfxSystem Vfx;
        public IAudioService Audio;
        public UltimateVisualBank Visuals;
        public Action<float> RequestHitStop;
        public Func<Sprite, Vector2, Vector2, Color, Image> AcquireSprite;
        public Action<Image> ReleaseSprite;
        public Action<Sprite, Vector2, Vector2, float, float, float, Color> SpawnBurst;
        public Action<float, float, string, Color> SpawnPopup;
    }

    /// <summary>
    /// [OOP: Abstract Parent Class, Inheritance &amp; Polymorphism — Materi Minggu 5, 6, 7 TP304]
    /// Kelas induk abstrak untuk seluruh 7 Skill Ultimate Hero OUTBREAK.
    /// Mengelola siklus hidup aktivasi, durasi, pembersihan pooled sprite otomatis,
    /// serta helper damage &amp; visual agar setiap subclass cukup fokus pada keunikan jurusnya masing-masing.
    /// </summary>
    public abstract class HeroUltimateBase : IHeroUltimate
    {
        protected HeroUltimateContext _ctx;
        protected bool _isActive;
        protected float _elapsed;
        protected float _facingDir = 1f;
        protected float _originX;
        protected float _originY;

        private readonly List<Image> _ownedSprites = new List<Image>();

        public abstract int HeroIndex { get; }
        public abstract string UltimateName { get; }
        public abstract string ShortDescription { get; }
        public abstract Color ThemeColor { get; }
        public abstract float DurationSeconds { get; }

        public bool IsActive => _isActive;
        public float ElapsedSeconds => _elapsed;

        /// <summary>Mengaktifkan Skill Ultimate pada frame saat tombol [F] ditekan.</summary>
        public void Activate(HeroUltimateContext context)
        {
            if (context == null || context.Player == null) return;
            ForceStop();

            _ctx = context;
            _isActive = true;
            _elapsed = 0f;
            _facingDir = context.Player.FacingRight ? 1f : -1f;
            _originX = context.Player.X;
            _originY = context.Player.Y;

            // Tampilkan Pose Khusus Ultimate Hero di medan tempur!
            Sprite pose = context.Visuals.GetHeroPose(HeroIndex);
            if (pose != null) context.Player.SetUltimatePoseOverride(pose);

            OnActivate();
        }

        /// <summary>Memperbarui animasi &amp; efek damage Ultimate setiap frame gameplay.</summary>
        public void Tick(float deltaTime)
        {
            if (!_isActive || _ctx == null) return;
            _elapsed += deltaTime;
            OnTick(deltaTime);

            if (_elapsed >= DurationSeconds)
            {
                ForceStop();
            }
        }

        /// <summary>Menghentikan Ultimate secara bersih &amp; mengembalikan semua pooled VFX ke ObjectPool.</summary>
        public void ForceStop()
        {
            if (!_isActive && _ownedSprites.Count == 0) return;
            if (_isActive)
            {
                OnComplete();
                if (_ctx != null && _ctx.Player != null)
                {
                    _ctx.Player.SetUltimatePoseOverride(null);
                }
            }
            _isActive = false;

            if (_ctx != null && _ctx.ReleaseSprite != null)
            {
                for (int i = 0; i < _ownedSprites.Count; i++)
                {
                    if (_ownedSprites[i] != null) _ctx.ReleaseSprite(_ownedSprites[i]);
                }
            }
            _ownedSprites.Clear();
        }

        protected abstract void OnActivate();
        protected abstract void OnTick(float deltaTime);
        protected virtual void OnComplete() { }

        protected int ScaledDamage(int baseDamage)
        {
            float scale = _ctx != null && _ctx.Player != null ? _ctx.Player.DamageScale : 1f;
            return Mathf.Max(1, Mathf.RoundToInt(baseDamage * Mathf.Max(0.75f, scale)));
        }

        protected Image TrackSprite(Sprite sprite, float x, float y, float w, float h, Color color)
        {
            if (_ctx == null || _ctx.AcquireSprite == null || sprite == null) return null;
            Image img = _ctx.AcquireSprite(sprite, new Vector2(x, y), new Vector2(w, h), color);
            if (img != null) _ownedSprites.Add(img);
            return img;
        }

        protected static void PlaceSprite(Image img, float x, float y, float w, float h, float rotDeg, float alpha = 1f, float scaleX = 1f)
        {
            if (img == null) return;
            RectTransform rt = img.rectTransform;
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
            rt.localEulerAngles = new Vector3(0f, 0f, rotDeg);
            rt.localScale = new Vector3(scaleX, 1f, 1f);
            Color c = img.color;
            c.a = Mathf.Clamp01(alpha);
            img.color = c;
        }

        protected void SpawnImpactBurst(float x, float y, float size = 148f)
        {
            if (_ctx?.SpawnBurst != null && _ctx.Visuals.KineticHit != null)
            {
                _ctx.SpawnBurst(_ctx.Visuals.KineticHit, new Vector2(x, y), new Vector2(size, size), 0.30f, 0.72f, 1.25f, Color.white);
            }
        }
    }
}
