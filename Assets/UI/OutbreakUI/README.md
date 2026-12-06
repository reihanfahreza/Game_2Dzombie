# OUTBREAK UI KIT (v9.2)

Semua layar dan komponen UI OUTBREAK, dirapikan per kategori supaya bisa diimport ke **Figma** untuk dicek dan diubah, lalu dipakai di **Unity**.

- Layar penuh: 30 • Komponen terpisah: 344 • Resolusi desain: **1920 x 1080**
- Font: **Inter** (ExtraBold / Black). Install dulu supaya teks di Figma tampil benar (Figma sudah punya Inter bawaan).

## Yang berubah setelah v9.2: siluet hero terkunci baru (2026-11-14)

- `10_game_art_png/sil_hero.png` dibuat ulang dari art ALEKK terbaru (`hero_run_tanpa_pistol` + LUCKY), hitam penuh, kanvas tetap 372x233 dan tetap menghadap kiri. Siluet lama rambutnya hilang. Versi besarnya ada di `sil_hero_hires.png` (1088x920).
- Siluet lama masih disimpan di `12_source/assets/sil_hero_v8.png`. `12_source/assets/sil_hero.png` ikut diganti supaya build ulang memakai siluet baru.
- Layer `HERO_siluet_terkunci` diganti di `11_heroes`, `12_heroes_locked`, `slot_hero_locked`, `slot_hero_locked_focus` dan `sheet_05_panels_cards`. Posisi dan ukuran layer tidak berubah, dan preview PNG-nya (1x/2x) sudah dirender ulang.
- Di Unity (`Assets/UI/OutbreakUI/10_game_art_png/sil_hero.png`) belum diganti. Kalau mau ikut, timpa PNG-nya saja dan jangan hapus `.meta`.

## Yang berubah di v9.2 (revisi lanjutan, siap Figma dan Unity)

**1. Main menu punya 3 state** (dibuat dengan `12_source/main_menu_b.js`). Kartu di tengah yang besar selalu misi yang sedang dipilih. Kartu lain bergeser seperti carousel, dan tombol panah jadi abu-abu kalau sudah di ujung daftar.

| Layar | Isi |
|---|---|
| `03_main_menu` | Default: misi berikutnya (MISSION 3) dipilih, dengan tag **NEXT** |
| `03c_main_menu_ulang_misi1` | Pemain memilih misi yang sudah selesai: tag **REPLAY**, bintang terbaik, dan tab di atas PLAY menulis "REPLAY" |
| `03d_main_menu_semua_selesai` | Semua misi selesai: judul **ALL CLEAR**, kartu trofi "ALL MISSIONS CLEARED" dengan total bintang |

- Cap **CLEARED** sekarang berupa stempel miring di atas gambar peta, jadi tidak lagi menabrak nama zona yang panjang.
- Berat file main menu turun dari **7,2 MB ke 2,1 MB**: latar memakai `bg_map.jpg`, dan gambar kartu memakai potongan kecil.

**2. Komponen main menu untuk Unity dan Figma: `20_main_menu/`**
- `svg/` (Figma), `png/` (1x), dan `png_2x/` (2x). Totalnya 38 komponen: dasar kartu misi, bingkai kartu dipilih, lencana misi 1-5, tag kesulitan (5 warna + terkunci), tag zona, NEXT, REPLAY, cap CLEARED, gembok, plat hero, bar statistik bersegmen, plat senjata miring, chip statistik, tombol PLAY miring (normal/hover/pressed/disabled), ikon play, panah », tombol geser, dasar bar bawah, dan lampu sorot hero.
- Daftar lengkap dan cara pakainya ada di `20_main_menu/DAFTAR_KOMPONEN.md`. Nilai 9-slice untuk 12 komponen yang bisa di-slice sudah ditambahkan ke `unity_9slice.csv`.
- `20_main_menu/gambar/` berisi gambar kartu misi `peta_misi_1…5_kartu.jpg` (800x500) dan `hero_alekk_bar.png`.

**3. Peta misi (`03b`) sekarang layar peta saja.** Judul MISSION MAP, pin, panel info misi, dan tombol **BACK**. DAILY, SHOP, GUNS, dan HEROES tidak muncul dua kali lagi. Tag HARD di panel misi memakai warna misinya (ungu), sama seperti pin.

