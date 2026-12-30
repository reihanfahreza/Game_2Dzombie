using System;
using System.Collections.Generic;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Aggregation — Materi Minggu 10 TP304]
    /// Mengelola seluruh daftar proyektil peluru (<see cref="BulletProjectile"/>) yang sedang terbang di arena:
    /// menciptakan peluru dari senjata aktif, menggerakkan tiap peluru, mendeteksi tumbukan dengan zombie
    /// (termasuk peluru tembus 3x milik <see cref="PhantomSniper"/> dan ledakan api AoE milik <see cref="InfernoLauncher"/>!),
    /// lalu menghapus peluru yang habis atau keluar layar.
    /// </summary>
    public sealed class BulletSystem
    {
        private readonly List<BulletProjectile> _activeBullets = new List<BulletProjectile>();

        public IReadOnlyList<BulletProjectile> ActiveBullets => _activeBullets;

        /// <summary>Event saat peluru ledakan api (INFERNO) meledak di arena (x, y, radius).</summary>
        public event Action<float, float, float> SplashDetonated;

        /// <summary>Event saat proyektil mengenai zombie (dipakai untuk mengisi Energy Skill saat menyerang Boss).</summary>
        public event Action<ZombieEnemy> ZombieHit;

        /// <summary>Meminta senjata aktif (WeaponBase) menembakkan proyektil ke dalam arena.</summary>
        public void SpawnFromWeapon(
            WeaponBase weapon,
            RectTransform worldParent,
            float muzzleX,
            float muzzleY,
            float directionSignX)
        {
            if (weapon == null || worldParent == null) return;
            weapon.CreateProjectiles(worldParent, muzzleX, muzzleY, directionSignX, _activeBullets);
        }

        /// <summary>
        /// Fungsi update semua peluru setiap frame:
        /// menggerakkan peluru, mengecek tabrakan dengan setiap <see cref="ZombieEnemy"/>,
        /// mendukung tembusan multi-target (PHANTOM Sniper) serta ledakan splash api (INFERNO Launcher).
        /// </summary>
        public void UpdateBullets(float deltaTime, IReadOnlyList<ZombieEnemy> zombies, IAudioService audio)
        {
            for (int i = _activeBullets.Count - 1; i >= 0; i--)
            {
                BulletProjectile bullet = _activeBullets[i];
                bullet.Move(deltaTime);

                bool bulletExpired = false;
                for (int j = 0; j < zombies.Count; j++)
                {
                    ZombieEnemy zombie = zombies[j];
                    if (bullet.HasAlreadyHit(zombie)) continue;
                    if (!zombie.ContainsBulletPoint(bullet.X, bullet.Y)) continue;

                    zombie.TakeDamage(bullet.Damage, bullet.DirectionSignX);
                    ZombieHit?.Invoke(zombie);
                    if (zombie.IsAlive)
                    {
                        audio?.PlayHitZombieSfx();
                    }

                    // Efek khusus INFERNO Launcher: ledakan api AoE membakar zombie lain dalam radius!
                    if (bullet.HasSplash)
                    {
                        ApplySplashDamage(bullet, zombie, zombies);
                        SplashDetonated?.Invoke(bullet.X, bullet.Y, bullet.SplashRadius);
                    }

                    // Efek khusus PHANTOM Sniper: jika masih punya sisa tembusan, peluru terus melesat!
                    if (!bullet.RegisterHitAndCanContinue(zombie))
                    {
                        bulletExpired = true;
                        break;
                    }
                }

                if (bulletExpired || bullet.IsOutOfBoundsOrSpent)
                {
                    bullet.DestroyVisual();
                    _activeBullets.RemoveAt(i);
                }
            }
        }

        private static void ApplySplashDamage(BulletProjectile bullet, ZombieEnemy directTarget, IReadOnlyList<ZombieEnemy> zombies)
        {
            int splashDmg = Mathf.Max(1, Mathf.RoundToInt(bullet.Damage * 0.72f));
            float radius = bullet.SplashRadius;
            Vector2 center = new Vector2(bullet.X, bullet.Y);

            for (int k = 0; k < zombies.Count; k++)
            {
                ZombieEnemy other = zombies[k];
                if (other == directTarget || !other.IsAlive) continue;
                float dist = Vector2.Distance(center, new Vector2(other.X, other.Y));
                if (dist <= radius)
                {
                    other.TakeDamage(splashDmg, bullet.DirectionSignX);
                }
            }
        }

        /// <summary>Menghapus seluruh peluru yang masih ada di arena (saat reset/ganti misi).</summary>
        public void ClearAll()
        {
            for (int i = 0; i < _activeBullets.Count; i++)
            {
                _activeBullets[i].DestroyVisual();
            }
            _activeBullets.Clear();
        }
    }
}
