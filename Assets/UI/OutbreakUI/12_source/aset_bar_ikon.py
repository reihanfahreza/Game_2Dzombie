# -*- coding: utf-8 -*-
"""
Aset terpisah OUTBREAK: (1) ikon stat & setting, (2) bar stats bersegmen.
Memakai konstanta & bentuk yang sama dengan build2.py supaya identik dengan desain.
Output: folder aset_bar_ikon/ikon dan aset_bar_ikon/bar (SVG + PNG transparan)
"""
import os, math, cairosvg
import build2 as B
from PIL import Image, ImageDraw

ROOT = 'aset_bar_ikon'; ICO = f'{ROOT}/ikon'; BAR = f'{ROOT}/bar'
for d in (ICO, BAR): os.makedirs(d, exist_ok=True)
INK, BONE, DARAH, HAZARD = B.INK, B.BONE, B.DARAH, B.HAZARD

def svg(body, w, h, vb=None):
    return f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="{vb or f"0 0 {w} {h}"}">{B.defs()}{body}</svg>'

def save(folder, name, s, px=None):
    open(f'{folder}/{name}.svg', 'w', encoding='utf-8').write(s)
    cairosvg.svg2png(bytestring=s.encode(), write_to=f'{folder}/{name}.png', output_width=px)

# ============ 1. IKON ============
# warna tiap stat (sama dengan layar Heroes/Guns)
C_HP, C_ATK, C_SPD, C_DMG, C_AMMO, C_FR = '#E53935', '#FF8F00', HAZARD, '#FF8F00', HAZARD, '#7CB518'