**4. Hero memegang senjata yang dipakai di semua layar dan komponen.** Sebelumnya hero di layar pegang pistol biru, padahal HUD bilang LUCKY.
- Layer-nya: `HERO_Alekk_pegang_LUCKY`, isinya `HERO_Alekk_tanpa_pistol` + `GUN_lucky_di_tangan`. Gagang senjata ditutup kepalan tangan lewat clip.
- Untuk HAZMAT/BUTCHER: di Figma ganti gambar `gun_lucky`. Di Unity: Image hero + Image senjata + Mask kepalan.
- Dipakai di layar 02, 11, 12, 18, 20, 21, 22-30 dan di komponen `loadout_card_hero`, `slot_hero_selected`, `loading_tile_hero`.
- Art yang dipakai: `10_game_art_png/hero_run_tanpa_pistol.png` (penuh) dan `_497.png` (kecil).

**5. Heroes:** gambar preview ALEKK diperbesar dan bayangannya menempel di kaki (dulu melayang).
**6. Settings:** ALEKK ditaruh di kiri dan panel digeser ke kanan, jadi sisi layar tidak kosong lagi. Popup Quit Game (`18`) ikut memakai tampilan ini.
**7. Gameplay ada zombienya** (layar 22-30): 2 walker + 1 heavy, memakai sprite asli game (`14_sprites`), masing-masing dengan bayangan dan bar HP zombie dari kit.

**Dicek:** semua layar dirender ulang dan dibandingkan dengan v8. 15 layar yang tidak direvisi tetap identik (0 piksel beda). Semua layer di 33 layar punya nama, tanpa nama kembar.

**Dibuang ke Recycle Bin** (masih bisa dikembalikan dari Windows):
- `10_game_art_png/w_knife`, `w_ak`, `w_katana`, `w_scythe`. Sudah diganti `19_ikon_misi`; salinannya untuk skrip Python tetap ada di `12_source/assets2`.
- `05_panels_cards/card_guns` dan `card_heroes` (kartu main menu lama, sudah tidak dipakai di layar mana pun), termasuk di sheet-nya.
- Skrip lama `menu_concepts.js` dan `install_menu_b.js`.

**Membuat ulang:** `node 12_source/main_menu_b.js <kit>` (layar 03/03c/03d + komponen), lalu `node 12_source/revisi_layar.js <kit> <folder project Unity>`. Keduanya aman dijalankan berulang. Lanjutkan dengan `node 12_source/flowmap.js <kit>`.

## Yang berubah di v9.1 (main menu baru + ikon misi bertema)

**1. Main menu baru: konsep "kartu misi"** (`01_screens/svg/03_main_menu.svg`, dibuat dengan `12_source/menu_concepts.js`).
Lima misi berjajar sebagai kartu: peta zona, ikon, nama zona, kesulitan, target, hadiah, dan bintang. Misi berikutnya dibesarkan dengan bingkai kuning + tag NEXT, misi terkunci digembok dengan syarat buka.
Bar bawah berisi:
- hero (ALEKK pegang senjata yang dipakai, plat nama + bar HP/ATK/SPD + tombol ganti)
- senjata di plat miring (EQUIPPED, DMG/AMMO, tombol GUNS)
- kartu DAILY dan SHOP
- tombol PLAY miring dengan tab misi yang dipilih

Layer atas: `BG_latar` → `KONTEN` (`JUDUL_pilih_misi`, `KARTU_misi_1…5`, `PANAH_geser`) → `BAR_bawah` (`LOADOUT_hero`, `LOADOUT_senjata`, `MENU_cepat`, `AKSI_PLAY`) → `HEADER`.

**2. Peta misi lama tetap ada** sebagai `03b_peta_misi`, dibuka dari tombol **MAP** di main menu.

**3. Ikon misi dummy diganti ikon bertema** sesuai peta tiap misi (`19_ikon_misi/`: `svg`, `png` 128 px, `png_2x` 256 px):

| Misi | Ikon | Tempat di peta |
|---|---|---|
| 1 HIGHWAY | barikade + kerucut lalu lintas | jalan raya, bus ringsek |
| 2 BRIDGE | jembatan gantung putus di atas air | jembatan tepi pantai |
| 3 WATER TOWER | menara air berkarat bocor cairan hijau | plaza menara air |
| 4 DOWNTOWN | gedung kaca retak | pusat kota |
| 5 THE NEST | tangan zombie keluar dari tanah | reruntuhan paling parah |

