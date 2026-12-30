<p align="center">
  <img src="Docs/banner.png" alt="OUTBREAK - Survive in a city that fell apart" width="100%">
</p>

<h1 align="center">☣️ OUTBREAK — 2D Zombie Survival</h1>

<p align="center">
  <b>Game 2D Tactical Zombie Survival bergaya Comic Action • Dibangun dengan Unity 6.3 LTS & Arsitektur C# OOP Modular</b>
</p>

<p align="center">
  <img alt="Unity 6.3 LTS" src="https://img.shields.io/badge/Unity-6000.3.24f1%20LTS-0B0B0B?style=for-the-badge&logo=unity&logoColor=white">
  <img alt="C# OOP" src="https://img.shields.io/badge/C%23%20OOP-104%20Scripts-700000?style=for-the-badge&logo=csharp&logoColor=white">
  <img alt="Build v15" src="https://img.shields.io/badge/Build-v15%20Latest-B30000?style=for-the-badge">
  <img alt="7 Heroes" src="https://img.shields.io/badge/7%20Heroes%20%2B%207%20Ultimates-F2C200?style=for-the-badge&logoColor=black">
  <img alt="Languages" src="https://img.shields.io/badge/Bahasa-EN%20%7C%20ID%20%7C%20%E4%B8%AD%E6%96%87-1E6BD6?style=for-the-badge">
  <a href="https://www.figma.com/design/tdadtYKBvJsADs6bZSKZBu"><img alt="Figma Design v15" src="https://img.shields.io/badge/Figma-UI%20Kit%20v15-0ACF83?style=for-the-badge&logo=figma&logoColor=white"></a>
</p>

<p align="center">
  <a href="#-preview-terbaru-v15">Preview</a> •
  <a href="#-progres-terbaru-dikerjakan-oleh-m-reihan-fahreza">Log Progres</a> •
  <a href="#-7-hero-senjata-khas--ultimate-f">7 Heroes & Ultimates</a> •
  <a href="#-5-zona-misi">Zona Misi</a> •
  <a href="#-events-hub-3-minigame--event-shop">Events Hub</a> •
  <a href="#-arsitektur-oop-c">Arsitektur OOP</a> •
  <a href="#-cara-menjalankan">Cara Menjalankan</a> •
  <a href="#-tim-rrby">Tim RRBY</a>
</p>

---

