using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Composition &amp; Coordinator / Game Loop — Materi Minggu 10 TP304]
    /// Koordinator utama Gameplay 2.5D Zombie Survival pada layar 11_GameplayHUD.
    ///
    /// Class ini sengaja dibuat tipis dan terstruktur dengan membagi tanggung jawab ke class OOP terpisah:
    /// - Input pemain       -> <see cref="PlayerInputReader"/>
    /// - Entitas Hero       -> <see cref="PlayerSurvivor"/> (turunan <see cref="CharacterEntity"/>)
    /// - Gerak 2.5D (WASD)  -> <see cref="PlayerMovementController"/>
    /// - Menembak &amp; Reload  -> <see cref="PlayerWeaponController"/> &amp; hierarki <see cref="WeaponBase"/> (5 senjata)
    /// - Peluru &amp; Tabrakan  -> <see cref="BulletSystem"/> &amp; <see cref="BulletProjectile"/>
    /// - Musuh &amp; Boss AI    -> <see cref="ZombieSpawner"/> &amp; hierarki <see cref="ZombieEnemy"/> (6 zombie)
    /// - Item Konsumsi      -> <see cref="MedkitItem"/>, <see cref="AmmoBoxItem"/>, <see cref="ReviveItem"/> (<see cref="IUsableItem"/>)
    /// - Efek Visual/Shake  -> <see cref="CombatVfxSystem"/>
    /// - Timer/Wave/Menang  -> <see cref="MissionSessionManager"/>
    /// - Tutorial Tempur    -> <see cref="CombatTrainingManager"/>
    /// - Tampilan HUD       -> <see cref="GameplayHudPresenter"/>
    /// </summary>
    public partial class OutbreakGameplayController : MonoBehaviour
    {
        private const int GunCount = 7;

        [Header("Sprites")]
        [SerializeField] private CharacterSpriteSet heroSprites;
        [SerializeField] private CharacterSpriteSet walkerSprites;
        [SerializeField] private CharacterSpriteSet runnerSprites;
        [SerializeField] private CharacterSpriteSet heavySprites;
        [SerializeField] private CharacterSpriteSet riotSprites;
        [SerializeField] private CharacterSpriteSet toxicSprites;
        [SerializeField] private CharacterSpriteSet bossSprites;
        [Tooltip("Sprite set per Hero sesuai urutan HeroCatalog (0 ALEKK, 1 ERIKA, 2 HANK).")]
        [SerializeField] private CharacterSpriteSet[] heroRoster;
        [Tooltip("Sprite set per kombinasi Hero x Senjata (hero * 5 + gun).")]
        [SerializeField] private CharacterSpriteSet[] heroGunRoster;

        [Header("Stage & Player References")]
        [SerializeField] private RectTransform gameplayWorld;
        [SerializeField] private Image stageBgImage;
        [SerializeField] private Sprite defaultBgSprite;
        [SerializeField] private Sprite mission2BgSprite;
        [Tooltip("Background stage khusus per misi (index 0..4 = Misi 1..5).")]
        [SerializeField] private Sprite[] missionBgSprites;
        [SerializeField] private RectTransform heroRect;
        [SerializeField] private Image heroImage;
        [SerializeField] private RectTransform heroShadowRect;

        [Header("HUD References")]
        [SerializeField] private Image hpFillImage;
        [SerializeField] private TextMeshProUGUI[] hpValueTexts;
        [SerializeField] private TextMeshProUGUI[] weaponNameTexts;
        [SerializeField] private TextMeshProUGUI[] ammoCountTexts;
        [SerializeField] private TextMeshProUGUI ammoLabelText;
        [SerializeField] private TextMeshProUGUI[] medkitCountTexts;
        [SerializeField] private TextMeshProUGUI[] ammoBoxCountTexts;
        [SerializeField] private Image objProgressFillImage;
        [SerializeField] private Image hudWeaponImage;
        [SerializeField] private Image hudHeroPortraitImage;
        [SerializeField] private Sprite[] hudHeroPortraits;
        [SerializeField] private TextMeshProUGUI hudHeroNameText;
        [SerializeField] private TextMeshProUGUI hudHeroLevelText;
        [SerializeField] private TextMeshProUGUI hudWaveValueText;
        [SerializeField] private TextMeshProUGUI hudAmmoMaxText;
        [SerializeField] private TextMeshProUGUI hudRunCashText;

        [Header("HUD Alerts")]
        [SerializeField] private Image lowHpVignette;
        [SerializeField] private GameObject lowHpChip;
        [SerializeField] private GameObject ammoBoxHighlight;
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private Image bossBarFill;
        [SerializeField] private TextMeshProUGUI[] bossBarPercentTexts;
        [SerializeField] private Sprite[] zombieBarSprites;

        [Header("Hero Ultimate System (v4)")]
        [SerializeField] private UltimateVisualBank ultimateVisuals;
        [SerializeField] private Image hudEnergyBarFillImage;
        [SerializeField] private TextMeshProUGUI hudEnergyValueText;
        [SerializeField] private Button ultHudButton;
        [SerializeField] private Image ultHudIconImage;
        [SerializeField] private Image ultHudReadyRingImage;
        [SerializeField] private Image ultHudChargeFillImage;
        [SerializeField] private Image ultHudStatusBorderImage;
        [SerializeField] private TextMeshProUGUI ultHudStatusText;
        [SerializeField] private RectTransform ultCutInRoot;
        [SerializeField] private Image ultCutInBannerImage;
        [SerializeField] private Image ultCutInPortraitImage;
        [SerializeField] private TextMeshProUGUI ultCutInSubText;
        [SerializeField] private TextMeshProUGUI ultCutInTitleText;

        // --- Komposisi Subsistem OOP (Composition: setiap sistem punya 1 tanggung jawab jelas) ---
        private readonly PlayerInputReader _input = new PlayerInputReader();
        private readonly PlayerSurvivor _player = new PlayerSurvivor();
        private readonly PlayerMovementController _movement = new PlayerMovementController();
        private readonly PlayerWeaponController _weaponCtrl = new PlayerWeaponController();
        private readonly ZombieSpawner _zombieSpawner = new ZombieSpawner();
        private readonly BulletSystem _bulletSystem = new BulletSystem();
        private readonly CombatVfxSystem _vfxSystem = new CombatVfxSystem();
        private readonly HeroUltimateSystem _ultimateSystem = new HeroUltimateSystem();
        private readonly MissionSessionManager _missionSession = new MissionSessionManager();
        private readonly CombatTrainingManager _training = new CombatTrainingManager();
        private readonly GameplayHudPresenter _hudPresenter = new GameplayHudPresenter();

        private MedkitItem _medkitItem;
        private AmmoBoxItem _ammoBoxItem;
        private ReviveItem _reviveItem;
        private bool _subsystemsInitialized;
        private readonly List<(RectTransform rt, float y)> _depthSortBuf = new List<(RectTransform, float)>(32);

        // --- Akses Publik Terenkapsulasi untuk Inspeksi & Automated Test ---
        public bool IsTrainingMode => _training.IsActive;
        public PlayerSurvivor Player => _player;
        public PlayerWeaponController WeaponController => _weaponCtrl;
        public BulletSystem Bullets => _bulletSystem;
        public ZombieSpawner Spawner => _zombieSpawner;
        public HeroUltimateSystem Ultimates => _ultimateSystem;
        public MissionSessionManager MissionSession => _missionSession;
        public CharacterSpriteSet DefaultHeroSprites => heroSprites;
        public CharacterSpriteSet[] HeroRoster => heroRoster;
        public CharacterSpriteSet[] HeroGunRoster => heroGunRoster;
        public RectTransform HeroRect => heroRect;
        public Image HeroImage => heroImage;
        public Image HpFillImage => hpFillImage;
        public TextMeshProUGUI[] HpValueTexts => hpValueTexts;

        /// <summary>Menghitung lebar RectTransform Hero sesuai proporsi frame sprite-nya.</summary>
        public static float HeroRectWidth(float baseWidth, Sprite reference, Sprite frame)
        {
            return PlayerSurvivor.ComputeHeroRectWidth(baseWidth, reference, frame);
        }

        // ==================== LIFECYCLE & INISIALISASI ====================

        private void EnsureSubsystemsInitialized()
        {
            if (_subsystemsInitialized) return;
            _subsystemsInitialized = true;

            _player.BindSceneVisuals(heroRect, heroImage, heroShadowRect);
            _player.HurtTaken += OnPlayerHurt;

            _weaponCtrl.BindAmmoInventory(
                () => OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.OwnedAmmo : 0,
                needed => OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.ConsumeReserveAmmo(needed) : needed,
                unused => OutbreakUIManager.Instance?.RefundUnusedMagAmmo(unused));
            _weaponCtrl.ReloadStarted += () => _training.RecordReloadStarted(AudioService);

            _zombieSpawner.ZombieDied += OnZombieDied;
            _zombieSpawner.ZombieAttackedPlayer += _ => AudioService?.PlayZombieAttackSfx();
            _zombieSpawner.ToxicExplosionTriggered += OnToxicZombieExploded;
            _zombieSpawner.BossEnraged += _ => _vfxSystem.TriggerScreenShake(0.32f, 9f);
            _zombieSpawner.BossAppeared += () => _vfxSystem.TriggerScreenShake(0.35f, 10f);
            _bulletSystem.SplashDetonated += OnInfernoSplashDetonated;
            _bulletSystem.ZombieHit += _ultimateSystem.OnZombieHit;

            _training.StepAdvanced += OnTrainingStepAdvanced;
            _training.ProgressChanged += (step, prog, counter, doneE, doneQ) =>
                OutbreakUIManager.Instance?.UpdateTutorialTrainingProgress(step, prog, counter, doneE, doneQ);
            _training.TrainingCompleted += () =>
            {
                StopTutorialTraining();
                OutbreakUIManager.Instance?.FinishCombatTrainingAndStartLobbyTour();
            };

            _medkitItem = new MedkitItem(
                _player,
                () => _missionSession.MatchEnded,
                () => _training.IsActive,
                () => _missionSession.Rule.IsNoMedkitMode,
                () => OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.OwnedMedkits : 2,
                () => OutbreakUIManager.Instance == null || OutbreakUIManager.Instance.ConsumeMedkit(),
                () => AudioService,
                healAmount =>
                {
                    ShowHudToast(ToastKind.Success, "HEALED!", OutbreakLocalization.TrF("+{0} HP restored.", healAmount));
                    _training.RecordHealUsed(AudioService);
                    RefreshHudNow();
                });

            _ammoBoxItem = new AmmoBoxItem(
                _player,
                _weaponCtrl,
                () => _missionSession.MatchEnded,
                () => _training.IsActive,
                () => OutbreakUIManager.Instance != null && OutbreakUIManager.Instance.OpenAmmoBox(),
                () => AudioService,
                rounds =>
                {
                    _hudPresenter.ResetAmmoWarning();
                    ShowHudToast(ToastKind.Success, "AMMO BOX OPENED!", OutbreakLocalization.TrF("+{0} ammo added.", rounds));
                    _training.RecordAmmoBoxUsed(AudioService);
                    RefreshHudNow();
                });

            _reviveItem = new ReviveItem(
                _player,
                _zombieSpawner,
                _vfxSystem,
                () => OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.OwnedRevives : 0,
                () => OutbreakUIManager.Instance != null && OutbreakUIManager.Instance.ConsumeRevive(),
                () => AudioService,
                () =>
                {
                    ShowHudToast(ToastKind.Success, "REVIVED!", OutbreakLocalization.Tr("Back in the fight with full HP."));
                    RefreshHudNow();
                });

            _hudPresenter.BindReferences(
                hpFillImage, hpValueTexts, weaponNameTexts, ammoCountTexts, ammoLabelText,
                medkitCountTexts, ammoBoxCountTexts, objProgressFillImage, hudWeaponImage,
                hudHeroPortraitImage, hudHeroPortraits, hudHeroNameText, hudHeroLevelText, hudWaveValueText,
                hudAmmoMaxText, hudRunCashText,
                lowHpVignette, lowHpChip, ammoBoxHighlight, bossBarRoot, bossBarFill, bossBarPercentTexts);

            _ultimateSystem.ConfigureVisuals(gameplayWorld, ultimateVisuals);
            _ultimateSystem.BindHud(
                ultHudButton, ultHudIconImage, ultHudReadyRingImage, ultHudChargeFillImage, ultHudStatusText,
                ultCutInRoot, ultCutInBannerImage, ultCutInPortraitImage, ultCutInSubText, ultCutInTitleText,
                hudEnergyBarFillImage, hudEnergyValueText, ultHudStatusBorderImage);
        }

        private static IAudioService AudioService => OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.Audio : null;

        private void OnEnable() => StartMission();

        private void OnDisable()
        {
            if (!_subsystemsInitialized) return;
            _weaponCtrl.RefundUnusedMagToInventory();
            ClearAllWorldEntities();
            _hudPresenter.HideAlerts();
        }

        // ==================== MULAI MISI & MODE LATIHAN ====================

        /// <summary>Memulai misi resmi yang sedang dipilih pemain (Misi 1 sampai Misi 5).</summary>
        public void StartMission()
        {
            EnsureSubsystemsInitialized();
            _training.StopTraining();
            _weaponCtrl.RefundUnusedMagToInventory();
            ClearAllWorldEntities();

            int missionNum = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.SelectedMission : 1;
            _missionSession.BeginMission(missionNum);
            ApplyStageBackground(missionNum);
            ConfigureHeroAndWeaponForRun(startX: 520f, isTraining: false);
            ConfigureSpawnerVisuals();

            _zombieSpawner.Reset(initialDelay: 0.8f);
            _medkitItem.ResetCooldown();
            _reviveItem.ResetForNewMission();
            _hudPresenter.HideAlerts();
            RefreshHudNow();
        }

        /// <summary>Memulai mode Tutorial Latihan Tempur aman (4 langkah dasar untuk pemain baru).</summary>
        public void StartTutorialTraining()
        {
            EnsureSubsystemsInitialized();
            _weaponCtrl.RefundUnusedMagToInventory();
            ClearAllWorldEntities();

            _missionSession.BeginTrainingPlaceholder(CombatTrainingManager.KillTargetCount);
            ApplyStageBackground(1);
            ConfigureHeroAndWeaponForRun(startX: 460f, isTraining: true);
            ConfigureSpawnerVisuals();

            _zombieSpawner.Reset(initialDelay: 0.4f);
            _medkitItem.ResetCooldown();
            _reviveItem.ResetForNewMission();
            _hudPresenter.HideAlerts();

            _training.StartTraining();
            RefreshHudNow();
        }

        /// <summary>Menghentikan mode latihan tempur dan membersihkan arena.</summary>
        public void StopTutorialTraining()
        {
            _training.StopTraining();
            _weaponCtrl.EquipWeapon(WeaponFactory.CreateWeapon(0, 1f), 0, 0, true);
            ClearAllWorldEntities();
            _hudPresenter.HideAlerts();
        }

        private void ConfigureHeroAndWeaponForRun(float startX, bool isTraining)
        {
            OutbreakUIManager ui = OutbreakUIManager.Instance;
            int heroIdx = ui != null ? ui.SelectedHeroIndex : 0;
            int heroLevel = ui != null ? ui.SelectedHeroLevel : 1;

            HeroProfile heroProfile = HeroCatalog.Get(heroIdx);
            int gunIdx = heroProfile.SignatureWeaponIndex;
            CharacterSpriteSet chosenSprites = PickHeroSprites(heroIdx, gunIdx);
            _player.BindSceneVisuals(heroRect, heroImage, heroShadowRect);
            _player.ConfigureForRun(heroProfile, chosenSprites, heroSprites, startX, 815f, isTraining, heroLevel);

            float dmgScale = heroProfile.GetUpgradedDamageScale(heroLevel);
            float magScale = HeroUpgradeRules.GetMagMultiplier(heroLevel);
            WeaponBase weapon = WeaponFactory.CreateWeapon(gunIdx, dmgScale, magScale);
            int initialMag;
            int freeReserve;
            if (isTraining)
            {
                initialMag = weapon.MaxMagSize;
                freeReserve = 999; // peluru tak terbatas selama tutorial aman
            }
            else if (ui != null)
            {
                ui.EnsureStarterAmmoForMission(weapon.MaxMagSize);
                initialMag = ui.ConsumeReserveAmmo(weapon.MaxMagSize);
                freeReserve = 0;
            }
            else
            {
                initialMag = weapon.MaxMagSize;
                freeReserve = 0;
            }

            _weaponCtrl.EquipWeapon(weapon, initialMag, freeReserve, isTraining);
            _ultimateSystem.SetupForHero(heroIdx, _player, _weaponCtrl, _zombieSpawner, _vfxSystem, AudioService, isTraining ? 100f : 0f);
            Sprite gunSprite = ui != null ? ui.GetGunSprite(gunIdx) : null;
            _hudPresenter.SetupRunHeader(heroIdx, heroProfile.Name, heroLevel, gunSprite, weapon.WeaponName, weapon.MaxMagSize);
        }

        private void ConfigureSpawnerVisuals()
        {
            Sprite shadowSp = heroShadowRect != null ? heroShadowRect.GetComponent<Image>()?.sprite : null;
            _zombieSpawner.ConfigureVisuals(
                gameplayWorld, walkerSprites, runnerSprites, heavySprites,
                riotSprites, toxicSprites, bossSprites, shadowSp, zombieBarSprites);
        }

        private void ApplyStageBackground(int missionNumber)
        {
            if (stageBgImage == null) return;

            Sprite chosen = null;
            int bgIdx = missionNumber - 1;
            if (missionBgSprites != null && bgIdx >= 0 && bgIdx < missionBgSprites.Length)
                chosen = missionBgSprites[bgIdx];

            if (chosen != null) stageBgImage.sprite = chosen;
            else if (MissionRuleConfig.IsDuskMission(missionNumber) && mission2BgSprite != null) stageBgImage.sprite = mission2BgSprite;
            else if (defaultBgSprite != null) stageBgImage.sprite = defaultBgSprite;
        }

        // ==================== GAME LOOP UTAMA (UPDATE) ====================

        private void Update()
        {
            if (!_subsystemsInitialized) return;
            if (OutbreakUIManager.Instance != null && OutbreakUIManager.Instance.ActiveModal != ModalType.None)
                return;

            float dt = Time.deltaTime;
            _vfxSystem.UpdateScreenShake(dt, gameplayWorld);

            if (_missionSession.MatchEnded) return;

            if (_training.IsActive)
            {
                RunGameplayFrame(dt, isTraining: true);
                _training.TickCompletion(dt);
                return;
            }

            if (!_player.IsDead) OutbreakUIManager.Instance?.RecordPlayTime(dt);
            if (_missionSession.Rule.HasToxicFogDrain) _player.ApplyToxicFogDrain(dt);

            MissionTimerStatus timerStatus = _missionSession.TickTimer(dt, _player.IsDead);
            if (timerStatus == MissionTimerStatus.VictoryTimeSurvived) { TriggerVictory(); return; }
            if (timerStatus == MissionTimerStatus.DefeatTimeUp) { TriggerDefeat(); return; }

            RunGameplayFrame(dt, isTraining: false);
        }

        /// <summary>Menjalankan satu frame pertempuran: input -> gerak/tembak/ultimate -> animasi -> spawn -> peluru -> zombie -> VFX -> HUD.</summary>
        private void RunGameplayFrame(float dt, bool isTraining)
        {
            float simDt = _ultimateSystem.TickHitStopAndGetSimDt(dt);

            ProcessPlayerControls(simDt);
            _player.UpdateAnimation(simDt, _input.IsAnyMoveKeyHeld(), _weaponCtrl.IsPlayingShootAnim);

            if (isTraining) _zombieSpawner.UpdateTrainingSpawning(simDt, _training, _player.Y);
            else _zombieSpawner.UpdateMissionSpawning(simDt, _missionSession);

            _bulletSystem.UpdateBullets(simDt, _zombieSpawner.ActiveZombies, AudioService);
            _zombieSpawner.UpdateAllZombies(simDt, _player);
            _ultimateSystem.UpdateSystem(simDt, dt);
            _vfxSystem.UpdateVfx(simDt);
            SortEntitiesByDepth();
            RefreshHudNow();
            UpdateHudAlertsNow();
        }

        /// <summary>Membaca input pemain dan meneruskannya ke controller gerak, senjata, dan item.</summary>
        private void ProcessPlayerControls(float dt)
        {
            if (_player.IsDead) return;

            _medkitItem.TickCooldown(dt);
            _player.TickInvulnerability(dt);
            _weaponCtrl.TickTimers(dt);

            // 1) Gerak 2.5D (WASD / Panah)
            Vector2 moveDir = _input.ReadMoveDirection();
            float movedPx = _movement.MovePlayer(_player, moveDir, dt, _weaponCtrl.IsPlayingShootAnim);
            if (movedPx > 0f) _training.RecordMovement(movedPx, AudioService);

            // 2) Tombol aksi cepat: Reload (R), Medkit (E/H), Ammo Box (Q), Skill Ultimate (F)
            if (_input.IsReloadPressed()) _weaponCtrl.StartReload(AudioService);
            if (_input.IsHealPressed()) UseMedkit();
            if (_input.IsAmmoBoxPressed()) UseAmmoBox();
            if (_input.IsUltimatePressed()) TriggerUltimate();

            // 3) Menembak (Klik kiri Mouse atau Spasi)
            bool firePressed = _input.IsSpaceFireHeld();
            if (_input.IsMouseFireHeldOnStage(out float mouseStageX))
            {
                firePressed = true;
                _movement.FaceTowardMouseX(_player, mouseStageX);
            }
            if (firePressed)
            {
                _weaponCtrl.FireWeapon(_player, gameplayWorld, _bulletSystem, _vfxSystem, AudioService);
            }
        }

        // ==================== AKSI PUBLIK (TOMBOL HUD & POPUP) ====================

        /// <summary>Fungsi tembak yang dipanggil dari tombol HUD atau automated smoke test.</summary>
        public void TriggerShootFromButton()
        {
            if (_player.IsDead || _missionSession.MatchEnded) return;
            _weaponCtrl.FireWeapon(_player, gameplayWorld, _bulletSystem, _vfxSystem, AudioService);
        }

        /// <summary>Fungsi memakai Medkit [E] — mendelegasikan ke objek <see cref="MedkitItem"/>.</summary>
        public void UseMedkit() => _medkitItem?.Use();

        /// <summary>Fungsi membuka Kotak Peluru [Q] — mendelegasikan ke objek <see cref="AmmoBoxItem"/>.</summary>
        public void UseAmmoBox() => _ammoBoxItem?.Use();

        /// <summary>Fungsi mengaktifkan Skill Ultimate Hero [F] (dipanggil dari keyboard [F], tombol HUD, atau automated test).</summary>
        public bool TriggerUltimate(bool forceForTest = false)
        {
            if (_player.IsDead || _missionSession.MatchEnded) return false;
            return _ultimateSystem.TryActivate(forceForTest);
        }

        /// <summary>Wrapper void khusus UnityEvent tombol HUD [F] ULTIMATE.</summary>
        public void TriggerUltimateFromHud() => TriggerUltimate(false);

        /// <summary>Fungsi menerima Revive saat darah habis — mendelegasikan ke objek <see cref="ReviveItem"/>.</summary>
        public void AcceptRevive()
        {
            if (_reviveItem == null || !_reviveItem.Use())
            {
                KillPlayerAndScheduleDefeat();
            }
        }

        /// <summary>Fungsi menolak Revive -> langsung masuk ke animasi kalah.</summary>
        public void DeclineRevive() => KillPlayerAndScheduleDefeat();

        /// <summary>Memberikan damage langsung ke player melalui interface <see cref="IDamageable"/>.</summary>
        public void DamagePlayer(int dmg) => _player.TakeDamage(dmg);

        // ==================== EVENT HANDLER PERISTIWA TEMPUR ====================

        private void OnPlayerHurt(int damage)
        {
            AudioService?.PlayPlayerHurtSfx();
            if (_training.IsActive)
            {
                _vfxSystem.TriggerScreenShake(0.10f, 4f);
                return;
            }

            _vfxSystem.TriggerScreenShake(0.15f, 7f);

            if (_missionSession.IsFatalHpThreshold(_player.CurrentHp, _player.MaxHp))
            {
                if (_reviveItem.CanOfferRevive())
                {
                    _reviveItem.MarkOffered();
                    RefreshHudNow();
                    OutbreakUIManager.Instance?.OpenRevivePopup();
                    return;
                }
                KillPlayerAndScheduleDefeat();
            }
        }

        private void OnZombieDied(ZombieEnemy zombie)
        {
            AudioService?.PlayZombieDeathSfx();
            _ultimateSystem.OnZombieKilled(zombie);

            if (_training.IsActive)
            {
                _missionSession.RecordKillAndCheckVictory(zombie);
                _training.RecordTargetKilled(AudioService);
                return;
            }

            OutbreakUIManager.Instance?.RecordZombieKill();
            bool missionWon = _missionSession.RecordKillAndCheckVictory(zombie);
            if (zombie.IsBoss) _vfxSystem.TriggerScreenShake(0.4f, 12f);
            if (missionWon) TriggerVictory();
        }

        private void OnToxicZombieExploded(float x, float y, float radius, int damage)
        {
            Sprite circleSprite = heroShadowRect != null ? heroShadowRect.GetComponent<Image>()?.sprite : null;
            _vfxSystem.SpawnToxicBurst(gameplayWorld, circleSprite, x, y);

            float distToPlayer = Vector2.Distance(new Vector2(x, y), new Vector2(_player.X, _player.Y));
            if (distToPlayer < radius && _player.IsAlive)
            {
                _player.TakeDamage(damage);
            }
        }

        private void OnInfernoSplashDetonated(float x, float y, float radius)
        {
            Sprite circleSprite = heroShadowRect != null ? heroShadowRect.GetComponent<Image>()?.sprite : null;
            _vfxSystem.SpawnFireBurst(gameplayWorld, circleSprite, x, y, radius);
            _vfxSystem.TriggerScreenShake(0.10f, 4.8f);
        }

        private void OnTrainingStepAdvanced(int step)
        {
            if (step == 1) _zombieSpawner.SetNextSpawnDelay(0.25f);
            else if (step == 2) _weaponCtrl.EnsureReloadableForTraining();
            else if (step == 3)
            {
                _player.SetHpForHealTraining();
                _medkitItem.ResetCooldown();
            }
        }

        private void KillPlayerAndScheduleDefeat()
        {
            _player.ForceDie();
            Invoke(nameof(TriggerDefeat), 0.85f);
        }

        private void TriggerVictory()
        {
            if (!_missionSession.TryMarkMatchEnded()) return;
            _ultimateSystem.ClearAll();
            _weaponCtrl.RefundUnusedMagToInventory();
            _hudPresenter.HideAlerts();

            OutbreakUIManager.Instance?.CompleteCurrentMission(
                _missionSession.ElapsedSeconds,
                _missionSession.TimeRemaining,
                Mathf.CeilToInt(_player.CurrentHp),
                _missionSession.FormatVictoryKillsText(),
                _missionSession.Rule.IsSurvivalTimeMode);
        }

        private void TriggerDefeat()
        {
            if (!_missionSession.TryMarkMatchEnded()) return;
            _ultimateSystem.ClearAll();
            _weaponCtrl.RefundUnusedMagToInventory();
            _hudPresenter.HideAlerts();

            OutbreakUIManager.Instance?.FailCurrentMission(
                _missionSession.CurrentKills,
                _missionSession.CurrentWave,
                _missionSession.TimeRemaining <= 0f,
                _missionSession.CalculateObjectiveProgress(_zombieSpawner.BossSpawned));
        }

        // ==================== HELPER VISUAL & DEPTH SORTING ====================

        private void RefreshHudNow()
        {
            OutbreakUIManager ui = OutbreakUIManager.Instance;
            int medkits = ui != null ? ui.OwnedMedkits : 2;
            int ammoBoxes = ui != null ? ui.OwnedAmmoBoxes : 1;

            _hudPresenter.RefreshHud(
                _player, _weaponCtrl, _missionSession, _training,
                medkits, ammoBoxes, _zombieSpawner.BossSpawned,
                stepStr => ui?.UpdateLiveHUDTraining(stepStr),
                (progStr, secLeft) => ui?.UpdateLiveHUD(progStr, secLeft));
        }

        private void UpdateHudAlertsNow()
        {
            OutbreakUIManager ui = OutbreakUIManager.Instance;
            int medkits = ui != null ? ui.OwnedMedkits : 2;
            int ammoBoxes = ui != null ? ui.OwnedAmmoBoxes : 1;

            _hudPresenter.UpdateAlerts(
                _player, _weaponCtrl, _zombieSpawner,
                _missionSession.Rule.IsNoMedkitMode, medkits, ammoBoxes,
                (kind, title, msg, y) => ui?.ShowToast(kind, OutbreakLocalization.Tr(title), msg, y));
        }

        private void ShowHudToast(ToastKind kind, string title, string line)
        {
            float y = _hudPresenter.GetToastY(_zombieSpawner.IsBossAlive);
            OutbreakUIManager.Instance?.ShowToast(kind, OutbreakLocalization.Tr(title), line, y);
        }

        /// <summary>Mengurutkan kedalaman gambar (Y-Sorting) tanpa alokasi memori per frame &amp; menjaga VFX Ultimate di depan.</summary>
        private void SortEntitiesByDepth()
        {
            if (gameplayWorld == null) return;
            IReadOnlyList<ZombieEnemy> zombies = _zombieSpawner.ActiveZombies;
            _depthSortBuf.Clear();
            if (heroRect != null) _depthSortBuf.Add((heroRect, _player.Y));
            for (int i = 0; i < zombies.Count; i++)
            {
                if (zombies[i].BodyRect != null) _depthSortBuf.Add((zombies[i].BodyRect, zombies[i].Y));
            }
            _depthSortBuf.Sort((a, b) => a.y.CompareTo(b.y));
            for (int i = 0; i < _depthSortBuf.Count; i++) _depthSortBuf[i].rt.SetAsLastSibling();
            _ultimateSystem.BringActiveVfxToFront();
        }

        private void ClearAllWorldEntities()
        {
            _bulletSystem.ClearAll();
            _zombieSpawner.ClearAll();
            _vfxSystem.ClearAll();
            _ultimateSystem.ClearAll();
        }

        private CharacterSpriteSet PickHeroSprites(int hero, int gun)
        {
            // Setiap Hero (0..6) kini memegang senjata khasnya langsung di heroRoster[hero]!
            if (heroRoster != null && hero >= 0 && hero < heroRoster.Length && HasFrames(heroRoster[hero]))
                return heroRoster[hero];
            int slot = hero * GunCount + gun;
            if (heroGunRoster != null && slot >= 0 && slot < heroGunRoster.Length && HasFrames(heroGunRoster[slot]))
                return heroGunRoster[slot];
            return heroSprites;
        }

        private static bool HasFrames(CharacterSpriteSet set) => set != null && set.HasValidFrames;
    }
}
