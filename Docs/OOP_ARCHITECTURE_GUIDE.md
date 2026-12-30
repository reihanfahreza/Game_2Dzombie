# Panduan Arsitektur OOP — Game OUTBREAK (2D Zombie Survival)

> Dokumen ini disusun khusus untuk memenuhi revisi mata kuliah **Pemrograman Berorientasi Objek (TP304 — DIV Teknologi Permainan, Politeknik Negeri Batam)** sesuai silabus RPS Minggu 3–14 (Dosen Pengampu: **Noper Ardi** & **Syaprilla Donata**).
> Diperbarui mencakup arsitektur **7 Hero = 7 Senjata Khas (termasuk ALEKK Crimson Fire Axe & ERIKA Cyber Katana)**, sistem **Upgrade Hero (`IUpgradeable` LV.1 → LV.5)**, **Events Hub (`IEventMinigame`)**, serta **7 Hero Ultimate Skills (`IHeroUltimate` + `ObjectPool<T>` VFX + Persona Cut-In)**.

---

## 1. Ringkasan Perubahan (Sebelum vs Sesudah Refactor OOP + 7-Hero Upgrade)

Sebelumnya, logika game menumpuk pada sedikit file raksasa (monolitik) sehingga sulit dibaca dan belum memisahkan tanggung jawab antar-class:

| Metrik Kode (`Assets/Scripts/`) | Sebelum Revisi | Sesudah Revisi OOP + 7-Hero Upgrade |
|---|---|---|
| Jumlah file C# | **10 file** (monolitik) | **104 file** (terstruktur ketat per class & Single Responsibility) |
| Ukuran file terbesar | `OutbreakUIManager.cs` (**3.490 baris**)<br>`OutbreakGameplayController.cs` (**2.051 baris**)<br>`OutbreakMenuV13Controller.cs` (**1.675 baris**)<br>`OutbreakLocalization.cs` (**1.234 baris**) | Rata-rata **19–325 baris** per class<br>Coordinator terbesar: `OutbreakGameplayController.cs` (**658 baris**)<br>Events Hub & Tutorial dipecah rapi jadi `299–325 baris` per bagian<br>Engine lokalisasi: `OutbreakLocalization.cs` (**126 baris**) |
| Hierarki Class & Interface | Semua logika di `if/else` dan `switch` dalam 1 file | **7 Interface** (`IDamageable`, `IAttacker`, `IUsableItem`, `IAudioService`, `IUpgradeable`, `IEventMinigame`, `IHeroUltimate`) + **6 Abstract Class** + **26 Subclass Polimorfik** + **14+ Sistem Modular** |
| Roster Hero & Senjata | 3 Hero terpisah dari 5 Senjata | **7 Hero = 7 Senjata Khas + 7 Ultimate** (`ALEKK/CRIMSON AXE`, `ERIKA/CYBER KATANA`, `REX/BUTCHER`, `VEX/HAZMAT`, `LUNA/PHANTOM`, `NOVA/INFERNO`, `HANK/VULCAN`) + **Upgrade LV.1–LV.5** |
| Komentar & Keterbacaan | Minim keterangan fungsi | Setiap class dan method inti memiliki komentar XML Bahasa Indonesia yang menjelaskan peran & pilar OOP-nya |
| Kompatibilitas Scene Unity | — | **100% utuh** (`0` Missing Script di `OutbreakUIScene.unity`, semua automated & Play-Mode test **PASS**) |

---

## 2. Struktur Folder `Assets/Scripts/`

Kode dipisahkan menjadi **4 layer (lapisan)** sesuai prinsip *Separation of Concerns* & *Single Responsibility*:

