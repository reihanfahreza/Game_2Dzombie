using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Class &amp; Encapsulation — Materi Minggu 3 &amp; 4 TP304]
    /// Mewakili satu proyektil peluru (peluru standar, pellet shotgun, peluru sniper piercing, atau bola api AoE).
    /// Bertanggung jawab menggerakkan posisinya setiap frame, mencatat target yang sudah ditembus, dan batas jarak tempuh.
    /// </summary>
    public sealed class BulletProjectile
    {
        private readonly RectTransform _rect;
        private float _x;
        private float _y;
        private readonly float _vx;
        private readonly float _vy;
        private readonly int _damage;
        private readonly float _maxRange; // 0 = melesat sampai keluar layar
        private readonly float _splashRadius; // > 0 untuk peluru ledakan api (INFERNO)
        private readonly Color _splashColor;
        private int _remainingHits; // 1 = peluru biasa, 3 = sniper piercing (PHANTOM)
        private float _traveled;
        private readonly float _spinDegPerSec;
        private float _currentSpinAngle;
        private HashSet<ZombieEnemy> _alreadyHit;

        public RectTransform Rect => _rect;
        public float X => _x;
        public float Y => _y;
        public float VelocityX => _vx;
        public float VelocityY => _vy;
        public int Damage => _damage;
        public float DirectionSignX => Mathf.Sign(_vx);
        public float SplashRadius => _splashRadius;
        public Color SplashColor => _splashColor;
        public bool IsPiercing => _remainingHits > 1;
        public bool HasSplash => _splashRadius > 0f;

        /// <summary>Bernilai true jika peluru sudah mencapai batas jarak maksimal atau keluar layar.</summary>
        public bool IsOutOfBoundsOrSpent =>
            _remainingHits <= 0 || (_maxRange > 0f && _traveled >= _maxRange) || _x < -120f || _x > 2040f;

        /// <summary>
        /// Membuat objek visual peluru pada kanvas gameplayWorld dan menyimpannya ke dalam entitas ini.
        /// </summary>
        public BulletProjectile(
            RectTransform worldParent,
            float startX,
            float startY,
            float vx,
            float vy,
            int damage,
            float maxRange,
            bool isPellet,
            Color tracerColor,
            int maxPierceHits = 1,
            float splashRadius = 0f,
            float customLength = 0f,
            float customThickness = 0f,
            Sprite customSprite = null,
            float spinDegreesPerSec = 0f)
        {
            _x = startX;
            _y = startY;
            _vx = vx;
            _vy = vy;
            _damage = Mathf.Max(1, damage);
            _maxRange = Mathf.Max(0f, maxRange);
            _remainingHits = Mathf.Max(1, maxPierceHits);
            _splashRadius = Mathf.Max(0f, splashRadius);
            _splashColor = tracerColor;
            _traveled = 0f;
            _spinDegPerSec = spinDegreesPerSec;
            _currentSpinAngle = Mathf.Atan2(-_vy, _vx) * Mathf.Rad2Deg;

            GameObject obj = new GameObject(customSprite != null ? "WeaponProj" : (isPellet ? "Pellet" : "Bullet"), typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(worldParent, false);

            _rect = obj.GetComponent<RectTransform>();
            _rect.anchorMin = new Vector2(0f, 1f);
            _rect.anchorMax = new Vector2(0f, 1f);
            _rect.pivot = new Vector2(0.5f, 0.5f);

            float len = customLength > 0f ? customLength : (isPellet ? 16f : 28f);
            float thk = customThickness > 0f ? customThickness : (isPellet ? 6f : 8f);
            _rect.sizeDelta = new Vector2(len, thk);
            _rect.anchoredPosition = new Vector2(_x, -_y);
            _rect.localEulerAngles = new Vector3(0f, 0f, _currentSpinAngle);
            if (customSprite != null && _vx < 0f && Mathf.Approximately(_spinDegPerSec, 0f))
            {
                _rect.localScale = new Vector3(-1f, 1f, 1f);
                _rect.localEulerAngles = Vector3.zero;
            }

            Image img = obj.GetComponent<Image>();
            if (customSprite != null)
            {
                img.sprite = customSprite;
                img.preserveAspect = true;
                img.color = Color.white;
            }
            else
            {
                img.color = tracerColor;
            }
            img.raycastTarget = false;
        }

        /// <summary>Mengecek apakah zombie ini sudah pernah ditembus oleh peluru ini (mencegah double-hit).</summary>
        public bool HasAlreadyHit(ZombieEnemy zombie)
        {
            return _alreadyHit != null && _alreadyHit.Contains(zombie);
        }

        /// <summary>Mencatat 1 tumbukan dan mengembalikan true jika peluru masih punya sisa tembusan.</summary>
        public bool RegisterHitAndCanContinue(ZombieEnemy zombie)
        {
            _remainingHits--;
            if (_remainingHits > 0)
            {
                if (_alreadyHit == null) _alreadyHit = new HashSet<ZombieEnemy>();
                _alreadyHit.Add(zombie);
                return true;
            }
            return false;
        }

        /// <summary>Fungsi untuk menggerakkan peluru maju sesuai kecepatan (vx, vy) setiap frame.</summary>
        public void Move(float deltaTime)
        {
            _x += _vx * deltaTime;
            _y += _vy * deltaTime;
            if (_maxRange > 0f)
            {
                _traveled += Mathf.Sqrt(_vx * _vx + _vy * _vy) * deltaTime;
            }
            if (_rect != null)
            {
                _rect.anchoredPosition = new Vector2(_x, -_y);
                if (!Mathf.Approximately(_spinDegPerSec, 0f))
                {
                    _currentSpinAngle -= _spinDegPerSec * Mathf.Sign(_vx) * deltaTime;
                    _rect.localEulerAngles = new Vector3(0f, 0f, _currentSpinAngle);
                }
            }
        }

        /// <summary>Menghapus GameObject peluru dari layar saat mengenai target atau habis jarak.</summary>
        public void DestroyVisual()
        {
            if (_rect != null)
            {
                Object.Destroy(_rect.gameObject);
            }
        }
    }
}
