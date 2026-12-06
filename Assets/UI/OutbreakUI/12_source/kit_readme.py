# -*- coding: utf-8 -*-
"""Membuat README.md + unity_9slice.csv di dalam OUTBREAK_UI_KIT (jalankan setelah build_kit.py)."""
import os, glob, csv
from PIL import Image
KIT = 'OUTBREAK_UI_KIT'

# ---------- tabel 9-slice untuk Unity ----------
rows = []
def add(folder, pred, borders, note):
    for f in sorted(glob.glob(f'{KIT}/{folder}/png/*.png')):
        n = os.path.basename(f)[:-4]
        if not pred(n): continue
        w, h = Image.open(f).size
        rows.append([f'{folder}/png/{n}.png', f'{folder}/png_2x/{n}@2x.png', w, h, *borders, note])
add('04_buttons', lambda n: n.startswith('btn_') and n.endswith('_blank'), (22, 30, 22, 22), 'Sliced - tombol kosong')
add('04_buttons', lambda n: n.startswith('btnicon_') and n.endswith('_blank_112'), (26, 35, 26, 26), 'Sliced - tombol ikon kosong')
add('15_button_states', lambda n: n.startswith('btn_') and n.endswith('_blank'), (22, 30, 22, 22), 'Sliced - state tombol (ukuran kanvas sama di semua state)')
add('15_button_states', lambda n: n.startswith('btnicon_') and n.endswith('_blank'), (26, 35, 26, 26), 'Sliced - state tombol ikon')
add('05_panels_cards', lambda n: n.startswith('panel_') and n.endswith('_blank'), (30, 40, 40, 30), 'Sliced - panel kosong (ada bayangan 10px di kanan/bawah)')
add('05_panels_cards', lambda n: n.startswith('modal_frame_'), (0, 0, 0, 0), 'Tidak di-slice (bingkai modal ukuran tetap)')
with open(f'{KIT}/unity_9slice.csv', 'w', newline='', encoding='utf-8') as fh:
    wr = csv.writer(fh); wr.writerow(['png_1x', 'png_2x', 'lebar_px', 'tinggi_px', 'border_L', 'border_B', 'border_R', 'border_T', 'catatan'])
    wr.writerows(rows)

