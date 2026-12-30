using System;
using System.Collections.Generic;
using UnityEngine;
using Outbreak.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Aggregation — Materi Minggu 10 TP304]
    /// Bertanggung jawab penuh mengatur jadwal kemunculan (spawn) zombie, memilih komposisi jenis zombie
    /// sesuai misi 1..5, membuat instance subclass <see cref="ZombieEnemy"/> yang tepat (Polymorphic Collection),
    /// dan mengendalikan daftar seluruh zombie aktif di medan tempur.
    /// </summary>
    public sealed class ZombieSpawner
    {
        private const int MaxActiveZombies = 14;

        private readonly List<ZombieEnemy> _activeZombies = new List<ZombieEnemy>();
        private MutantBossZombie _activeBoss;
        private float _spawnTimer = 0.8f;
        private bool _bossSpawned;

        // Kumpulan sprite 6 jenis zombie
        private CharacterSpriteSet _walkerSprites;
        private CharacterSpriteSet _runnerSprites;
        private CharacterSpriteSet _heavySprites;
        private CharacterSpriteSet _riotSprites;
        private CharacterSpriteSet _toxicSprites;
        private CharacterSpriteSet _bossSprites;
        private Sprite _shadowSprite;
        private Sprite[] _hpBarSprites;
        private RectTransform _worldParent;

        public IReadOnlyList<ZombieEnemy> ActiveZombies => _activeZombies;
        public MutantBossZombie ActiveBoss => _activeBoss;
        public bool BossSpawned => _bossSpawned;
        public bool IsBossAlive => _activeBoss != null && _activeBoss.IsAlive;

        public event Action<ZombieEnemy> ZombieSpawned;
        public event Action<ZombieEnemy> ZombieDied;
        public event Action<ZombieEnemy> ZombieAttackedPlayer;
        public event Action<float, float, float, int> ToxicExplosionTriggered;
        public event Action<MutantBossZombie> BossEnraged;
        public event Action BossAppeared;

        /// <summary>Menyiapkan referensi sprite &amp; parent kanvas untuk spawn zombie.</summary>
        public void ConfigureVisuals(
            RectTransform worldParent,
            CharacterSpriteSet walker,
            CharacterSpriteSet runner,
            CharacterSpriteSet heavy,
            CharacterSpriteSet riot,
            CharacterSpriteSet toxic,
            CharacterSpriteSet boss,
            Sprite shadowSprite,
            Sprite[] hpBarSprites)
        {
            _worldParent = worldParent;
            _walkerSprites = walker;
            _runnerSprites = runner;
            _heavySprites = heavy;
            _riotSprites = riot;
            _toxicSprites = toxic;
            _bossSprites = boss;
            _shadowSprite = shadowSprite;
            _hpBarSprites = hpBarSprites;
        }

        /// <summary>Mereset kondisi spawner untuk memulai misi atau sesi latihan baru.</summary>
        public void Reset(float initialDelay)
        {
            ClearAll();
            _spawnTimer = initialDelay;
            _bossSpawned = false;
            _activeBoss = null;
        }

        /// <summary>Menghapus semua zombie aktif dari medan tempur.</summary>
        public void ClearAll()
        {
            for (int i = 0; i < _activeZombies.Count; i++)
            {
                _activeZombies[i].DestroyVisuals();
            }
            _activeZombies.Clear();
            _activeBoss = null;
        }

        /// <summary>
        /// Fungsi update jadwal spawn zombie untuk misi normal (Misi 1..5).
        /// Mempercepat interval spawn sesuai tingkat misi dan nomor wave.
        /// </summary>
        public void UpdateMissionSpawning(float deltaTime, MissionSessionManager mission)
        {
            _spawnTimer -= deltaTime;
            if (_spawnTimer > 0f) return;

            float baseInterval = Mathf.Max(0.75f, 2.4f - mission.MissionNumber * 0.28f - mission.CurrentWave * 0.08f);
            _spawnTimer = baseInterval * UnityEngine.Random.Range(0.75f, 1.2f);

            if (_activeZombies.Count >= MaxActiveZombies) return;

            // Misi 5 (Boss Mode): munculkan Mutant Boss setelah 8 kill atau 20 detik berjalan
            if (mission.Rule.IsBossMode && !_bossSpawned && (mission.CurrentKills >= 8 || mission.ElapsedSeconds > 20f))
            {
                _bossSpawned = true;
                SpawnZombie(ZombieKind.Boss, mission.MissionNumber);
                BossAppeared?.Invoke();
                return;
            }

            ZombieKind nextKind = PickMissionZombieKind(mission.MissionNumber);
            SpawnZombie(nextKind, mission.MissionNumber);
        }

        /// <summary>
        /// Fungsi update spawn khusus target latihan (3 Walker lambat dari sisi kanan layar).
        /// </summary>
        public void UpdateTrainingSpawning(float deltaTime, CombatTrainingManager training, float heroY)
        {
            if (!training.ShouldSpawnTrainingTarget()) return;

            _spawnTimer -= deltaTime;
            if (_spawnTimer > 0f) return;

            _spawnTimer = 1.15f;
            training.RegisterTargetSpawned();

            ZombieEnemy target = SpawnZombie(ZombieKind.Walker, 1);
            if (target != null)
            {
                float safeY = Mathf.Clamp(heroY + UnityEngine.Random.Range(-65f, 65f), ZombieEnemy.MinWalkY + 15f, ZombieEnemy.MaxWalkY - 15f);
                target.ConfigureAsTrainingTarget(1860f, safeY);
            }
        }

        /// <summary>Mengatur timer spawn secara eksplisit (misal saat pindah langkah tutorial).</summary>
        public void SetNextSpawnDelay(float delaySeconds)
        {
            _spawnTimer = delaySeconds;
        }

        /// <summary>
        /// Menggerakkan seluruh zombie aktif (Polymorphism: memanggil TickBehavior pada setiap ZombieEnemy)
        /// dan membersihkan zombie yang sudah selesai animasi matinya.
        /// </summary>
        public void UpdateAllZombies(float deltaTime, PlayerSurvivor player)
        {
            for (int i = _activeZombies.Count - 1; i >= 0; i--)
            {
                ZombieEnemy zombie = _activeZombies[i];
                zombie.TickBehavior(deltaTime, player);

                if (zombie.ReadyToRemove)
                {
                    zombie.DestroyVisuals();
                    _activeZombies.RemoveAt(i);
                }
            }
        }

        /// <summary>Mendorong semua zombie di sekitar player menjauh saat player menggunakan Revive.</summary>
        public void PushNearbyZombiesAway(float originX, float radiusX, float pushDistance, float stunDuration)
        {
            for (int i = 0; i < _activeZombies.Count; i++)
            {
                ZombieEnemy z = _activeZombies[i];
                if (z.IsDead) continue;
                if (Mathf.Abs(z.X - originX) < radiusX)
                {
                    float dir = z.X >= originX ? 1f : -1f;
                    z.PushBack(dir * pushDistance, stunDuration);
                }
            }
        }

        /// <summary>
        /// Fungsi pabrik (Factory) yang menciptakan subclass ZombieEnemy sesuai jenisnya,
        /// memasang visualnya, lalu memasukkannya ke daftar polimorfik <see cref="_activeZombies"/>.
        /// </summary>
        public ZombieEnemy SpawnZombie(ZombieKind kind, int missionNumber)
        {
            if (_worldParent == null) return null;

            bool fromRight = UnityEngine.Random.value > 0.28f;
            float spawnX = fromRight ? 2020f : -100f;
            float spawnY = UnityEngine.Random.Range(ZombieEnemy.MinWalkY + 10f, ZombieEnemy.MaxWalkY - 10f);

            ZombieEnemy zombie;
            string goName;
            float scale, width, height;

            switch (kind)
            {
                case ZombieKind.Runner:
                    zombie = new RunnerZombie(missionNumber, spawnX, spawnY);
                    goName = "ZombieRunner"; scale = 0.98f; width = 236f * scale; height = 224f * scale;
                    break;
                case ZombieKind.Heavy:
                    zombie = new HeavyZombie(missionNumber, spawnX, spawnY);
                    goName = "ZombieHeavy"; scale = 1.08f; width = 250f * scale; height = 235f * scale;
                    break;
                case ZombieKind.Riot:
                    zombie = new RiotZombie(missionNumber, spawnX, spawnY);
                    goName = "ZombieRiot"; scale = 1.08f; width = 248f * scale; height = 236f * scale;
                    break;
                case ZombieKind.Toxic:
                    var toxic = new ToxicZombie(missionNumber, spawnX, spawnY);
                    toxic.ToxicExploded += (x, y, rad, dmg) => ToxicExplosionTriggered?.Invoke(x, y, rad, dmg);
                    zombie = toxic;
                    goName = "ZombieToxic"; scale = 1.02f; width = 240f * scale; height = 228f * scale;
                    break;
                case ZombieKind.Boss:
                    var boss = new MutantBossZombie(spawnX, spawnY);
                    boss.Enraged += b => BossEnraged?.Invoke(b);
                    _activeBoss = boss;
                    zombie = boss;
                    goName = "MutantBoss"; scale = 1.58f; width = 276f * scale; height = 242f * scale;
                    break;
                default:
                    zombie = new WalkerZombie(missionNumber, spawnX, spawnY);
                    goName = "ZombieWalker"; scale = 0.95f; width = 230f * scale; height = 210f * scale;
                    break;
            }

            CharacterSpriteSet sprites = PickZombieSprites(kind);
            bool fallbackBossTint = kind == ZombieKind.Boss && !HasFrames(_bossSprites);
            zombie.AttachVisuals(_worldParent, sprites, _shadowSprite, _hpBarSprites, goName, width, height, scale, fallbackBossTint);

            zombie.Died += z => ZombieDied?.Invoke(z);
            zombie.AttackedPlayer += z => ZombieAttackedPlayer?.Invoke(z);

            _activeZombies.Add(zombie);
            ZombieSpawned?.Invoke(zombie);
            return zombie;
        }

        private ZombieKind PickMissionZombieKind(int mission)
        {
            float r = UnityEngine.Random.value;
            switch (mission)
            {
                case 1: // EASY: Walker + Heavy
                    return r < 0.72f ? ZombieKind.Walker : ZombieKind.Heavy;
                case 2: // NORMAL: fokus Runner + Walker + Heavy
                    if (r < 0.54f) return ZombieKind.Runner;
                    if (r < 0.84f) return ZombieKind.Walker;
                    return ZombieKind.Heavy;
                case 3: // HARD: fokus Riot + Runner + Heavy + Walker
                    if (r < 0.30f) return ZombieKind.Riot;
                    if (r < 0.55f) return ZombieKind.Runner;
                    if (r < 0.80f) return ZombieKind.Heavy;
                    return ZombieKind.Walker;
                case 4: // EXPERT: fokus Toxic + Riot + Runner + Heavy
                    if (r < 0.34f) return ZombieKind.Toxic;
                    if (r < 0.58f) return ZombieKind.Riot;
                    if (r < 0.82f) return ZombieKind.Runner;
                    return ZombieKind.Heavy;
                default: // NIGHTMARE: semua 5 tipe bersama Mutant Boss
                    if (r < 0.22f) return ZombieKind.Walker;
                    if (r < 0.46f) return ZombieKind.Runner;
                    if (r < 0.64f) return ZombieKind.Heavy;
                    if (r < 0.82f) return ZombieKind.Riot;
                    return ZombieKind.Toxic;
            }
        }

        private CharacterSpriteSet PickZombieSprites(ZombieKind kind)
        {
            switch (kind)
            {
                case ZombieKind.Runner: return HasFrames(_runnerSprites) ? _runnerSprites : _walkerSprites;
                case ZombieKind.Heavy:  return HasFrames(_heavySprites)  ? _heavySprites  : _walkerSprites;
                case ZombieKind.Riot:   return HasFrames(_riotSprites)   ? _riotSprites   : (HasFrames(_heavySprites) ? _heavySprites : _walkerSprites);
                case ZombieKind.Toxic:  return HasFrames(_toxicSprites)  ? _toxicSprites  : _walkerSprites;
                case ZombieKind.Boss:   return HasFrames(_bossSprites)   ? _bossSprites   : (HasFrames(_heavySprites) ? _heavySprites : _walkerSprites);
                default:                return _walkerSprites;
            }
        }

        private static bool HasFrames(CharacterSpriteSet set) => set != null && set.HasValidFrames;
    }
}