Sudah diganti di semua tempat: pin misi (`09_mission_pins`, 15 pin), lencana target loading misi (`18_loading_misi`, 5 lencana), kedua sheet-nya, `03b_peta_misi`, dan `21_loading_misi`. Preview PNG yang berubah sudah dirender ulang.
File lama `w_knife`, `w_ak`, `w_katana`, `w_scythe` sudah dibuang dari kit di v9.2 (scene Unity masih punya salinannya sendiri sampai pin di game diganti). `w_skull` tetap ada karena dipakai sebagai ikon tengkorak umum.

**4. `10_game_art_png/hero_run_tanpa_pistol.png`**: art ALEKK tanpa pistol biru, kepalan tangannya sudah dirapikan.
Senjata yang sedang dipakai ditaruh di tangannya (gagangnya ditutup kepalan). Cara ini dipakai di bar bawah main menu.

## Yang berubah di v9 (layer rapi buat Figma)

Gambarnya **tidak berubah sama sekali**: tiap layar dirender sebelum dan sesudah dirapikan, selisihnya 0 piksel di ke-30 layar. Yang berubah cuma susunan dan nama layer-nya.

**1. Layar diurutkan sesuai alur main.** Nama file di `01_screens/svg` dan `png` sekarang diawali nomor, dari buka game sampai menang/kalah. Kalau semua file di-drag ke Figma, urutannya langsung benar. Gambaran alurnya ada di **`00_ALUR_layar.png`**.

| No | Bagian | Layar |
|---|---|---|
| 01-03d | Buka game | splash RRBY, loading awal, main menu (3 state: 03, 03c, 03d), peta misi 03b (dari tombol MAP) |
| 04-20 | Menu utama dan isinya | daily (+popup), shop (+3 popup), top up, heroes (+terkunci), guns (+terkunci, cash kurang, popup unlock), settings (+popup quit), about, how to play |
| 21-30 | Misi | loading misi, tutorial, gameplay map 1 & 2, HP rendah, pause, popup back to menu, popup revive, menang, kalah |

**2. Susunan layer atas sama di semua layar** (urut dari belakang ke depan; di panel Figma urutannya kebalik, yang paling depan ada di atas):

| Jenis layar | Layer atas |
|---|---|
| Layar menu | `BG_menu` → `TABS` → `KONTEN` → `HEADER` → `FOOTER` |
| Splash, loading, main menu | `BG_latar` → `KONTEN` (→ `HEADER`) |
| Popup di atas menu | `LAYAR_belakang_<layar>` → `OVERLAY_gelap` → `POPUP_<nama>` |
| Gameplay | `SCENE_gameplay` → `OVERLAY_…` → `MODAL_…` / `POPUP_…` / `TUTORIAL_…` |

**3. Tidak ada lagi layer tanpa nama di level atas.** Elemen yang dulu lepas sekarang dikelompokkan dan diberi nama. Contohnya: 69 `polygon` di layar loading sekarang jadi `BAR_loading` (`bingkai`, `segmen_isi_1…`, `segmen_kosong_…`), lalu ada `STRIP_hazard_atas`, `LOGO_judul`, `PANEL_settings` › `BARIS_sfx_volume`…, dan `KREDIT_programming`.

**4. Teks punya nama dan pasangannya kelihatan.** Teks berbayangan terdiri dari 2 layer teks. Sekarang keduanya ada dalam satu grup `TEKS_<isi>`, isinya `TEKS_<isi>_bayangan` + `TEKS_<isi>`. Kalau teksnya diganti, ganti dua-duanya (atau hapus layer bayangan dan pakai efek *Drop Shadow* Figma: X 3, Y 4, blur 0, hitam 65%).

**5. Nama kembar diberi nomor** (`cipratan_darah_1…4`, `BINTANG_nyala_1/2`, `CHIP_nama_M_Arroyan_1/2`…), juga di 416 SVG komponen dan sheet.

**Nama lama → baru**