```text
Assets/Scripts/
├── Core/                           # Kontrak abstrak, entitas induk, & model data murni
│   ├── Interfaces/
│   │   ├── IDamageable.cs          # Kontrak objek yang bisa menerima damage (Player & Zombie)
│   │   ├── IAttacker.cs            # Kontrak objek yang bisa menyerang (Senjata & Zombie)
│   │   ├── IUsableItem.cs          # Kontrak item konsumsi (Medkit, AmmoBox, Revive)
│   │   ├── IAudioService.cs        # Kontrak layanan audio (Loose Coupling SFX & BGM)
│   │   ├── IUpgradeable.cs         # Kontrak entitas yang dapat di-upgrade bertingkat (LV 1..5)
│   │   ├── IEventMinigame.cs       # Kontrak minigame Events Hub & EventRewardPayload
│   │   └── IHeroUltimate.cs        # Kontrak 7 Skill Ultimate Hero & UltimateVisualBank
│   ├── Entities/
│   │   └── CharacterEntity.cs      # Abstract Parent Class untuk PlayerSurvivor & ZombieEnemy
│   └── Models/
│       ├── OutbreakEase.cs         # Kurva easing game-feel (OutCubic, OutBack, InOutQuad)
│       ├── CharacterSpriteSet.cs   # Data frame animasi sprite & titik moncong (muzzle)
│       ├── GameEnums.cs            # Enum layar, modal, toast, dan jenis zombie
│       ├── HeroProfile.cs          # Data profil, aturan scaling level & katalog 7 Hero
│       ├── WeaponCatalog.cs        # Data spesifikasi & katalog 7 Senjata Khas (bound ke Hero)
│       ├── MissionRuleConfig.cs    # Aturan & target untuk Misi 1 sampai Misi 5
│       ├── GameGuideCatalog.cs     # Data ensiklopedia Survival Guide & profil tim
│       └── EventShopCatalog.cs     # Data 6 hadiah eksklusif Event Shop (Cash, Crate, Upgrade Core, LUNA, NOVA)
│
├── Gameplay/                       # Seluruh mekanik pertempuran 2.5D
│   ├── OutbreakGameplayController.cs   # Koordinator Game Loop (Composition + Zero-GC Depth Sorter)
│   ├── OutbreakGameplayController.EditorSetup.cs # Wiring referensi Scene/Sprite khusus Editor
│   ├── Player/
│   │   ├── PlayerInputReader.cs        # Membaca input Keyboard (WASD, R, E, Q, Spasi) & Mouse
│   │   ├── PlayerSurvivor.cs           # Entitas Hero (turunan CharacterEntity, scaling level + Toxic Resist)
│   │   ├── PlayerMovementController.cs # Fungsi menggerakkan Hero di jalur 2.5D & arah hadap
│   │   └── PlayerWeaponController.cs   # Fungsi MENEMBAK, RELOAD, magasin terskala level, & cooldown
│   ├── Weapons/                        # Hierarki Polimorfik 7 Senjata Khas
│   │   ├── WeaponBase.cs               # Abstract Parent Class (: IAttacker) + scaling Hero Level
│   │   ├── CrimsonAxeWeapon.cs         # Subclass 0 (ALEKK): Override -> Lempar Kapak Pemadam berputar tembus 2 zombie!
│   │   ├── HazmatRifle.cs              # Subclass 1 (VEX): Bio-Rifle (Day 7 Chest eksklusif)
│   │   ├── ButcherShotgun.cs           # Subclass 2 (REX): Override -> 7 pellet menyebar!
│   │   ├── CyberKatanaWeapon.cs        # Subclass 3 (ERIKA): Override -> Gelombang tebasan Katana cyan tembus 3 zombie!
│   │   ├── VulcanLmg.cs                # Subclass 4 (HANK): Heavy Minigun 80 peluru
│   │   ├── PhantomSniper.cs            # Subclass 5 (LUNA): Override -> peluru tembus 3 zombie (Piercing Rail)!
│   │   ├── InfernoLauncher.cs          # Subclass 6 (NOVA): Override -> proyektil api ledakan AoE 115px!
│   │   ├── BulletProjectile.cs         # Entitas 1 proyektil (piercing, splash, sprite & spin rotation)
│   │   └── WeaponFactory.cs            # Factory pembuat objek WeaponBase sesuai indeks 0..6
│   ├── Ultimates/                      # Hierarki Polimorfik 7 Skill Ultimate [F]
│   │   ├── HeroUltimateBase.cs         # Abstract Parent Class (: IHeroUltimate) + pooled sprite lifecycle
│   │   ├── AlekkCrimsonAxeUltimate.cs  # Subclass 0: Crimson Axe Storm (Boomerang Fire Axe Vortex!)
│   │   ├── ErikaKatanaBlitzUltimate.cs # Subclass 1: Cyber Katana Blitz (Invulnerable Dash + Klona + 3x X-Slash!)
│   │   ├── RexBreachShockwaveUltimate.cs # Subclass 2: Breach Shockwave (SWAT Mine + Knockback + STUN 2.5s!)
│   │   ├── VexBioPurgeUltimate.cs      # Subclass 3: Bio-Purge Nova (Toxic Skull Cloud Slow/DoT + Heal +25 HP!)
│   │   ├── LunaOrbitalRailgunUltimate.cs # Subclass 4: Orbital Railgun (Full-screen Purple Laser -450 Boss Crit!)
│   │   ├── NovaNapalmAirstrikeUltimate.cs # Subclass 5: Napalm Airstrike (5 Shark-Tooth Rockets + Comic Fireballs!)
│   │   ├── HankIronJuggernautUltimate.cs # Subclass 6: Iron Juggernaut (Hex Shield -60% DMG + Unlimited 2x ROF!)
│   │   └── HeroUltimateFactory.cs      # Factory pembuat objek HeroUltimateBase sesuai Hero 0..6
│   ├── Enemies/                        # Hierarki Polimorfik 6 Musuh Zombie & Boss
│   │   ├── ZombieEnemy.cs              # Abstract Parent Class (: CharacterEntity, IAttacker)
│   │   ├── WalkerZombie.cs             # Subclass: Zombie standar (M1–M5)
│   │   ├── RunnerZombie.cs             # Subclass: Pelari cepat (override animasi lari)
│   │   ├── HeavyZombie.cs              # Subclass: Tank HP tebal & tahan knockback
│   │   ├── RiotZombie.cs               # Subclass: SWAT berzirah (override HurtDuration singkat)
│   │   ├── ToxicZombie.cs              # Subclass: Override OnDeath -> ledakan racun area!
│   │   ├── MutantBossZombie.cs         # Subclass: Boss Misi 5 (override OnDamaged -> Enrage <= 50% HP!)
│   │   └── ZombieSpawner.cs            # Mengelola koleksi polimorfik List<ZombieEnemy> & wave spawn
│   ├── Items/                          # Hierarki Polimorfik Item Konsumsi
│   │   ├── ConsumableItemBase.cs       # Abstract Parent Class (: IUsableItem)
│   │   ├── MedkitItem.cs               # Tombol [E]: pulihkan +25 HP & cooldown
│   │   ├── AmmoBoxItem.cs              # Tombol [Q]: buka kotak +30 peluru cadangan
│   │   └── ReviveItem.cs               # Bangkit 1x/misi dengan HP penuh + shockwave
│   ├── Events/                         # Hierarki Polimorfik 3 Minigame OUTBREAK Events Hub
│   │   ├── EventMinigameBase.cs        # Abstract Parent Class (: IEventMinigame)
│   │   ├── DeadeyeRangeEvent.cs        # Subclass 1: Latihan tembak zombie 30 detik (Easy/Normal/Hard)
│   │   ├── SignalDecryptEvent.cs       # Subclass 2: Puzzle Word Radar 9x9 (4 arah: —, |, /, \)
│   │   └── OutbreakGridEvent.cs        # Subclass 3: Duel taktis Bo3 3x3 Helm Merah vs Zombie AI
│   └── Systems/
│       ├── BulletSystem.cs             # Pergerakan peluru, Piercing deduplication, Splash AoE & Boss Hit Energy
│       ├── CombatVfxSystem.cs          # Screen shake, ledakan asam Toxic & ledakan api Inferno
│       ├── HeroUltimateSystem.cs       # Koordinator Energy 0..100, aktivasi [F] & Hit-Stop
│       ├── UltimateVfxPool.cs          # ObjectPool<Image> VFX 2D komik, burst, & popup crit
│       ├── UltimateHudPresenter.cs     # Presenter smooth Energy Bar, tombol oktagonal [F] & Cut-In Banner
│       ├── MissionSessionManager.cs    # Timer misi (MM:SS), penghitung wave/kill, aturan menang/kalah
│       ├── CombatTrainingManager.cs    # Alur 4 langkah tutorial latihan tempur pemain baru
│       └── GameplayHudPresenter.cs     # Update Smooth HP Bar, 3-Chip HUD (Wave, Enemy, Time, LV, Ammo)
│
├── Systems/                        # Layanan global lintas layar (Economy, Audio, Progression)
│   ├── Audio/
│   │   ├── GameAudioService.cs         # Implementasi IAudioService (7 SFX senjata, zombie, UI, BGM)
│   │   └── ProceduralAudioGenerator.cs # Synthesizer audio cadangan (termasuk Sniper & Inferno flame)
│   ├── Economy/
│   │   ├── HeroUpgradeSlot.cs          # Implementasi IUpgradeable: simpan & validasi LV 1..5 per Hero
│   │   ├── PlayerInventory.cs          # Enkapsulasi Cash, Event Tokens, item, 7 Hero + Signature Weapon & Upgrade
│   │   ├── EventShopService.cs         # Layanan penukaran Event Token -> 6 hadiah eksklusif Event Shop
│   │   └── DailyRewardManager.cs       # Logika hadiah harian 7 hari (Day 7 membuka Hero VEX + HAZMAT)
│   ├── Progression/
│   │   └── MissionProgressionManager.cs# Progres buka misi 1–5, bintang terbaik, & rekor waktu
│   └── Localization/
│       ├── LocalizationDictionaryId.cs # Kamus Bahasa Indonesia (data terpisah dari mesin)
│       └── LocalizationDictionaryZh.cs # Kamus Bahasa Mandarin / 中文 (data terpisah)
│
└── UI/                             # Tampilan antarmuka Unity (uGUI + TextMeshPro)
    ├── Models/                         # Model serialisasi komponen UI (ButtonSkin, ShopCardUI, dll.)
    ├── OutbreakUIManager*.cs           # 7 file partial terfokus (Navigasi, Shop/Daily, Arsenal+Upgrade, Audio, Modal)
    ├── OutbreakMenuV13Controller*.cs   # 4 file partial terfokus (Lobby, Mission/Daily, Profile, Survival Guide)
    ├── OutbreakLocalization.cs         # Mesin ganti bahasa (EN / ID / ZH)
    ├── OutbreakButton.cs / OutbreakSwitch.cs
    ├── OutbreakLoadingScreen.cs / OutbreakMissionLoadingScreen.cs
    ├── OutbreakHeroCardAnimator.cs     # Tema animasi kartu untuk 7 Hero
    ├── OutbreakPinSonarAnimator.cs     # Animasi Sonar Pulse 60fps pada Pin Misi
    ├── OutbreakEventsController*.cs    # 4 file partial terfokus (Core, DeadeyeRange, SignalDecrypt, GridAndShop)
    └── OutbreakTutorialOverlay*.cs     # 3 file partial terfokus (Core, WelcomeAnim 60fps, TrainingAndTour)
```

