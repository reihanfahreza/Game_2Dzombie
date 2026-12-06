# -*- coding: utf-8 -*-
"""Tiga opsi ikon pin misi: A) angka, B) tengkorak (tingkat bahaya), C) senjata vektor bersih."""
import os, math, cairosvg
import build2 as B
from build2 import INK, HAZARD, GOLD
OUT = 'pin_opsi'; os.makedirs(OUT, exist_ok=True)
DIFF = {1: ('EASY', '#FFCB6B', '#8A5A0A', '#FFDD99'), 2: ('NORMAL', '#A8E634', '#4A7A0A', '#C6F26B'), 3: ('HARD', '#B266F2', '#5A2A8A', '#CD94FF'),
        4: ('EXPERT', '#6FC6FF', '#1F5A8A', '#8FD6FF'), 5: ('NIGHTMARE', '#FF5A5A', '#8A1A1A', '#FF8A8A')}

# ---------- glyph (kotak 48x48) ----------
S = f'stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
def g_knife():
    return (f'<g transform="rotate(38 24 24)"><path d="M24 2 C32 10 32 22 29 31 L19 31 C16 22 16 10 24 2Z" fill="#F2F4F6" {S}/>'
            f'<path d="M24 6 C26 14 26 22 25 29" fill="none" stroke="#B9C0C8" stroke-width="2.5" stroke-linecap="round"/>'
            f'<rect x="18" y="31" width="12" height="4" fill="#FFD21A" {S}/><rect x="19.5" y="35" width="9" height="12" rx="3" fill="#8B4A2B" {S}/></g>')
def g_ak():
    return (f'<polygon points="3,21 9,21 9,31 3,37" fill="#B5651D" {S}/><rect x="9" y="21" width="24" height="9" fill="#4A4A50" {S}/>'
            f'<rect x="31" y="19" width="12" height="6" fill="#B5651D" {S}/><rect x="40" y="21" width="7" height="3" fill="#2A2A2D" {S}/>'
            f'<polygon points="19,30 26,30 29,44 21,44" fill="#2A2A2D" {S}/><polygon points="10,30 16,30 14,41 8,41" fill="#B5651D" {S}/>')
def g_katana():
    return (f'<g transform="rotate(-42 24 24)"><polygon points="1,20.5 37,19.5 37,26.5 1,26.5" fill="#F2F4F6" {S}/><polygon points="1,20.5 -3,26.5 1,26.5" fill="#F2F4F6" {S}/>'
            f'<rect x="36" y="17" width="4" height="11" rx="1" fill="{HAZARD}" {S}/><rect x="40" y="20" width="9" height="5" rx="2" fill="#7A1010" {S}/></g>')
def g_scythe():
    return (f'<path d="M10 46 L31 9" stroke="{INK}" stroke-width="8" stroke-linecap="round"/><path d="M10 46 L31 9" stroke="#8B4A2B" stroke-width="3.5" stroke-linecap="round"/>'
            f'<path d="M30 8 C43 6 47 18 44 27 C41 18 36 15 27 16 Z" fill="#C9B6F5" {S}/>')

def g_skull():
    return (f'<path d="M24 3 C12 3 7 12 8 21 C8.5 26 11 29 14 31 L14 38 C14 40 15.5 41.5 17.5 41.5 L30.5 41.5 C32.5 41.5 34 40 34 38 L34 31 C37 29 39.5 26 40 21 C41 12 36 3 24 3Z" fill="#fff" {S}/>'
            f'<ellipse cx="17" cy="22" rx="4.6" ry="5.4" fill="{INK}"/><ellipse cx="31" cy="22" rx="4.6" ry="5.4" fill="{INK}"/>'
            f'<polygon points="24,27 21.5,32 26.5,32" fill="{INK}"/><path d="M20 41 V36 M24 41 V36 M28 41 V36" stroke="{INK}" stroke-width="2.5"/>')

