using System;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Inheritance &amp; Encapsulation — Subclass dari CharacterEntity (Materi Minggu 4 &amp; 5 TP304)]
    /// Mewakili karakter pemain (Hero Survivor: ALEKK, ERIKA, atau HANK) di medan tempur 2.5D.
    /// Mengelola darah (HP), invulnerability (kebal sementara setelah revive), tata letak frame &amp; posisi moncong senjata,
    /// serta pemutaran animasi idle / lari / menembak / mati.
    /// </summary>
    public sealed class PlayerSurvivor : CharacterEntity
    {
        public static readonly Vector2 DefaultMuzzleOffset = new Vector2(95f, -22f);

        private HeroProfile _profile;
        private int _heroLevel = HeroUpgradeRules.MinLevel;
        private float _moveSpeedScale = 1f;
        private float _damageScale = 1f;
        private float _invulnerableTimer;
        private float _damageReduction; // 0..0.8 (dipakai HANK Iron Juggernaut Hex Shield = 0.60f)
        private Sprite _ultimatePoseOverride;
        private bool _isTrainingSafeMode;
        private Vector2 _muzzleOffset = DefaultMuzzleOffset;
        private Vector2 _baseSceneSize;
        private bool _baseSceneSizeKnown;

        public HeroProfile Profile => _profile;
        public int HeroLevel => _heroLevel;
        public float MoveSpeedScale => _moveSpeedScale;
        public float DamageScale => _damageScale;
        public float InvulnerableTimer => _invulnerableTimer;
        public bool IsInvulnerable => _invulnerableTimer > 0f;
        public float DamageReduction => _damageReduction;
        public Vector2 MuzzleOffset => _muzzleOffset;

        /// <summary>Event ketika player menerima serangan damage (untuk SFX kesakitan, getaran layar, &amp; cek kalah/revive).</summary>
        public event Action<int> HurtTaken;

        public PlayerSurvivor() : base(maxHp: 100, startX: 520f, startY: 815f)
        {
            _profile = HeroCatalog.Get(0);
        }

        /// <summary>Menghubungkan referensi RectTransform &amp; Image Hero dari scene Unity.</summary>
        public void BindSceneVisuals(RectTransform heroRect, Image heroImage, RectTransform shadowRect)
        {
            _bodyRect = heroRect;
            _bodyImage = heroImage;
            _shadowRect = shadowRect;
            if (_bodyRect != null && !_baseSceneSizeKnown)
            {
                _baseSceneSize = _bodyRect.sizeDelta;
                _baseSceneSizeKnown = true;
            }
        }

        /// <summary>
        /// Menyiapkan status awal karakter Hero untuk memulai misi atau sesi latihan tempur.
        /// </summary>
        public void ConfigureForRun(
            HeroProfile profile,
            CharacterSpriteSet activeSprites,
            CharacterSpriteSet referenceAlekkSprites,
            float startX,
            float startY,
            bool isTrainingSafeMode,
            int heroLevel = 1)
        {
            _profile = profile ?? HeroCatalog.Get(0);
            _heroLevel = HeroUpgradeRules.ClampLevel(heroLevel);
            _spriteSet = activeSprites ?? referenceAlekkSprites;
            _maxHp = _profile.GetUpgradedMaxHp(_heroLevel);
            _currentHp = _maxHp;
            _moveSpeedScale = _profile.SpeedScale;
            _damageScale = _profile.GetUpgradedDamageScale(_heroLevel);
            _isTrainingSafeMode = isTrainingSafeMode;

            _posX = startX;
            _posY = startY;
            _facingRight = true;
            _isDead = false;
            _invulnerableTimer = 0f;
            _damageReduction = 0f;
            _ultimatePoseOverride = null;
            _animTime = 0f;

            ApplyFrameLayout(referenceAlekkSprites);

            if (_bodyImage != null)
            {
                _bodyImage.color = Color.white;
                if (_spriteSet != null && _spriteSet.HasValidFrames)
                {
                    _bodyImage.sprite = _spriteSet.idle[0];
                }
            }

            SyncVisualPosition();
        }

        /// <summary>Menghitung lebar RectTransform Hero secara proporsional sesuai aspek frame senjata.</summary>
        public static float ComputeHeroRectWidth(float baseWidth, Sprite reference, Sprite frame)
        {
            if (reference == null || frame == null || reference.rect.width <= 0f || frame.rect.height <= 0f)
                return baseWidth;
            return baseWidth * (frame.rect.width / frame.rect.height) / (reference.rect.width / reference.rect.height);
        }

        /// <summary>
        /// Menyesuaikan ukuran RectTransform Hero dan menghitung koordinat titik moncong senjata (muzzle)
        /// tempat peluru keluar agar presisi untuk setiap kombinasi Hero + Senjata.
        /// </summary>
        private void ApplyFrameLayout(CharacterSpriteSet referenceAlekkSprites)
        {
            _muzzleOffset = DefaultMuzzleOffset;
            if (_bodyRect == null) return;
            if (!_baseSceneSizeKnown)
            {
                _baseSceneSize = _bodyRect.sizeDelta;
                _baseSceneSizeKnown = true;
            }

            Sprite refSp = referenceAlekkSprites != null && referenceAlekkSprites.HasValidFrames
                ? referenceAlekkSprites.idle[0] : null;
            Sprite curSp = _spriteSet != null && _spriteSet.HasValidFrames
                ? _spriteSet.idle[0] : null;

            Vector2 size = new Vector2(ComputeHeroRectWidth(_baseSceneSize.x, refSp, curSp), _baseSceneSize.y);
            _bodyRect.sizeDelta = size;

            if (curSp != null && _spriteSet.muzzle != Vector2.zero)
            {
                float sx = size.x / curSp.rect.width;
                float sy = size.y / curSp.rect.height;
                _muzzleOffset = new Vector2(
                    (_spriteSet.muzzle.x - curSp.rect.width * 0.5f) * sx,
                    -12f + (_spriteSet.muzzle.y - curSp.rect.height * 0.5f) * sy);
            }
        }

        /// <summary>Menghitung koordinat dunia (X, Y) titik moncong senjata saat ini untuk menembakkan peluru.</summary>
        public Vector2 GetWorldMuzzlePosition()
        {
            float dir = _facingRight ? 1f : -1f;
            return new Vector2(_posX + dir * _muzzleOffset.x, _posY + _muzzleOffset.y);
        }

        /// <summary>
        /// [OOP: Polymorphism — Override TakeDamage dari CharacterEntity]
        /// Mengurangi darah player dengan mempertimbangkan status kebal (invulnerable) dan mode latihan aman.
        /// </summary>
        public override void TakeDamage(int damage)
        {
            if (_isDead || damage <= 0 || _invulnerableTimer > 0f) return;

            int finalDmg = _damageReduction > 0f
                ? Mathf.Max(1, Mathf.RoundToInt(damage * (1f - _damageReduction)))
                : damage;

            if (_isTrainingSafeMode)
            {
                // Di mode latihan, HP tidak pernah turun di bawah 25 agar pemain baru tidak mati
                _currentHp = Mathf.Max(25f, _currentHp - finalDmg);
                HurtTaken?.Invoke(finalDmg);
                return;
            }

            _currentHp = Mathf.Max(0f, _currentHp - finalDmg);
            HurtTaken?.Invoke(finalDmg);
        }

        /// <summary>Memasang pengurangan damage sementara (misal HANK Iron Juggernaut Shield -60%).</summary>
        public void SetDamageReduction(float reduction01)
        {
            _damageReduction = Mathf.Clamp(reduction01, 0f, 0.85f);
        }

        /// <summary>Mengganti sementara pose sprite Hero di arena menjadi Pose Khusus Ultimate.</summary>
        public void SetUltimatePoseOverride(Sprite poseSprite)
        {
            _ultimatePoseOverride = poseSprite;
            if (_bodyImage != null && _ultimatePoseOverride != null)
            {
                _bodyImage.sprite = _ultimatePoseOverride;
                _bodyImage.preserveAspect = true;
            }
        }

        /// <summary>Memindahkan posisi Hero secara aman di batas arena (dipakai Dash Erika &amp; Recoil Luna).</summary>
        public void SetPositionClamped(float x, float y)
        {
            _posX = Mathf.Clamp(x, 85f, 1835f);
            _posY = Mathf.Clamp(y, 695f, 935f);
            SyncVisualPosition();
        }

        /// <summary>Menurunkan HP perlahan akibat kabut beracun (Misi 4 Toxic Fog — VEX kebal 65%!).</summary>
        public void ApplyToxicFogDrain(float deltaTime)
        {
            if (_isDead) return;
            float resist = _profile != null ? _profile.ToxicFogResistance : 0f;
            float drain = deltaTime * 0.8f * (1f - resist);
            _currentHp = Mathf.Max(1f, _currentHp - drain);
        }

        /// <summary>Menyetel HP sementara ke 60% pada langkah latihan menggunakan Medkit [E].</summary>
        public void SetHpForHealTraining()
        {
            _currentHp = Mathf.Max(25f, Mathf.Round(_maxHp * 0.60f));
        }

        /// <summary>Memastikan HP berkurang sedikit sebelum latihan Medkit jika HP masih penuh.</summary>
        public void PrepareHpIfFullForTrainingHeal(int healAmount)
        {
            if (_currentHp >= _maxHp)
            {
                _currentHp = Mathf.Max(25f, _maxHp - healAmount);
            }
        }

        /// <summary>Memulihkan HP penuh dan memberi status kebal sementara saat memakai Revive.</summary>
        public void ReviveWithFullHp(float invulnerableSeconds)
        {
            _isDead = false;
            _currentHp = _maxHp;
            _invulnerableTimer = invulnerableSeconds;
        }

        /// <summary>Mengatur timer kebal (dipakai juga oleh automated smoke test).</summary>
        public void SetInvulnerableTimer(float seconds)
        {
            _invulnerableTimer = Mathf.Max(0f, seconds);
        }

        /// <summary>Menandai Hero gugur dan mereset waktu animasi kematian.</summary>
        public void ForceDie()
        {
            _animTime = 0f;
            MarkAsDead();
        }

        /// <summary>Memperbarui efek berkedip kuning saat player dalam status kebal sementara.</summary>
        public void TickInvulnerability(float deltaTime)
        {
            if (_invulnerableTimer > 0f)
            {
                _invulnerableTimer -= deltaTime;
                if (_bodyImage != null)
                {
                    bool flash = Mathf.FloorToInt(_invulnerableTimer * 14f) % 2 == 0;
                    _bodyImage.color = flash ? new Color(1f, 0.92f, 0.35f, 1f) : Color.white;
                }
            }
            else if (_bodyImage != null)
            {
                _bodyImage.color = Color.white;
            }
        }

        /// <summary>Memutar animasi sprite Hero (mati, menembak, berlari, atau diam/idle).</summary>
        public void UpdateAnimation(float deltaTime, bool isMoving, bool isShooting)
        {
            _animTime += deltaTime;
            if (_bodyImage == null || _spriteSet == null) return;

            if (_isDead)
            {
                Sprite[] deathSeq = _spriteSet.death;
                if (deathSeq != null && deathSeq.Length > 0)
                {
                    int idx = Mathf.Min(deathSeq.Length - 1, Mathf.FloorToInt(_animTime * 8f));
                    _bodyImage.sprite = deathSeq[idx];
                }
                return;
            }

            if (_ultimatePoseOverride != null)
            {
                _bodyImage.sprite = _ultimatePoseOverride;
                _bodyImage.preserveAspect = true;
                return;
            }

            Sprite[] seq;
            float fps;
            if (isShooting && _spriteSet.shootOrAttack != null && _spriteSet.shootOrAttack.Length > 0)
            {
                seq = _spriteSet.shootOrAttack;
                fps = 16f;
            }
            else if (isMoving && _spriteSet.run != null && _spriteSet.run.Length > 0)
            {
                seq = _spriteSet.run;
                // Kecepatan animasi kaki mengikuti SPD masing-masing Hero (ALEKK 12, ERIKA ~14.3, HANK ~9.2 fps)
                fps = 12f * _moveSpeedScale;
            }
            else
            {
                seq = _spriteSet.idle;
                fps = 7f;
            }

            if (seq != null && seq.Length > 0)
            {
                int frame = Mathf.FloorToInt(_animTime * fps) % seq.Length;
                _bodyImage.sprite = seq[frame];
            }
        }

        /// <summary>Menyinkronkan posisi, arah hadap, dan bayangan Hero di kanvas 2.5D.</summary>
        public override void SyncVisualPosition()
        {
            if (_bodyRect != null)
            {
                _bodyRect.anchoredPosition = new Vector2(_posX, -(_posY - 12f));
                _bodyRect.localScale = new Vector3(_facingRight ? 1f : -1f, 1f, 1f);
            }
            if (_shadowRect != null)
            {
                _shadowRect.anchoredPosition = new Vector2(_posX, -(_posY + 95f));
            }
        }
    }
}