def count(p, ext): return len(glob.glob(f'{KIT}/{p}/**/*.{ext}', recursive=True))
md = f"""# OUTBREAK UI KIT

Semua layar dan komponen UI OUTBREAK yang sudah dibuat, dirapikan per kategori supaya bisa diimport ke **Figma** untuk dicek dan diubah, lalu dipakai di **Unity**.

- Layar penuh: {count('01_screens/svg','svg')} • Komponen terpisah: {len(glob.glob(f'{KIT}/0[4-9]_*/svg/*.svg'))} • Resolusi desain: **1920 x 1080**
- Font: **Inter** (ExtraBold / Black). Install dulu supaya teks di Figma tampil benar (Figma sudah punya Inter bawaan).

## 1. Isi folder

| Folder | Isinya | Format |
|---|---|---|
| `01_screens` | 19 layar penuh: splash RRBY, loading, main menu, shop, daily reward, top up, cara bermain, about, setting, heroes, guns, gameplay, win, lose, pause, plus 4 popup (`popup_confirm_buy`, `popup_not_enough_cash`, `popup_confirm_quit`, `popup_purchase_success`) | `svg/` (Figma) + `png/` (pratinjau) |
| `02_background` | Background dipisah per lapisan: foto gelap, bintik halftone, cipratan darah, vignette, plus peta main menu dan background gameplay (map 1 dan map 2; versi 1920x1080 dan `_hires` resolusi asli) | SVG, PNG, JPG |
| `03_navbar_garis` | Header, strip tab (tiap kondisi aktif), garis diagonal, pita hazard, garis tepi | SVG + PNG |
| `04_buttons` | Tombol (kosong dan berlabel), tombol ikon, keycap, switch ON/OFF, selector bahasa, tab | `svg/`, `png/` (1x), `png_2x/` |
| `05_panels_cards` | Panel, header panel, chip, kartu top up, kartu daily/heroes/guns, slot hero/gun, bar loading, bingkai modal win/lose/pause | sama |
| `06_icons_ui` | Ikon putih: home, retry, next, play, pause, clock, gift, trophy, medkit | sama |
| `07_stats_bars` | `bar/` bar stats bersegmen, segmen tunggal, per warna dan per nilai; `ikon/` ikon stat dan setting (HP, ATK, SPD, DMG, AMMO, F.RATE, music, HD, sound, dll.) | SVG + PNG |
| `08_hud_gameplay` | Panel pemain, panel misi, timer, tombol pause, tombol medkit, petunjuk kontrol | sama |
| `09_mission_pins` | Pin misi 1 sampai 5 (hexagon + plate) | sama |
| `10_game_art_png` | Sprite mentah: karakter, senjata, siluet terkunci, uang, logo, tengkorak, ikon sosial, ikon senjata misi, ilustrasi heroes | PNG transparan |
| `11_pola_tile_png` | Tile bintik dan garis yang bisa di-repeat | PNG |
| `13_shop_komponen` | Kartu item (normal, terpilih, saldo kurang, bertag), panel detail, stepper jumlah, tombol harga, art item vektor: medkit, ammo box, **cash** (tumpukan uang), **revive**; masing-masing tunggal (96 px) + tumpukan paket (medkit x1/x3/x5, ammo x1/x4, cash x1/x2/x3), plus chest; lihat `_pratinjau_art_item.png` dan `_pratinjau_cash_revive.png` | `svg/`, `png/`, `png_2x/` |
| `14_daily_komponen` | Kartu hari (claimed, today, upcoming, bonus hari ke-7), banner streak, countdown, tombol claim | sama |
| `15_button_states` | Tombol kosong (S/M/L, 5 warna) dan tombol ikon dalam 4 state: `normal`, `hover`, `pressed`, `disabled` | `svg/`, `png/`, `png_2x/` |
| `16_popups` | Bingkai dialog kosong (info, warning, danger, success, cash), 4 dialog lengkap, dan tombol dialog (CANCEL, BUY, STAY, LEAVE, TOP UP, OK) | sama |
| `_SHEETS_import_sekali_klik` | Satu file per kategori berisi semua komponen tersusun dan **sudah bernama** | SVG + PNG |
| `12_source` | Skrip Python pembuat semua file ini | .py |

## 2. Import ke Figma

1. Buka file Figma baru. Bikin satu Page per kategori (misalnya `Screens`, `Buttons`, `Panels`).
2. **Cara tercepat:** drag file di `_SHEETS_import_sekali_klik` ke canvas. Setiap komponen jadi satu grup dengan nama layer yang jelas (misalnya `btn_green_M_blank`).
3. Layar penuh: drag isi `01_screens/svg` ke canvas. Tiap layar jadi 1 frame ukuran 1920 x 1080 (kalau jadi grup, ubah ke Frame dengan Ctrl/Cmd + Alt + G).
4. Ubah elemen yang dipakai berulang jadi **Component** (pilih lalu Ctrl/Cmd + Alt + K). Mulai dari tombol, panel, dan tab.
5. Tombol bernama `*_blank` sengaja **tanpa teks**: taruh teks sendiri di atasnya (dan itu cocok untuk Unity, lihat bagian 3).
6. Gambar tertanam di dalam SVG, jadi nggak perlu file tambahan. Teks tetap bisa diedit selama font Inter terpasang.

Catatan: pola hazard, bintik, dan garis diagonal sudah diratakan jadi gambar tertanam, karena Figma tidak membaca `<pattern>` dari SVG. Kalau mau mengatur ukuran bintik lagi, pakai `bintik_generator.html` atau tile di `11_pola_tile_png` (Fill, Image, mode Tile). **Paket ini belum diuji langsung di akun Figma lu**, jadi kalau ada elemen yang tampil beda saat import, kabarkan layar dan elemen mana-nya.

## 3. Dari Figma ke Unity

**Pengaturan project**
- Canvas Scaler: *Scale With Screen Size*, Reference Resolution **1920 x 1080**, Match **0.5**.
- Import PNG sebagai Texture Type **Sprite (2D and UI)**, Compression **None** atau High Quality, Filter Mode **Bilinear**, Pixels Per Unit **100**.
- Pakai folder `png_2x` untuk tampilan tajam di layar besar; pakai `png` (1x) kalau ukuran file jadi masalah.

**Tombol dan panel (9-slice)**
- Pakai tombol/panel `*_blank` sebagai sprite sliced (Image Type: *Sliced*). Nilai border (kiri, bawah, kanan, atas) per file ada di **`unity_9slice.csv`** dan dimasukkan lewat Sprite Editor. Untuk file 2x, kalikan nilai border dengan 2.
- Teks tombol dibuat dengan **TextMeshPro** di atas sprite, jangan memakai gambar yang sudah ada teksnya (file `btn_label_*` hanya contoh tampilan).
- Font: buat TMP Font Asset dari Inter ExtraBold (Window, TextMeshPro, Font Asset Creator).
- **State tombol:** pada komponen `Button`, atur *Transition* ke **Sprite Swap**. Isi *Target Graphic* dengan Image tombol, lalu *Highlighted* dan *Selected Sprite* dengan file `*_hover_blank`, *Pressed Sprite* dengan `*_pressed_blank`, dan *Disabled Sprite* dengan `*_disabled_blank` (semua di `15_button_states`). Kanvas keempat state sama persis, dan pada state pressed wajah tombol turun sedikit sementara bayangannya mengecil. Karena itu teks atau ikon tombol sebaiknya ikut turun sedikit (sekitar 5 px) saat ditekan.
- **Popup:** susun dari `dialog_frame_*_blank` (sliced tidak perlu, ukuran tetap), isi dengan TMP, lalu pasang tombol dari `dialogbtn_*` atau tombol `_blank` beserta state-nya. Latar gelap di belakang popup cukup `Image` hitam dengan alpha sekitar 0.6 yang menutupi seluruh layar.

**Elemen lain**
- Switch, selector bahasa, tab: ukuran tetap, pakai sebagai Image biasa (tidak di-slice). Tab aktif dan nonaktif adalah dua sprite untuk ditukar lewat script.
- Bar stats: pakai `segmen_isi_*` dan `segmen_kosong` sebagai Image yang diulang (atau bar jadi dengan Fill Amount); jumlah segmen berwarna = nilai / nilai maksimum x 20.
- Background berlapis: susun dari bawah ke atas: `bg_1_foto_gelap`, `bg_2_bintik_halftone`, `bg_3_cipratan_darah`, `bg_4_vignette` (atau pakai tile bintik dengan Image Type *Tiled*).
- Anchor yang disarankan: header di atas (stretch horizontal, tinggi 120), footer dan tombol BACK di kiri bawah, HUD: panel pemain di kiri atas, panel misi di tengah atas, pause di kanan atas, medkit di kiri bawah.

## 4. Palet warna

| Nama | Hex | Dipakai untuk |
|---|---|---|
| Marun | `#700000` | header, brand |
| Darah | `#B30000` | aksen merah |
| Hitam tinta | `#0B0B0B` | semua border |
| Aspal | `#1D1D20` | panel gelap |
| Krem | `#F2EEE6` | panel terang, keycap |
| Hazard | `#F2C200` | pita, tombol kuning |
| Toxic | `#5AA000` | tombol hijau, ON |
| Emas | `#FFD21A` | angka uang |
| HP / ATK / SPD | `#E53935` / `#FF8F00` / `#F2C200` | warna stat |
| DMG / AMMO / F.RATE | `#FF8F00` / `#F2C200` / `#7CB518` | warna stat senjata |

## 5. Ukuran penting
- Header 120 px • Strip tab 100 px (mulai di y=122) • Konten mulai y=232 • Footer mulai y=960
- Tombol kecil (S) 160x56 • sedang (M) 260x66 • besar (L) 380x84; tiap tombol punya lip bawah 8 px
- Kartu kontrol 570x274 • Panel besar 880x640 • Slot daftar hero/gun 470x206

## 6. Hal yang masih perlu lu isi atau ganti
- Nama kontributor **Art & Assets** di layar About (diisi dari jobdesk tim; "Eby" belum ada nama lengkap).
- **Paket dan harga top up** (Rp, bonus, metode bayar) adalah contoh, belum data asli.
- Slot **ERIKA, HANK**, dan senjata **LOCKED** masih siluet placeholder.
- Zombie belum ada aset, jadi layar gameplay cuma menampilkan karakter.
- Background bersih dari tim sudah dipasang: peta main menu (`bg_map`), gameplay map 1 (`bg_game`), dan map 2 senja (`bg_game2`, contohnya `gameplay_map2`). Versi resolusi asli buat Unity ada di `02_background` dengan akhiran `_hires.jpg`. Kalau map gameplay bertambah, taruh gambar baru di `12_source/assets2` lalu jalankan `build_kit.py`.
- Kartu **GUNS**, tombol **SHOP**, tombol **medkit**, dan toggle di layar Pause adalah tambahan dari gw, hapus kalau tidak sesuai fitur game.

## 7. Layar yang belum ada (saran urutan pembuatan)
1. **Notifikasi singkat (toast)** ("Item dibeli", "Hadiah diambil").
2. **Popup detail misi** saat pin misi diklik (objective, waktu, hadiah, pilih hero dan senjata, tombol PLAY).
3. **Loading setelah klik PLAY** (varian loading dengan info misi, bukan logo).
4. **Popup hadiah / unlock** ("senjata baru terbuka", hadiah daily, level up).
5. **Tutorial overlay** untuk pemain baru (sorotan tombol A/D, klik, medkit).
6. **Daily mission / achievement** (kalau mau ada selain login reward).
7. **Error / tanpa internet** dan **popup pilih bahasa**.

## 8. Membuat ulang semua file
`python3 build_kit.py` lalu `python3 kit_readme.py` (di folder `12_source`; butuh Python, Pillow, numpy, scipy, cairosvg). Semua warna ada di bagian KONFIG `build2.py`.
"""
open(f'{KIT}/README.md', 'w', encoding='utf-8').write(md)
print('README + csv:', len(rows), 'baris slice')