| Lama | Baru | Lama | Baru |
|---|---|---|---|
| rrby_studio | 01_splash_rrby_studio | layer_setting | 17_settings |
| loading_screen | 02_loading_awal | popup_quit_game | 18_popup_quit_game |
| main_menu | 03_main_menu | layer_ABOUT | 19_about |
| daily | 04_daily_reward | layer_CARA_BERMAIN | 20_how_to_play |
| popup_daily_reward | 05_popup_daily_reward | loading_mission | 21_loading_misi |
| shop | 06_shop | tutorial_overlay | 22_tutorial |
| popup_confirm_buy | 07_popup_confirm_buy | gameplay | 23_gameplay_map1 |
| popup_purchase_success | 08_popup_purchase_success | gameplay_map2 | 24_gameplay_map2 |
| popup_not_enough_cash | 09_popup_not_enough_cash | gameplay_alert | 25_gameplay_hp_rendah |
| topup_cash | 10_topup_cash | pause_condition | 26_pause |
| LAYER_HEROES | 11_heroes | popup_confirm_quit | 27_popup_back_to_menu |
| LAYER_HEROES_locked | 12_heroes_locked | popup_revive | 28_popup_revive |
| LAYERS_GUN | 13_guns | win_condition | 29_menang_victory |
| LAYERS_GUN_locked | 14_guns_locked | LOSE_CONDITION | 30_kalah_defeat |
| LAYERS_GUN_locked_broke | 15_guns_locked_cash_kurang | popup_unlock_success | 16_popup_unlock_success |

**Kalau kit dibuat ulang dari skrip Python** (`build_kit.py`), hasilnya kembali ke nama dan susunan v8. Jalankan lagi perapiannya (butuh Node.js dan Microsoft Edge buat cek render):
`node 12_source/build_v9.js <folder kit hasil build> <folder output>` lalu `node 12_source/flowmap.js <folder output>`.
Pengelompokan per layar ada di tabel `SPEC` di `12_source/figma_layers.js`. Kalau isi layar berubah, cek nomornya dengan `node 12_source/inspect.js <layar.svg>`.

## Cek v9: yang masih perlu ditambah atau direvisi

**Perlu ditambah**
1. **Layar misi terkunci.** Komponen `panel_mission_locked` sudah ada, tapi belum ada layar yang memperlihatkannya (tap pin misi 4/5).
2. ~~**Zombie di layar gameplay.**~~ Sudah di v9.2 (walker + heavy dari `14_sprites`, dengan bar HP).
3. **ERIKA dan HANK yang sudah bisa dipilih.** Di game keduanya sudah playable, tapi di kit masih siluet terkunci. Tunggu art karakter final.
4. **Versi Bahasa Indonesia.** Game punya EN/ID, kit baru EN. Teks ID lebih panjang (misalnya PENGATURAN, BELI SEKARANG), jadi perlu dicek muat atau tidak di tombol dan tab.
5. (Opsional) Loading misi 1, 2, 4, 5. Komponennya sudah ada, layarnya baru misi 3.

**Perlu direvisi**
1. ~~Karakter pegang pistol biru~~: sudah pegang LUCKY di v9.2. Art karakter final tetap menyusul.
2. ~~Heroes: hero kecil dan bayangan melayang~~: sudah di v9.2.
3. ~~Settings kosong di samping~~: sudah di v9.2.
4. ~~Warna HARD di peta misi~~: sudah di v9.2.
5. ~~Main menu baru~~ dan ~~ikon misi~~: sudah, lihat v9.1.

<details><summary>Riwayat v8</summary>


**1. Bug karakter Alekk diperbaiki**
- Di layar win, lose, pause, popup *back to menu* dan *revive*, Alekk dulu masuk ke balik panel dialog (setengah badan dan pistolnya tertutup). Sekarang di layar-layar itu Alekk digeser ke kiri, jadi selalu utuh di samping dialog.
- `hero_run.png` diganti gambar baru yang **menghadap kanan** dan **dipangkas rapat** (993 x 920, tidak ada ruang kosong transparan lagi). Dulu file menghadap kiri + ruang kosong besar, lalu dibalik lewat transform di SVG, sehingga kotak layernya di Figma jauh lebih besar dari karakternya dan menimpa layer lain. Sekarang di SVG tidak ada transform flip untuk Alekk.
- **Di Unity: matikan Flip X** untuk `hero_run` (gambar sudah menghadap kanan). Ukuran karakter tetap sama: kalau dipakai sebagai sprite di dunia game, Pixels Per Unit tetap **400**. Untuk UI cukup atur ukuran RectTransform (Preserve Aspect aktif).
- Posisi Alekk di semua layar lain tidak berubah.