---

## 3. UML Class Diagram (Materi Minggu 8–9 TP304)

Diagram berikut menunjukkan relasi **Inheritance (`<|--`)**, **Interface Realization (`<|..`)**, **Composition (`*--`)**, **Aggregation (`o--`)**, dan **Dependency (`..>`)** pada sistem Gameplay, Economy/Upgrade, & Services OUTBREAK:

```mermaid
classDiagram
    %% === INTERFACES (Minggu 7) ===
    class IDamageable {
        <<interface>>
        +float CurrentHp
        +int MaxHp
        +bool IsAlive
        +TakeDamage(int damage)
    }

    class IAttacker {
        <<interface>>
        +int AttackDamage
        +Attack(IDamageable target)
    }

    class IUsableItem {
        <<interface>>
        +string ItemName
        +string HotkeyLabel
        +bool CanUse()
        +bool Use()
    }

    class IAudioService {
        <<interface>>
        +PlayShootSfx(int gunIndex)
        +PlayReloadSfx()
        +PlayHitZombieSfx()
        +PlayHealSfx()
    }

    class IUpgradeable {
        <<interface>>
        +int CurrentLevel
        +int MaxLevel
        +bool IsMaxLevel
        +int NextUpgradeCost
        +bool CanUpgrade(int availableCash)
        +bool TryUpgrade(ref int availableCash)
    }

    %% === CHARACTER INHERITANCE (Minggu 5 & 6) ===
    class CharacterEntity {
        <<abstract>>
        #int _maxHp
        #float _currentHp
        #float _posX
        #float _posY
        #bool _isDead
        +TakeDamage(int damage)
        +TakeDamage(int damage, float knockbackDirX)
        +Heal(float amount)
        #OnDamaged(int damage)*
        #OnDeath()*
        +SyncVisualPosition()*
    }

    class PlayerSurvivor {
        +HeroProfile Profile
        +int HeroLevel
        +float MoveSpeedScale
        +float ToxicFogResistance
        +TakeDamage(int damage)
        +ReviveWithFullHp(float seconds)
        +GetWorldMuzzlePosition() Vector2
    }

    class ZombieEnemy {
        <<abstract>>
        #float _moveSpeed
        #int _attackDamage
        +ZombieKind Kind*
        +float HurtDuration
        +Attack(IDamageable target)
        +UpdateBehavior(float dt, PlayerSurvivor player)
    }

    class WalkerZombie
    class RunnerZombie {
        +ShouldUseRunAnimation()
    }
    class HeavyZombie {
        +IsHeavy()
    }
    class RiotZombie {
        +HurtDuration = 0.10f
    }
    class ToxicZombie {
        +OnDeath() ToxicExplosion
    }
    class MutantBossZombie {
        +OnDamaged() EnrageAt50Percent
    }

    IDamageable <|.. CharacterEntity
    CharacterEntity <|-- PlayerSurvivor
    CharacterEntity <|-- ZombieEnemy
    IAttacker <|.. ZombieEnemy
    ZombieEnemy <|-- WalkerZombie
    ZombieEnemy <|-- RunnerZombie
    ZombieEnemy <|-- HeavyZombie
    ZombieEnemy <|-- RiotZombie
    ZombieEnemy <|-- ToxicZombie
    ZombieEnemy <|-- MutantBossZombie

    %% === WEAPON INHERITANCE (7 SIGNATURE WEAPONS) ===
    class WeaponBase {
        <<abstract>>
        +string WeaponName
        +int HeroLevel
        +int MaxMagSize
        +int AttackDamage
        +ApplyHeroLevel(int level)
        +Attack(IDamageable target)
        +CreateProjectiles(...)
    }
    class CrimsonAxeWeapon {
        +CreateProjectiles() Spinning Fire Axe x2 Pierce
    }
    class HazmatRifle
    class ButcherShotgun {
        +CreateProjectiles() 7 pellets
    }
    class CyberKatanaWeapon {
        +CreateProjectiles() Cyan Slash Wave x3 Pierce
    }
    class VulcanLmg
    class PhantomSniper {
        +CreateProjectiles() Piercing x3
    }
    class InfernoLauncher {
        +CreateProjectiles() AoE Splash 115px
    }

    IAttacker <|.. WeaponBase
    WeaponBase <|-- CrimsonAxeWeapon
    WeaponBase <|-- HazmatRifle
    WeaponBase <|-- ButcherShotgun
    WeaponBase <|-- CyberKatanaWeapon
    WeaponBase <|-- VulcanLmg
    WeaponBase <|-- PhantomSniper
    WeaponBase <|-- InfernoLauncher

    %% === ECONOMY & UPGRADE (ENCAPSULATION + INTERFACE) ===
    class HeroUpgradeSlot {
        +int HeroIndex
        +int CurrentLevel
        +int NextUpgradeCost
        +TryUpgrade(ref int cash) bool
    }
    class PlayerInventory {
        +int Cash
        +int SelectedHeroIndex
        +int ActiveGunIndex
        +TryBuyHero(int heroIndex) bool
        +TryUpgradeHero(int heroIndex) bool
    }

    IUpgradeable <|.. HeroUpgradeSlot
    PlayerInventory *-- HeroUpgradeSlot : 7 Upgrade Slots

    %% === CONSUMABLE ITEMS (Minggu 7) ===
    class ConsumableItemBase {
        <<abstract>>
        +string ItemName*
        +bool CanUse()*
        +bool Use()*
    }
    class MedkitItem
    class AmmoBoxItem
    class ReviveItem

    IUsableItem <|.. ConsumableItemBase
    ConsumableItemBase <|-- MedkitItem
    ConsumableItemBase <|-- AmmoBoxItem
    ConsumableItemBase <|-- ReviveItem

    %% === COMPOSITION & AGGREGATION (Minggu 9 & 10) ===
    class OutbreakGameplayController {
        +StartMission()
        +TriggerShootFromButton()
        +UseMedkit()
        +UseAmmoBox()
    }
    class PlayerMovementController {
        +MovePlayer(...)
    }
    class PlayerWeaponController {
        +FireWeapon(...)
        +StartReload(...)
    }
    class ZombieSpawner {
        +IReadOnlyList~ZombieEnemy~ ActiveZombies
        +UpdateAllZombies(...)
    }
    class BulletSystem {
        +SpawnFromWeapon(...)
        +UpdateBullets(...)
    }
    class GameAudioService

    OutbreakGameplayController *-- PlayerSurvivor : Composition
    OutbreakGameplayController *-- PlayerMovementController : Composition
    OutbreakGameplayController *-- PlayerWeaponController : Composition
    OutbreakGameplayController *-- ZombieSpawner : Composition
    OutbreakGameplayController *-- BulletSystem : Composition
    OutbreakGameplayController *-- MedkitItem : Composition
    OutbreakGameplayController *-- AmmoBoxItem : Composition
    OutbreakGameplayController *-- ReviveItem : Composition
    PlayerWeaponController o-- WeaponBase : Aggregation
    ZombieSpawner o-- ZombieEnemy : Polymorphic List
    PlayerWeaponController ..> IAudioService : Dependency
    IAudioService <|.. GameAudioService
```

