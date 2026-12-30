using System;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Composition &amp; Single Responsibility — Materi Minggu 10 TP304]
    /// Khusus menangani aksi MENEMBAK (<see cref="FireWeapon"/>), ISI ULANG PELURU (<see cref="StartReload"/>),
    /// cooldown tembakan, jumlah peluru di magasin, dan integrasi dengan <see cref="WeaponBase"/>.
    /// </summary>
    public sealed class PlayerWeaponController
    {
        private const float ReloadDurationSeconds = 1.0f;
        private const float ShootAnimDurationSeconds = 0.25f;

        private WeaponBase _activeWeapon;
        private int _currentMag;
        private int _freeTrainingReserve;
        private float _reloadTimer;
        private float _shootCooldown;
        private float _shootAnimTimer;
        private float _overdriveTimer;
        private float _overdriveFireRateMult = 1f;
        private bool _overdriveUnlimitedAmmo;
        private bool _isTrainingMode;

        // Delegate longgar untuk mengambil & mengembalikan peluru cadangan dari inventaris
        private Func<int> _getShopReserveAmmo;
        private Func<int, int> _consumeShopReserveAmmo;
        private Action<int> _refundShopReserveAmmo;

        public WeaponBase ActiveWeapon => _activeWeapon;
        public int CurrentMag => _currentMag;
        public int MaxMag => _activeWeapon != null ? _activeWeapon.MaxMagSize : 30;
        public int BulletDamage => _activeWeapon != null ? _activeWeapon.AttackDamage : 25;
        public bool IsReloading => _reloadTimer > 0f;
        public bool IsPlayingShootAnim => _shootAnimTimer > 0f;
        public bool IsOverdriveActive => _overdriveTimer > 0f;
        public bool CanShootNow => _shootCooldown <= 0f && _reloadTimer <= 0f;
        public bool IsCompletelyOutOfAmmo => _currentMag <= 0 && _reloadTimer <= 0f && GetTotalReserveAmmo() <= 0;

        /// <summary>Event saat reload dimulai (dipakai tutorial tempur langkah reload).</summary>
        public event Action ReloadStarted;

        /// <summary>Menghubungkan controller senjata dengan sistem inventaris peluru cadangan (Loose Coupling).</summary>
        public void BindAmmoInventory(
            Func<int> getShopReserve,
            Func<int, int> consumeShopReserve,
            Action<int> refundShopReserve)
        {
            _getShopReserveAmmo = getShopReserve;
            _consumeShopReserveAmmo = consumeShopReserve;
            _refundShopReserveAmmo = refundShopReserve;
        }

        /// <summary>Memasang senjata aktif (subclass <see cref="WeaponBase"/>) beserta peluru awalnya.</summary>
        public void EquipWeapon(WeaponBase weapon, int initialMagRounds, int freeTrainingReserve, bool isTrainingMode)
        {
            _activeWeapon = weapon;
            _currentMag = Mathf.Clamp(initialMagRounds, 0, weapon.MaxMagSize);
            _freeTrainingReserve = Mathf.Max(0, freeTrainingReserve);
            _isTrainingMode = isTrainingMode;
            _reloadTimer = 0f;
            _shootCooldown = 0f;
            _shootAnimTimer = 0f;
            _overdriveTimer = 0f;
            _overdriveFireRateMult = 1f;
            _overdriveUnlimitedAmmo = false;
        }

        /// <summary>Mengaktifkan mode Overdrive (dipakai Ultimate HANK: Unlimited Ammo + 2x Fire Rate).</summary>
        public void SetOverdrive(float duration, float fireRateMultiplier, bool unlimitedAmmo)
        {
            _overdriveTimer = Mathf.Max(0f, duration);
            _overdriveFireRateMult = Mathf.Max(1f, fireRateMultiplier);
            _overdriveUnlimitedAmmo = unlimitedAmmo;
            if (unlimitedAmmo && _activeWeapon != null)
            {
                _reloadTimer = 0f;
                if (_currentMag <= 0) _currentMag = _activeWeapon.MaxMagSize;
            }
        }

        /// <summary>Menghitung total peluru cadangan (cadangan latihan + cadangan inventaris dari toko).</summary>
        public int GetTotalReserveAmmo()
        {
            int shopAmmo = _getShopReserveAmmo != null ? _getShopReserveAmmo() : 0;
            return _freeTrainingReserve + shopAmmo;
        }

        /// <summary>Menambahkan peluru gratis khusus selama sesi latihan tempur.</summary>
        public void AddTrainingReserveAmmo(int amount)
        {
            if (amount > 0) _freeTrainingReserve += amount;
        }

        /// <summary>Mengembalikan sisa peluru di dalam magasin ke inventaris saat keluar dari misi.</summary>
        public void RefundUnusedMagToInventory()
        {
            if (_isTrainingMode)
            {
                _currentMag = 0;
                return;
            }
            if (_currentMag > 0 && _refundShopReserveAmmo != null)
            {
                _refundShopReserveAmmo(_currentMag);
                _currentMag = 0;
            }
        }

        /// <summary>Mengurangi beberapa peluru di mode latihan agar tombol R langsung bisa dites pemain.</summary>
        public void EnsureReloadableForTraining()
        {
            if (_currentMag >= MaxMag)
            {
                _currentMag = Mathf.Max(1, MaxMag - Mathf.Min(5, MaxMag - 1));
            }
            _reloadTimer = 0f;
        }

        /// <summary>Memperbarui timer cooldown tembakan, animasi tembak, dan proses reload setiap frame.</summary>
        public void TickTimers(float deltaTime)
        {
            if (_reloadTimer > 0f)
            {
                _reloadTimer -= deltaTime;
                if (_reloadTimer <= 0f)
                {
                    CompleteReload();
                }
            }
            if (_shootCooldown > 0f) _shootCooldown -= deltaTime;
            if (_shootAnimTimer > 0f) _shootAnimTimer -= deltaTime;
            if (_overdriveTimer > 0f)
            {
                _overdriveTimer -= deltaTime;
                if (_overdriveTimer <= 0f)
                {
                    _overdriveTimer = 0f;
                    _overdriveFireRateMult = 1f;
                    _overdriveUnlimitedAmmo = false;
                }
            }
        }

        /// <summary>
        /// Fungsi untuk MENEMBAK senjata aktif!
        /// Mengecek peluru di magasin, memicu auto-reload atau suara dry-fire jika kosong,
        /// lalu meminta objek <see cref="WeaponBase"/> menciptakan peluru secara polimorfik
        /// (1 peluru lurus untuk pistol/rifle/SMG/LMG, atau 7 pellet menyebar untuk Shotgun!).
        /// </summary>
        public bool FireWeapon(
            PlayerSurvivor player,
            RectTransform worldParent,
            BulletSystem bulletSystem,
            CombatVfxSystem vfxSystem,
            IAudioService audioService)
        {
            if (player == null || player.IsDead || _activeWeapon == null) return false;
            if (!CanShootNow) return false;

            bool freeShot = _overdriveTimer > 0f && _overdriveUnlimitedAmmo;
            if (!freeShot && _currentMag <= 0)
            {
                if (GetTotalReserveAmmo() > 0)
                {
                    StartReload(audioService);
                }
                else
                {
                    // Peluru benar-benar habis: putar suara pelatuk kosong
                    _shootCooldown = 0.35f;
                    audioService?.PlayDryFireSfx();
                }
                return false;
            }

            if (!freeShot) _currentMag--;
            float rateDiv = _overdriveTimer > 0f ? _overdriveFireRateMult : 1f;
            _shootCooldown = _activeWeapon.FireInterval / Mathf.Max(1f, rateDiv);
            _shootAnimTimer = ShootAnimDurationSeconds;

            if (!freeShot && _currentMag <= 0 && GetTotalReserveAmmo() > 0)
            {
                StartReload(audioService);
            }

            audioService?.PlayShootSfx(_activeWeapon.GunIndex);
            vfxSystem?.TriggerScreenShake(_activeWeapon.RecoilShakeDuration, _activeWeapon.RecoilShakeIntensity);

            Vector2 muzzlePos = player.GetWorldMuzzlePosition();
            float dirX = player.FacingRight ? 1f : -1f;
            bulletSystem.SpawnFromWeapon(_activeWeapon, worldParent, muzzlePos.x, muzzlePos.y, dirX);
            return true;
        }

        /// <summary>
        /// Fungsi untuk memulai ISI ULANG PELURU (tombol R atau otomatis saat magasin habis).
        /// </summary>
        public bool StartReload(IAudioService audioService)
        {
            if (_activeWeapon == null || _currentMag >= MaxMag || _reloadTimer > 0f || GetTotalReserveAmmo() <= 0)
                return false;

            _reloadTimer = ReloadDurationSeconds;
            audioService?.PlayReloadSfx();
            ReloadStarted?.Invoke();
            return true;
        }

        /// <summary>
        /// Fungsi internal untuk memasukkan peluru dari cadangan ke magasin setelah durasi reload selesai.
        /// </summary>
        private void CompleteReload()
        {
            int needed = MaxMag - _currentMag;
            if (needed <= 0) return;

            if (_isTrainingMode)
            {
                _currentMag = MaxMag;
                return;
            }

            int loaded = _consumeShopReserveAmmo != null ? _consumeShopReserveAmmo(needed) : needed;
            _currentMag += loaded;
        }

        /// <summary>Menyiapkan senjata siap tembak seketika (digunakan oleh automated smoke test).</summary>
        public void ForceReadyForTestShot(int magRounds)
        {
            _shootCooldown = 0f;
            _reloadTimer = 0f;
            _currentMag = Mathf.Clamp(magRounds, 1, MaxMag);
        }
    }
}
