# OUTBREAK UI KIT (v7)

Semua layar dan komponen UI OUTBREAK, dirapikan per kategori supaya bisa diimport ke **Figma** untuk dicek dan diubah, lalu dipakai di **Unity**.

- Layar penuh: 30 • Komponen terpisah: 343 • Resolusi desain: **1920 x 1080**
- Font: **Inter** (ExtraBold / Black). Install dulu supaya teks di Figma tampil benar (Figma sudah punya Inter bawaan).

## Yang berubah di v7

**1. Layar loading misi didesain ulang** (`01_screens/loading_mission`)
Kotak misi besar di atas layar dihapus. Sekarang konsepnya *deploy*: kamera satelit mengunci zona misi di peta, jadi nyambung langsung dari main menu (yang juga peta).
- **Kiri:** peta di-zoom ke pin misi yang dipilih, reticle target, titik merah = zombie di zona itu, zona merah terinfeksi, bingkai kamera + tag `LIVE SATELLITE FEED`, dan plat **ZONE 03** dengan meter **THREAT** (jumlah segmen = tingkat kesulitan 1-5, warna = warna pin misi).
- **Kanan:** judul **MISSION 3** besar di pita merah miring + cap kesulitan miring (HARD), lalu 3 baris intel (target, batas waktu, hadiah) dan loadout (hero + senjata yang dipakai).
- **Bawah:** `DEPLOYING...` [bar] `42%` dalam satu baris. Karakter berlari di atas bar, jadi di progres berapa pun tidak pernah menimpa teks. Tips cukup satu baris.
- Sudah dicek untuk misi 1-5 (tiap misi punya peta, lencana, warna, dan cap sendiri).

**2. Tiga senjata digambar ulang sesuai tema** (`17_senjata`)
Semua senjata sekarang **vektor** (tajam di ukuran berapa pun, bisa diedit di Figma) dengan gaya yang sama seperti art item Shop: garis tinta tebal, kilap, dan detail senjata rakitan penyintas.

| Senjata | Peran (sama seperti v6) | Ciri khas |
|---|---|---|
| **LUCKY** | revolver awal (pengganti DOPH) | gagang kayu dililit lakban, emblem X seperti headphone Alekk, bandana merah di laras, coretan hitungan kill, karat & darah |
| **HAZMAT** | senapan otomatis, unlock 500 (pengganti RIFLE) | milik tim karantina: popor & handguard kuning hazard, lambang biohazard, red dot, senter dan 2 magasin dilakban, glowstick hijau |
| **BUTCHER** | shotgun laras ganda, unlock 1.000 (pengganti SHOTGUN) | popor kayu dengan sabuk peluru merah, emblem tengkorak OUTBREAK di badan senjata, parang dilakban di bawah laras |

- Layar baru `LAYERS_GUN_locked_broke`: BUTCHER sedang dilihat tapi cash kurang (tombol UNLOCK gelap + harga merah), HAZMAT sudah dimiliki.
- Ikut berubah otomatis: layar Guns (+ terkunci), kartu GUNS di main menu, panel senjata di HUD (semua layar gameplay, win/lose/pause, revive, tutorial), kartu loadout, dan popup `unlock_success`.
- Siluet terkunci (`sil_*`) dibuat dari bentuk senjata yang sama, jadi garis luarnya selalu cocok.
- Gambar senjata lama (DOPH, RIFLE, SHOTGUN dari tim) tidak dihapus, disimpan di `12_source/assets_v6_lama/`.

**Folder baru:** `17_senjata` (senjata + siluet), `18_loading_misi` (komponen loading misi), dan `02_background/bg_loading_mission1-5.jpg` (peta zoom tiap misi).

<details><summary>Riwayat v6</summary>

- Semua komponen dicek otomatis supaya tidak ada yang terpotong di tepi PNG; tombol/tag yang keluar bingkai dirapikan; jarak yang mepet dilonggarkan.
- HUD: ikon senjata yang dipakai, angka amunisi satu, tombol medkit (**E**) dan ammo box (**Q**) + keycap.
- Guns & Heroes bisa di-unlock pakai cash (slot terkunci + harga, tombol UNLOCK). Settings: FULLSCREEN, volume bersegmen, QUIT GAME. About/Credits sesuai jobdesk tim.
- Layar baru v6: `LAYERS_GUN_locked`, `LAYER_HEROES_locked`, `gameplay_alert`, `tutorial_overlay`, popup unlock/daily/revive/quit. Victory punya bintang 1-3; Defeat punya alasan kalah + tips; main menu menampilkan status misi.
</details>