---

## 4. Pemetaan Materi PBO (TP304) ke Kode Nyata OUTBREAK

| Minggu RPS TP304 | Konsep OOP | Implementasi Nyata di Project OUTBREAK |
|---|---|---|
| **Minggu 3** | **Class, Object, Property & Method** | Class terpisah untuk setiap entitas game: `PlayerSurvivor`, `ZombieEnemy`, `WeaponBase`, `BulletProjectile`, `HeroUpgradeSlot`, `PlayerInventory`, `MissionSessionManager`. |
| **Minggu 4** | **Encapsulation (`private`/`protected`, Validasi)** | Field `_cash`, `_medkits`, `_currentHp`, `_currentLevel` bersifat `private`/`protected` dan hanya bisa diubah lewat method tervalidasi (`PlayerInventory.TrySpendCash()`, `TryBuyHero()`, `TryUpgradeHero()`, `HeroUpgradeSlot.TryUpgrade()`, `CharacterEntity.TakeDamage()`). |
| **Minggu 5** | **Inheritance (`:`, `base(...)`, `protected`)** | • `CharacterEntity` → `PlayerSurvivor` & `ZombieEnemy`<br>• `ZombieEnemy` → `WalkerZombie`, `RunnerZombie`, `HeavyZombie`, `RiotZombie`, `ToxicZombie`, **`MutantBossZombie`** (sesuai studi kasus kelas *Boss mewarisi Enemy*!)<br>• `WeaponBase` → **7 subclass senjata khas** (`CrimsonAxeWeapon`, `HazmatRifle`, `ButcherShotgun`, `CyberKatanaWeapon`, `VulcanLmg`, `PhantomSniper`, `InfernoLauncher`)<br>• `HeroUltimateBase` → **7 subclass skill Ultimate** (`AlekkCrimsonAxeUltimate`, `ErikaKatanaBlitzUltimate`, `RexBreachShockwaveUltimate`, `VexBioPurgeUltimate`, `LunaOrbitalRailgunUltimate`, `NovaNapalmAirstrikeUltimate`, `HankIronJuggernautUltimate`)<br>• `EventMinigameBase` → **3 subclass minigame Events** (`DeadeyeRangeEvent`, `SignalDecryptEvent`, `OutbreakGridEvent`)<br>• `ConsumableItemBase` → `MedkitItem`, `AmmoBoxItem`, `ReviveItem`. |
| **Minggu 6** | **Polymorphism (Overloading & Overriding)** | • **Overloading**: `CharacterEntity.TakeDamage(int)` & `TakeDamage(int, float knockbackDirX)`<br>• **Overriding Senjata**: `ButcherShotgun.CreateProjectiles()` menembakkan **7 pellet menyebar**; `PhantomSniper.CreateProjectiles()` menembakkan peluru **Piercing tembus 3 zombie**; `InfernoLauncher.CreateProjectiles()` melepaskan peluru api **ledakan AoE 115px**!<br>• **Overriding Musuh**: `MutantBossZombie.OnDamaged()` memicu **Enrage** saat HP <= 50%; `ToxicZombie.OnDeath()` memicu **ledakan racun area**; `RiotZombie.HurtDuration` lebih singkat (`0.10s`).<br>• **Polymorphic Collection**: `ZombieSpawner` menyimpan semua 6 jenis musuh dalam satu `List<ZombieEnemy>`. |
| **Minggu 7** | **Abstraction & Interfaces** | • `abstract class`: `CharacterEntity`, `ZombieEnemy`, `WeaponBase`, `ConsumableItemBase`<br>• `interface`: `IDamageable`, `IAttacker`, `IUsableItem`, `IAudioService`, **`IUpgradeable`**<br>• **Multiple Interface**: `ZombieEnemy` mewarisi `CharacterEntity` (`IDamageable`) sekaligus mengimplementasikan `IAttacker`. |
| **Minggu 8–9** | **UML & Inter-Object Relationships** | • **Composition (`*--`)**: `OutbreakGameplayController` memiliki subsistem gameplay; `PlayerInventory` memiliki 7 `HeroUpgradeSlot`<br>• **Aggregation (`o--`)**: `PlayerWeaponController` memegang senjata khas aktif `WeaponBase`; `ZombieSpawner` menampung objek `ZombieEnemy`<br>• **Dependency (`..>`)**: `PlayerWeaponController` & item memakai kontrak `IAudioService`. |
| **Minggu 10** | **Game Object Design Principles** | • **Single Responsibility**: 1 class = 1 tugas (mis. `HeroUpgradeSlot` khusus status level & biaya upgrade, `PlayerInputReader` baca input, `GameplayHudPresenter` update Tactical 3-Chip HUD)<br>• **Loose Coupling**: Komunikasi antar subsistem menggunakan C# `event` (`Died`, `HurtTaken`, `Enraged`, `ToxicExploded`, `SplashDetonated`) & interface `IAudioService`<br>• **Program to Abstraction**: Kode menembak cukup memanggil `WeaponBase.CreateProjectiles()` tanpa `if (gun == shotgun/sniper/inferno)`. |

