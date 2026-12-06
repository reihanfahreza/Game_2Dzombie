using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Outbreak.UI
{
    [Serializable]
    public class CharacterSpriteSet
    {
        public Sprite[] idle;
        public Sprite[] walk;
        public Sprite[] run;
        public Sprite[] shootOrAttack;
        public Sprite[] hurt;
        public Sprite[] death;
        [Tooltip("Heroes only: where bullets leave the gun, in shoot-frame pixels from the frame's top-left. (0,0) = ALEKK's default offset.")]
        public Vector2 muzzle;
    }

    /// <summary>
    /// Full 2.5D Zombie Survival gameplay loop running inside 09_GameplayHUD.
    /// Supports W/A/S/D movement (left/right + up/down across street lanes),
    /// Mouse/Space shooting, R reload, E/H medkit, Q ammo box, per-mission background map switching,
    /// Walker & Heavy zombies + Mutant Boss, real-time HUD bars and alerts, and Win/Lose conditions.
    /// </summary>
    public class OutbreakGameplayController : MonoBehaviour
    {
        [Header("Sprites")]
        [SerializeField] private CharacterSpriteSet heroSprites;
        [SerializeField] private CharacterSpriteSet walkerSprites;
        [SerializeField] private CharacterSpriteSet heavySprites;
        [Tooltip("Sprite sets per hero, same order as OutbreakUIManager.HeroNames (0 ALEKK, 1 ERIKA, 2 HANK). Empty = use heroSprites.")]
        [SerializeField] private CharacterSpriteSet[] heroRoster;
        [Tooltip("Frames per hero and gun, index hero * 3 + gun (0 LUCKY, 1 HAZMAT, 2 BUTCHER), for heroes drawn holding the equipped gun. Empty = the hero's heroRoster set.")]
        [SerializeField] private CharacterSpriteSet[] heroGunRoster;

        [Header("Stage & Player References")]
        [SerializeField] private RectTransform gameplayWorld;
        [SerializeField] private Image stageBgImage;
        [SerializeField] private Sprite defaultBgSprite;
        [SerializeField] private Sprite mission2BgSprite;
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

        [Header("HUD Alerts")]
        [SerializeField] private Image lowHpVignette;
        [SerializeField] private GameObject lowHpChip;
        [SerializeField] private GameObject ammoBoxHighlight;
        [SerializeField] private GameObject bossBarRoot;
        [SerializeField] private Image bossBarFill;
        [SerializeField] private TextMeshProUGUI[] bossBarPercentTexts;
        [SerializeField] private Sprite[] zombieBarSprites; // index = lit segments, 0-8

        // Player 2.5D state (X and Y movement across the street)
        private float _heroX = 520f;
        private float _heroY = 815f;
        private const float MinWalkY = 695f;
        private const float MaxWalkY = 935f;
        private const float MoveSpeedX = 390f;
        private const float MoveSpeedY = 260f;
        private const float BulletSpeed = 1350f;
        private const float PelletSpeed = 1500f;
        private const float PelletSpreadDeg = 9f;
        private const float PelletRange = 560f;
        private const float LowHpRatio = 0.25f;
        private const float DefaultToastY = 240f;
        private const float BossToastY = 326f; // below the boss bar
        private const float ZombieBarWidth = 112f;
        private const float ZombieBarHeight = 22.4f;
        private const int MedkitHeal = 25;
        private bool _facingRight = true;
        private CharacterSpriteSet _activeHeroSprites; // the selected hero's frames (falls back to heroSprites)
        private const int GunCount = 3;
        private static readonly Vector2 DefaultMuzzleOffset = new Vector2(95f, -22f); // ALEKK's pistol, from (_heroX, _heroY)
        private Vector2 _muzzleOffset = DefaultMuzzleOffset;
        private Vector2 _heroBaseSize;    // HeroPlayer size from the scene, sized for ALEKK's frames
        private bool _heroBaseSizeKnown;
        private float _moveSpeedScale = 1f;            // hero SPD / ALEKK SPD
        private float _damageScale = 1f;               // hero ATK / ALEKK ATK
        private int _maxHp = 100;
        private float _currentHp = 100f;
        private int _maxMag = 30;
        private int _currentMag = 0; // anything above 0 here is refunded to the reserve by the first StartMission
        private int _missionFreeReserveAmmo = 90;
        private int _bulletDamage = 25;
        private float _fireInterval = 0.16f;
        private int _pelletsPerShot = 1;
        private int _gunIndex = 0; // 0 = LUCKY, 1 = HAZMAT, 2 = BUTCHER (picks the shot sound)
        private float _reloadTimer = 0f;
        private int _medkits = 2;
        private bool _reviveUsedThisGame = false;
        private bool _ammoWarningShown = false;
        private bool _lowHpWarned = false;
        private float _invulnerableTimer = 0f;
        private float _shootAnimTimer = 0f;
        private float _shootCooldown = 0f;
        private float _medkitCooldown = 0f;
        private float _animTime = 0f;
        private bool _isDead = false;
        private bool _matchEnded = false;

        // Mission state
        private int _missionNumber = 1;
        private bool _isSurvivalTimeMode = false;
        private bool _isBossMode = false;
        private bool _noMedkitMode = false;
        private int _targetKills = 20;
        private int _currentKills = 0;
        private int _totalWaves = 3;
        private int _currentWave = 1;
        private float _timeRemaining = 90f;
        private float _totalMissionTime = 90f;
        private float _spawnTimer = 1.2f;
        private bool _bossSpawned = false;
        private bool _bossKilled = false;

        private float _shakeTimer = 0f;
        private float _shakeIntensity = 0f;

        private class ActiveBullet
        {
            public RectTransform rt;
            public float x;
            public float y;
            public float vx;
            public float vy;
            public int damage;
            public float range; // 0 = flies until off-screen
            public float traveled;
        }

        private class ActiveZombie
        {
            public RectTransform rt;
            public RectTransform shadowRt;
            public Image img;
            public Image hpBar;
            public CharacterSpriteSet sprites;
            public bool isHeavy;
            public bool isBoss;
            public bool defaultFacesRight;
            public float x;
            public float y;
            public float speed;
            public int maxHp;
            public int hp;
            public int attackDamage;
            public float animTime;
            public float hurtTimer;
            public float attackTimer;
            public float attackCooldown;
            public bool isDead;
            public float deathTimer;
        }

        private readonly List<ActiveBullet> _bullets = new List<ActiveBullet>();
        private readonly List<ActiveZombie> _zombies = new List<ActiveZombie>();
        private ActiveZombie _boss;

        public void Setup(
            CharacterSpriteSet hero,
            CharacterSpriteSet walker,
            CharacterSpriteSet heavy,
            RectTransform world,
            Image bgImg,
            Sprite defBg,
            Sprite m2Bg,
            RectTransform heroRt,
            Image heroImg,
            RectTransform shadowRt,
            Image hpFill,
            TextMeshProUGUI[] hpTxts,
            TextMeshProUGUI[] nameTxts,
            TextMeshProUGUI[] ammoTxts,
            TextMeshProUGUI ammoLbl,
            TextMeshProUGUI[] medkitTxts,
            TextMeshProUGUI[] ammoBoxTxts,
            Image objFill,
            Image hudWeapon)
        {
            heroSprites = hero;
            walkerSprites = walker;
            heavySprites = heavy;
            gameplayWorld = world;
            stageBgImage = bgImg;
            defaultBgSprite = defBg;
            mission2BgSprite = m2Bg;
            heroRect = heroRt;
            heroImage = heroImg;
            heroShadowRect = shadowRt;
            hpFillImage = hpFill;
            hpValueTexts = hpTxts;
            weaponNameTexts = nameTxts;
            ammoCountTexts = ammoTxts;
            ammoLabelText = ammoLbl;
            medkitCountTexts = medkitTxts;
            ammoBoxCountTexts = ammoBoxTxts;
            objProgressFillImage = objFill;
            hudWeaponImage = hudWeapon;
        }

        public void SetupHeroRoster(CharacterSpriteSet[] roster)
        {
            heroRoster = roster;
        }

        public void SetupHeroGunRoster(CharacterSpriteSet[] gunRoster)
        {
            heroGunRoster = gunRoster;
        }

        private static bool HasFrames(CharacterSpriteSet set)
        {
            return set != null && set.idle != null && set.idle.Length > 0;
        }

        // The hero's frames for the equipped gun if it has a set for that gun, else its own set, else ALEKK's
        private CharacterSpriteSet PickHeroSprites(int hero, int gun)
        {
            int g = hero * GunCount + gun;
            if (heroGunRoster != null && g >= 0 && g < heroGunRoster.Length && HasFrames(heroGunRoster[g])) return heroGunRoster[g];
            if (heroRoster != null && hero >= 0 && hero < heroRoster.Length && HasFrames(heroRoster[hero])) return heroRoster[hero];
            return heroSprites;
        }

        /// <summary>HeroPlayer width for a frame, given the scene width that fits ALEKK's frame (reference): same height,
        /// width follows the frame's aspect. Public for the hero tests, which render the lane the same way.</summary>
        public static float HeroRectWidth(float baseWidth, Sprite reference, Sprite frame)
        {
            if (reference == null || frame == null || reference.rect.width <= 0f || frame.rect.height <= 0f) return baseWidth;
            return baseWidth * (frame.rect.width / frame.rect.height) / (reference.rect.width / reference.rect.height);
        }

        // Frames wider than ALEKK's (a long gun and its muzzle flash) get a wider HeroPlayer at the same height and pixel
        // scale, so nothing is squeezed; the hip stays on the rect's centre, so flipping doesn't move the body.
        // The bullet spawn point follows the set's muzzle.
        private void ApplyHeroFrameLayout()
        {
            _muzzleOffset = DefaultMuzzleOffset;
            if (heroRect == null) return;
            if (!_heroBaseSizeKnown)
            {
                _heroBaseSize = heroRect.sizeDelta;
                _heroBaseSizeKnown = true;
            }
            Sprite refSp = HasFrames(heroSprites) ? heroSprites.idle[0] : null;
            Sprite sp = HasFrames(_activeHeroSprites) ? _activeHeroSprites.idle[0] : null;
            Vector2 size = new Vector2(HeroRectWidth(_heroBaseSize.x, refSp, sp), _heroBaseSize.y);
            heroRect.sizeDelta = size;

            if (sp != null && _activeHeroSprites.muzzle != Vector2.zero)
            {
                // The rect's centre sits at (_heroX, _heroY - 12) (UpdatePlayerVisualPosition); frame y grows downwards like _heroY
                float sx = size.x / sp.rect.width, sy = size.y / sp.rect.height;
                _muzzleOffset = new Vector2(
                    (_activeHeroSprites.muzzle.x - sp.rect.width * 0.5f) * sx,
                    -12f + (_activeHeroSprites.muzzle.y - sp.rect.height * 0.5f) * sy);
            }
        }

        public void SetupAlerts(Image vignette, GameObject chip, GameObject ammoHighlight, GameObject bossRoot, Image bossFill, TextMeshProUGUI[] bossPercentTxts, Sprite[] zombieBars)
        {
            zombieBarSprites = zombieBars;
            lowHpVignette = vignette;
            lowHpChip = chip;
            ammoBoxHighlight = ammoHighlight;
            bossBarRoot = bossRoot;
            bossBarFill = bossFill;
            bossBarPercentTexts = bossPercentTxts;
        }

        private void OnEnable()
        {
            StartMission();
        }

        private void OnDisable()
        {
            ReturnUnusedMagToInventory();
            ClearEntities();
            HideAlerts();
        }

        private void ReturnUnusedMagToInventory()
        {
            if (_currentMag > 0 && OutbreakUIManager.Instance != null)
            {
                OutbreakUIManager.Instance.RefundUnusedMagAmmo(_currentMag);
                _currentMag = 0;
            }
        }

        public void StartMission()
        {
            ReturnUnusedMagToInventory();
            ClearEntities();

            _missionNumber = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.SelectedMission : 1;

            // Switch stage background per mission (Missions 2, 4, 5 use MAP 2 · DUSK; Missions 1, 3 use MAP 1 · CITY)
            if (stageBgImage != null)
            {
                if (OutbreakUIManager.IsDuskMission(_missionNumber) && mission2BgSprite != null)
                    stageBgImage.sprite = mission2BgSprite;
                else if (defaultBgSprite != null)
                    stageBgImage.sprite = defaultBgSprite;
            }

            _heroX = 520f;
            _heroY = 815f;
            _facingRight = true;

            // Selected hero: frames (for the equipped gun, if the hero has them) + stats (ALEKK is the 1.0 reference)
            int hero = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.SelectedHeroIndex : 0;
            int gun = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.ActiveGunIndex : 0;
            _activeHeroSprites = PickHeroSprites(hero, gun);
            ApplyHeroFrameLayout();
            _maxHp = OutbreakUIManager.HeroMaxHp(hero);
            _moveSpeedScale = OutbreakUIManager.HeroSpeedScale(hero);
            _damageScale = OutbreakUIManager.HeroDamageScale(hero);
            _currentHp = _maxHp;
            if (heroImage != null && HasFrames(_activeHeroSprites)) heroImage.sprite = _activeHeroSprites.idle[0];

            _gunIndex = gun;
            switch (gun)
            {
                case 1: // HAZMAT assault rifle: fast, accurate, long range
                    _maxMag = 45; _bulletDamage = 42; _fireInterval = 0.11f; _pelletsPerShot = 1;
                    break;
                case 2: // BUTCHER shotgun: 7-pellet spread, short range, heavy knockback
                    _maxMag = 8; _bulletDamage = 16; _fireInterval = 0.55f; _pelletsPerShot = 7;
                    break;
                default: // LUCKY revolver
                    _maxMag = 30; _bulletDamage = 25; _fireInterval = 0.16f; _pelletsPerShot = 1;
                    break;
            }
            _bulletDamage = Mathf.Max(1, Mathf.RoundToInt(_bulletDamage * _damageScale));
            _missionFreeReserveAmmo = 0;

            // Show the equipped gun in the HUD weapon box (fit inside the box, whatever the art's aspect)
            Sprite gunSprite = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.EquippedGunSprite : null;
            if (hudWeaponImage != null && gunSprite != null)
            {
                hudWeaponImage.sprite = gunSprite;
                hudWeaponImage.preserveAspect = true;
            }
            if (OutbreakUIManager.Instance != null)
            {
                SetTextArray(weaponNameTexts, OutbreakUIManager.Instance.EquippedGunName);
            }

            if (OutbreakUIManager.Instance != null)
            {
                // Always grant at least 1 magazine of the equipped gun (30 LUCKY / 45 HAZMAT / 8 BUTCHER) at start;
                // any extra ammo above that must be bought in the SHOP!
                OutbreakUIManager.Instance.EnsureStarterAmmoForMission(_maxMag);
                _currentMag = OutbreakUIManager.Instance.ConsumeReserveAmmo(_maxMag);
            }
            else
            {
                _currentMag = _maxMag;
            }

            _reloadTimer = 0f;
            _reviveUsedThisGame = false;
            _ammoWarningShown = false;
            _lowHpWarned = false;
            _boss = null;
            _invulnerableTimer = 0f;
            _shootAnimTimer = 0f;
            _shootCooldown = 0f;
            _medkitCooldown = 0f;
            _animTime = 0f;
            _isDead = false;
            _matchEnded = false;
            _currentKills = 0;
            _currentWave = 1;
            _bossSpawned = false;
            _bossKilled = false;

            // Configure rules per mission
            switch (_missionNumber)
            {
                case 1: // EASY: KILL 20 ZOMBIE (90s)
                    _isSurvivalTimeMode = false;
                    _isBossMode = false;
                    _noMedkitMode = false;
                    _targetKills = 20;
                    _totalWaves = 3;
                    _totalMissionTime = 90f;
                    break;
                case 2: // NORMAL: SURVIVE 150 SEC (4 Waves Runners)
                    _isSurvivalTimeMode = true;
                    _isBossMode = false;
                    _noMedkitMode = false;
                    _targetKills = 40;
                    _totalWaves = 4;
                    _totalMissionTime = 150f;
                    break;
                case 3: // HARD: DEFEND BARRICADE (KILL 65, Keep HP > 50%)
                    _isSurvivalTimeMode = false;
                    _isBossMode = false;
                    _noMedkitMode = false;
                    _targetKills = 65;
                    _totalWaves = 5;
                    _totalMissionTime = 180f;
                    break;
                case 4: // EXPERT: SURVIVE TOXIC FOG (240s, No Medkit!)
                    _isSurvivalTimeMode = true;
                    _isBossMode = false;
                    _noMedkitMode = true;
                    _targetKills = 80;
                    _totalWaves = 6;
                    _totalMissionTime = 240f;
                    break;
                default: // NIGHTMARE: SLAY MUTANT BOSS (100 Zombie + Tyrant)
                    _isSurvivalTimeMode = false;
                    _isBossMode = true;
                    _noMedkitMode = false;
                    _targetKills = 30;
                    _totalWaves = 8;
                    _totalMissionTime = 300f;
                    break;
            }

            _medkits = _noMedkitMode ? 0 : (OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.OwnedMedkits : 2);

            _timeRemaining = _totalMissionTime;
            _spawnTimer = 0.8f;

            if (hpFillImage != null)
            {
                hpFillImage.type = Image.Type.Filled;
                hpFillImage.fillMethod = Image.FillMethod.Horizontal;
                hpFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            }
            if (objProgressFillImage != null)
            {
                objProgressFillImage.type = Image.Type.Filled;
                objProgressFillImage.fillMethod = Image.FillMethod.Horizontal;
                objProgressFillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            }

            UpdatePlayerVisualPosition();
            RefreshHUD();
            HideAlerts();
        }

        private void ClearEntities()
        {
            foreach (var b in _bullets)
            {
                if (b.rt != null) Destroy(b.rt.gameObject);
            }
            _bullets.Clear();

            foreach (var z in _zombies)
            {
                if (z.rt != null) Destroy(z.rt.gameObject);
                if (z.shadowRt != null) Destroy(z.shadowRt.gameObject);
            }
            _zombies.Clear();
        }

        private void Update()
        {
            if (OutbreakUIManager.Instance != null && OutbreakUIManager.Instance.ActiveModal != ModalType.None)
                return;

            float dt = Time.deltaTime;
            _animTime += dt;

            // Screen shake
            if (_shakeTimer > 0f)
            {
                _shakeTimer -= dt;
                if (gameplayWorld != null)
                {
                    gameplayWorld.anchoredPosition = new Vector2(
                        UnityEngine.Random.Range(-_shakeIntensity, _shakeIntensity),
                        UnityEngine.Random.Range(-_shakeIntensity, _shakeIntensity));
                }
            }
            else if (gameplayWorld != null)
            {
                gameplayWorld.anchoredPosition = Vector2.zero;
            }

            if (_matchEnded) return;

            if (!_isDead) OutbreakUIManager.Instance?.RecordPlayTime(dt);

            // Mission 4 Toxic Fog slow poison drain
            if (_missionNumber == 4 && !_isDead)
            {
                _currentHp = Mathf.Max(1f, _currentHp - dt * 0.8f);
            }

            // Timer countdown
            _timeRemaining -= dt;
            if (_timeRemaining <= 0f)
            {
                _timeRemaining = 0f;
                if (_isSurvivalTimeMode && !_isDead)
                {
                    TriggerVictory();
                    return;
                }
                else
                {
                    TriggerDefeat();
                    return;
                }
            }

            // Update Wave counter based on elapsed time
            float elapsedRatio = 1f - (_timeRemaining / Mathf.Max(1f, _totalMissionTime));
            _currentWave = Mathf.Clamp(1 + Mathf.FloorToInt(elapsedRatio * _totalWaves), 1, _totalWaves);

            HandlePlayerInput(dt);
            UpdateHeroAnimation(dt);
            UpdateSpawning(dt);
            UpdateBullets(dt);
            UpdateZombies(dt);
            SortEntitiesByDepth();
            RefreshHUD();
            UpdateAlerts();
        }

        private void HandlePlayerInput(float dt)
        {
            if (_isDead) return;

            if (_medkitCooldown > 0f)
            {
                _medkitCooldown -= dt;
            }

            if (_invulnerableTimer > 0f)
            {
                _invulnerableTimer -= dt;
                if (heroImage != null)
                {
                    bool flash = Mathf.FloorToInt(_invulnerableTimer * 14f) % 2 == 0;
                    heroImage.color = flash ? new Color(1f, 0.92f, 0.35f, 1f) : Color.white;
                }
            }
            else if (heroImage != null)
            {
                heroImage.color = Color.white;
            }

            // Reload timer
            if (_reloadTimer > 0f)
            {
                _reloadTimer -= dt;
                if (_reloadTimer <= 0f)
                {
                    CompleteReload();
                }
            }

            if (_shootCooldown > 0f) _shootCooldown -= dt;
            if (_shootAnimTimer > 0f) _shootAnimTimer -= dt;

            // 2.5D Movement: A/D (Left/Right) + W/S (Up/Down across the road!)
            float moveX = 0f;
            float moveY = 0f;
            if (GetKey(KeyCode.A) || GetKey(KeyCode.LeftArrow)) moveX -= 1f;
            if (GetKey(KeyCode.D) || GetKey(KeyCode.RightArrow)) moveX += 1f;
            if (GetKey(KeyCode.W) || GetKey(KeyCode.UpArrow)) moveY -= 1f;   // Up on screen = smaller Y
            if (GetKey(KeyCode.S) || GetKey(KeyCode.DownArrow)) moveY += 1f; // Down on screen = larger Y

            if (Mathf.Abs(moveX) > 0.01f || Mathf.Abs(moveY) > 0.01f)
            {
                // Normalize diagonal movement so diagonal speed stays balanced
                Vector2 dir = new Vector2(moveX, moveY);
                if (dir.sqrMagnitude > 1f) dir.Normalize();

                _heroX = Mathf.Clamp(_heroX + dir.x * MoveSpeedX * _moveSpeedScale * dt, 150f, 1770f);
                _heroY = Mathf.Clamp(_heroY + dir.y * MoveSpeedY * _moveSpeedScale * dt, MinWalkY, MaxWalkY);

                if (_shootAnimTimer <= 0f && Mathf.Abs(moveX) > 0.01f)
                {
                    _facingRight = moveX > 0f;
                }
                UpdatePlayerVisualPosition();
            }

            // Manual reload (R)
            if (GetKeyDown(KeyCode.R) && _currentMag < _maxMag && _reloadTimer <= 0f && GetTotalReserveAmmo() > 0)
            {
                StartReload();
            }

            // Heal shortcut (H or E)
            if (GetKeyDown(KeyCode.H) || GetKeyDown(KeyCode.E))
            {
                UseMedkit();
            }

            // Ammo box shortcut (Q)
            if (GetKeyDown(KeyCode.Q))
            {
                UseAmmoBox();
            }

            // Shooting (Left Mouse Click on battlefield or Spacebar)
            bool firePressed = GetKey(KeyCode.Space);
            if (GetMouseLeftButton() && !IsPointerOverInteractiveUI())
            {
                firePressed = true;
                float mouseStageX = GetMouseStageX();
                if (Mathf.Abs(mouseStageX - _heroX) > 20f)
                {
                    _facingRight = mouseStageX >= _heroX;
                    UpdatePlayerVisualPosition();
                }
            }

            if (firePressed && _shootCooldown <= 0f && _reloadTimer <= 0f)
            {
                FireBullet();
            }
        }

        private int GetTotalReserveAmmo()
        {
            int shopAmmo = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.OwnedAmmo : 0;
            return _missionFreeReserveAmmo + shopAmmo;
        }

        private void StartReload()
        {
            _reloadTimer = 1.0f;
            OutbreakUIManager.Instance?.PlayReloadSFX();
        }

        private void CompleteReload()
        {
            int needed = _maxMag - _currentMag;
            if (needed <= 0) return;

            int loaded = 0;
            if (OutbreakUIManager.Instance != null)
            {
                loaded = OutbreakUIManager.Instance.ConsumeReserveAmmo(needed);
            }

            _currentMag += loaded;
        }

        public void TriggerShootFromButton()
        {
            if (_isDead || _matchEnded || _shootCooldown > 0f || _reloadTimer > 0f) return;
            FireBullet();
        }

        public void UseMedkit()
        {
            if (_isDead || _matchEnded || _noMedkitMode || _medkitCooldown > 0f) return;
            if (_medkits <= 0 || _currentHp >= _maxHp) return;

            if (OutbreakUIManager.Instance != null)
            {
                if (!OutbreakUIManager.Instance.ConsumeMedkit()) return;
                _medkits = OutbreakUIManager.Instance.OwnedMedkits;
            }
            else
            {
                _medkits--;
            }

            // Balanced heal: +25 HP (25% of 100 Max HP bar) with 1.5s cooldown
            _currentHp = Mathf.Min(_maxHp, _currentHp + MedkitHeal);
            _medkitCooldown = 1.5f;
            OutbreakUIManager.Instance?.PlayHealSFX();
            ShowHudToast(ToastKind.Success, "HEALED!", OutbreakLocalization.TrF("+{0} HP restored.", MedkitHeal));
            RefreshHUD();
        }

        public void UseAmmoBox()
        {
            if (_isDead || _matchEnded || OutbreakUIManager.Instance == null) return;
            if (!OutbreakUIManager.Instance.OpenAmmoBox()) return;

            _ammoWarningShown = false;
            if (_currentMag <= 0 && _reloadTimer <= 0f) StartReload();
            else OutbreakUIManager.Instance.PlayAmmoPickupSFX();
            ShowHudToast(ToastKind.Success, "AMMO BOX OPENED!", OutbreakLocalization.TrF("+{0} ammo added.", OutbreakUIManager.AmmoBoxRounds));
            RefreshHUD();
        }

        private void FireBullet()
        {
            if (_currentMag <= 0)
            {
                if (GetTotalReserveAmmo() > 0)
                {
                    StartReload();
                }
                else
                {
                    // Completely out of ammo! Must buy more in the SHOP.
                    _shootCooldown = 0.35f;
                    OutbreakUIManager.Instance?.PlayDryFireSFX();
                }
                return;
            }

            _currentMag--;
            _shootCooldown = _fireInterval;
            _shootAnimTimer = 0.25f;

            if (_currentMag <= 0 && GetTotalReserveAmmo() > 0)
            {
                StartReload();
            }

            bool isShotgun = _pelletsPerShot > 1;
            OutbreakUIManager.Instance?.PlayShootSFX(_gunIndex);
            TriggerScreenShake(isShotgun ? 0.12f : 0.06f, isShotgun ? 7f : 3.5f);

            float dir = _facingRight ? 1f : -1f;
            float spawnX = _heroX + dir * _muzzleOffset.x;
            for (int i = 0; i < _pelletsPerShot; i++)
            {
                // Pellets fan out evenly over +/- PelletSpreadDeg (with a little jitter) so they reach the lanes above and below
                float angle = isShotgun
                    ? Mathf.Lerp(-PelletSpreadDeg, PelletSpreadDeg, (i + UnityEngine.Random.Range(0.25f, 0.75f)) / _pelletsPerShot)
                    : 0f;
                float speed = isShotgun ? PelletSpeed : BulletSpeed;
                float rad = angle * Mathf.Deg2Rad;
                float spawnY = _heroY + _muzzleOffset.y + UnityEngine.Random.Range(-5f, 5f);
                SpawnBullet(spawnX, spawnY, dir * speed * Mathf.Cos(rad), speed * Mathf.Sin(rad), isShotgun);
            }
        }

        private void SpawnBullet(float x, float y, float vx, float vy, bool pellet)
        {
            GameObject bObj = new GameObject(pellet ? "Pellet" : "Bullet", typeof(RectTransform), typeof(Image));
            bObj.transform.SetParent(gameplayWorld, false);
            RectTransform rt = bObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = pellet ? new Vector2(16f, 6f) : new Vector2(28f, 8f);
            rt.anchoredPosition = new Vector2(x, -y);
            // Stage Y points down while UI Y points up, so the streak's angle uses -vy
            rt.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(-vy, vx) * Mathf.Rad2Deg);

            Image img = bObj.GetComponent<Image>();
            img.color = pellet ? new Color(1f, 0.72f, 0.25f, 1f) : new Color(1f, 0.88f, 0.25f, 1f);
            img.raycastTarget = false;

            _bullets.Add(new ActiveBullet
            {
                rt = rt,
                x = x,
                y = y,
                vx = vx,
                vy = vy,
                damage = _bulletDamage,
                range = pellet ? PelletRange : 0f
            });
        }

        private void UpdateHeroAnimation(float dt)
        {
            CharacterSpriteSet heroSprites = _activeHeroSprites ?? this.heroSprites;
            if (heroImage == null || heroSprites == null) return;

            Sprite[] seq;
            float fps = 10f;

            if (_isDead)
            {
                seq = heroSprites.death;
                int idx = Mathf.Min(seq.Length - 1, Mathf.FloorToInt(_animTime * 8f));
                if (seq != null && seq.Length > 0) heroImage.sprite = seq[idx];
                return;
            }

            bool moving = GetKey(KeyCode.A) || GetKey(KeyCode.D) || GetKey(KeyCode.W) || GetKey(KeyCode.S)
                       || GetKey(KeyCode.LeftArrow) || GetKey(KeyCode.RightArrow) || GetKey(KeyCode.UpArrow) || GetKey(KeyCode.DownArrow);

            if (_shootAnimTimer > 0f && heroSprites.shootOrAttack != null && heroSprites.shootOrAttack.Length > 0)
            {
                seq = heroSprites.shootOrAttack;
                fps = 16f;
            }
            else if (moving && heroSprites.run != null && heroSprites.run.Length > 0)
            {
                seq = heroSprites.run;
                // Legs keep pace with the hero's speed: ALEKK 12 fps, ERIKA (SPD 280) ~14.3, HANK (SPD 180) ~9.2
                fps = 12f * _moveSpeedScale;
            }
            else
            {
                seq = heroSprites.idle;
                fps = 7f;
            }

            if (seq != null && seq.Length > 0)
            {
                int frame = Mathf.FloorToInt(_animTime * fps) % seq.Length;
                heroImage.sprite = seq[frame];
            }
        }

        private void UpdateSpawning(float dt)
        {
            _spawnTimer -= dt;
            if (_spawnTimer > 0f) return;

            // Spawn interval gets faster with higher missions and later waves
            float baseInterval = Mathf.Max(0.75f, 2.4f - _missionNumber * 0.28f - _currentWave * 0.08f);
            _spawnTimer = baseInterval * UnityEngine.Random.Range(0.75f, 1.2f);

            if (_zombies.Count >= 14) return;

            // In Mission 5 Boss Mode, spawn the Mutant Boss once player clears 8 zombies (or after 20s)
            if (_isBossMode && !_bossSpawned && (_currentKills >= 8 || (_totalMissionTime - _timeRemaining) > 20f))
            {
                _bossSpawned = true;
                SpawnZombie(true, true);
                TriggerScreenShake(0.35f, 10f);
                return;
            }

            // Pick Walker vs Heavy Zombie based on mission difficulty
            float heavyChance = Mathf.Clamp01(0.15f + (_missionNumber - 1) * 0.14f);
            bool spawnHeavy = UnityEngine.Random.value < heavyChance;
            SpawnZombie(spawnHeavy, false);
        }

        private void SpawnZombie(bool isHeavy, bool isBoss)
        {
            if (gameplayWorld == null) return;

            bool fromRight = UnityEngine.Random.value > 0.28f;
            float spawnX = fromRight ? 2020f : -100f;
            float spawnY = UnityEngine.Random.Range(MinWalkY + 10f, MaxWalkY - 10f);

            float scale = isBoss ? 1.65f : (isHeavy ? 1.08f : 0.95f);
            float w = (isHeavy ? 250f : 230f) * scale;
            float h = (isHeavy ? 235f : 210f) * scale;

            // Shadow
            GameObject shObj = new GameObject("ZombieShadow", typeof(RectTransform), typeof(Image));
            shObj.transform.SetParent(gameplayWorld, false);
            RectTransform shRt = shObj.GetComponent<RectTransform>();
            shRt.anchorMin = new Vector2(0f, 1f);
            shRt.anchorMax = new Vector2(0f, 1f);
            shRt.pivot = new Vector2(0.5f, 0.5f);
            shRt.sizeDelta = new Vector2(w * 0.65f, 26f * scale);
            Image shImg = shObj.GetComponent<Image>();
            shImg.sprite = heroShadowRect != null ? heroShadowRect.GetComponent<Image>()?.sprite : null;
            shImg.color = new Color(0f, 0f, 0f, 0.45f);
            shImg.raycastTarget = false;

            // Zombie body
            GameObject zObj = new GameObject(isBoss ? "MutantBoss" : (isHeavy ? "ZombieHeavy" : "ZombieWalker"), typeof(RectTransform), typeof(Image));
            zObj.transform.SetParent(gameplayWorld, false);
            RectTransform zRt = zObj.GetComponent<RectTransform>();
            zRt.anchorMin = new Vector2(0f, 1f);
            zRt.anchorMax = new Vector2(0f, 1f);
            zRt.pivot = new Vector2(0.5f, 0.5f);
            zRt.sizeDelta = new Vector2(w, h);

            Image zImg = zObj.GetComponent<Image>();
            CharacterSpriteSet set = isHeavy ? heavySprites : walkerSprites;
            if (set != null && set.walk != null && set.walk.Length > 0)
                zImg.sprite = set.walk[0];
            if (isBoss)
                zImg.color = new Color(1f, 0.65f, 0.65f, 1f);
            zImg.raycastTarget = false;

            // Overhead 8-segment HP bar; the boss has the big bar at the top of the HUD instead
            Image hpBarImg = null;
            if (!isBoss)
            {
                GameObject hpBarObj = new GameObject("HpBar", typeof(RectTransform), typeof(Image));
                hpBarObj.transform.SetParent(zRt, false);
                RectTransform hpBarRt = hpBarObj.GetComponent<RectTransform>();
                hpBarRt.anchorMin = new Vector2(0.5f, 1f);
                hpBarRt.anchorMax = new Vector2(0.5f, 1f);
                hpBarRt.pivot = new Vector2(0.5f, 0.5f);
                hpBarRt.sizeDelta = new Vector2(ZombieBarWidth, ZombieBarHeight);
                hpBarRt.anchoredPosition = new Vector2(0f, -10f);
                hpBarImg = hpBarObj.GetComponent<Image>();
                hpBarImg.sprite = ZombieBarSprite(1f);
                hpBarImg.raycastTarget = false;
            }

            int baseHp = isBoss
                ? 900
                : (_missionNumber == 1
                    ? (isHeavy ? 50 : 25)
                    : (isHeavy ? (80 + _missionNumber * 20) : (40 + _missionNumber * 10)));
            float baseSpd = isBoss ? 88f : (isHeavy ? UnityEngine.Random.Range(95f, 135f) : UnityEngine.Random.Range(130f, 195f + _missionNumber * 12f));

            var az = new ActiveZombie
            {
                rt = zRt,
                shadowRt = shRt,
                img = zImg,
                hpBar = hpBarImg,
                sprites = set,
                isHeavy = isHeavy,
                isBoss = isBoss,
                defaultFacesRight = isHeavy,
                x = spawnX,
                y = spawnY,
                speed = baseSpd,
                maxHp = baseHp,
                hp = baseHp,
                attackDamage = isBoss ? 22 : (isHeavy ? 12 : 7),
                animTime = UnityEngine.Random.Range(0f, 2f)
            };

            if (isBoss) _boss = az;
            UpdateZombieVisualPosition(az);
            _zombies.Add(az);
        }

        private void UpdateBullets(float dt)
        {
            for (int i = _bullets.Count - 1; i >= 0; i--)
            {
                var b = _bullets[i];
                b.x += b.vx * dt;
                b.y += b.vy * dt;
                if (b.range > 0f) b.traveled += Mathf.Sqrt(b.vx * b.vx + b.vy * b.vy) * dt;

                if (b.rt != null)
                {
                    b.rt.anchoredPosition = new Vector2(b.x, -b.y);
                }

                bool hit = false;
                for (int j = 0; j < _zombies.Count; j++)
                {
                    var z = _zombies[j];
                    if (z.isDead) continue;
                    float hitRadiusX = z.isBoss ? 95f : (z.isHeavy ? 62f : 52f);
                    float hitRadiusY = z.isBoss ? 105f : 68f;
                    if (Mathf.Abs(b.x - z.x) <= hitRadiusX && Mathf.Abs(b.y - (z.y - 22f)) <= hitRadiusY)
                    {
                        DamageZombie(z, b.damage, Mathf.Sign(b.vx));
                        hit = true;
                        break;
                    }
                }

                bool spent = b.range > 0f && b.traveled >= b.range;
                if (hit || spent || b.x < -120f || b.x > 2040f)
                {
                    if (b.rt != null) Destroy(b.rt.gameObject);
                    _bullets.RemoveAt(i);
                }
            }
        }

        private void DamageZombie(ActiveZombie z, int dmg, float pushDir)
        {
            z.hp -= dmg;
            z.hurtTimer = 0.16f;
            z.x += pushDir * (z.isBoss ? 4f : (z.isHeavy ? 12f : 22f));

            if (z.hpBar != null) z.hpBar.sprite = ZombieBarSprite((float)z.hp / z.maxHp);

            if (z.hp > 0)
            {
                OutbreakUIManager.Instance?.PlayHitZombieSFX();
            }

            if (z.hp <= 0 && !z.isDead)
            {
                z.isDead = true;
                z.deathTimer = 0f;
                if (z.hpBar != null) z.hpBar.gameObject.SetActive(false);

                _currentKills++;
                OutbreakUIManager.Instance?.RecordZombieKill();
                OutbreakUIManager.Instance?.PlayZombieDeathSFX();

                if (z.isBoss)
                {
                    _bossKilled = true;
                    TriggerScreenShake(0.4f, 12f);
                    TriggerVictory();
                    return;
                }

                if (!_isSurvivalTimeMode && !_isBossMode && _currentKills >= _targetKills)
                {
                    TriggerVictory();
                }
            }
        }

        private void UpdateZombies(float dt)
        {
            for (int i = _zombies.Count - 1; i >= 0; i--)
            {
                var z = _zombies[i];
                z.animTime += dt;

                if (z.isDead)
                {
                    z.deathTimer += dt;
                    if (z.sprites != null && z.sprites.death != null && z.sprites.death.Length > 0)
                    {
                        int idx = Mathf.Min(z.sprites.death.Length - 1, Mathf.FloorToInt(z.deathTimer * 8f));
                        z.img.sprite = z.sprites.death[idx];
                    }
                    if (z.deathTimer > 0.7f && z.img != null)
                    {
                        float alpha = Mathf.Clamp01(1f - (z.deathTimer - 0.7f) / 0.5f);
                        z.img.color = new Color(1f, 1f, 1f, alpha);
                    }
                    if (z.deathTimer >= 1.2f)
                    {
                        if (z.rt != null) Destroy(z.rt.gameObject);
                        if (z.shadowRt != null) Destroy(z.shadowRt.gameObject);
                        _zombies.RemoveAt(i);
                    }
                    continue;
                }

                float dx = _heroX - z.x;
                float dy = _heroY - z.y;
                float distX = Mathf.Abs(dx);
                float distY = Mathf.Abs(dy);
                bool moveRight = dx >= 0f;
                float attackRangeX = z.isBoss ? 110f : 72f;
                float attackRangeY = z.isBoss ? 75f : 48f;

                if (z.attackCooldown > 0f) z.attackCooldown -= dt;

                if (z.hurtTimer > 0f)
                {
                    z.hurtTimer -= dt;
                    if (z.sprites != null && z.sprites.hurt != null && z.sprites.hurt.Length > 0)
                    {
                        int idx = Mathf.FloorToInt(z.animTime * 10f) % z.sprites.hurt.Length;
                        z.img.sprite = z.sprites.hurt[idx];
                    }
                }
                else if (distX <= attackRangeX && distY <= attackRangeY && !_isDead)
                {
                    // Attack player
                    z.attackTimer += dt;
                    if (z.sprites != null && z.sprites.shootOrAttack != null && z.sprites.shootOrAttack.Length > 0)
                    {
                        int idx = Mathf.FloorToInt(z.attackTimer * 10f) % z.sprites.shootOrAttack.Length;
                        z.img.sprite = z.sprites.shootOrAttack[idx];
                    }

                    if (z.attackCooldown <= 0f)
                    {
                        z.attackCooldown = 0.85f;
                        OutbreakUIManager.Instance?.PlayZombieAttackSFX();
                        DamagePlayer(z.attackDamage);
                    }
                }
                else
                {
                    // Move toward player in 2.5D (both X and Y)
                    Vector2 moveDir = new Vector2(dx, dy * 1.35f);
                    if (moveDir.sqrMagnitude > 0.001f) moveDir.Normalize();

                    z.x += moveDir.x * z.speed * dt;
                    z.y = Mathf.Clamp(z.y + moveDir.y * (z.speed * 0.65f) * dt, MinWalkY, MaxWalkY);

                    Sprite[] moveSeq = (z.speed > 155f && z.sprites.run != null && z.sprites.run.Length > 0) ? z.sprites.run : z.sprites.walk;
                    if (moveSeq != null && moveSeq.Length > 0)
                    {
                        int idx = Mathf.FloorToInt(z.animTime * 9f) % moveSeq.Length;
                        z.img.sprite = moveSeq[idx];
                    }
                }

                // Flip zombie sprite so it faces the player
                if (z.rt != null)
                {
                    float scaleX = (moveRight == z.defaultFacesRight) ? 1f : -1f;
                    z.rt.localScale = new Vector3(scaleX, 1f, 1f);
                    if (z.hpBar != null)
                    {
                        z.hpBar.rectTransform.localScale = new Vector3(scaleX, 1f, 1f);
                    }
                }

                UpdateZombieVisualPosition(z);
            }
        }

        private void SortEntitiesByDepth()
        {
            if (gameplayWorld == null) return;

            // Keep BG_Game at index 0, shadows right above BG_Game, and sort characters by Y coordinate
            var chars = new List<(RectTransform rt, float y)>(_zombies.Count + 1);
            if (heroRect != null) chars.Add((heroRect, _heroY));
            for (int i = 0; i < _zombies.Count; i++)
            {
                if (_zombies[i].rt != null)
                    chars.Add((_zombies[i].rt, _zombies[i].y));
            }

            chars.Sort((a, b) => a.y.CompareTo(b.y));
            for (int i = 0; i < chars.Count; i++)
            {
                chars[i].rt.SetAsLastSibling();
            }
        }

        private void DamagePlayer(int dmg)
        {
            if (_isDead || _matchEnded || _invulnerableTimer > 0f) return;

            _currentHp = Mathf.Max(0f, _currentHp - dmg);
            OutbreakUIManager.Instance?.PlayHurtSFX();
            TriggerScreenShake(0.15f, 7f);

            // Mission 3 rule is "HP > 50%" of the hero's own max (ERIKA 80, ALEKK 100, HANK 160), not a flat 50 HP
            bool fatalThreshold = (_currentHp <= 0f) || (_missionNumber == 3 && _currentHp < _maxHp * 0.5f);
            if (fatalThreshold)
            {
                // Revive offer (MAX 1/GAME) if player owns a Revive item from Shop / Daily Chest!
                if (!_reviveUsedThisGame && OutbreakUIManager.Instance != null && OutbreakUIManager.Instance.OwnedRevives > 0)
                {
                    _reviveUsedThisGame = true;
                    RefreshHUD();
                    OutbreakUIManager.Instance.OpenRevivePopup();
                    return;
                }

                Die();
            }
        }

        public void AcceptRevive()
        {
            if (OutbreakUIManager.Instance == null || !OutbreakUIManager.Instance.ConsumeRevive())
            {
                Die();
                return;
            }

            _currentHp = _maxHp;
            _invulnerableTimer = 2.6f;
            OutbreakUIManager.Instance.PlayHealSFX();
            TriggerScreenShake(0.3f, 11f);

            // Push nearby zombies away on revive shockwave
            for (int i = 0; i < _zombies.Count; i++)
            {
                var z = _zombies[i];
                if (z.isDead) continue;
                float pushDir = (z.x >= _heroX) ? 1f : -1f;
                if (Mathf.Abs(z.x - _heroX) < 320f)
                {
                    z.x += pushDir * 190f;
                    z.hurtTimer = 0.45f;
                }
            }
            ShowHudToast(ToastKind.Success, "REVIVED!", OutbreakLocalization.Tr("Back in the fight with full HP."));
            RefreshHUD();
        }

        public void DeclineRevive()
        {
            Die();
        }

        private void Die()
        {
            _isDead = true;
            _animTime = 0f;
            Invoke(nameof(TriggerDefeat), 0.85f);
        }

        private void TriggerVictory()
        {
            if (_matchEnded) return;
            _matchEnded = true;
            ReturnUnusedMagToInventory();
            HideAlerts();

            string killsText = _isSurvivalTimeMode || _isBossMode ? _currentKills.ToString() : $"{_currentKills}/{_targetKills}";
            OutbreakUIManager.Instance?.CompleteCurrentMission(
                _totalMissionTime - _timeRemaining, _timeRemaining, Mathf.CeilToInt(_currentHp), killsText, _isSurvivalTimeMode);
        }

        private void TriggerDefeat()
        {
            if (_matchEnded) return;
            _matchEnded = true;
            ReturnUnusedMagToInventory();
            HideAlerts();
            OutbreakUIManager.Instance?.FailCurrentMission(_currentKills, _currentWave, _timeRemaining <= 0f, ObjectiveProgress());
        }

        private float ObjectiveProgress()
        {
            if (_isBossMode) return _bossKilled ? 1f : (_bossSpawned ? 0.75f : Mathf.Clamp01(_currentKills / 8f) * 0.5f);
            if (_isSurvivalTimeMode) return Mathf.Clamp01(1f - (_timeRemaining / Mathf.Max(1f, _totalMissionTime)));
            return Mathf.Clamp01((float)_currentKills / Mathf.Max(1, _targetKills));
        }

        // Low HP: pulsing red vignette + "LOW HP! [E] HEAL" chip. Out of ammo: red count, toast, Q button highlighted.
        private void UpdateAlerts()
        {
            bool lowHp = !_isDead && _currentHp < _maxHp * LowHpRatio;
            if (lowHpVignette != null)
            {
                if (lowHpVignette.gameObject.activeSelf != lowHp) lowHpVignette.gameObject.SetActive(lowHp);
                if (lowHp) lowHpVignette.color = new Color(1f, 1f, 1f, 0.65f + 0.35f * Mathf.Sin(Time.time * 5f));
            }
            bool canHeal = !_noMedkitMode && _medkits > 0;
            if (lowHpChip != null) lowHpChip.SetActive(lowHp && canHeal);
            if (lowHp && !_lowHpWarned)
            {
                ShowHudToast(ToastKind.Danger, "LOW HP!", OutbreakLocalization.Tr(canHeal ? "Press E to use a medkit." : "No medkits left!"));
            }
            _lowHpWarned = lowHp;

            OutbreakUIManager mgr = OutbreakUIManager.Instance;
            int boxes = mgr != null ? mgr.OwnedAmmoBoxes : 0;
            bool outOfAmmo = _currentMag <= 0 && _reloadTimer <= 0f && GetTotalReserveAmmo() <= 0;
            if (ammoBoxHighlight != null) ammoBoxHighlight.SetActive(outOfAmmo && boxes > 0);
            if (outOfAmmo && !_ammoWarningShown)
            {
                _ammoWarningShown = true;
                ShowHudToast(ToastKind.Warning, "OUT OF AMMO!", OutbreakLocalization.Tr(boxes > 0 ? "Press Q to open an AMMO BOX." : "Buy an AMMO BOX in the SHOP."));
            }

            bool bossAlive = _boss != null && !_boss.isDead;
            if (bossBarRoot != null && bossBarRoot.activeSelf != bossAlive) bossBarRoot.SetActive(bossAlive);
            if (bossAlive)
            {
                float ratio = Mathf.Clamp01((float)_boss.hp / _boss.maxHp);
                if (bossBarFill != null) bossBarFill.fillAmount = ratio;
                SetTextArray(bossBarPercentTexts, Mathf.CeilToInt(ratio * 100f) + "%");
            }
        }

        private void HideAlerts()
        {
            if (lowHpVignette != null) lowHpVignette.gameObject.SetActive(false);
            if (lowHpChip != null) lowHpChip.SetActive(false);
            if (ammoBoxHighlight != null) ammoBoxHighlight.SetActive(false);
            if (bossBarRoot != null) bossBarRoot.SetActive(false);
        }

        // Below the timer, or below the boss bar while the boss is alive
        private void ShowHudToast(ToastKind kind, string title, string line)
        {
            float y = _boss != null && !_boss.isDead ? BossToastY : DefaultToastY;
            OutbreakUIManager.Instance?.ShowToast(kind, OutbreakLocalization.Tr(title), line, y);
        }

        // Rounds up, so a zombie that's still standing always keeps at least one lit segment
        private Sprite ZombieBarSprite(float ratio)
        {
            if (zombieBarSprites == null || zombieBarSprites.Length == 0) return null;
            int full = zombieBarSprites.Length - 1;
            return zombieBarSprites[Mathf.Clamp(Mathf.CeilToInt(ratio * full), 0, full)];
        }

        private void UpdatePlayerVisualPosition()
        {
            if (heroRect != null)
            {
                heroRect.anchoredPosition = new Vector2(_heroX, -(_heroY - 12f));
                heroRect.localScale = new Vector3(_facingRight ? 1f : -1f, 1f, 1f);
            }
            if (heroShadowRect != null)
            {
                heroShadowRect.anchoredPosition = new Vector2(_heroX, -(_heroY + 95f));
            }
        }

        private static void UpdateZombieVisualPosition(ActiveZombie z)
        {
            if (z.rt != null)
            {
                z.rt.anchoredPosition = new Vector2(z.x, -(z.y - 10f));
            }
            if (z.shadowRt != null)
            {
                z.shadowRt.anchoredPosition = new Vector2(z.x, -(z.y + 92f));
            }
        }

        private void RefreshHUD()
        {
            int hpInt = Mathf.CeilToInt(_currentHp);
            SetTextArray(hpValueTexts, hpInt.ToString());
            if (hpFillImage != null)
            {
                hpFillImage.fillAmount = Mathf.Clamp01(_currentHp / _maxHp);
            }

            int reserve = GetTotalReserveAmmo();
            int totalAmmoLeft = _currentMag + reserve;
            SetTextArray(ammoCountTexts, _reloadTimer > 0f ? ".." : _currentMag.ToString());
            bool noAmmo = totalAmmoLeft <= 0 && _reloadTimer <= 0f;
            if (ammoCountTexts != null)
            {
                foreach (var t in ammoCountTexts)
                {
                    if (t != null && !t.name.EndsWith("_Shadow")) t.color = noAmmo ? new Color(1f, 0.353f, 0.353f, 1f) : Color.white;
                }
            }
            if (ammoLabelText != null)
            {
                ammoLabelText.color = noAmmo ? new Color(1f, 0.541f, 0.541f, 1f) : new Color(0.604f, 0.604f, 0.627f, 1f);
                if (_invulnerableTimer > 0f)
                    ammoLabelText.text = OutbreakLocalization.Tr("REVIVED!");
                else if (_reloadTimer > 0f)
                    ammoLabelText.text = OutbreakLocalization.Tr("RELOADING");
                else if (totalAmmoLeft <= 0)
                    ammoLabelText.text = OutbreakLocalization.Tr("NO AMMO!");
                else
                    ammoLabelText.text = reserve > 0 ? $"AMMO (+{reserve})" : "AMMO";
            }

            if (!_noMedkitMode && OutbreakUIManager.Instance != null)
            {
                _medkits = OutbreakUIManager.Instance.OwnedMedkits;
            }
            SetTextArray(medkitCountTexts, _noMedkitMode ? "X" : _medkits.ToString());
            if (OutbreakUIManager.Instance != null)
            {
                SetTextArray(ammoBoxCountTexts, OutbreakUIManager.Instance.OwnedAmmoBoxes.ToString());
            }

            string progressStr;
            if (_isBossMode)
            {
                progressStr = _bossKilled ? OutbreakLocalization.Tr("SLAIN") : (_bossSpawned ? OutbreakLocalization.Tr("BOSS!") : $"{_currentKills}/8");
            }
            else if (_isSurvivalTimeMode)
            {
                progressStr = $"WAVE {_currentWave}/{_totalWaves}";
            }
            else
            {
                progressStr = $"{_currentKills}/{_targetKills}";
            }

            if (objProgressFillImage != null)
            {
                objProgressFillImage.fillAmount = ObjectiveProgress();
            }

            OutbreakUIManager.Instance?.UpdateLiveHUD(progressStr, Mathf.CeilToInt(_timeRemaining));
        }

        private void TriggerScreenShake(float duration, float intensity)
        {
            _shakeTimer = duration;
            _shakeIntensity = intensity;
        }

        private static void SetTextArray(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            foreach (var t in arr)
            {
                if (t != null) t.text = val;
            }
        }

        // Cross-Input-System helpers (works whether Project uses Unity Input System or Legacy Input Manager)
        private static bool GetKey(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                switch (key)
                {
                    case KeyCode.A: if (Keyboard.current.aKey.isPressed) return true; break;
                    case KeyCode.D: if (Keyboard.current.dKey.isPressed) return true; break;
                    case KeyCode.W: if (Keyboard.current.wKey.isPressed) return true; break;
                    case KeyCode.S: if (Keyboard.current.sKey.isPressed) return true; break;
                    case KeyCode.LeftArrow: if (Keyboard.current.leftArrowKey.isPressed) return true; break;
                    case KeyCode.RightArrow: if (Keyboard.current.rightArrowKey.isPressed) return true; break;
                    case KeyCode.UpArrow: if (Keyboard.current.upArrowKey.isPressed) return true; break;
                    case KeyCode.DownArrow: if (Keyboard.current.downArrowKey.isPressed) return true; break;
                    case KeyCode.Space: if (Keyboard.current.spaceKey.isPressed) return true; break;
                    case KeyCode.R: if (Keyboard.current.rKey.isPressed) return true; break;
                    case KeyCode.H: if (Keyboard.current.hKey.isPressed) return true; break;
                    case KeyCode.E: if (Keyboard.current.eKey.isPressed) return true; break;
                }
            }
#endif
            try { return Input.GetKey(key); }
            catch { return false; }
        }

        private static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null)
            {
                switch (key)
                {
                    case KeyCode.A: if (Keyboard.current.aKey.wasPressedThisFrame) return true; break;
                    case KeyCode.D: if (Keyboard.current.dKey.wasPressedThisFrame) return true; break;
                    case KeyCode.W: if (Keyboard.current.wKey.wasPressedThisFrame) return true; break;
                    case KeyCode.S: if (Keyboard.current.sKey.wasPressedThisFrame) return true; break;
                    case KeyCode.LeftArrow: if (Keyboard.current.leftArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.RightArrow: if (Keyboard.current.rightArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.UpArrow: if (Keyboard.current.upArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.DownArrow: if (Keyboard.current.downArrowKey.wasPressedThisFrame) return true; break;
                    case KeyCode.Space: if (Keyboard.current.spaceKey.wasPressedThisFrame) return true; break;
                    case KeyCode.R: if (Keyboard.current.rKey.wasPressedThisFrame) return true; break;
                    case KeyCode.H: if (Keyboard.current.hKey.wasPressedThisFrame) return true; break;
                    case KeyCode.E: if (Keyboard.current.eKey.wasPressedThisFrame) return true; break;
                    case KeyCode.Q: if (Keyboard.current.qKey.wasPressedThisFrame) return true; break;
                }
            }
#endif
            try { return Input.GetKeyDown(key); }
            catch { return false; }
        }

        private static bool GetMouseLeftButton()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null && Mouse.current.leftButton.isPressed)
                return true;
#endif
            try { return Input.GetMouseButton(0); }
            catch { return false; }
        }

        private static Vector2 GetMouseScreenPos()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current != null)
                return Mouse.current.position.ReadValue();
#endif
            try { return Input.mousePosition; }
            catch { return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f); }
        }

        private static float GetMouseStageX()
        {
            Vector2 mp = GetMouseScreenPos();
            float normX = Mathf.Clamp01(mp.x / Mathf.Max(1f, Screen.width));
            return normX * 1920f;
        }

        private static bool IsPointerOverInteractiveUI()
        {
            Vector2 mp = GetMouseScreenPos();
            float mx = mp.x / Mathf.Max(1f, Screen.width) * 1920f;
            float my = (1f - mp.y / Mathf.Max(1f, Screen.height)) * 1080f;
            if (mx > 1700f && my < 180f) return true; // pause button
            if (mx < 330f && my > 850f) return true;  // medkit & ammo box buttons
            return false;
        }
    }
}