## 1. Isi folder

| Folder | Isinya | Format |
|---|---|---|
| `01_screens` | 30 layar penuh: splash RRBY, loading, **loading misi (baru)**, main menu, shop, daily reward, top up, cara bermain, about, setting, heroes (+ terkunci), guns (+ terkunci, + cash kurang), gameplay (map 1, map 2, alert HP rendah), tutorial, win, lose, pause, plus 8 popup | `svg/` (Figma) + `png/` (pratinjau) |
| `02_background` | Background dipisah per lapisan, peta main menu, background gameplay (map 1 & 2), dan **peta loading misi 1-5** (`bg_loading_mission*.jpg`) | SVG, PNG, JPG |
| `03_navbar_garis` | Header, strip tab, garis diagonal, pita hazard, garis tepi | SVG + PNG |
| `04_buttons` | Tombol (kosong dan berlabel), tombol ikon, keycap, switch, selector bahasa, pengatur volume, tab, tombol UNLOCK + harga, EQUIPPED/SELECTED, QUIT GAME | `svg/`, `png/` (1x), `png_2x/` |
| `05_panels_cards` | Panel, header, chip, kartu top up/daily/heroes/guns, slot hero/gun, plat nama, chip harga, panel misi, kartu loadout, chip statistik, banner, kotak tips, bar loading, bingkai modal | sama |
| `06_icons_ui` | Ikon putih (home, retry, next, play, pause, clock, gift, trophy, medkit, gembok, centang) dan bintang | sama |
| `07_stats_bars` | `bar/` bar stats bersegmen; `ikon/` ikon stat dan setting | SVG + PNG |
| `08_hud_gameplay` | Panel pemain, panel misi, timer, pause, tombol medkit/ammo, petunjuk kontrol, bar HP zombie & boss, overlay HP rendah, toast, callout tutorial | sama |
| `09_mission_pins` | Pin misi 1-5 dalam 4 status (biasa, `_current`, `_cleared`, `_locked`) + baris bintang | sama |
| `10_game_art_png` | Sprite: karakter, uang, logo, tengkorak, ikon sosial, ikon senjata misi (`w_*`), ilustrasi heroes lama. **Sprite senjata pindah ke `17_senjata`.** | PNG transparan |
| `11_pola_tile_png` | Tile bintik dan garis yang bisa di-repeat | PNG |
| `13_shop_komponen` | Kartu item, panel detail, stepper, tombol harga, art item vektor | `svg/`, `png/`, `png_2x/` |
| `14_daily_komponen` | Kartu hari, banner streak, countdown, tombol claim | sama |
| `15_button_states` | Tombol kosong dalam 4 state: `normal`, `hover`, `pressed`, `disabled` | sama |
| `16_popups` | Bingkai dialog kosong, 8 dialog lengkap, tombol dialog | sama |
| `17_senjata` | **Baru:** `gun_lucky`, `gun_hazmat`, `gun_butcher` + siluet `sil_*` (PNG 1x muat di kotak 420 x 260, 2x untuk layar besar) | `svg/`, `png/`, `png_2x/` |
| `18_loading_misi` | **Baru:** reticle target, lencana target misi 1-5, plat zona 1-5, cap kesulitan 5 warna, titik zombie, tag LIVE, bingkai kamera, pita judul (berisi & kosong), baris intel (berisi & kosong), kartu loadout (hero, gun, kosong), bar deploy (kosong, 42%, penuh), strip tips (berisi & kosong) | `svg/`, `png/`, `png_2x/` |
| `_SHEETS_import_sekali_klik` | Satu file per kategori berisi semua komponen tersusun dan **sudah bernama** | SVG + PNG |
| `12_source` | Skrip Python pembuat semua file ini (`guns_art.py` = gambar senjata, `build7.py` = loading misi) | .py |