---

## 5. Cheat-Sheet Presentasi: "Fungsi Ini Ada Di Mana?"

Jika dosen bertanya saat presentasi *"Mana fungsi untuk menembak? Mana fungsi upgrade hero? Mana polimorfisme sniper & shotgun?"*, langsung buka file & method berikut:

| Fitur / Aksi di Game | Class & File | Nama Method Utama |
|---|---|---|
| **Menembak senjata** | `Gameplay/Player/PlayerWeaponController.cs` | `FireWeapon(...)` |
| **Polimorfisme 7 Senjata Khas (Shotgun 7 pellet / Sniper tembus 3 / Inferno AoE 115px)** | `Gameplay/Weapons/WeaponBase.cs`, `ButcherShotgun.cs`, `PhantomSniper.cs`, `InfernoLauncher.cs` | `CreateProjectiles(...)` *(virtual / override)* |
| **Upgrade Hero LV.1 → LV.5 (HP, ATK, Mag)** | `Systems/Economy/HeroUpgradeSlot.cs` & `PlayerInventory.cs` | `TryUpgrade(ref int)` & `TryUpgradeHero(int)` |
| **Auto-sinkron Hero ↔ Senjata Khas** | `Core/Models/HeroProfile.cs` & `Systems/Economy/PlayerInventory.cs` | `SignatureWeaponIndex`, `TrySelectHero(int)`, `ActiveGunIndex` |
| **Isi ulang peluru (Reload tombol R)** | `Gameplay/Player/PlayerWeaponController.cs` | `StartReload(...)` & `CompleteReload()` |
| **Menggerakkan Hero (WASD / Panah)** | `Gameplay/Player/PlayerMovementController.cs` | `MovePlayer(...)` & `FaceTowardMouseX(...)` |
| **Membaca tombol Keyboard & Mouse** | `Gameplay/Player/PlayerInputReader.cs` | `ReadMoveDirection()`, `IsReloadPressed()`, `IsHealPressed()` |
| **Hero terkena damage & resistensi kabut racun VEX (65%)** | `Gameplay/Player/PlayerSurvivor.cs` | `TakeDamage(int)` *(override)* & `TakeToxicFogDamage(float)` |
| **Memakai Medkit [E] (+25 HP)** | `Gameplay/Items/MedkitItem.cs` | `CanUse()` & `Use()` |
| **Membuka Ammo Box [Q] (+30 Peluru)** | `Gameplay/Items/AmmoBoxItem.cs` | `CanUse()` & `Use()` |
| **Bangkit dengan Revive + Shockwave** | `Gameplay/Items/ReviveItem.cs` | `Use()` |
| **Pergerakan peluru, Piercing Sniper & Splash AoE Inferno** | `Gameplay/Systems/BulletSystem.cs` | `UpdateBullets(...)`, `TryHitZombie(...)`, `ApplySplashDamage(...)` |
| **Zombie mengejar & menyerang player** | `Gameplay/Enemies/ZombieEnemy.cs` | `UpdateBehavior(...)` & `Attack(IDamageable)` |
| **Boss mengamuk (Enrage <= 50% HP)** | `Gameplay/Enemies/MutantBossZombie.cs` | `OnDamaged(int)` *(override)* |
| **Toxic Zombie meledak racun saat mati** | `Gameplay/Enemies/ToxicZombie.cs` | `OnDeath()` *(override)* |
| **Spawn wave zombie & Boss Misi 5** | `Gameplay/Enemies/ZombieSpawner.cs` | `UpdateMissionSpawning(...)` & `SpawnZombie(...)` |
| **Timer misi (`MM:SS`) & cek Menang / Kalah** | `Gameplay/Systems/MissionSessionManager.cs` | `TickTimer(...)`, `FormatHudWaveText()`, `RecordKillAndCheckVictory(...)` |
| **Memperbarui Tactical 3-Chip HUD (Wave, Enemy, Time, LV)** | `Gameplay/Systems/GameplayHudPresenter.cs` | `RefreshHud(...)` & `UpdateAlerts(...)` |
| **Mengelola uang, stok item & beli 7 Hero** | `Systems/Economy/PlayerInventory.cs` | `TrySpendCash(int)`, `TryBuyHero(int)`, `UnlockHero(int)` |
| **Hadiah Harian 7 Hari (Day 7 buka VEX + HAZMAT)** | `Systems/Economy/DailyRewardManager.cs` | `CanClaimNow(bool)` & `MarkClaimedToday()` |
| **Progres Misi 1–5 & bintang terbaik** | `Systems/Progression/MissionProgressionManager.cs` | `RecordMissionVictory(...)` |
| **Efek Suara 7 Senjata (SFX) & Musik Latar (BGM)** | `Systems/Audio/GameAudioService.cs` | `PlayShootSfx(int)`, `PlayZombieDeathSfx()`, `PlayHealSfx()` |
| **Terjemahan Bahasa (EN / ID / ZH)** | `UI/OutbreakLocalization.cs` + `Systems/Localization/` | `Tr(string)` & `TrF(string, ...)` |

