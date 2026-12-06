# Komponen main menu (20_main_menu)

| File | Ukuran 1x | 9-slice (L,B,R,T) | Pakai sebagai |
|---|---|---|---|
| `kartu_misi_panel_blank` | 312 x 482 | 26, 30, 30, 26 | Sliced - dasar kartu misi (kecil 300x470, besar 428x540) |
| `kartu_misi_bingkai_dipilih` | 452 x 564 | 34, 34, 34, 34 | Sliced - bingkai kuning kartu yang dipilih |
| `lencana_misi_1_highway` | 116 x 116 | - | Image - lencana di tengah garis warna kartu |
| `tag_kesulitan_easy_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan, isi teks TMP putih |
| `lencana_misi_2_bridge` | 116 x 116 | - | Image - lencana di tengah garis warna kartu |
| `tag_kesulitan_normal_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan, isi teks TMP putih |
| `lencana_misi_3_water_tower` | 116 x 116 | - | Image - lencana di tengah garis warna kartu |
| `tag_kesulitan_hard_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan, isi teks TMP putih |
| `lencana_misi_4_downtown` | 116 x 116 | - | Image - lencana di tengah garis warna kartu |
| `tag_kesulitan_expert_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan, isi teks TMP putih |
| `lencana_misi_5_the_nest` | 116 x 116 | - | Image - lencana di tengah garis warna kartu |
| `tag_kesulitan_nightmare_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan, isi teks TMP putih |
| `tag_kesulitan_terkunci_blank` | 170 x 38 | 12, 12, 12, 12 | Sliced - tag kesulitan misi terkunci, teks abu |
| `tag_zona_blank` | 200 x 34 | 12, 10, 12, 10 | Sliced - tag nama zona di pojok peta (titik warna misi + teks TMP) |
| `tag_NEXT` | 144 x 48 | - | Image - di atas kartu misi berikutnya |
| `tag_REPLAY` | 164 x 48 | - | Image - di atas kartu misi selesai yang dipilih |
| `cap_CLEARED` | 120 x 38 | - | Image - cap di pojok kartu misi selesai |
| `ikon_gembok_kartu` | 84 x 96 | - | Image - gembok kartu misi terkunci |
| `panel_tab_misi_dipilih_blank` | 430 x 50 | - | Image - tab misi di atas PLAY (teks TMP) |
| `bar_bawah_dasar` | 1920 x 250 | - | Image - dasar bar bawah, anchor bawah layar (y 830-1080) |
| `sorot_lantai_hero` | 280 x 52 | - | Image - lampu sorot di bawah kaki hero |
| `plat_hero_blank` | 276 x 180 | 20, 22, 24, 56 | Sliced - plat nama hero (kepala merah 50 px) |
| `bar_stat_dasar_blank` | 140 x 24 | 6, 6, 6, 6 | Sliced - dasar bar statistik 10 segmen |
| `bar_stat_segmen_isi` | 16 x 18 | - | Image - segmen terisi, warnai di Unity (HP #E53935, ATK #FF8F00, SPD #F2C200) |
| `bar_stat_segmen_kosong` | 16 x 18 | - | Image - segmen kosong |
| `btn_ganti_hero` | 64 x 46 | - | Button - ganti hero |
| `plat_senjata_miring_blank` | 412 x 168 | - | Image - plat senjata miring (senjata 17_senjata di kiri, teks di kanan) |
| `chip_stat_blank` | 90 x 26 | 8, 8, 8, 8 | Sliced - chip DMG/AMMO (garis warna = Image kecil) |
| `btn_play_miring_normal_blank` | 536 x 170 | - | Button - Sprite Swap: normal |
| `btn_play_miring_hover_blank` | 536 x 170 | - | Button - Sprite Swap: highlighted/selected |
| `btn_play_miring_pressed_blank` | 536 x 170 | - | Button - Sprite Swap: pressed (geser teks 5 px) |
| `btn_play_miring_disabled_blank` | 536 x 170 | - | Button - Sprite Swap: disabled |
| `ikon_play_lingkaran` | 112 x 112 | - | Image - ikon di kiri tombol PLAY |
| `panah_chevron_play` | 90 x 50 | - | Image - panah » di kanan tombol PLAY |
| `btn_geser_kiri` | 60 x 104 | - | Button - geser kartu ke kiri |
| `btn_geser_kanan` | 60 x 104 | - | Button - geser kartu ke kanan |
| `btn_geser_mati` | 60 x 104 | - | Button - disabled (ujung daftar), ikon panah alpha 0.35 |
| `garis_hazard_judul` | 560 x 10 | - | Image - garis di bawah judul SELECT MISSION |

Gambar kartu misi: `gambar/peta_misi_{1-5}_kartu.jpg` (800x500, isi kotak gambar kartu dengan Preserve Aspect / Mask). Hero di bar: `gambar/hero_alekk_bar.png`.
Kartu DAILY/SHOP: `05_panels_cards/card_daily`, `card_shop`. Tombol GUNS/MAP: `04_buttons/btn_red_S_blank`, `btn_dark_M_blank`. Bintang: `06_icons_ui/star_filled`, `star_empty`. Ikon misi: `19_ikon_misi`.
