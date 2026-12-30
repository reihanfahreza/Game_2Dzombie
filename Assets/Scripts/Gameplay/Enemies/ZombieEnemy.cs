using System;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Abstract Subclass, Inheritance, Polymorphism &amp; Interface — Materi Minggu 5, 6, 7 TP304]
    /// Kelas induk abstrak untuk seluruh 6 jenis musuh zombie:
    /// - Mewarisi <see cref="CharacterEntity"/> (HP, posisi 2.5D, IDamageable)
    /// - Mengimplementasikan <see cref="IAttacker"/> (kemampuan menyerang player)
    /// - Diwarisi oleh: WalkerZombie, RunnerZombie, HeavyZombie, RiotZombie, ToxicZombie, dan MutantBossZombie.
    /// </summary>
    public abstract class ZombieEnemy : CharacterEntity, IAttacker
    {
        public const float MinWalkY = 695f;
        public const float MaxWalkY = 935f;
        private const float OverheadBarWidth = 112f;
        private const float OverheadBarHeight = 22.4f;

        protected float _moveSpeed;
        protected int _attackDamage;
        protected float _knockbackPx;
        protected bool _defaultFacesRight;
        protected float _hurtTimer;
        protected float _slowTimer;
        protected float _slowFactor = 1f;
        protected float _attackTimer;
        protected float _attackCooldown;
        protected float _deathTimer;
        protected Image _hpBarImage;
        protected Sprite[] _hpBarSprites;

        // --- Properties Publik (Encapsulation) ---
        public abstract ZombieKind Kind { get; }
        public virtual bool IsHeavy => false;
        public virtual bool IsBoss => false;
        public virtual bool IsEnraged => false;
        public virtual float HurtDuration => 0.16f;
        public virtual float HitRadiusX => IsHeavy ? 62f : 52f;
        public virtual float HitRadiusY => 68f;
        public virtual float AttackRangeX => 72f;
        public virtual float AttackRangeY => 48f;
        public virtual float MoveAnimationFps => IsHeavy ? 8f : 9f;
        public virtual bool ShouldUseRunAnimation => _moveSpeed > 155f;

        public int AttackDamage => _attackDamage;
        public float MoveSpeed => _moveSpeed;
        public bool ReadyToRemove => _isDead && _deathTimer >= 1.2f;

        /// <summary>Event saat zombie mati (dipakai controller untuk skor kill, SFX, dan ledakan racun).</summary>
        public event Action<ZombieEnemy> Died;

        /// <summary>Event saat zombie menggigit/menyerang player.</summary>
        public event Action<ZombieEnemy> AttackedPlayer;

        protected ZombieEnemy(
            int maxHp,
            float moveSpeed,
            int attackDamage,
            float knockbackPx,
            bool defaultFacesRight,
            float spawnX,
            float spawnY)
            : base(maxHp, spawnX, spawnY)
        {
            _moveSpeed = moveSpeed;
            _attackDamage = attackDamage;
            _knockbackPx = knockbackPx;
            _defaultFacesRight = defaultFacesRight;
            _animTime = UnityEngine.Random.Range(0f, 2f);
        }

        /// <summary>
        /// Membuat tampilan visual zombie (body, bayangan, dan HP bar di atas kepala) di dalam kanvas gameplay.
        /// </summary>
        public void AttachVisuals(
            RectTransform worldParent,
            CharacterSpriteSet sprites,
            Sprite shadowSprite,
            Sprite[] hpBarSprites,
            string goName,
            float width,
            float height,
            float scale,
            bool applyFallbackBossTint = false)
        {
            _spriteSet = sprites;
            _hpBarSprites = hpBarSprites;

            // Bayangan di bawah kaki zombie
            GameObject shObj = new GameObject("ZombieShadow", typeof(RectTransform), typeof(Image));
            shObj.transform.SetParent(worldParent, false);
            _shadowRect = shObj.GetComponent<RectTransform>();
            _shadowRect.anchorMin = new Vector2(0f, 1f);
            _shadowRect.anchorMax = new Vector2(0f, 1f);
            _shadowRect.pivot = new Vector2(0.5f, 0.5f);
            _shadowRect.sizeDelta = new Vector2(width * 0.62f, 26f * scale);
            Image shImg = shObj.GetComponent<Image>();
            shImg.sprite = shadowSprite;
            shImg.color = new Color(0f, 0f, 0f, 0.45f);
            shImg.raycastTarget = false;

            // Badan sprite zombie
            GameObject zObj = new GameObject(goName, typeof(RectTransform), typeof(Image));
            zObj.transform.SetParent(worldParent, false);
            _bodyRect = zObj.GetComponent<RectTransform>();
            _bodyRect.anchorMin = new Vector2(0f, 1f);
            _bodyRect.anchorMax = new Vector2(0f, 1f);
            _bodyRect.pivot = new Vector2(0.5f, 0.5f);
            _bodyRect.sizeDelta = new Vector2(width, height);

            _bodyImage = zObj.GetComponent<Image>();
            if (sprites != null && sprites.walk != null && sprites.walk.Length > 0)
            {
                _bodyImage.sprite = sprites.walk[0];
            }
            if (applyFallbackBossTint)
            {
                _bodyImage.color = new Color(1f, 0.65f, 0.65f, 1f);
            }
            _bodyImage.raycastTarget = false;

            // HP bar 8 segmen di atas kepala (Boss memakai bar besar di atas HUD)
            if (!IsBoss)
            {
                GameObject hpBarObj = new GameObject("HpBar", typeof(RectTransform), typeof(Image));
                hpBarObj.transform.SetParent(_bodyRect, false);
                RectTransform hpBarRt = hpBarObj.GetComponent<RectTransform>();
                hpBarRt.anchorMin = new Vector2(0.5f, 1f);
                hpBarRt.anchorMax = new Vector2(0.5f, 1f);
                hpBarRt.pivot = new Vector2(0.5f, 0.5f);
                hpBarRt.sizeDelta = new Vector2(OverheadBarWidth, OverheadBarHeight);
                hpBarRt.anchoredPosition = new Vector2(0f, -10f);
                _hpBarImage = hpBarObj.GetComponent<Image>();
                _hpBarImage.sprite = PickHpBarSprite(1f);
                _hpBarImage.raycastTarget = false;
            }

            SyncVisualPosition();
        }

        /// <summary>Menyesuaikan stats khusus target latihan tempur agar aman untuk pemain baru.</summary>
        public void ConfigureAsTrainingTarget(float x, float y)
        {
            _posX = x;
            _posY = y;
            _moveSpeed = 62f;
            _maxHp = 45;
            _currentHp = 45f;
            _attackDamage = 3;
            SyncVisualPosition();
        }

        /// <summary>Mengecek apakah posisi peluru mengenai hitbox tubuh zombie ini.</summary>
        public bool ContainsBulletPoint(float bulletX, float bulletY)
        {
            if (_isDead) return false;
            return Mathf.Abs(bulletX - _posX) <= HitRadiusX
                && Mathf.Abs(bulletY - (_posY - 22f)) <= HitRadiusY;
        }

        /// <summary>
        /// [OOP: Polymorphism — Method Overriding]
        /// Menerima damage peluru beserta arah dorongan (knockback) dan memperbarui HP bar zombie.
        /// </summary>
        public override void TakeDamage(int damage, float knockbackDirectionX)
        {
            if (_isDead || damage <= 0) return;

            _hurtTimer = HurtDuration;
            _posX += knockbackDirectionX * _knockbackPx;
            base.TakeDamage(damage);

            if (_hpBarImage != null && !_isDead)
            {
                _hpBarImage.sprite = PickHpBarSprite(HpRatio);
            }
        }

        /// <summary>Mendorong zombie menjauh &amp; memberi STUN sementara (dipakai ReviveItem &amp; REX Breach Shockwave).</summary>
        public void PushBack(float deltaX, float stunDuration)
        {
            if (_isDead) return;
            _posX = Mathf.Clamp(_posX + deltaX, 90f, 1890f);
            _hurtTimer = Mathf.Max(_hurtTimer, stunDuration);
            SyncVisualPosition();
        }

        /// <summary>Memperlambat gerak zombie sementara (dipakai VEX Bio-Purge Nova -50% slow).</summary>
        public void ApplySlow(float speedMultiplier, float duration)
        {
            if (_isDead) return;
            _slowFactor = Mathf.Clamp(speedMultiplier, 0.25f, 1f);
            _slowTimer = Mathf.Max(_slowTimer, duration);
        }

        /// <summary>
        /// Implementasi kontrak <see cref="IAttacker"/>: melancarkan serangan cakaran/gigitan ke target player.
        /// </summary>
        public virtual void Attack(IDamageable target)
        {
            if (target == null || !target.IsAlive) return;
            target.TakeDamage(_attackDamage);
            AttackedPlayer?.Invoke(this);
        }

        /// <summary>
        /// Fungsi update AI zombie setiap frame: mengejar player dalam 2.5D, menyerang saat dekat,
        /// memainkan animasi terluka, atau animasi mati lalu memudar.
        /// </summary>
        public virtual void TickBehavior(float deltaTime, PlayerSurvivor targetPlayer)
        {
            _animTime += deltaTime;

            if (_isDead)
            {
                UpdateDeathAnimation(deltaTime);
                return;
            }

            float targetX = targetPlayer.X;
            float targetY = targetPlayer.Y;
            float dx = targetX - _posX;
            float dy = targetY - _posY;
            float distX = Mathf.Abs(dx);
            float distY = Mathf.Abs(dy);
            bool moveRight = dx >= 0f;

            if (_attackCooldown > 0f) _attackCooldown -= deltaTime;
            if (_slowTimer > 0f)
            {
                _slowTimer -= deltaTime;
                if (_slowTimer <= 0f) _slowFactor = 1f;
            }

            if (_hurtTimer > 0f)
            {
                _hurtTimer -= deltaTime;
                PlayFrameSequence(_spriteSet != null ? _spriteSet.hurt : null, _animTime, 10f);
            }
            else if (distX <= AttackRangeX && distY <= AttackRangeY && targetPlayer.IsAlive)
            {
                // Dalam jarak serang: mainkan animasi serang & berikan damage saat cooldown habis
                _attackTimer += deltaTime;
                PlayFrameSequence(_spriteSet != null ? _spriteSet.shootOrAttack : null, _attackTimer, 10f);

                if (_attackCooldown <= 0f)
                {
                    _attackCooldown = 0.85f;
                    Attack(targetPlayer);
                }
            }
            else
            {
                // Mengejar player secara 2.5D (X dan Y di atas jalan)
                MoveTowardTarget(deltaTime, dx, dy);
                UpdateMovementAnimation();
            }

            UpdateVisualTint();
            ApplyFacingFlip(moveRight);
            SyncVisualPosition();
        }

        /// <summary>Fungsi gerak zombie mengejar player di arena 2.5D.</summary>
        protected virtual void MoveTowardTarget(float deltaTime, float dx, float dy)
        {
            Vector2 moveDir = new Vector2(dx, dy * 1.35f);
            if (moveDir.sqrMagnitude > 0.001f) moveDir.Normalize();

            float effSpeed = _moveSpeed * (_slowTimer > 0f ? _slowFactor : 1f);
            _posX += moveDir.x * effSpeed * deltaTime;
            _posY = Mathf.Clamp(_posY + moveDir.y * (effSpeed * 0.65f) * deltaTime, MinWalkY, MaxWalkY);
        }

        /// <summary>Memilih animasi lari atau jalan sesuai sifat masing-masing jenis zombie.</summary>
        protected virtual void UpdateMovementAnimation()
        {
            if (_spriteSet == null) return;
            bool useRun = ShouldUseRunAnimation && _spriteSet.run != null && _spriteSet.run.Length > 0;
            Sprite[] seq = useRun ? _spriteSet.run : _spriteSet.walk;
            PlayFrameSequence(seq, _animTime, MoveAnimationFps);
        }

        /// <summary>Hook virtual untuk efek warna khusus (misal MutantBoss berkedip saat Enraged).</summary>
        protected virtual void UpdateVisualTint() { }

        protected override void OnDeath()
        {
            _deathTimer = 0f;
            if (_hpBarImage != null) _hpBarImage.gameObject.SetActive(false);
            Died?.Invoke(this);
        }

        private void UpdateDeathAnimation(float deltaTime)
        {
            _deathTimer += deltaTime;
            if (_spriteSet != null && _spriteSet.death != null && _spriteSet.death.Length > 0 && _bodyImage != null)
            {
                int idx = Mathf.Min(_spriteSet.death.Length - 1, Mathf.FloorToInt(_deathTimer * 8f));
                _bodyImage.sprite = _spriteSet.death[idx];
            }
            if (_deathTimer > 0.7f && _bodyImage != null)
            {
                float alpha = Mathf.Clamp01(1f - (_deathTimer - 0.7f) / 0.5f);
                _bodyImage.color = new Color(1f, 1f, 1f, alpha);
            }
        }

        private void PlayFrameSequence(Sprite[] seq, float time, float fps)
        {
            if (_bodyImage == null || seq == null || seq.Length == 0) return;
            int idx = Mathf.FloorToInt(time * fps) % seq.Length;
            _bodyImage.sprite = seq[idx];
        }

        private void ApplyFacingFlip(bool moveRight)
        {
            if (_bodyRect == null) return;
            float scaleX = (moveRight == _defaultFacesRight) ? 1f : -1f;
            _bodyRect.localScale = new Vector3(scaleX, 1f, 1f);
            if (_hpBarImage != null)
            {
                _hpBarImage.rectTransform.localScale = new Vector3(scaleX, 1f, 1f);
            }
        }

        private Sprite PickHpBarSprite(float ratio)
        {
            if (_hpBarSprites == null || _hpBarSprites.Length == 0) return null;
            int full = _hpBarSprites.Length - 1;
            return _hpBarSprites[Mathf.Clamp(Mathf.CeilToInt(ratio * full), 0, full)];
        }

        /// <summary>Menyinkronkan posisi RectTransform badan &amp; bayangan zombie pada layar 2.5D.</summary>
        public override void SyncVisualPosition()
        {
            if (_bodyRect != null)
            {
                _bodyRect.anchoredPosition = new Vector2(_posX, -(_posY - 10f));
            }
            if (_shadowRect != null)
            {
                _shadowRect.anchoredPosition = new Vector2(_posX, -(_posY + 92f));
            }
        }

        /// <summary>Menghapus seluruh objek visual zombie (body &amp; bayangan) dari kanvas.</summary>
        public void DestroyVisuals()
        {
            if (_bodyRect != null) UnityEngine.Object.Destroy(_bodyRect.gameObject);
            if (_shadowRect != null) UnityEngine.Object.Destroy(_shadowRect.gameObject);
        }
    }
}
