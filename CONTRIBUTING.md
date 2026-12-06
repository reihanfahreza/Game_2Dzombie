# Panduan Kontribusi Tim — OUTBREAK (`Game_2Dzombie`)

Supaya kerja bareng di Unity **aman, rapi, dan tidak bentrok (*merge conflict*)**, ikuti 4 aturan singkat ini:

---

## 1. Setup Awal
- Gunakan **Unity `6000.3.24f1`** (Unity 6.3 LTS).
- Clone repo:
  ```bash
  git clone https://github.com/reihanfahreza/Game_2Dzombie.git
  ```
- Buka folder `Game_2Dzombie` di Unity Hub, lalu buka scene `Assets/Scenes/OutbreakUIScene.unity`.

---

## 2. Wajib Pakai Branch Sendiri (Jangan Push ke `main`)
Sebelum mulai mengedit atau menambah file, selalu ambil update terbaru dari `main` lalu buat branch sendiri:

```bash
git checkout main
git pull origin main
git checkout -b nama-bagian
```

Contoh nama branch:
- `arroyan-hero` (2D Artist · Hero)
- `ebi-zombie` atau `zahara-zombie` (2D Artist · Zombie)
- `bintang-sound` atau `bintang-sfx` (Sound Designer)
- `reihan-ui` (UI/UX, Alur Game, & Helper)

Setelah selesai:
```bash
git status
git add .
git commit -m "feat: tambah aset zombie tipe 3"
git push -u origin nama-bagian
```
Lalu buka GitHub → klik **Compare & pull request** → buat **Pull Request ke branch `main`** supaya direview dan digabung oleh ketua tim.

---

## 3. Pembagian Jobdesk & Lokasi Folder Aset Tiap Bagian

| Bagian | PIC | Lokasi Folder | Catatan Penting |
|---|---|---|---|
| **UI/UX, Alur Game & Integrasi** | **Reihan** *(Helper semua divisi)* | `Assets/UI/OutbreakUI/`, `Assets/Scenes/`, `Assets/Scripts/` | Desain UI/UX, alur game, manajemen GitHub/PR, integrasi Unity, serta bantu divisi lain (termasuk SFX & polesan). |
| **Sprite Karakter (Hero)** | **Arroyan** | `Assets/UI/OutbreakUI/14_sprites/` | Folder per hero (`hero`, `hero_erika`, `hero_hank`, atau `<hero>_<lucky\|hazmat\|butcher>`). Format `r{0..5}_c{0..5}.png` (baris: idle, walk, shoot, hurt, run, death). |
| **Sprite Zombie & Boss** | **Zahara (Ebi)** | `Assets/UI/OutbreakUI/14_sprites/` | Folder `zombie_walker`, `zombie_heavy`, atau buat folder baru (misal `zombie_runner`, `zombie_boss`). |
| **Art Full-Body / Menu** | **Arroyan / Reihan** | `Assets/UI/OutbreakUI/10_game_art_png/` | Kalau mengganti gambar lama, **timpa file PNG-nya saja dan jangan hapus file `.meta`**. |
| **Background Map** | **Tim 2D / Reihan** | `Assets/UI/OutbreakUI/02_background/` | Resolusi ideal `1920x1080` (`.jpg` / `.png`). |
| **Sound Effect (SFX) & BGM** | **Bintang** *(dibantu Reihan)* | `Assets/Resources/Audio/` | Lihat `Assets/Resources/Audio/README_AUDIO.txt` untuk daftar nama file & slot yang masih kosong. Format ideal: WAV mono 48kHz, trim hening awal/akhir, normalize `-1 dB`. |
| **Script C#** | **Reihan** | `Assets/Scripts/` | Pastikan **0 error** di Unity Console sebelum commit. |

---

## 4. Aturan Anti-Rusak di Unity
- **Jangan edit `Assets/Scenes/OutbreakUIScene.unity` atau `ProjectSettings/`** kalau tugasmu hanya menambah aset (gambar/audio). Cukup taruh file asetnya di folder di atas + file `.meta`-nya (setelah dibuka di Unity), nanti integrasi ke scene dilakukan lewat review PR.
- **Jangan pernah hapus atau edit file `.meta`** milik aset orang lain.
- **Jangan jalankan menu `Outbreak UI > 2. Build Complete Outbreak UI Scene`** (itu akan menimpa hasil edit manual di scene).
- Kalau hanya ganti gambar/audio yang sudah ada, **timpa langsung file dengan nama & ekstensi yang sama** supaya referensi Unity tidak putus.