**2. Semua grup punya nama yang jelas** (lihat bagian *Nama layer di Figma* di bawah)
Tidak ada lagi `Group 123`. Tiap bagian langsung kelihatan isinya: `HERO_Alekk`, `HEADER`, `CARD_DAILY`, `PIN_misi_3_HARD_current`, `PANEL_info_misi_3`, `BTN_PLAY`, `MODAL_menang_VICTORY`, dst.

**3. Main menu lebih lega**
DAILY dan SHOP sekarang dua kartu sejajar di kiri atas (gaya sama dengan kartu GUNS / HEROES), panel misi tetap di kiri bawah dengan jarak yang lapang. SHOP tidak lagi terhimpit di antara DAILY dan panel misi. Komponen baru: `card_daily` (diperbarui) dan `card_shop` di `05_panels_cards`.

**4. Kotak hari di Daily Reward bergaya peti suplai**
Kotak hari (`daycard_*`) sekarang seperti peti suplai penyintas: badan baja bertekstur garis miring + bracing silang, baut di sudut, plat **DAY n** stensil, pita hazard di bawah plat, dan plat hadiah di bawah. Hari yang sudah diambil diredupkan dengan **cap merah CLAIMED**, hari ini berbingkai hazard menyala + tag TODAY, hari ke-7 jadi peti BONUS emas.

**5. File lama dibersihkan**
Dihapus karena sudah tidak dipakai: skrip lama `build.py`, `extract.py`, `extract2.py`, `extract_bg_bersih.py`, `pin_opsi.py`; gambar lama `heroes_art.png`, `hud_ak.png`, `sil_gun.png`, `rrby_logo_asli.png`, `ic_move.png`, `ic_medkit.png`, `ic_money.png`, `_t.png`, screenshot `scr_gameplay.jpg` & `scr_shop.jpg`; folder `assets_v6_lama` (senjata DOPH/RIFLE/SHOTGUN yang sudah diganti LUCKY/HAZMAT/BUTCHER); `02_background/bg_menu_dark.jpg` (gambarnya sama dengan `bg_1_foto_gelap.jpg`); serta fungsi layar versi lama di skrip.

</details>

## Nama layer di Figma

Nama grup di SVG = nama layer di Figma. Awalan menunjukkan jenis bagian:

| Awalan | Artinya | Contoh |
|---|---|---|
| `HERO_` | karakter yang dimainkan | `HERO_Alekk`, `HERO_siluet_terkunci` |
| `BG_` | latar belakang | `BG_menu`, `BG_peta_kota`, `BG_map1_kota` |
| `HEADER`, `TABS`, `FOOTER`, `KONTEN` | bagian tetap layar | `TAB_GUNS_aktif`, `BTN_BACK`, `UANG_saldo` |
| `BTN_` | tombol yang bisa ditekan | `BTN_PLAY`, `BTN_UNLOCK_cash_kurang`, `BTN_item_medkit_E` |
| `TAG_` / `KEY_` | label kecil / tombol keyboard | `TAG_TODAY`, `TAG_kesulitan_HARD`, `KEY_W` |
| `CARD_` / `PANEL_` / `SLOT_` | kotak isi | `CARD_DAILY`, `CARD_hari_3_today`, `PANEL_stats`, `SLOT_gun_LUCKY` |
| `PIN_misi_` | pin di peta (nomor, kesulitan, status) | `PIN_misi_4_EXPERT_locked` |
| `HUD_` | tampilan saat bermain | `HUD_panel_pemain`, `HUD_target_misi`, `HUD_timer` |
| `MODAL_` / `POPUP_` / `OVERLAY_` | dialog dan lapisan gelap | `MODAL_kalah_DEFEAT`, `POPUP_revive`, `OVERLAY_gelap` |
| `IKON_` / `ART_` | ikon kecil / gambar item | `IKON_gembok`, `ART_medkit`, `gun_lucky` |
| `BARIS_` / `BAR_` / `PLAT_` | baris info, bar bersegmen, plat nama | `BARIS_info_REWARD`, `BAR_segmen`, `PLAT_nama_ALEKK` |
| huruf kecil | detail di dalam komponen | `panel_dasar`, `bayangan`, `dasar_tombol_green`, `TEKS_...` |

<details><summary>Riwayat v7.1</summary>

- Sprite Alekk diganti gambar baru yang bersih (versi 4x, menghadap kiri). Di v8 diganti lagi dengan versi menghadap kanan yang dipangkas rapat.
- `hero_alek.png`: garis di tepi atas dibuang dan gambar dipangkas (207 x 234).
</details>