## 2. Import ke Figma

1. Buka file Figma baru. Bikin satu Page per kategori (misalnya `Screens`, `Buttons`, `Panels`).
2. **Cara tercepat:** drag file di `_SHEETS_import_sekali_klik` ke canvas. Setiap komponen jadi satu grup dengan nama layer yang jelas (misalnya `btn_green_M_blank`).
3. Layar penuh: drag isi `01_screens/svg` ke canvas. Tiap layar jadi 1 frame ukuran 1920 x 1080 (kalau jadi grup, ubah ke Frame dengan Ctrl/Cmd + Alt + G).
4. Ubah elemen yang dipakai berulang jadi **Component** (pilih lalu Ctrl/Cmd + Alt + K). Mulai dari tombol, panel, dan tab.
5. Tombol bernama `*_blank` sengaja **tanpa teks**: taruh teks sendiri di atasnya (dan itu cocok untuk Unity, lihat bagian 3).
6. Gambar tertanam di dalam SVG, jadi nggak perlu file tambahan. Teks tetap bisa diedit selama font Inter terpasang. **Senjata v7 masuk sebagai vektor** (grup bernama `gun_lucky`, `sil_hazmat`, dst.), jadi warnanya bisa langsung diubah.

Catatan: pola hazard, bintik, dan garis diagonal sudah diratakan jadi gambar tertanam, karena Figma tidak membaca `<pattern>` dari SVG. Kalau mau mengatur ukuran bintik lagi, pakai `bintik_generator.html` atau tile di `11_pola_tile_png` (Fill, Image, mode Tile).

## 3. Dari Figma ke Unity

**Pengaturan project**
- Canvas Scaler: *Scale With Screen Size*, Reference Resolution **1920 x 1080**, Match **0.5**.
- Import PNG sebagai Texture Type **Sprite (2D and UI)**, Compression **None** atau High Quality, Filter Mode **Bilinear**, Pixels Per Unit **100**.
- Pakai folder `png_2x` untuk tampilan tajam di layar besar; pakai `png` (1x) kalau ukuran file jadi masalah.

**Tombol dan panel (9-slice)**
- Pakai tombol/panel `*_blank` sebagai sprite sliced (Image Type: *Sliced*). Nilai border (kiri, bawah, kanan, atas) per file ada di **`unity_9slice.csv`** dan dimasukkan lewat Sprite Editor. Untuk file 2x, kalikan nilai border dengan 2.
- Teks tombol dibuat dengan **TextMeshPro** di atas sprite, jangan memakai gambar yang sudah ada teksnya (file `btn_label_*` hanya contoh tampilan).
- Font: buat TMP Font Asset dari Inter ExtraBold (Window, TextMeshPro, Font Asset Creator).
- **State tombol:** pada komponen `Button`, atur *Transition* ke **Sprite Swap**. Isi *Highlighted* dan *Selected Sprite* dengan `*_hover_blank`, *Pressed Sprite* dengan `*_pressed_blank`, dan *Disabled Sprite* dengan `*_disabled_blank` (semua di `15_button_states`). Saat ditekan, geser teks/ikon tombol turun sekitar 5 px.
- **Popup:** susun dari `dialog_frame_*_blank`, isi dengan TMP, lalu pasang tombol dari `dialogbtn_*`. Latar gelap di belakang popup cukup `Image` hitam alpha sekitar 0.6 yang menutupi layar.