---

## 6. Hasil Verifikasi Otomatis di Unity `6000.3.24f1`

Dua suite test otomatis telah dijalankan ulang dan lulus 100% di Unity Editor `6000.3.24f1`:

1. **Verifikasi Arsitektur OOP, 7-Hero Upgrade, Ultimate & Integritas Scene** (`Assets/Editor/OutbreakOopArchitectureTest.cs` — menu `Outbreak UI > Test > OOP Architecture Verification`):
   - **25/25 PASS** — Kompilasi seluruh **104 script C#**: **0 error, 0 warning**.
   - Validasi Inheritance & 7 Interface (`IDamageable`, `IAttacker`, `IUsableItem`, `IAudioService`, `IUpgradeable`, `IEventMinigame`, `IHeroUltimate`, 6 subclass `ZombieEnemy`, 7 subclass `WeaponBase`, 7 subclass `HeroUltimateBase`, 3 subclass `EventMinigameBase`, 3 subclass `ConsumableItemBase`, `HeroUpgradeSlot`): **PASS**.
   - Validasi Polymorphism (`CrimsonAxeWeapon` = lempar kapak tembus 2 zombie, `CyberKatanaWeapon` = tebasan cyan tembus 3 zombie, `ButcherShotgun` = 7 pellet, `PhantomSniper` = Piercing 3 zombie, `InfernoLauncher` = AoE Splash 115px, `MutantBossZombie` Enrage 92 → 136 speed saat <= 50% HP, `ToxicZombie` meledak saat mati, `RiotZombie` `HurtDuration` lebih singkat): **PASS**.
   - Validasi Signal Decrypt 4-arah (`—`, `|`, `/`, `\`), Energy Ultimate (`0..100`), Encapsulation & 7-Hero Signature Sync (`HeroCatalog=7`, `WeaponCatalog=7`): **PASS**.
   - Cek `Assets/Scenes/OutbreakUIScene.unity`: **0 Missing MonoBehaviour Script**, seluruh **7/7 Hero sprite sets** terpasang utuh.
2. **Play-Mode Smoke Test 7-Hero, Ultimate & Live Upgrade** (`Assets/Editor/OutbreakHeroPlaySmokeTest.cs` — menu `Outbreak UI > Test > Hero Play Smoke Test`):
   - **74/74 PASS** — Menguji langsung di Play Mode seluruh **7 Hero** (`ALEKK`, `ERIKA`, `REX`, `VEX`, `LUNA`, `NOVA`, `HANK`) + **7 Senjata Khas** (`CRIMSON AXE`, `CYBER KATANA`, `BUTCHER`, `HAZMAT`, `PHANTOM`, `INFERNO`, `VULCAN`) + **7 Ultimate `[F]`**, posisi proyektil, kecepatan gerak, Smooth HP & Energy HUD, aturan Misi 3 (`HP > 50%`), bintang kemenangan, serta **Live Upgrade `HANK LV.1 → LV.3`**: **RESULT: PASS**.
