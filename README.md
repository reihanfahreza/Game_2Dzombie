<p align="center">
  <img src="Docs/banner.png" alt="OUTBREAK - Survive in a city that fell apart" width="100%">
</p>

<p align="center">
  <img alt="Unity 6.3 LTS" src="https://img.shields.io/badge/Unity-6.3%20LTS-0B0B0B?style=for-the-badge&logo=unity&logoColor=white">
  <img alt="C#" src="https://img.shields.io/badge/C%23-700000?style=for-the-badge&logo=csharp&logoColor=white">
  <img alt="Genre: 2D Zombie Survival" src="https://img.shields.io/badge/2D-Zombie%20Survival-B30000?style=for-the-badge">
  <img alt="Versi 0.1" src="https://img.shields.io/badge/Versi-0.1-F2C200?style=for-the-badge&logoColor=black">
</p>

> **Project:** PBLTP303 - OUTBREAK (Repo Kolaborasi Tim RRBY)<br>
> **Branch utama:** `main` *(wajib kerja di branch sendiri & kirim lewat Pull Request — baca [CONTRIBUTING.md](CONTRIBUTING.md))*

---

## ☣️ Laporan Situasi

Wabah sudah menelan kota. Jalanan runtuh, zona karantina jatuh satu per satu, dan yang tersisa cuma gerombolan zombie yang terus berdatangan.

Pilih karakter (**Alekk**, **Erika**, atau **Hank**), lengkapi senjata, kunci zona di peta satelit, lalu terjun ke lima misi yang makin mematikan sampai berhadapan dengan **Mutant Boss** di zona terakhir.

<p align="center">
  <img src="Docs/gameplay.jpg" alt="Gameplay: menghadapi gerombolan zombie" width="85%">
</p>

## 🗺️ Zona Misi

Misi terbuka berurutan. Selesaikan satu zona untuk membuka zona berikutnya.

| Zona | Tingkat | Target | Waktu | Hadiah |
|:---:|---|---|:---:|---:|
| 01 | 🟡 Easy | Bunuh 20 zombie | 90 dtk | +100 |
| 02 | 🟢 Normal | Bertahan 4 wave pelari | 150 dtk | +300 |
| 03 | 🟣 Hard | Jaga barikade: bunuh 65, HP di atas 50% | 180 dtk | +650 |
| 04 | 🔵 Expert | Lewati kabut racun tanpa medkit | 240 dtk | +1.400 |
| 05 | 🔴 Nightmare | Bunuh Mutant Boss | 300 dtk | +3.000 |

<p align="center">
  <img src="Docs/peta-misi.jpg" alt="Peta misi di main menu" width="49%">
  <img src="Docs/deploy.jpg" alt="Layar deploy sebelum misi" width="49%">
</p>

## 🔫 Gudang Senjata

| | Senjata | Tipe | DMG | Peluru | F.Rate | Cara dapat |
|:---:|---|---|:---:|:---:|:---:|---|
| <img src="Assets/UI/OutbreakUI/17_senjata/png/gun_lucky.png" width="110" alt="LUCKY"> | **LUCKY** | Revolver | 25 | 30 | 250 | Senjata awal |
| <img src="Assets/UI/OutbreakUI/17_senjata/png/gun_hazmat.png" width="130" alt="HAZMAT"> | **HAZMAT** | Senapan otomatis | 42 | 45 | 420 | Peti Daily hari ke-7 |
| <img src="Assets/UI/OutbreakUI/17_senjata/png/gun_butcher.png" width="130" alt="BUTCHER"> | **BUTCHER** | Shotgun 7 pelet | 16x7 | 8 | 110 | Beli 1.500 cash |

## 🎮 Kontrol

| Tombol | Aksi |
|:---:|---|
| `W` `A` `S` `D` | Bergerak |
| Klik kiri / `Space` | Menembak |
| `R` | Isi ulang |
| `E` | Pakai medkit (+25 HP) |
| `Q` | Buka ammo box (+30 peluru) |

## 🧰 Perlengkapan Bertahan Hidup

- **Shop:** medkit, ammo box, dan revive, dibeli pakai cash hasil misi.
- **Daily Reward:** hadiah 7 hari, dengan peti misteri di hari ke-7.
- **Revive:** saat HP habis, ada 5 detik untuk memilih bangkit atau menyerah.
- **Rating bintang:** 1 sampai 3 bintang di tiap misi, tergantung sisa HP dan waktu.
- **Peringatan HUD:** layar memerah saat HP rendah, toast saat peluru habis, dan bar boss.
- **Dua bahasa:** English dan Indonesia.

<p align="center">
  <img src="Docs/senjata.jpg" alt="Layar Guns" width="49%">
  <img src="Docs/victory.jpg" alt="Layar Victory dengan bintang" width="49%">
</p>

## 🚀 Cara Menjalankan & Kontribusi Tim

1. Clone repo tim ini:
   ```bash
   git clone https://github.com/reihanfahreza/Game_2Dzombie.git
   ```
2. Buka folder project lewat Unity Hub dengan **Unity 6000.3.24f1**.
3. Buka scene `Assets/Scenes/OutbreakUIScene.unity`, lalu tekan **Play**.
4. **Mau nambahin aset / fitur?** Baca dulu panduan singkat di **[CONTRIBUTING.md](CONTRIBUTING.md)** (wajib bikin branch sendiri & kirim lewat Pull Request).

Mode mulai bisa diganti di menu **Outbreak UI > Open Layer & Design Studio**: "Dari Awal" untuk progres dari nol, atau "Semua Ter-unlock" untuk demo.

## 👥 Tim RRBY

| Nama | Peran Utama | Fokus Jobdesk |
|---|---|---|
| **M. Reihan Fahreza** | UI/UX, Game Flow & All-Round Helper | Desain UI/UX, alur permainan, manajemen tim & GitHub/PR, serta bantu semua divisi (integrasi Unity, SFX, polesan) |
| **M. Arroyan** | 2D Artist · Hero | Sprite & animasi karakter playable Hero, variasi per senjata, dan art full-body |
| **Zahara Febriani Ahmad (Ebi)** | 2D Artist · Zombie | Desain, sprite, dan animasi musuh Zombie (Walker, Runner, Heavy) & Mutant Boss |
| **Bintang Raffi Pasha Islami** | Sound Designer (SFX & BGM) | Efek suara senjata, zombie, item, tombol UI, musik latar (BGM), dan balancing audio |

---

<p align="center"><b>Tetap bergerak. Hemat peluru. Jangan sampai kena gigit.</b></p>