**Loading misi (baru di v7)** - susunan dari bawah ke atas:
1. `bg_loading_mission{n}.jpg` sesuai misi yang dipilih (layar penuh). Di semua gambar ini **pin misi selalu jatuh di x = 560, y = 440** (dihitung dari kiri atas layar 1920 x 1080), jadi reticle dan lencana tidak perlu dipindah, cukup ganti gambar peta.
2. `Image` hitam alpha ~0.38 layar penuh, lalu `bg_4_vignette`.
3. `loading_target_reticle` di tengah (560, 440): putar pelan (misalnya 20 derajat/detik). Di atasnya `loading_target_badge_mission{n}_*` sesuai misi.
4. `loading_zombie_blip`: munculkan 12-16 buah secara acak 120-330 px dari pusat reticle, animasikan skala/alpha naik-turun supaya berdenyut.
5. `loading_zone_plate_mission{n}` di kanan atas reticle, `loading_viewfinder_1000x760` + `loading_live_tag` di kiri atas.
6. Kolom kanan (mulai x = 1096): `loading_title_ribbon_blank` + teks TMP "MISSION" dan angka misi (warna emas `#FFD21A`), `loading_diff_stamp_*` sesuai kesulitan (diputar -7 derajat), `loading_intel_row_blank` x3 + ikon + TMP, `loading_tile_blank` x2 + sprite hero & senjata yang sedang dipakai + TMP nama.
7. Bar: `loading_deploy_bar_empty` sebagai dasar, `loading_deploy_bar_full` di atasnya dengan Image Type **Filled** (Horizontal, origin Left) dan `fillAmount = progres`. Karakter (`hero_run`, dibalik menghadap kanan, lebar 160) berdiri di atas bar pada x = 360 + progres x 1300.
8. `loading_tip_strip_blank` + keycap + TMP untuk tips.

**Elemen lain**
- Switch, selector bahasa, pengatur volume, tab: ukuran tetap, pakai sebagai Image biasa (tidak di-slice). Tab aktif dan nonaktif adalah dua sprite untuk ditukar lewat script.
- Bar stats & volume: jumlah segmen berwarna = nilai / nilai maksimum x jumlah segmen (stats 20, volume 10).
- **Senjata:** pakai `17_senjata/png_2x/gun_*@2x.png` untuk panel Guns, slot, HUD, dan loadout (Preserve Aspect aktif). Untuk slot terkunci pakai `sil_*` dengan alpha ~0.55 + gembok.
- **Tombol keyboard di HUD:** medkit = **E**, ammo box = **Q** (tampil di HUD, How to Play, Shop, dan tips loading). Kalau tombolnya diganti di Unity, ganti juga hurufnya di keycap.
- **Pin misi:** tukar sprite sesuai progres pemain: `_locked` untuk misi yang belum terbuka, `_current` untuk misi berikutnya, `_cleared` + `pin_stars_Nof3` untuk misi selesai. Klik pin terkunci menampilkan `panel_mission_locked`.
- **Bintang hasil misi** (saran aturan): 1 bintang = menang, 2 = menang dengan HP di atas 50%, 3 = menang dengan HP di atas 50% dan sisa waktu di atas 30 detik.
- **Unlock hero/senjata:** slot terkunci menampilkan harga; tombol `btn_unlock_price` (hijau kalau cash cukup, `_broke` kalau kurang, lalu munculkan `popup_not_enough_cash`). Setelah berhasil tampilkan `popup_unlock_success`.
- **Revive:** saat HP habis dan pemain punya REVIVE, tampilkan `popup_revive` dengan hitung mundur 5 detik sebelum layar Defeat.
- **Toast:** muncul 2-3 detik di tengah atas (di bawah timer), lalu menghilang. **Overlay HP rendah** (`hud_low_hp_vignette`): Image layar penuh, aktifkan saat HP di bawah 25% dan animasikan alpha-nya naik-turun.
- **Tutorial:** lapisan gelap dengan lubang sorotan bisa dibuat dari 4 Image hitam di sekeliling area yang disorot (atau Mask), lalu `tutorial_callout` + `tutorial_arrow_down`.
- Background berlapis: susun dari bawah ke atas `bg_1_foto_gelap`, `bg_2_bintik_halftone`, `bg_3_cipratan_darah`, `bg_4_vignette`.
- Anchor yang disarankan: header di atas (stretch horizontal, tinggi 120), footer dan tombol BACK di kiri bawah, HUD: panel pemain kiri atas, panel misi tengah atas, pause kanan atas, tombol medkit & ammo kiri bawah.

## 4. Palet warna

