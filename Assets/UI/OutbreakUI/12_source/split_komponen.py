# -*- coding: utf-8 -*-
"""
Memecah elemen UI OUTBREAK v2 jadi file terpisah:
  - background: 4 layer (foto gelap, bintik halftone, cipratan darah, vignette) + versi gabungan berlapis
  - navbar: header (logo, uang, tombol) + strip tab (tiap kondisi aktif)
Memakai fungsi-fungsi dari build2.py supaya tampilannya persis sama.
"""
import os, cairosvg
import build2 as B
from PIL import Image

OUT = 'komponen'
os.makedirs(OUT, exist_ok=True)
W, H = B.W, B.H

def svg(body, w=W, h=H, vb=None):
    vb = vb or f'0 0 {w} {h}'
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="{vb}">{B.defs()}{body}</svg>'

def save(name, s, png=True, scale_w=None):
    open(f'{OUT}/{name}.svg', 'w', encoding='utf-8').write(s)
    if png:
        cairosvg.svg2png(bytestring=s.encode('utf-8'), write_to=f'{OUT}/{name}.png', output_width=scale_w)

# ---------- BACKGROUND: tiap layer dipisah ----------
foto = B.img('bg_menu_dark', 0, 0, W, H)                      # layer 1: foto peta digelapkan + blur
bintik = B.rect(0, 0, W, H, 'url(#dots)')                      # layer 2: pola bintik halftone
darah = (B.splat(40, 300, 1.1, 1) + B.splat(1880, 330, 0.9, 2) +
         B.splat(1860, 900, 1.3, 3) + B.splat(70, 880, 0.8, 4))  # layer 3: cipratan darah
vignette = B.rect(0, 0, W, H, 'url(#vig)')                     # layer 4: sudut gelap

# JPG foto (layer 1) disalin apa adanya, sisanya PNG transparan
Image.open('assets2/bg_menu_dark.jpg').save(f'{OUT}/bg_1_foto_gelap.jpg', quality=90)
save('bg_2_bintik_halftone', svg(bintik))
save('bg_3_cipratan_darah', svg(darah))
save('bg_4_vignette', svg(vignette))

# bintik: tile kecil 16x16 (untuk pattern fill di Figma) dan versi diperbesar biar kelihatan
tile = ('<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 16 16">'
        '<circle cx="8" cy="8" r="2.2" fill="#FFFFFF" fill-opacity="0.05"/></svg>')
open(f'{OUT}/bintik_tile_16px.svg', 'w').write(tile)
cairosvg.svg2png(bytestring=tile.encode(), write_to=f'{OUT}/bintik_tile_16px.png', output_width=16, output_height=16)
tile_big = ('<svg xmlns="http://www.w3.org/2000/svg" width="64" height="64" viewBox="0 0 16 16">'
            '<rect width="16" height="16" fill="#1d1d20"/><circle cx="8" cy="8" r="2.2" fill="#FFFFFF" fill-opacity="0.5"/></svg>')
cairosvg.svg2png(bytestring=tile_big.encode(), write_to=f'{OUT}/bintik_tile_contoh_diperbesar.png', output_width=256, output_height=256)

# gabungan berlapis: tiap <g> punya id = nama layer di Figma
layered = (f'<g id="1_foto_gelap">{foto}</g><g id="2_bintik_halftone">{bintik}</g>'
           f'<g id="3_cipratan_darah">{darah}</g><g id="4_vignette">{vignette}</g>')
save('bg_menu_berlapis', svg(layered))

# ---------- NAVBAR ----------
head_body = B.header()
# header saja, tinggi 122 px
save('navbar_header', svg(head_body, W, 122, f'0 0 {W} 122'))

tabs_set = {
    'tabs_how_to_play': (['HOW TO PLAY'], 0),
    'tabs_options_aktif': (['OPTIONS', 'ABOUT'], 0),
    'tabs_about_aktif': (['OPTIONS', 'ABOUT'], 1),
    'tabs_heroes_aktif': (['HEROES', 'GUNS'], 0),
    'tabs_guns_aktif': (['HEROES', 'GUNS'], 1),
}
for name, (labels, act) in tabs_set.items():
    # strip tab menempati y=122..226, digeser ke atas supaya file mulai dari y=0
    body = f'<g transform="translate(0,-122)">{B.tabs(labels, act)}</g>'
    save(name, svg(body, W, 104, f'0 0 {W} 104'))

# gabungan header + tab (contoh pemakaian) dengan latar transparan
full = B.header() + B.tabs(['HEROES', 'GUNS'], 0)
save('navbar_header_plus_tabs_contoh', svg(full, W, 226, f'0 0 {W} 226'))
print(sorted(os.listdir(OUT)))
