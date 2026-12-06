# -*- coding: utf-8 -*-
"""
Aset bintik (halftone) dan garis-garis navbar OUTBREAK v2, dipisah per elemen.
Output: folder aset_bintik_garis/  (SVG vektor + PNG transparan + tile yang bisa di-repeat)
"""
import os, cairosvg
import numpy as np
from PIL import Image

OUT = 'aset_bintik_garis'
os.makedirs(OUT, exist_ok=True)
W = 1920
HAZARD, DARAH, INK = '#F2C200', '#B30000', '#0B0B0B'

def svg(body, w, h, defs=''):
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}"><defs>{defs}</defs>{body}</svg>'

def save(name, s, w=None, h=None):
    open(f'{OUT}/{name}.svg', 'w', encoding='utf-8').write(s)
    cairosvg.svg2png(bytestring=s.encode(), write_to=f'{OUT}/{name}.png', output_width=w, output_height=h)

# ---------------- 1. BINTIK (halftone) ----------------
dot_def = lambda op: (f'<pattern id="p" width="16" height="16" patternUnits="userSpaceOnUse">'
                      f'<circle cx="8" cy="8" r="2.2" fill="#fff" fill-opacity="{op}"/></pattern>')
# tile 16x16: versi asli (opacity 5%) dan versi solid (putih 100%, atur opacity sendiri di Figma)
for nm, op in (('bintik_tile_16px', 0.05), ('bintik_tile_16px_solid', 1)):
    save(nm, svg(f'<circle cx="8" cy="8" r="2.2" fill="#fff" fill-opacity="{op}"/>', 16, 16), 16, 16)
# overlay layar penuh (1920x1080, transparan) memakai pola yang sama
save('bintik_overlay_1920x1080', svg('<rect width="1920" height="1080" fill="url(#p)"/>', 1920, 1080, dot_def(0.05)))

# ---------------- 2. GARIS DIAGONAL HEADER ----------------
# aslinya: pola lebar 24 px, garis lebar 8 px, diputar 45 derajat, hitam opacity 14%
lines_def = ('<pattern id="l" width="24" height="24" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
             '<rect width="8" height="24" fill="#000" fill-opacity="0.14"/></pattern>')
save('garis_header_overlay_1920x120', svg('<rect width="1920" height="120" fill="url(#l)"/>', 1920, 120, lines_def))
# tile yang bisa di-repeat tanpa sambungan (diagonal): periode 34 px, tebal 11 px (= 24 dan 8 px setelah diputar 45 derajat)
def diag_tile(p, w, rgba_on, rgba_off, name):
    y, x = np.mgrid[0:p, 0:p]
    on = ((x + y) % p) < w
    a = np.zeros((p, p, 4), np.uint8); a[:] = rgba_off; a[on] = rgba_on
    Image.fromarray(a, 'RGBA').save(f'{OUT}/{name}.png')
diag_tile(34, 11, (0, 0, 0, 36), (0, 0, 0, 0), 'garis_diagonal_tile_34px')         # 14% hitam
diag_tile(34, 11, (0, 0, 0, 255), (0, 0, 0, 0), 'garis_diagonal_tile_34px_solid')  # solid, atur opacity sendiri

# ---------------- 3. PITA HAZARD (kuning-hitam di strip tab) ----------------
hz_def = (f'<pattern id="h" width="40" height="40" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">'
          f'<rect width="20" height="40" fill="{HAZARD}"/><rect x="20" width="20" height="40" fill="#111"/></pattern>')
save('pita_hazard_strip_1920x20', svg('<rect width="1920" height="20" fill="url(#h)"/>', 1920, 20, hz_def))
diag_tile(57, 28, (242, 194, 0, 255), (17, 17, 17, 255), 'pita_hazard_tile_57px')

# ---------------- 4. GARIS TEPI (border pemisah) ----------------
# header: garis merah terang 5px di atas garis hitam 8px
save('garis_tepi_header_1920x14', svg(f'<rect y="0" width="1920" height="5" fill="{DARAH}" fill-opacity="0.7"/>'
                                      f'<rect y="6" width="1920" height="8" fill="{INK}"/>', 1920, 14))
save('garis_tepi_tabs_1920x6', svg(f'<rect width="1920" height="6" fill="{INK}"/>', 1920, 6))

# ---------------- 5. GARIS MIRING DI HEADER PANEL (3 batang HITAM) ----------------
bars = ''.join(f'<polygon points="{i*22},0 {i*22+12},0 {i*22-8},46 {i*22-20},46" fill="{INK}" fill-opacity="0.9"/>' for i in range(3))
save('garis_miring_header_panel_3bar', svg(f'<g transform="translate(24,4)">{bars}</g>', 88, 54))

# ---------------- PREVIEW ----------------
from PIL import ImageDraw
sheet = Image.new('RGBA', (1400, 760), (40, 40, 44, 255)); d = ImageDraw.Draw(sheet)
def put(name, x, y, scale=1, label=''):
    im = Image.open(f'{OUT}/{name}.png').convert('RGBA')
    if scale != 1: im = im.resize((int(im.width * scale), int(im.height * scale)), Image.NEAREST)
    sheet.alpha_composite(im, (x, y)); d.text((x, y - 14), label or name, fill=(200, 200, 200, 255))
def tiled(name, x, y, w, h, label):
    t = Image.open(f'{OUT}/{name}.png').convert('RGBA'); pad = Image.new('RGBA', (w, h), (120, 30, 30, 255))
    for xx in range(0, w, t.width):
        for yy in range(0, h, t.height): pad.alpha_composite(t, (xx, yy))
    sheet.alpha_composite(pad, (x, y)); d.text((x, y - 14), label, fill=(200, 200, 200, 255))
tiled('bintik_tile_16px_solid', 20, 40, 300, 160, 'bintik solid (di-repeat) - atur opacity sendiri')
tiled('bintik_tile_16px', 340, 40, 300, 160, 'bintik asli (opacity 5%)')
tiled('garis_diagonal_tile_34px_solid', 660, 40, 300, 160, 'garis diagonal solid (di-repeat)')
tiled('garis_diagonal_tile_34px', 980, 40, 300, 160, 'garis diagonal asli (14%)')
tiled('pita_hazard_tile_57px', 20, 250, 300, 120, 'pita hazard (di-repeat)')
hd = Image.open(f'{OUT}/garis_header_overlay_1920x120.png').convert('RGBA').crop((0, 0, 700, 120))
base = Image.new('RGBA', hd.size, (112, 0, 0, 255)); base.alpha_composite(hd); sheet.alpha_composite(base, (340, 250)); d.text((340, 236), 'overlay garis header (di atas merah)', fill=(200, 200, 200, 255))
hz = Image.open(f'{OUT}/pita_hazard_strip_1920x20.png').convert('RGBA').crop((0, 0, 700, 20)); sheet.alpha_composite(hz, (340, 410)); d.text((340, 396), 'pita_hazard_strip', fill=(200, 200, 200, 255))
for i, n in enumerate(['garis_tepi_header_1920x14', 'garis_tepi_tabs_1920x6']):
    im = Image.open(f'{OUT}/{n}.png').convert('RGBA').crop((0, 0, 700, 14)); sheet.alpha_composite(im, (340, 470 + i * 40)); d.text((340, 456 + i * 40), n, fill=(200, 200, 200, 255))
put('garis_miring_header_panel_3bar', 1100, 260, 2, 'garis_miring_header_panel_3bar')
sheet.convert('RGB').save(f'{OUT}/_preview.png')
print(sorted(os.listdir(OUT)))