def glyph(kind, c):
    """Isi ikon di kotak 48x48 (belum ada chip)."""
    st = f'fill="{c}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'hp':    return f'<path d="M24 42 C6 28 4 14 14 9 C19 6.5 23 9 24 13 C25 9 29 6.5 34 9 C44 14 42 28 24 42Z" {st}/>'
    if kind == 'atk':   return f'<path d="{B.BULLET}" {st}/><rect x="13" y="40" width="22" height="5" {st}/>'
    if kind == 'spd':   return f'<polygon points="28,2 9,28 21,28 17,46 39,18 27,18" {st}/>'
    if kind == 'dmg':   return B.poly(B.star(24, 24, 22, 11, 8), c, INK, 3)
    if kind == 'ammo':  return ''.join(f'<g transform="translate({dx},4) scale(0.52)"><path d="{B.BULLET}" {st}/></g>' for dx in (2, 16, 30)) + f'<rect x="3" y="30" width="42" height="8" {st}/>'
    if kind == 'frate': return ''.join(f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
                                       f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{c}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>' for a in (6, 22))
    if kind == 'sound_on':
        return (f'<polygon points="6,18 16,18 28,8 28,40 16,30 6,30" {st}/>'
                f'<path d="M34 16 Q40 24 34 32" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/><path d="M39 10 Q49 24 39 38" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/>')
    if kind == 'sound_off':
        return f'<polygon points="6,18 16,18 28,8 28,40 16,30 6,30" {st}/><path d="M34 16 L46 32 M46 16 L34 32" stroke="{INK}" stroke-width="5" stroke-linecap="round"/>'
    if kind == 'music': return f'<ellipse cx="15" cy="36" rx="9" ry="7" {st}/><path d="M23 36 V8 L40 13 V18 L28 15" {st}/>'
    if kind == 'hd':    return B.rect(3, 9, 42, 30, c, INK, 3, rx=5) + B.text(24, 31, 'HD', 19, 900, INK, 'middle')
    if kind == 'vib':   return B.rect(15, 4, 18, 40, c, INK, 3, rx=4) + f'<path d="M8 14 L4 24 L8 34 M40 14 L44 24 L40 34" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>'
    if kind == 'lang':  return (f'<circle cx="24" cy="24" r="19" {st}/><ellipse cx="24" cy="24" rx="8" ry="19" fill="none" stroke="{INK}" stroke-width="3"/>'
                                f'<path d="M5 24 H43 M8 14 H40 M8 34 H40" stroke="{INK}" stroke-width="3" fill="none"/>')

ICONS = [  # (nama file, jenis, warna)
    ('ikon_hp_heart', 'hp', C_HP), ('ikon_atk_peluru', 'atk', C_ATK), ('ikon_spd', 'spd', C_SPD),
    ('ikon_dmg', 'dmg', C_DMG), ('ikon_ammo', 'ammo', C_AMMO), ('ikon_frate', 'frate', C_FR),
    ('ikon_music', 'music', BONE), ('ikon_hd', 'hd', BONE), ('ikon_sound_on', 'sound_on', BONE),
    ('ikon_sound_off', 'sound_off', DARAH), ('ikon_vibration', 'vib', BONE), ('ikon_language', 'lang', BONE)]

for name, kind, col in ICONS:
    g = glyph(kind, col)
    save(ICO, name + '_polos', svg(f'<g id="{name}">{g}</g>', 48, 48), 256)                    # tanpa kotak, transparan
    chip = B.poly(B.cham(0, 0, 64, 64, 10), 'url(#g_dark)', INK, 4) + f'<g transform="translate(8,8)">{g}</g>'
    save(ICO, name + '_chip', svg(f'<g id="{name}_chip">{chip}</g>', 64, 64), 256)             # dengan kotak gelap seperti di UI

# ============ 2. BAR STATS ============
BW, BH, N, GAP = 330, 40, 20, 3             # lebar, tinggi, jumlah segmen, jarak segmen
SW = (BW - GAP * (N - 1) - 6) / N            # lebar tiap segmen
PAD = 6                                      # tebal bingkai hitam
TW, TH = BW + 2 * PAD, BH + 2 * PAD          # ukuran total file bar

def seg_poly(i, fill, gloss=False):
    sx = PAD + i * (SW + GAP); y = PAD
    p = B.poly([(sx + 6, y), (sx + SW + 6, y), (sx + SW, y + BH), (sx, y + BH)], fill)
    if gloss: p += B.poly([(sx + 6, y), (sx + SW + 6, y), (sx + SW + 5, y + BH * 0.3), (sx + 1, y + BH * 0.3)], '#fff', extra='opacity="0.3"')
    return p

def frame():  return B.poly(B.cham(0, 0, TW, TH, 8, 'tr-bl'), INK)
def empties(): return ''.join(seg_poly(i, '#333337') for i in range(N))
def fills(k, color): return ''.join(seg_poly(i, color, True) for i in range(k))

def bar_svg(k, color, layered=True):
    """Bar lengkap, 3 grup: bingkai / segmen_kosong / segmen_isi (tiap grup jadi layer sendiri di Figma)."""
    return svg(f'<g id="bingkai">{frame()}</g><g id="segmen_kosong">{empties()}</g><g id="segmen_isi">{fills(k, color)}</g>', TW, TH)

COL = {'merah': C_HP, 'oranye': C_ATK, 'kuning': HAZARD, 'hijau': C_FR}
# a) bar penuh per warna
for nm, c in COL.items(): save(BAR, f'bar_penuh_{nm}', bar_svg(N, c), TW * 2)
# b) bar kosong dan bingkai saja
save(BAR, 'bar_kosong', svg(f'<g id="bingkai">{frame()}</g><g id="segmen_kosong">{empties()}</g>', TW, TH), TW * 2)
save(BAR, 'bar_bingkai_saja', svg(f'<g id="bingkai">{frame()}</g>', TW, TH), TW * 2)
# c) satu segmen (isi per warna + kosong) - ukuran sesuai di bar, diperbesar saat PNG
segw = SW + 6
for nm, c in COL.items():
    s = B.poly([(6, 0), (SW + 6, 0), (SW, BH), (0, BH)], c) + B.poly([(6, 0), (SW + 6, 0), (SW + 5, BH * 0.3), (1, BH * 0.3)], '#fff', extra='opacity="0.3"')
    save(BAR, f'segmen_isi_{nm}', svg(s, round(segw, 2), BH), 160)
save(BAR, 'segmen_kosong', svg(B.poly([(6, 0), (SW + 6, 0), (SW, BH), (0, BH)], '#333337'), round(segw, 2), BH), 160)
# d) bar sesuai angka di layar Heroes dan Guns (nilai/maks -> jumlah segmen)
EXAMPLES = [('hp_100', 100, 200, 'merah'), ('atk_40', 40, 100, 'oranye'), ('spd_235', 235, 300, 'kuning'),
            ('dmg_24', 24, 100, 'oranye'), ('ammo_40', 40, 100, 'kuning'), ('frate_250', 250, 500, 'hijau')]
for nm, v, mx, c in EXAMPLES:
    k = max(1, round(v / mx * N))
    save(BAR, f'bar_{nm}', bar_svg(k, COL[c]), TW * 2)

# ============ PREVIEW ============
sheet = Image.new('RGBA', (1500, 860), (232, 226, 214, 255)); d = ImageDraw.Draw(sheet)
dark = Image.new('RGBA', (1500, 430), (42, 42, 46, 255)); sheet.alpha_composite(dark, (0, 0))
x = 20
for name, *_ in ICONS:
    im = Image.open(f'{ICO}/{name}_chip.png').convert('RGBA').resize((96, 96))
    r, c = divmod(ICONS.index((name, *_)), 6)
    sheet.alpha_composite(im, (20 + c * 120, 30 + r * 120)); d.text((20 + c * 120, 14 + r * 120), name.replace('ikon_', ''), fill=(200, 200, 200, 255))
for i, (name, *_) in enumerate(ICONS):
    im = Image.open(f'{ICO}/{name}_polos.png').convert('RGBA').resize((72, 72))
    r, c = divmod(i, 6); sheet.alpha_composite(im, (760 + c * 120, 40 + r * 120))
d.text((760, 14), 'versi polos (tanpa kotak)', fill=(200, 200, 200, 255))
for i, (nm, *_) in enumerate(EXAMPLES):
    im = Image.open(f'{BAR}/bar_{nm}.png').convert('RGBA').resize((TW, TH))
    sheet.alpha_composite(im, (20 + (i % 3) * 360, 470 + (i // 3) * 70)); d.text((20 + (i % 3) * 360, 456 + (i // 3) * 70), f'bar_{nm}', fill=(60, 60, 60, 255))
for i, nm in enumerate(COL):
    im = Image.open(f'{BAR}/bar_penuh_{nm}.png').convert('RGBA').resize((TW, TH)); sheet.alpha_composite(im, (20 + (i % 3) * 360, 630 + (i // 3) * 70))
im = Image.open(f'{BAR}/bar_kosong.png').convert('RGBA').resize((TW, TH)); sheet.alpha_composite(im, (380, 700))
for i, nm in enumerate(list(COL) + ['kosong']):
    f = f'{BAR}/segmen_isi_{nm}.png' if nm != 'kosong' else f'{BAR}/segmen_kosong.png'
    im = Image.open(f).convert('RGBA'); im = im.resize((im.width // 3, im.height // 3)); sheet.alpha_composite(im, (1180 + i * 50, 480))
d.text((1180, 466), 'segmen tunggal', fill=(60, 60, 60, 255))
sheet.convert('RGB').save(f'{ROOT}/_preview.png')
print(sorted(os.listdir(ICO))[:4], len(os.listdir(ICO)), len(os.listdir(BAR)))