<details><summary>Riwayat v7</summary>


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

**Folder baru:** `17_senjata` (senjata + siluet), `18_loading_misi` (komponen loading misi), dan `02_background/bg_loading_mission1-5.jpg` (peta zoom tiap misi).
</details>

<details><summary>Riwayat v6</summary>

- Semua komponen dicek otomatis supaya tidak ada yang terpotong di tepi PNG; tombol/tag yang keluar bingkai dirapikan; jarak yang mepet dilonggarkan.
- HUD: ikon senjata yang dipakai, angka amunisi satu, tombol medkit (**E**) dan ammo box (**Q**) + keycap.
- Guns & Heroes bisa di-unlock pakai cash (slot terkunci + harga, tombol UNLOCK). Settings: FULLSCREEN, volume bersegmen, QUIT GAME. About/Credits sesuai jobdesk tim.
- Layar baru v6: `LAYERS_GUN_locked`, `LAYER_HEROES_locked`, `gameplay_alert`, `tutorial_overlay`, popup unlock/daily/revive/quit. Victory punya bintang 1-3; Defeat punya alasan kalah + tips; main menu menampilkan status misi.
</details>

## 1. Isi folder

| Folder | Isinya | Format |
|---|---|---|
| `00_ALUR_layar.png` | Semua layar dalam urutan alur main | PNG |
| `01_screens` | 30 layar penuh (nama diawali nomor urut alur): splash RRBY, loading, loading misi, main menu, shop, daily reward, top up, cara bermain, about, setting, heroes (+ terkunci), guns (+ terkunci, + cash kurang), gameplay (map 1, map 2, alert HP rendah), tutorial, win, lose, pause, plus 8 popup | `svg/` (Figma) + `png/` (pratinjau) |
| `02_background` | Background dipisah per lapisan, peta main menu, background gameplay (map 1 & 2), dan **peta loading misi 1-5** (`bg_loading_mission*.jpg`) | SVG, PNG, JPG |
| `03_navbar_garis` | Header, strip tab, garis diagonal, pita hazard, garis tepi | SVG + PNG |
| `04_buttons` | Tombol (kosong dan berlabel), tombol ikon, keycap, switch, selector bahasa, pengatur volume, tab, tombol UNLOCK + harga, EQUIPPED/SELECTED, QUIT GAME | `svg/`, `png/` (1x), `png_2x/` |
| `05_panels_cards` | Panel, header, chip, kartu top up/daily/shop/heroes/guns, slot hero/gun, plat nama, chip harga, panel misi, kartu loadout, chip statistik, banner, kotak tips, bar loading, bingkai modal | sama |
| `06_icons_ui` | Ikon putih (home, retry, next, play, pause, clock, gift, trophy, medkit, gembok, centang) dan bintang | sama |
| `07_stats_bars` | `bar/` bar stats bersegmen; `ikon/` ikon stat dan setting | SVG + PNG |
| `08_hud_gameplay` | Panel pemain, panel misi, timer, pause, tombol medkit/ammo, petunjuk kontrol, bar HP zombie & boss, overlay HP rendah, toast, callout tutorial | sama |
| `09_mission_pins` | Pin misi 1-5 dalam 4 status (biasa, `_current`, `_cleared`, `_locked`) + baris bintang | sama |
| `10_game_art_png` | Sprite: karakter, uang, logo, tengkorak, ikon sosial, ikon senjata misi (`w_*`). `hero_run` menghadap kanan. Sprite senjata ada di `17_senjata`. | PNG transparan |
| `11_pola_tile_png` | Tile bintik dan garis yang bisa di-repeat | PNG |
| `13_shop_komponen` | Kartu item, panel detail, stepper, tombol harga, art item vektor | `svg/`, `png/`, `png_2x/` |
| `14_daily_komponen` | Kartu hari gaya peti suplai (`claimed`, `today`, `upcoming`, `bonus_day7`), banner streak, countdown, tombol claim | sama |
| `15_button_states` | Tombol kosong dalam 4 state: `normal`, `hover`, `pressed`, `disabled` | sama |
| `16_popups` | Bingkai dialog kosong, 8 dialog lengkap, tombol dialog | sama |
| `17_senjata` | `gun_lucky`, `gun_hazmat`, `gun_butcher` + siluet `sil_*` (PNG 1x muat di kotak 420 x 260, 2x untuk layar besar) | `svg/`, `png/`, `png_2x/` |
| `18_loading_misi` | Reticle target, lencana target misi 1-5, plat zona 1-5, cap kesulitan 5 warna, titik zombie, tag LIVE, bingkai kamera, pita judul (berisi & kosong), baris intel (berisi & kosong), kartu loadout (hero, gun, kosong), bar deploy (kosong, 42%, penuh), strip tips (berisi & kosong) | `svg/`, `png/`, `png_2x/` |
| `_SHEETS_import_sekali_klik` | Satu file per kategori berisi semua komponen tersusun dan **sudah bernama** | SVG + PNG |
| `12_source` | Skrip Python pembuat semua file ini (`guns_art.py` = gambar senjata, `build7.py` = loading misi, `layername.py` = nama layer Figma) | .py |