def mission(cx, cy, n, glyph, play=False):
    d, col, dk, ac = DIFF[n]
    p = []
    if play: p.append(f'<circle cx="{cx}" cy="{cy}" r="104" fill="url(#glowy)"/>')
    p += [B.poly([(cx - 20, cy + 54), (cx + 20, cy + 54), (cx, cy + 92)], dk, INK, 5), B.poly(B.hexagon(cx + 5, cy + 7, 66), '#000', extra='opacity="0.55"'),
          B.poly(B.hexagon(cx, cy, 66), dk, INK, 6), B.poly(B.hexagon(cx, cy, 54), col, INK, 3),
          B.poly([(cx - 40, cy - 26), (cx, cy - 48), (cx + 40, cy - 26), (cx + 40, cy - 6), (cx - 40, cy - 6)], '#fff', extra='opacity="0.22"'), glyph(cx, cy)]
    px, py, pw = cx - 150, cy - 128, 300
    p += [B.poly(B.cham(px + 4, py + 5, pw, 46, 10, 'tr-bl'), '#000', extra='opacity="0.6"'), B.poly(B.cham(px, py, pw, 46, 10, 'tr-bl'), 'url(#g_panel)', INK, 4),
          B.rect(px, py + 4, 8, 38, col), B.text(px + 22, py + 31, f'MISSION {n}', 22, 900, '#fff'), B.text(px + pw - 14, py + 31, d, 22, 900, ac, 'end')]
    return ''.join(p)

def opt_a(cx, cy, n):   # angka besar
    return B.text(cx + 3, cy + 26, str(n), 78, 900, '#000', 'middle', extra='opacity="0.55"') + B.text(cx, cy + 22, str(n), 78, 900, '#fff', 'middle') .replace('fill="#fff"', f'fill="#fff" stroke="{INK}" stroke-width="7" paint-order="stroke"')
def opt_b(cx, cy, n):   # n tengkorak
    rows = {1: [1], 2: [2], 3: [3], 4: [2, 2], 5: [3, 2]}[n]; sw, gap = (64 if n == 1 else 44 if n == 2 else 34), 3; out = []
    sh = sw; y0 = cy - (len(rows) * (sh + 2) - 2) / 2 + 2
    for r, k in enumerate(rows):
        x0 = cx - (k * sw + (k - 1) * gap) / 2
        for i in range(k): out.append(f'<g transform="translate({x0 + i * (sw + gap):.1f},{y0 + r * (sh + 2):.1f}) scale({sw/48:.3f})">{g_skull()}</g>')
    return ''.join(out)
GLY = {1: g_knife, 2: g_ak, 3: g_katana, 4: g_scythe}
def opt_c(cx, cy, n):   # senjata vektor bersih
    if n == 5: return f'<g transform="translate({cx-40},{cy-40}) scale(1.67)">{g_skull()}</g>'
    return f'<g transform="translate({cx-40},{cy-40}) scale(1.67)">{GLY[n]()}</g>'

def sheet():
    cw, rh = 360, 330; Wd, Hd = cw * 5 + 80, rh * 3 + 120
    parts = [B.rect(0, 0, Wd, Hd, '#2A2A2E')]
    for r, (label, fn) in enumerate([('A  ANGKA', opt_a), ('B  TENGKORAK (tingkat bahaya)', opt_b), ('C  SENJATA VEKTOR BERSIH', opt_c)]):
        y = 60 + r * rh
        parts.append(B.text(40, y - 12, label, 24, 900, '#9A9AA0'))
        for n in range(1, 6):
            cx, cy = 40 + (n - 1) * cw + cw / 2 - 10, y + 160
            parts.append(mission(cx, cy, n, lambda a, b, n=n, fn=fn: fn(a, b, n)))
    s = f'<svg xmlns="http://www.w3.org/2000/svg" width="{Wd}" height="{Hd}" viewBox="0 0 {Wd} {Hd}">{B.defs()}{"".join(parts)}</svg>'
    open(f'{OUT}/perbandingan_ikon_pin.svg', 'w', encoding='utf-8').write(s)
    cairosvg.svg2png(bytestring=s.encode(), write_to=f'{OUT}/perbandingan_ikon_pin.png')
sheet()