> ### 📌 Info Proyek & Penanggung Jawab Progres
> - **Proyek:** PBL TP303 / PBO TP304 — **OUTBREAK: 2D Zombie Survival** *(Tim RRBY — Politeknik Negeri Batam)*
> - **Progres & Pengembangan Terbaru Dikerjakan Oleh:** **M. Reihan Fahreza** (`NIM: 4352511014`)
> - **Desain UI/UX & Asset Kit (Figma v15):** [Buka File Figma OUTBREAK v15](https://www.figma.com/design/tdadtYKBvJsADs6bZSKZBu)
> - **Panduan Arsitektur OOP:** [Docs/OOP_ARCHITECTURE_GUIDE.md](Docs/OOP_ARCHITECTURE_GUIDE.md)
> - **Panduan Kontribusi Tim:** [CONTRIBUTING.md](CONTRIBUTING.md)

---

## ☣️ Tentang Game

Wabah zombie telah menelan seluruh kota. Jalanan runtuh, zona karantina jatuh satu per satu, dan yang tersisa hanyalah gerombolan mayat hidup yang terus berdatangan dari setiap penjuru.

Di **OUTBREAK**, kamu memimpin **7 penyintas elit** — masing-masing bersenjatakan **Signature Weapon unik** (mulai dari lemparan *Crimson Fire Axe* milik **ALEKK**, tebasan *Cyber Katana* milik **ERIKA**, hingga *Vulcan Rotary Minigun* milik **HANK**) serta **Skill Ultimate `[F]` dengan animasi Persona Cut-In**. Upgrade Hero hingga **LV.5**, kumpulkan **Event Token** dari **3 Minigame di Events Hub**, dan taklukkan **5 Zona Misi** hingga menjatuhkan **Mutant Boss** di Red Zone!

---

## 📸 Preview Terbaru (v15)

<p align="center">
  <img src="Docs/v15_lobby.png" alt="Main Menu Lobby v15 — Map Misi, Sonar Pulse & Events Hub" width="49%">
  <img src="Docs/v15_heroes.png" alt="Heroes Screen v15 — 7 Hero, Signature Weapon & Upgrade LV.1-5" width="49%">
</p>
<p align="center">
  <img src="Docs/v15_gameplay_hud.png" alt="Gameplay HUD v5 — Smooth HP Bar, Gold Energy Bar & Tombol Ultimate [F]" width="49%">
  <img src="Docs/v15_ultimate_cutin.png" alt="Ultimate Cut-In Banner — ALEKK Crimson Axe Storm!" width="49%">
</p>
<p align="center">
  <img src="Docs/v15_events_decrypt.png" alt="Events Hub — Signal Decrypt 4 Arah & Event Shop" width="80%">
</p>

---

## 📝 Progres Terbaru *(Dikerjakan oleh M. Reihan Fahreza)*

Seluruh pembaruan besar dari versi v13 ke **v15** berikut dikerjakan dan diintegrasikan langsung oleh **M. Reihan Fahreza** *(UI/UX, Gameplay Programming, OOP Architecture, VFX & Unity Integration)*:

- **Sistem 7 Hero = 7 Senjata Khas + Upgrade LV.1 → LV.5:** Menyatukan senjata permanen pada tiap Hero (`ALEKK`, `ERIKA`, `REX`, `VEX`, `LUNA`, `NOVA`, `HANK`), mengganti senjata starter ALEKK menjadi **Crimson Fire Axe** (lempar berputar tembus 2 zombie) dan ERIKA menjadi **Cyber Katana** (tebasan energi cyan tembus 3 zombie), lengkap dengan sistem upgrade bertingkat yang menskalakan HP, ATK, dan kapasitas magasin.
- **Sistem 7 Skill Ultimate `[F]` + Energy Bar + Cut-In Banner:** Menambahkan sistem **Energy `0–100`** (terisi dari kill zombie, elite, dan hit Boss), tombol Ultimate oktagonal `[F]` dengan indikator `READY 100%` & ring glow, animasi **Persona-style Cut-In Banner**, serta 7 efek VFX & pose aksi unik per Hero menggunakan `ObjectPool<Image>`.
- **Redesign Gameplay HUD v5 & Lobby Polish:** Mengganti HP bar berkotak menjadi **Smooth Crimson HP Bar**, menambahkan **Gold Energy Bar** kontras tinggi, menambahkan animasi **Sonar Pulse 60fps** pada pin misi aktif, memperbaiki arah hadap Hero (menghadap kanan) di Lobby & Loading Screen, serta mengganti ikon Lobby/Shop ke gaya **Flat 2D Comic**.
- **OUTBREAK Events Hub (3 Minigame + Event Shop):** Membangun sistem Events lengkap dengan 3 minigame polimorfik (**Deadeye Range**, **Signal Decrypt 9×9 4-arah `— | / \`**, dan **Outbreak Grid Bo3**) serta **Event Shop** (6 penawaran eksklusif termasuk kontrak Hero LUNA & NOVA).
- **Tutorial Interaktif & Dukungan 3 Bahasa:** Membuat alur tutorial pemain baru (bisa dijalankan atau di-skip) dengan Base Tour & 4 langkah Combat Training, serta menambah lokalisasi penuh **English, Bahasa Indonesia, dan Mandarin (中文)**.
- **Refactor Arsitektur OOP Modular (Revisi PBO TP304):** Memecah kode monolitik dari 10 file besar menjadi **104 file C# modular** (7 Interface, 6 Abstract Class, 26 Subclass Polimorfik) lengkap dengan dokumentasi UML di [Docs/OOP_ARCHITECTURE_GUIDE.md](Docs/OOP_ARCHITECTURE_GUIDE.md) dan lulus **100% automated test** (**25/25** OOP Architecture Test + **74/74** Play-Mode Smoke Test, 0 error).
- **Sinkronisasi Desain Figma v15:** Memperbarui seluruh file Figma (36 screen berlapis editable + 45 aset PNG v15 transparan) yang bisa dicek langsung oleh tim & dosen di [Figma OUTBREAK v15](https://www.figma.com/design/tdadtYKBvJsADs6bZSKZBu).

---

## 🦸 7 Hero, Senjata Khas & Ultimate `[F]`

<p align="center">
  <img src="Docs/v15_heroes_weapons_sheet.png" alt="7 Heroes & 7 Signature Weapons" width="100%">
</p>

<p align="center">
  <img src="Docs/v15_ultimates_poses_sheet.png" alt="7 Hero Ultimate Action Poses" width="100%">
</p>

Setiap Hero hadir membawa **Signature Weapon** sendiri dan dapat di-upgrade dari **LV.1 sampai LV.5** *(meningkatkan Max HP hingga `+75%`, ATK `+75%`, dan Magasin `+65%` dengan biaya Cash `250 / 500 / 900 / 1.400`)*.

| # | Hero | Role | Stat Dasar (HP / ATK / SPD) | Senjata Khas | Skill Ultimate `[F]` | Cara Unlock |
|:---:|---|---|:---:|---|---|---|
| **01** | **ALEKK** | Axe Fighter | `110` / `44` / `240` | **CRIMSON AXE** *(38 DMG · 2x Pierce Throw)* | **Crimson Axe Storm** — Boomerang Fire Axe Vortex (`-240 CRIT` bolak-balik) | Gratis *(Starter)* |
| **02** | **ERIKA** | Katana Assassin | `95` / `52` / `285` | **CYBER KATANA** *(34 DMG · 3x Cyan Cleave)* | **Cyber Katana Blitz** — Invulnerable Dash + Klona & 3x X-Slash (`-310 DMG`) | `600` Cash |
| **03** | **REX** | SWAT Breacher | `125` / `54` / `220` | **BUTCHER** *(16×7 Spread · Heavy Knockback)* | **Breach Shockwave** — SWAT Breach Charge + Knockback & **Stun 2.5 dtk** | `1.000` Cash |
| **04** | **VEX** | Bio-Hazmat | `110` / `50` / `245` | **HAZMAT** *(42 DMG · 45 Mag · Auto Bio-Rifle)* | **Bio-Purge Nova** — `-65%` Toxic Fog Resist + Acid Cloud DoT & **Heal +25 HP** | **Peti Daily Hari ke-7** *(Gratis)* |
| **05** | **LUNA** | Marksman Sniper | `90` / `72` / `240` | **PHANTOM** *(75 DMG · 3x Piercing Sniper)* | **Orbital Railgun** — Laser Ungu Full-Screen (`-450 Boss Crit!`) | `1.600` Cash / `8` Event Token |
| **06** | **NOVA** | Pyro-Engineer | `115` / `62` / `235` | **INFERNO** *(52 AoE · 115px Flame Splash)* | **Napalm Airstrike** — 5 Roket Shark-Tooth Napalm dari udara | `2.200` Cash / `10` Event Token |
| **07** | **HANK** | Heavy Tank | `165` / `60` / `185` | **VULCAN** *(34 DMG · 80 Drum · 600 RPM)* | **Iron Juggernaut** — Hex Shield (`-60% DMG`) + 5 dtk **Unlimited Ammo & 2x ROF** | `2.800` Cash |

---

## 🗺️ 5 Zona Misi

Misi terbuka berurutan dengan rating **1–3 bintang** (berdasarkan sisa HP dan waktu) serta **6 jenis musuh** (*Walker, Runner, Heavy, Riot SWAT, Toxic Exploder,* dan *Mutant Boss*):

| Zona | Lokasi | Tingkat | Target & Aturan Khusus | Wave | Waktu | Hadiah |
|:---:|---|---|:---|:---:|:---:|---:|
| **M1** | **HIGHWAY** | 🟡 Easy | Bunuh **20 zombie** | 3 | `90 dtk` | `+$100` |
| **M2** | **OLD BRIDGE** | 🟢 Normal | Bertahan dari gelombang **Runner** | 4 | `150 dtk` | `+$300` |
| **M3** | **TOXIC TOWER** | 🟣 Hard | Bunuh **65 zombie** dengan **HP tetap di atas 50%** | 5 | `180 dtk` | `+$650` |
| **M4** | **DOWNTOWN** | 🔵 Expert | Bertahan di **Kabut Racun tanpa Medkit** *(VEX tahan 65%!)* | 6 | `240 dtk` | `+$1.400` |
| **M5** | **RED ZONE** | 🔴 Nightmare | Kalahkan **Mutant Boss** *(Enrage saat HP ≤ 50%)* | 8 | `300 dtk` | `+$3.000` |

---

## 🎟️ Events Hub (3 Minigame + Event Shop)

Buka **Events Hub (`V`)** dari Lobby untuk mengumpulkan **Cash** & **Event Token**:

1. **Deadeye Range** — Tantangan menembak target zombie 30 detik *(Easy / Normal / Hard)*.
2. **Signal Decrypt** — Radar pencarian kata **9×9** bertema lore OUTBREAK dengan tarikan **4 arah / 8 penjuru (`—`, `|`, `/`, `\`)**.
3. **Outbreak Grid** — Duel taktis **Best-of-3 (3×3)** Helm Merah melawan Zombie AI.
4. **Event Shop (6 Penawaran Eksklusif)** — Tukar Event Token untuk *Tactical Cash Drop (`+$350`)*, *Combat Supply Crate*, *Hero Upgrade Core (`+1 LV Gratis`)*, *War Chest (`+$1.000`)*, hingga **Contract LUNA** & **Contract NOVA**.

---

## 🎮 Kontrol Permainan

| Tombol | Aksi |
|:---:|---|
| `W` `A` `S` `D` / Panah | Bergerak di arena 2.5D |
| Klik Kiri / `Space` | Menyerang / Menembak |
| `F` | Aktifkan **Skill Ultimate Hero** *(saat Energy `100%`)* |
| `R` | Isi ulang peluru *(Reload)* |
| `E` | Pakai **Medkit** (`+25 HP`) |
| `Q` | Buka **Ammo Box** (`+30` peluru cadangan) |
| `Esc` | Pause / Kembali |
| `P` / `H` / `R` / `B` / `F1` / `V` | Pintasan cepat di Lobby *(Profile, Heroes, Daily, Shop, Guide, Events)* |

---

## 🏗️ Arsitektur OOP C#

Seluruh logika game di `Assets/Scripts/` dirancang mengikuti prinsip **Object-Oriented Programming (PBO TP304)** yang bersih dan modular:

| Metrik | Detail |
|---|---|
| **Total Script C#** | **104 file modular** *(0 compiler error, 0 missing script di scene)* |
| **Interface (`7`)** | `IDamageable`, `IAttacker`, `IUsableItem`, `IAudioService`, `IUpgradeable`, `IEventMinigame`, `IHeroUltimate` |
| **Abstract Class (`6`)** | `CharacterEntity`, `ZombieEnemy`, `WeaponBase`, `HeroUltimateBase`, `EventMinigameBase`, `ConsumableItemBase` |
| **Subclass Polimorfik (`26`)** | 6 Musuh Zombie/Boss, 7 Senjata Khas, 7 Skill Ultimate, 3 Minigame Events, 3 Item Konsumsi |
| **Automated Testing** | **25/25 PASS** (`OutbreakOopArchitectureTest`) • **74/74 PASS** (`OutbreakHeroPlaySmokeTest`) |

📘 Baca dokumentasi struktur folder lengkap, **UML Class Diagram**, dan pemetaan kode di **[Docs/OOP_ARCHITECTURE_GUIDE.md](Docs/OOP_ARCHITECTURE_GUIDE.md)**.

---

## 🚀 Cara Menjalankan

1. **Clone repository ini:**
   ```bash
   git clone https://github.com/reihanfahreza/Game_2Dzombie.git
   ```
2. Buka folder project melalui **Unity Hub** menggunakan **Unity `6000.3.24f1`** *(Unity 6.3 LTS)*.
3. Buka scene utama `Assets/Scenes/OutbreakUIScene.unity`, lalu tekan **Play**.
4. *(Opsional)* Untuk pengujian cepat semua Hero/Misi/Daily, buka menu **`Outbreak UI > Open Layer & Design Studio`** di toolbar Unity dan pilih mode **"Dari Awal (tester)"** atau **"Semua Ter-unlock (demo)"**.
5. **Untuk anggota tim yang ingin berkontribusi:** wajib baca **[CONTRIBUTING.md](CONTRIBUTING.md)** *(buat branch sendiri & kirim lewat Pull Request)*.

---

## 👥 Tim RRBY

| Nama | Peran Utama | Fokus Kontribusi |
|---|---|---|
| **M. Reihan Fahreza** *(NIM 4352511014)* | **Lead Programmer, UI/UX, Game Flow & All-Round Helper** | Pengembangan seluruh progres v15 (7 Heroes/Weapons, 7 Ultimates `[F]`, Smooth HUD v5, Events Hub, Tutorial, 3 Bahasa, Refactor OOP 104 file, Integrasi Unity, Figma v15, & Manajemen GitHub/PR) |
| **M. Arroyan** | **2D Artist · Hero** | Konsep, sprite, dan animasi karakter playable Hero |
| **Zahara Febriani Ahmad (Ebi)** | **2D Artist · Zombie** | Desain, sprite, dan animasi musuh Zombie (Walker, Runner, Heavy, Riot, Toxic) & Mutant Boss |
| **Bintang Raffi Pasha Islami** | **Sound Designer (SFX & BGM)** | Efek suara senjata, zombie, item, tombol UI, musik latar (BGM), dan balancing audio |

---

<p align="center"><b>Tetap bergerak. Isi Energy-mu. Lepaskan Ultimate — jangan sampai kena gigit! ☣️</b></p>