## 2. Import ke Figma

1. Buka file Figma baru. Bikin satu Page per kategori (misalnya `Screens`, `Buttons`, `Panels`).
2. **Cara tercepat:** drag file di `_SHEETS_import_sekali_klik` ke canvas. Setiap komponen jadi satu grup dengan nama layer yang jelas (misalnya `btn_green_M_blank`), dan isinya juga bernama (lihat *Nama layer di Figma*).
3. Layar penuh: drag isi `01_screens/svg` ke canvas. Tiap layar jadi 1 frame ukuran 1920 x 1080 (kalau jadi grup, ubah ke Frame dengan Ctrl/Cmd + Alt + G).
4. Ubah elemen yang dipakai berulang jadi **Component** (pilih lalu Ctrl/Cmd + Alt + K). Mulai dari tombol, panel, dan tab.
5. Tombol bernama `*_blank` sengaja **tanpa teks**: taruh teks sendiri di atasnya (dan itu cocok untuk Unity, lihat bagian 3).
6. Gambar tertanam di dalam SVG, jadi nggak perlu file tambahan. Teks tetap bisa diedit selama font Inter terpasang. **Senjata v7 masuk sebagai vektor** (grup bernama `gun_lucky`, `sil_hazmat`, dst.), jadi warnanya bisa langsung diubah.

Catatan: pola hazard, bintik, dan garis diagonal sudah diratakan jadi gambar tertanam, karena Figma tidak membaca `<pattern>` dari SVG. Kalau mau mengatur ukuran bintik lagi, pakai tile di `11_pola_tile_png` (Fill, Image, mode Tile).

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
7. Bar: `loading_deploy_bar_empty` sebagai dasar, `loading_deploy_bar_full` di atasnya dengan Image Type **Filled** (Horizontal, origin Left) dan `fillAmount = progres`. Karakter (`hero_run`, sudah menghadap kanan, tinggi ~100) berdiri di atas bar pada x = 360 + progres x 1300.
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
- **Main menu:** kiri atas `card_daily` + `card_shop` (lencana `!` di DAILY muncul kalau hadiah hari ini belum diambil), kiri bawah panel misi, kanan bawah `card_guns` + `card_heroes`.
- **Daily:** tukar sprite kotak hari sesuai status: `daycard_claimed`, `daycard_today`, `daycard_upcoming`, hari ke-7 `daycard_bonus_day7`.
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
- **Kartu HEROES** di main menu menampilkan hero yang dipakai (Alekk).
- Zombie belum ada aset; bar HP zombie, bar boss, dan efek HP rendah sudah disiapkan sebagai komponen.

## 7. Ide lanjutan (opsional)
- Sprite senjata di tangan karakter saat gameplay masih pistol bawaan `hero_run`. Kalau mau, tangan karakter bisa diganti sesuai senjata yang dipakai.
- Daily mission / achievement, kalau ingin tujuan harian selain login reward.
- Layar pilih map kalau map gameplay bertambah.

## 8. Membuat ulang semua file
`python3 build_kit.py` lalu `python3 kit_readme.py` (di folder `12_source`; butuh Python, Pillow, numpy, cairosvg, dan font Inter). Folder pendukung (`komponen`, `aset_bintik_garis`, `aset_bar_ikon`) dan peta loading misi (`assets2/bg_loading_mission*.jpg`) dibuat otomatis kalau belum ada. Semua warna ada di bagian KONFIG `build2.py`.