| Nama | Hex | Dipakai untuk |
|---|---|---|
| Marun | `#700000` | header, brand |
| Darah | `#B30000` | aksen merah |
| Hitam tinta | `#0B0B0B` | semua border |
| Aspal | `#1D1D20` | panel gelap |
| Krem | `#F2EEE6` | panel terang, keycap |
| Hazard | `#F2C200` | pita, tombol kuning |
| Toxic | `#5AA000` | tombol hijau, ON, glowstick HAZMAT |
| Emas | `#FFD21A` | angka uang, bintang, angka misi |
| HP / ATK / SPD | `#E53935` / `#FF8F00` / `#F2C200` | warna stat |
| DMG / AMMO / F.RATE | `#FF8F00` / `#F2C200` / `#7CB518` | warna stat senjata |
| Warna misi 1-5 | `#FFCB6B` / `#A8E634` / `#B266F2` / `#6FC6FF` / `#FF5A5A` | pin, lencana target, cap kesulitan, meter THREAT |

## 5. Ukuran penting
- Header 120 px • Strip tab 100 px (mulai di y=122) • Konten mulai y=232 • Footer mulai y=960
- Tombol kecil (S) 160x56 • sedang (M) 260x66 • besar (L) 380x84; tiap tombol punya lip bawah 8 px
- Kartu kontrol 620x325 • Panel besar 880x640 • Slot daftar hero/gun 470x206 • Tombol item HUD 120x120 • Modal win/lose 720x820
- Loading misi: pusat reticle (560, 440) • kolom kanan x 1096-1864 • baris intel 768x64 • kartu loadout 375x192 • bar deploy x 340, y 900, 1340x64

## 6. Data contoh yang perlu lu ganti
- **Senjata:** nama, stat, dan harga ada di `GUNS` (`12_source/build2.py`). Stat contoh masih sama dengan v6: LUCKY 24/40/250, HAZMAT 32/90/450, BUTCHER 70/24/90 (DMG/AMMO/F.RATE); harga unlock HAZMAT 500, BUTCHER 1.000. Kalau tim mau tetap pakai nama lama (misalnya DOPH), cukup ganti teks namanya di `GUNS`, gambarnya tetap. Gambar senjata ada di `12_source/guns_art.py`.
- **Hero:** ERIKA dan HANK masih siluet. Stat contoh ERIKA 80/55/280, HANK 160/60/180, harga unlock 800 dan 1.500. Ubah di `HEROES` (`build2.py`).
- **Misi 2-5:** target, waktu, dan hadiah masih contoh (30/40/50/60 zombie, 120-210 detik, +150 sampai +500). Ubah di `MDATA` (`build3.py`). Progres di layar contoh: misi 1-2 selesai, misi 3 berikutnya, misi 4-5 terkunci (`PROGRESS`).
- **Loading misi:** jumlah titik zombie dan posisi zona merah cuma hiasan (acak); "ZONE 0n" mengikuti nomor misi.
- **Saldo contoh** di header: 100 (layar biasa), 1.250 (layar unlock), 750 (setelah unlock). **Paket dan harga top up** juga contoh.
- **Ikon Misi 4** digambar ulang karena potongan lamanya rusak. Kalau file sabit aslinya ada, timpa `12_source/assets2/w_scythe.png`.
- **Kartu HEROES** di main menu menampilkan hero yang dipakai (Alekk). Ilustrasi lama tetap ada di `10_game_art_png/heroes_art.png`.
- Zombie belum ada aset; bar HP zombie, bar boss, dan efek HP rendah sudah disiapkan sebagai komponen.

## 7. Ide lanjutan (opsional)
- Sprite senjata di tangan karakter saat gameplay masih pistol bawaan `hero_run`. Kalau mau, tangan karakter bisa diganti sesuai senjata yang dipakai.
- Daily mission / achievement, kalau ingin tujuan harian selain login reward.
- Layar pilih map kalau map gameplay bertambah.

## 8. Membuat ulang semua file
`python3 build_kit.py` lalu `python3 kit_readme.py` (di folder `12_source`; butuh Python, Pillow, numpy, cairosvg, dan font Inter). Folder pendukung (`komponen`, `aset_bintik_garis`, `aset_bar_ikon`) dan peta loading misi (`assets2/bg_loading_mission*.jpg`) dibuat otomatis kalau belum ada. Semua warna ada di bagian KONFIG `build2.py`.
