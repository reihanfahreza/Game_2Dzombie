using UnityEngine;
using UnityEngine.UI;
using Outbreak.UI;

namespace Outbreak.Core
{
    /// <summary>
    /// [OOP: Abstract Parent Class, Encapsulation &amp; Inheritance — Materi Minggu 4, 5, 7 TP304]
    /// Kelas induk abstrak untuk semua karakter hidup di medan tempur:
    /// - Diwarisi oleh <c>PlayerSurvivor</c> (karakter pemain: ALEKK, ERIKA, HANK)
    /// - Diwarisi oleh <c>ZombieEnemy</c> (semua 6 jenis zombie &amp; Mutant Boss)
    ///
    /// Menerapkan Encapsulation: data HP, posisi (X, Y), dan status hidup disimpan secara
    /// protected/private sehingga tidak bisa diubah sembarangan dari luar tanpa validasi.
    /// </summary>
    public abstract class CharacterEntity : IDamageable
    {
        // --- State karakter yang dienkapsulasi (protected agar hanya class ini & turunannya yang bisa mengatur) ---
        protected int _maxHp;
        protected float _currentHp;
        protected float _posX;
        protected float _posY;
        protected float _animTime;
        protected bool _isDead;
        protected bool _facingRight = true;

        // --- Referensi visual Unity UI (2.5D Canvas stage) ---
        protected RectTransform _bodyRect;
        protected RectTransform _shadowRect;
        protected Image _bodyImage;
        protected CharacterSpriteSet _spriteSet;

        // --- Public Read-Only Properties (Encapsulation: luar hanya bisa membaca) ---
        public int MaxHp => _maxHp;
        public float CurrentHp => _currentHp;
        public float HpRatio => _maxHp > 0 ? Mathf.Clamp01(_currentHp / _maxHp) : 0f;
        public bool IsDead => _isDead;
        public bool IsAlive => !_isDead && _currentHp > 0f;
        public float X => _posX;
        public float Y => _posY;
        public bool FacingRight => _facingRight;
        public RectTransform BodyRect => _bodyRect;
        public RectTransform ShadowRect => _shadowRect;
        public Image BodyImage => _bodyImage;
        public CharacterSpriteSet Sprites => _spriteSet;

        /// <summary>
        /// Konstruktor dasar untuk menginisialisasi HP, posisi awal, dan komponen visual karakter.
        /// Dipanggil oleh subclass menggunakan keyword <c>base(...)</c>.
        /// </summary>
        protected CharacterEntity(int maxHp, float startX, float startY)
        {
            _maxHp = Mathf.Max(1, maxHp);
            _currentHp = _maxHp;
            _posX = startX;
            _posY = startY;
            _isDead = false;
            _animTime = 0f;
        }

        /// <summary>
        /// Fungsi untuk menerima damage standar (implementasi kontrak IDamageable).
        /// Memvalidasi nilai damage agar selalu positif dan mencegah HP turun di bawah 0.
        /// </summary>
        public virtual void TakeDamage(int damage)
        {
            if (_isDead || damage <= 0) return;

            _currentHp = Mathf.Max(0f, _currentHp - damage);
            OnDamaged(damage);

            if (_currentHp <= 0f && !_isDead)
            {
                MarkAsDead();
            }
        }

        /// <summary>
        /// [OOP: Polymorphism — Method Overloading]
        /// Versi overload dari TakeDamage yang juga menerima arah dorongan (knockback).
        /// </summary>
        public virtual void TakeDamage(int damage, float knockbackDirectionX)
        {
            TakeDamage(damage);
        }

        /// <summary>
        /// Fungsi untuk memulihkan HP (validasi agar tidak melebihi MaxHp).
        /// </summary>
        public virtual void Heal(float amount)
        {
            if (_isDead || amount <= 0f) return;
            _currentHp = Mathf.Min(_maxHp, _currentHp + amount);
        }

        /// <summary>
        /// Memperbarui posisi karakter di koordinat jalan 2.5D dan menyinkronkan posisi visualnya.
        /// </summary>
        public virtual void SetPosition(float x, float y)
        {
            _posX = x;
            _posY = y;
            SyncVisualPosition();
        }

        /// <summary>
        /// Mengatur arah hadap karakter (true = hadap kanan, false = hadap kiri).
        /// </summary>
        public virtual void SetFacingRight(bool right)
        {
            _facingRight = right;
        }

        /// <summary>
        /// Menandai karakter telah mati dan memanggil hook virtual OnDeath() untuk perilaku spesifik turunan.
        /// </summary>
        protected void MarkAsDead()
        {
            if (_isDead) return;
            _isDead = true;
            OnDeath();
        }

        /// <summary>
        /// [OOP: Polymorphism — Virtual Hook]
        /// Dipanggil setiap kali karakter menerima damage; subclass bisa meng-override (misal Boss Enrage).
        /// </summary>
        protected virtual void OnDamaged(int damage) { }

        /// <summary>
        /// [OOP: Polymorphism — Virtual Hook]
        /// Dipanggil sekali saat karakter mati; subclass bisa meng-override (misal ToxicZombie meledak racun).
        /// </summary>
        protected virtual void OnDeath() { }

        /// <summary>
        /// [OOP: Abstraction — Abstract Method]
        /// Wajib diimplementasikan oleh setiap subclass untuk menyinkronkan posisi RectTransform &amp; bayangan di layar.
        /// </summary>
        public abstract void SyncVisualPosition();
    }
}
