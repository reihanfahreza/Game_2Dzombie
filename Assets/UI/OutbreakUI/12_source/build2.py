# -*- coding: utf-8 -*-
"""
OUTBREAK UI v2 - 10 layar (1920x1080) sebagai SVG.
Gaya baru: panel & tombol "chamfer" (sudut miring), tombol 3D (ada lip bawah),
tab miring (parallelogram), switch geser, bar bersegmen miring.
Jalankan: python3 build2.py  -> out2/*.svg
Semua warna ada di KONFIG; semua komponen (btn, panel, tabs, dst.) dipakai ulang di tiap layar.
"""
import base64, random, math, os
from PIL import Image
import items_art
import items_art as IA

W, H = 1920, 1080
OUT = 'out2'
os.makedirs(OUT, exist_ok=True)

# ===================== KONFIG =====================
MARUN, DARAH, INK = '#700000', '#B30000', '#0B0B0B'
BONE, HAZARD, TOXIC, GOLD = '#F2EEE6', '#F2C200', '#5AA000', '#FFD21A'
FONT = "Inter, 'Helvetica Neue', Arial, sans-serif"

# ===================== HELPER DASAR =====================
_cache = {}
def b64(name):
    if name not in _cache:
        for d, ext in (('assets', 'png'), ('assets2', 'png'), ('assets2', 'jpg')):
            p = f'{d}/{name}.{ext}'
            if os.path.exists(p):
                _cache[name] = (base64.b64encode(open(p, 'rb').read()).decode(),
                                'jpeg' if ext == 'jpg' else 'png', p)
                break
    return _cache[name]

def size(name):
    return Image.open(b64(name)[2]).size

def img(name, x, y, w=None, h=None, flip=False, opacity=1, scale=None):
    data, kind, path = b64(name)
    ow, oh = Image.open(path).size
    if scale: w, h = ow * scale, oh * scale
    if w and not h: h = w * oh / ow
    if h and not w: w = h * ow / oh
    if not w: w, h = ow, oh
    op = f' opacity="{opacity}"' if opacity != 1 else ''
    tf = f' transform="translate({x+w:.1f},{y:.1f}) scale(-1,1)"' if flip else f' x="{x:.1f}" y="{y:.1f}"'
    return f'<image{tf} width="{w:.1f}" height="{h:.1f}"{op} href="data:image/{kind};base64,{data}"/>'

def esc(s): return s.replace('&', '&amp;').replace('<', '&lt;')

def text(x, y, s, sz=32, wt=800, fill=INK, anchor='start', shadow=False, extra=''):
    t = (f'<text x="{x}" y="{y}" font-family="{FONT}" font-size="{sz}" font-weight="{wt}" '
         f'fill="{fill}" text-anchor="{anchor}" {extra}>{esc(s)}</text>')
    if shadow:
        t = (f'<text x="{x+3}" y="{y+4}" font-family="{FONT}" font-size="{sz}" font-weight="{wt}" '
             f'fill="#000" opacity="0.65" text-anchor="{anchor}" {extra}>{esc(s)}</text>') + t
    return t

def rect(x, y, w, h, fill, stroke=None, sw=0, rx=0, extra=''):
    st = f' stroke="{stroke}" stroke-width="{sw}"' if stroke else ''
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}" fill="{fill}"{st} {extra}/>'

def poly(p, fill, stroke=None, sw=0, extra=''):
    pts = ' '.join(f'{a:.1f},{b:.1f}' for a, b in p)
    st = f' stroke="{stroke}" stroke-width="{sw}" stroke-linejoin="round"' if stroke else ''
    return f'<polygon points="{pts}" fill="{fill}"{st} {extra}/>'

def cham(x, y, w, h, c=14, mode='tl-br'):
    """Kotak dengan sudut dipotong. mode: tl-br | tr-bl | tl | all"""
    if mode == 'tl-br': return [(x+c, y), (x+w, y), (x+w, y+h-c), (x+w-c, y+h), (x, y+h), (x, y+c)]
    if mode == 'tr-bl': return [(x, y), (x+w-c, y), (x+w, y+c), (x+w, y+h), (x+c, y+h), (x, y+h-c)]
    if mode == 'tl': return [(x+c, y), (x+w, y), (x+w, y+h), (x, y+h), (x, y+c)]
    return [(x+c, y), (x+w-c, y), (x+w, y+c), (x+w, y+h-c), (x+w-c, y+h), (x+c, y+h), (x, y+h-c), (x, y+c)]

# ===================== TOMBOL & PANEL =====================
VARIANTS = {  # gradient, warna lip, warna teks
    'red': ('g_red', '#3D0000', '#fff'), 'dark': ('g_dark', '#0B0B0D', '#fff'),
    'green': ('g_green', '#173B00', '#fff'), 'yellow': ('g_yellow', '#7A5600', INK),
    'bone': ('g_bone', '#8A8472', INK),
}

def soft_shadow(pts, dy=8, dx=0, spread=3, layers=3, op=0.26):
    """Bayangan hitam lembut di belakang bentuk `pts`: `layers` poligon hitam transparan yang makin jauh makin melebar.
    Dibuat tanpa filter blur supaya sama persis di Figma, Unity (PNG), dan viewer SVG apa pun."""
    xs = [a for a, _ in pts]; ys = [b for _, b in pts]
    cx, cy = (min(xs) + max(xs)) / 2, (min(ys) + max(ys)) / 2
    bw, bh = max(xs) - min(xs), max(ys) - min(ys)
    out = ''
    for i in range(layers):
        k = (layers - i) / layers                      # 1.0 = lapis terjauh/terluas, 1/layers = terdekat
        sx, sy = (bw + 2 * spread * k) / bw, (bh + 2 * spread * k) / bh
        out += poly([(cx + (a - cx) * sx + dx * k, cy + (b - cy) * sy + dy * k) for a, b in pts], '#000', extra=f'opacity="{op}"')
    return out

def btn(x, y, w, h, label=None, var='red', sz=34, lip=8, c=14, icon=None, isz=None, state='normal'):
    """Tombol 3D dengan bayangan lembut. state:
       normal   - tampilan dasar
       hover    - lebih terang (overlay putih) + kilap lebih kuat   (Unity: Highlighted/Selected Sprite)
       pressed  - wajah turun ~70% dari tinggi lip, bayangan mengecil, sedikit lebih gelap (Unity: Pressed Sprite)
       disabled - abu-abu pudar tanpa kilap, teks redup (Unity: Disabled Sprite)
       Ukuran kanvas semua state sama, jadi sprite bisa saling ditukar tanpa mengubah layout."""
    g, lipc, fg = VARIANTS[var]
    dy = lip * 0.7 if state == 'pressed' else 0
    sh_dy = lip * 0.3 if state == 'pressed' else lip
    fill = 'url(#g_disabled)' if state == 'disabled' else f'url(#{g})'
    if state == 'disabled': fg = '#8E8E94'
    face = cham(x, y + dy, w, h, c)
    p = [soft_shadow(cham(x, y, w, h, c), dy=sh_dy, op=0.15 if state == 'disabled' else 0.26),
         poly(face, fill, INK, 4)]
    if state == 'hover': p.append(poly(face, '#fff', extra='opacity="0.16"'))
    if state == 'pressed': p.append(poly(face, '#000', extra='opacity="0.16"'))
    if state != 'disabled':
        gl = 0.3 if state == 'hover' else (0.12 if state == 'pressed' else 0.2)
        p.append(poly([(x+c+4, y+dy+6), (x+w-6, y+dy+6), (x+w-6, y+dy+h*0.36), (x+6, y+dy+h*0.36), (x+6, y+dy+c+4)], '#fff', extra=f'opacity="{gl}"'))
    if label:
        p.append(text(x + w / 2, y + dy + h / 2 + sz * 0.36, label, sz, 900, fg, 'middle', shadow=(fg == '#fff')))
    if icon:
        s_ = isz or min(w, h) * 0.55
        ic = icon_svg(icon, x + w / 2 - s_ / 2, y + dy + h / 2 - s_ / 2, s_)
        p.append(f'<g opacity="0.45">{ic}</g>' if state == 'disabled' else ic)
    return '<g>' + ''.join(p) + '</g>'

def panel(x, y, w, h, fill=None, c=18, off=10, sw=5, shadow='#000'):
    f = fill or 'url(#g_bone)'
    return (poly(cham(x + off, y + off, w, h, c), shadow, extra='opacity="0.6"') +
            poly(cham(x, y, w, h, c), f, INK, sw))

def head(x, y, w, title, h=62, c=18, sz=36, var='g_red'):
    p = [poly(cham(x, y, w, h, c, 'tl'), f'url(#{var})', INK, 5)]
    for i in range(3):
        qx = x + w - 84 + i * 22
        p.append(poly([(qx, y+8), (qx+12, y+8), (qx-8, y+h-8), (qx-20, y+h-8)], INK, extra='opacity="0.9"'))
    p.append(text(x + 30, y + h / 2 + sz * 0.36, title, sz, 900, '#fff', shadow=True))
    return ''.join(p)

def keycap(x, y, w, label, var='bone', sz=26, h=46):
    return btn(x, y, w, h, label, var, sz, lip=5, c=8)

# ===================== ASET VEKTOR =====================
def star(cx, cy, ro, ri, n):
    return [(cx + math.cos(math.pi * i / n - math.pi / 2) * (ro if i % 2 == 0 else ri),
             cy + math.sin(math.pi * i / n - math.pi / 2) * (ro if i % 2 == 0 else ri)) for i in range(n * 2)]

BULLET = 'M24 3 C31 9 33 16 33 22 L33 40 L15 40 L15 22 C15 16 17 9 24 3Z'

def icon_svg(kind, x, y, s):
    """Ikon di kotak 48x48, diskalakan ke ukuran s. Putih bergaris hitam (gaya tombol UI)."""
    st = f'fill="#fff" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'home':
        g = f'<polygon points="5,24 24,7 43,24 38,24 38,42 28,42 28,30 20,30 20,42 10,42 10,24" {st}/>'
    elif kind == 'retry':
        arc = lambda d: (f'<path d="{d}" fill="none" stroke="{INK}" stroke-width="11" stroke-linecap="round"/>'
                         f'<path d="{d}" fill="none" stroke="#fff" stroke-width="5" stroke-linecap="round"/>')
        g = (arc('M10 22 A15 15 0 0 1 34 12') + arc('M38 26 A15 15 0 0 1 14 36') +
             f'<polygon points="30,3 43,13 28,19" {st}/><polygon points="18,45 5,35 20,29" {st}/>')
    elif kind == 'next':
        g = f'<rect x="6" y="10" width="7" height="28" {st}/><polygon points="19,8 43,24 19,40" {st}/>'
    elif kind == 'play':
        g = f'<polygon points="13,7 43,24 13,41" {st}/>'
    elif kind == 'pause':
        g = f'<rect x="10" y="8" width="11" height="32" {st}/><rect x="27" y="8" width="11" height="32" {st}/>'
    elif kind == 'clock':
        g = (f'<circle cx="24" cy="24" r="20" fill="{BONE}" stroke="{INK}" stroke-width="3"/>'
             f'<polyline points="24,12 24,24 33,29" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>')
    elif kind == 'gift':
        sg = f'stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
        g = (f'<rect x="7" y="22" width="34" height="20" fill="{DARAH}" {sg}/><rect x="4" y="15" width="40" height="9" fill="#E53935" {sg}/>'
             f'<rect x="21" y="15" width="6" height="27" fill="{GOLD}" {sg}/>'
             f'<ellipse cx="17" cy="10" rx="7" ry="5" fill="{GOLD}" {sg}/><ellipse cx="31" cy="10" rx="7" ry="5" fill="{GOLD}" {sg}/>')
    elif kind == 'trophy':
        sg = f'fill="{GOLD}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
        g = (f'<path d="M14 9 H7 V13 C7 19 11 22 15 22" fill="none" stroke="{INK}" stroke-width="8" stroke-linecap="round"/>'
             f'<path d="M34 9 H41 V13 C41 19 37 22 33 22" fill="none" stroke="{INK}" stroke-width="8" stroke-linecap="round"/>'
             f'<path d="M14 9 H7 V13 C7 19 11 22 15 22" fill="none" stroke="{GOLD}" stroke-width="3" stroke-linecap="round"/>'
             f'<path d="M34 9 H41 V13 C41 19 37 22 33 22" fill="none" stroke="{GOLD}" stroke-width="3" stroke-linecap="round"/>'
             f'<path d="M13 5 H35 V17 C35 26 30 31 24 31 C18 31 13 26 13 17 Z" {sg}/>'
             f'<rect x="21" y="31" width="6" height="8" {sg}/><rect x="13" y="39" width="22" height="6" rx="2" {sg}/>')
    elif kind == 'medkit':
        g = f'<g transform="scale(0.5)">{items_art.medkit()}</g>'   # art baru (items_art.py), digambar 96px -> diskala ke 48
    else:
        g = ''
    return f'<g transform="translate({x:.1f},{y:.1f}) scale({s/48:.4f})">{g}</g>'

def stat_icon(kind, x, y, color, s=64):
    st = f'fill="{color}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'hp':
        g = f'<path d="M24 42 C6 28 4 14 14 9 C19 6.5 23 9 24 13 C25 9 29 6.5 34 9 C44 14 42 28 24 42Z" {st}/>'
    elif kind == 'atk':
        g = f'<path d="{BULLET}" {st}/><rect x="13" y="40" width="22" height="5" {st}/>'
    elif kind == 'spd':
        g = f'<polygon points="28,2 9,28 21,28 17,46 39,18 27,18" {st}/>'
    elif kind == 'dmg':
        g = poly(star(24, 24, 22, 11, 8), color, INK, 3)
    elif kind == 'ammo':
        g = ''.join(f'<g transform="translate({dx},4) scale(0.52)"><path d="{BULLET}" {st}/></g>' for dx in (2, 16, 30)) + f'<rect x="3" y="30" width="42" height="8" {st}/>'
    else:
        g = ''.join(f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
                    f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{color}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>' for a in (6, 22))
    k = s / 64
    return (f'<g transform="translate({x},{y}) scale({k})">' + poly(cham(0, 0, 64, 64, 10), 'url(#g_dark)', INK, 4) +
            f'<g transform="translate(8,8)">{g}</g></g>')

def seg_bar(x, y, w, h, value, vmax, color, n=20, gap=3):
    """Bar bersegmen miring (parallelogram). Isi = value/vmax, minimal 1 segmen."""
    sw = (w - gap * (n - 1) - 6) / n
    k = max(1, round(value / vmax * n)); p = [poly(cham(x - 6, y - 6, w + 12, h + 12, 8, 'tr-bl'), INK)]
    for i in range(n):
        sx = x + i * (sw + gap); on = i < k
        p.append(poly([(sx + 6, y), (sx + sw + 6, y), (sx + sw, y + h), (sx, y + h)], color if on else '#333337'))
        if on: p.append(poly([(sx + 6, y), (sx + sw + 6, y), (sx + sw + 5, y + h * 0.3), (sx + 1, y + h * 0.3)], '#fff', extra='opacity="0.3"'))
    return ''.join(p)

# ===================== DEFS & BACKGROUND =====================
def grad(i, a, b): return f'<linearGradient id="{i}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="{a}"/><stop offset="1" stop-color="{b}"/></linearGradient>'

def defs():
    return f'''<defs>
  {grad('g_red', '#D41A1A', '#7A0000')}{grad('g_dark', '#45454A', '#232326')}{grad('g_green', '#79CC00', '#3F7F00')}
  {grad('g_yellow', '#FFE04D', '#E0A800')}{grad('g_bone', '#FFFFFF', '#DDD7C9')}{grad('g_panel', '#2E2E32', '#1A1A1D')}
  {grad('g_hdr', '#8E0000', '#5A0000')}{grad('g_disabled', '#66666C', '#3C3C41')}{grad('g_gold', '#FFE04D', '#D99A00')}
  <pattern id="dots" width="16" height="16" patternUnits="userSpaceOnUse"><circle cx="8" cy="8" r="2.2" fill="#fff" opacity="0.05"/></pattern>
  <pattern id="hz" width="40" height="40" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
    <rect width="20" height="40" fill="{HAZARD}"/><rect x="20" width="20" height="40" fill="#111"/></pattern>
  <pattern id="hdrlines" width="24" height="24" patternUnits="userSpaceOnUse" patternTransform="rotate(45)"><rect width="8" height="24" fill="#000" opacity="0.14"/></pattern>
  <radialGradient id="vig" cx="0.5" cy="0.5" r="0.75"><stop offset="0.55" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity="0.7"/></radialGradient>
  <radialGradient id="glow" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#D01414" stop-opacity="0.75"/><stop offset="0.6" stop-color="#8A0000" stop-opacity="0.28"/><stop offset="1" stop-color="#700000" stop-opacity="0"/></radialGradient>
  <radialGradient id="glowy" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#FFD21A" stop-opacity="0.8"/><stop offset="1" stop-color="#FFD21A" stop-opacity="0"/></radialGradient>
  <radialGradient id="glowg" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#7CD400" stop-opacity="0.6"/><stop offset="1" stop-color="#7CD400" stop-opacity="0"/></radialGradient>
  <linearGradient id="topfade" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#000" stop-opacity="0.65"/><stop offset="1" stop-color="#000" stop-opacity="0"/></linearGradient>
  <linearGradient id="botfade" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#000" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity="0.7"/></linearGradient>
</defs>'''

def splat(cx, cy, s, seed):
    r = random.Random(seed)
    g = [f'<circle cx="{cx}" cy="{cy}" r="{44*s:.1f}"/>']
    for _ in range(14):
        a = r.uniform(0, 2 * math.pi); d = r.uniform(55, 130) * s
        g.append(f'<circle cx="{cx+math.cos(a)*d:.1f}" cy="{cy+math.sin(a)*d:.1f}" r="{r.uniform(3,15)*s:.1f}"/>')
    for _ in range(4):
        dx = r.uniform(-30, 30) * s; l = r.uniform(50, 140) * s
        g.append(f'<rect x="{cx+dx-5*s:.1f}" y="{cy}" width="{10*s:.1f}" height="{l:.1f}" rx="{5*s:.1f}"/>')
    return f'<g fill="#8A0000" opacity="0.5">{"".join(g)}</g>'

def bg_menu():
    return ('<g id="background">' + img('bg_menu_dark', 0, 0, W, H) + rect(0, 0, W, H, 'url(#dots)') +
            splat(40, 300, 1.1, 1) + splat(1880, 330, 0.9, 2) + splat(1860, 900, 1.3, 3) + splat(70, 880, 0.8, 4) +
            rect(0, 0, W, H, 'url(#vig)') + '</g>')

# ===================== KOMPONEN BERSAMA =====================
def header():
    p = [rect(0, 0, W, 120, 'url(#g_hdr)'), rect(0, 0, W, 120, 'url(#hdrlines)'), rect(0, 114, W, 8, INK),
         rect(0, 108, W, 5, DARAH, extra='opacity="0.7"')]
    p.append(btn(40, 20, 76, 72, '?', 'yellow', 52, lip=7, c=12))
    p.append(img('logo_head', 146, 20, w=384))
    # counter uang: pill chamfer gelap + ikon uang + tombol +
    p.append(poly(cham(1330, 28, 360, 70, 16, 'tr-bl'), '#141416', INK, 4))
    p.append(poly(cham(1334, 32, 352, 24, 14, 'tr-bl'), '#fff', extra='opacity="0.08"'))
    p.append(IA.money(1294, 10, 160))
    p.append(text(1664, 80, '100', 46, 900, GOLD, 'end', shadow=True))
    p.append(btn(1710, 22, 74, 72, None, 'green', lip=7, c=12) + rect(1735, 54, 24, 8, '#fff') + rect(1743, 46, 8, 24, '#fff'))
    p.append(btn(1804, 22, 76, 72, None, 'dark', lip=7, c=12) + img('gear', 1818, 32, w=48))
    return '<g id="header">' + ''.join(p) + '</g>'

def tabs(labels, active, w=300):
    p = [rect(0, 122, W, 100, 'url(#g_panel)', extra='opacity="0.92"'), rect(0, 122, W, 100, 'url(#dots)')]
    p.append(rect(0, 200, W, 20, 'url(#hz)'))      # pita hazard FULL selebar layar, menempel ke garis hitam di y=220; tab berada di ATAS pita
    x = 24
    for i, lb in enumerate(labels):
        tw = w if len(labels) > 1 else 470; on = i == active
        shape = [(x + 22, 128), (x + tw, 128), (x + tw - 22, 194), (x, 194)]
        p.append(soft_shadow(shape, dy=4, dx=3, spread=2))
        p.append(poly(shape, 'url(#g_red)' if on else 'url(#g_dark)', INK, 5))
        p.append(poly([(x + 26, 134), (x + tw - 4, 134), (x + tw - 10, 154), (x + 18, 154)], '#fff', extra=f'opacity="{0.18 if on else 0.07}"'))
        if on: p.append(poly([(x + 12, 182), (x + tw - 14, 182), (x + tw - 18, 190), (x + 8, 190)], HAZARD))
        p.append(text(x + tw / 2, 176, lb, 42, 900, '#fff' if on else '#9A9AA0', 'middle', shadow=on))
        x += tw + 10
    p.append(rect(0, 220, W, 6, INK))
    return '<g id="tabs">' + ''.join(p) + '</g>'

def footer(back=True):
    p = [rect(0, 962, W, 118, 'url(#botfade)'), rect(0, 960, W, 6, INK)]
    if back:
        p.append(btn(50, 988, 230, 66, 'BACK', 'red', 34, lip=7, c=14))
        p.append(poly([(88, 1021), (108, 1005), (108, 1037)], '#fff', INK, 3))
    p.append(text(1860, 1030, 'OUTBREAK  v0.1', 22, 800, '#8C8C90', 'end'))
    return '<g id="footer">' + ''.join(p) + '</g>'

def page(name, body, bg=None, hdr=True, ftr=True, back=True):
    bg = bg if bg is not None else bg_menu()
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}">{defs()}{bg}{body}'
           f'{header() if hdr else ""}{footer(back) if ftr else ""}</svg>')
    open(f'{OUT}/{name}.svg', 'w', encoding='utf-8').write(svg)

# ===================== LAYER: HOW TO PLAY =====================
def how_card(x, y, title, icon, lines, extra_fn):
    w, h = 567, 274
    p = [panel(x, y, w, h), head(x, y, w, title, 66)]
    cx, cy = x + 114, y + 170
    p += [f'<circle cx="{cx}" cy="{cy}" r="86" fill="#1E1E21" stroke="{INK}" stroke-width="5"/>', f'<circle cx="{cx}" cy="{cy}" r="80" fill="url(#glow)"/>']
    iw, ih = size(icon); k = 118 / max(iw, ih)
    p.append(img(icon, cx - iw * k / 2, cy - ih * k / 2, scale=k))
    for i, ln in enumerate(lines): p.append(text(x + 212, y + 120 + i * 33, ln, 25, 700, '#161616'))
    p.append(extra_fn(x + 212, y + 212))
    return '<g>' + ''.join(p) + '</g>'

def layer_how():
    b = [tabs(['HOW TO PLAY'], 0)]
    b.append(f'<g transform="rotate(-1 964 270)">{poly([(381,248),(1547,248),(1547,292),(381,292)], "url(#hz)", INK, 4)}'
             f'{poly([(560,252),(1368,252),(1368,288),(560,288)], HAZARD, INK, 3)}'
             f'{text(964,282,"GOAL: SURVIVE THE HORDE AND CLEAR ALL MISSIONS.",25,900,INK,"middle")}</g>')
    b.append(how_card(381, 330, 'MOVE', 'ic_move', ['Press A to move left', 'and D to move right.'], lambda x, y: keycap(x, y, 52, 'A') + keycap(x + 64, y, 52, 'D')))
    b.append(how_card(980, 330, 'SHOOT', 'ic_shoot', ['Click the left mouse', 'button to shoot the', 'zombies in front of you.'], lambda x, y: btn(x, y, 170, 46, 'LEFT CLICK', 'red', 22, lip=5, c=8)))
    b.append(how_card(381, 636, 'HEAL', 'ic_medkit', ['Buy medkits in the SHOP.', 'Use them during mission', 'to restore your health.'], lambda x, y: btn(x, y, 110, 46, 'SHOP', 'yellow', 24, lip=5, c=8)))
    b.append(how_card(980, 636, 'GET PAID', 'ic_money', ['Complete missions to earn', 'money, or top it up with', 'the + button.'], lambda x, y: btn(x, y, 58, 46, '+', 'green', 36, lip=5, c=8)))
    page('layer_CARA_BERMAIN', ''.join(b))

# ===================== LAYER: ABOUT =====================
def chip(x, y, w, name, role=None):
    h = 62 if role else 50
    shape = cham(x, y, w, h, 10, 'tr-bl')
    # batang marun dipotong mengikuti sudut miring kiri-bawah; garis tepi hitam digambar ulang di atasnya supaya rapi
    p = [poly(cham(x + 4, y + 4, w, h, 10, 'tr-bl'), INK), poly(shape, '#fff'), poly([(x, y), (x + 10, y), (x + 10, y + h), (x, y + h - 10)], MARUN), poly(shape, 'none', INK, 3)]
    if role:
        p += [text(x + 26, y + 22, role, 15, 800, DARAH), text(x + 26, y + 49, name, 23, 800, INK)]
    else:
        p.append(text(x + 26, y + 34, name, 23, 800, INK))
    return ''.join(p)

def section(x, y, w, title):
    return poly(cham(x, y, w, 44, 12, 'tl'), 'url(#g_red)', INK, 4) + text(x + 18, y + 32, title, 25, 900, '#fff', shadow=True)

def layer_about():
    b = [tabs(['OPTIONS', 'ABOUT'], 1)]
    b += [panel(40, 262, 810, 680, 'url(#g_panel)', 22), head(40, 262, 810, 'ABOUT', 66, 22, 38),
          f'<circle cx="445" cy="470" r="150" fill="url(#glow)"/>',
          img('skull_big', 445 - 216 * 0.72 / 2, 356, scale=0.72), img('logo_word', 445 - 378 * 0.85 / 2, 534, scale=0.85),
          btn(445 - 95, 612, 190, 48, 'Version 0.1', 'yellow', 26, lip=5, c=10)]
    for i, ln in enumerate(['Survive in a city that fell apart.', 'Complete 5 missions, earn money,', 'and upgrade your weapons.']):
        b.append(text(445, 712 + i * 34, ln, 26, 600, '#DAD5CA', 'middle'))
    for i, n in enumerate(['soc_fb', 'soc_dc', 'soc_mail']):
        x = 445 - 50 + (i - 1) * 130
        b += [btn(x - 6, 820, 112, 100, None, 'dark', lip=7, c=12), img(n, x, 828, w=100, h=84)]
    b += [panel(890, 262, 990, 680, None, 22), head(890, 262, 990, 'CREDITS', 66, 22, 38), section(940, 350, 890, 'GAME DESIGN & PROGRAMMING')]
    for i, n in enumerate(['M. Reihan Fahreza', 'M. ARROYAN', 'Bintang Raffi Pasha Islami', 'zahara Febriani Ahmad']):
        b.append(chip(940 + (i % 2) * 450, 414 + (i // 2) * 62, 430, n))
    b.append(section(940, 566, 890, 'ART & ASSETS'))
    for i, (rl, n) in enumerate([('UI & LAYERS', 'Bintang Raffi Pasha Islami'), ('CHARACTERS', 'M. ARROYAN'), ('ZOMBIES', 'Eby')]):
        b.append(chip(940 + (i % 2) * 450, 630 + (i // 2) * 74, 430, n, rl))
    b += [section(940, 794, 890, 'ENGINE'), chip(940, 858, 430, 'UNITY 6')]
    page('layer_ABOUT', ''.join(b))

# ===================== LAYER: SETTINGS =====================
def switch(x, y, on):
    w, h = 200, 58
    face = 'url(#g_green)' if on else 'url(#g_dark)'
    kx = x + w - 54 if on else x + 4
    p = [soft_shadow(cham(x, y, w, h, 12, 'tr-bl'), dy=6), poly(cham(x, y, w, h, 12, 'tr-bl'), face, INK, 4),
         poly([(x + 8, y + 5), (x + w - 14, y + 5), (x + w - 14, y + 20), (x + 8, y + 20)], '#fff', extra='opacity="0.15"'),
         text(x + (28 if on else w - 28), y + 40, 'ON' if on else 'OFF', 28, 900, '#fff' if on else '#E05555', 'start' if on else 'end'),
         poly(cham(kx, y + 4, 50, h - 8, 8, 'tr-bl'), 'url(#g_bone)', INK, 4)]
    return ''.join(p)

def lang_selector(x, y, label):
    return (btn(x, y, 56, 58, None, 'dark', lip=6, c=10) + poly([(x + 36, y + 14), (x + 36, y + 44), (x + 18, y + 29)], HAZARD, INK, 2) +
            poly(cham(x + 62, y, 200, 58, 10, 'tr-bl'), 'url(#g_panel)', INK, 4) + text(x + 162, y + 40, label, 28, 900, '#fff', 'middle') +
            btn(x + 268, y, 56, 58, None, 'dark', lip=6, c=10) + poly([(x + 288, y + 14), (x + 288, y + 44), (x + 306, y + 29)], HAZARD, INK, 2))

def set_icon(kind, x, y, on=True):
    c = BONE if on else DARAH
    st = f'fill="{c}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'sound':
        s = (f'<polygon points="6,18 16,18 28,8 28,40 16,30 6,30" {st}/>' + (
            f'<path d="M34 16 Q40 24 34 32" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/><path d="M39 10 Q49 24 39 38" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/>' if on else
            f'<path d="M34 16 L46 32 M46 16 L34 32" stroke="{INK}" stroke-width="5" stroke-linecap="round"/>'))
    elif kind == 'music':
        s = f'<ellipse cx="15" cy="36" rx="9" ry="7" {st}/><path d="M23 36 V8 L40 13 V18 L28 15" {st}/>'
    elif kind == 'hd':
        s = rect(3, 9, 42, 30, c, INK, 3, rx=5) + text(24, 31, 'HD', 19, 900, INK, 'middle')
    elif kind == 'vib':
        s = rect(15, 4, 18, 40, c, INK, 3, rx=4) + f'<path d="M8 14 L4 24 L8 34 M40 14 L44 24 L40 34" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>'
    else:
        s = (f'<circle cx="24" cy="24" r="19" {st}/><ellipse cx="24" cy="24" rx="8" ry="19" fill="none" stroke="{INK}" stroke-width="3"/>'
             f'<path d="M5 24 H43 M8 14 H40 M8 34 H40" stroke="{INK}" stroke-width="3" fill="none"/>')
    return f'<g transform="translate({x},{y})">{poly(cham(0,0,64,64,10),"url(#g_dark)",INK,4)}<g transform="translate(8,8)">{s}</g></g>'

def layer_settings():
    b = [tabs(['OPTIONS', 'ABOUT'], 0), img('skull_big', 60, 330, scale=1.55, opacity=0.07), img('skull_big', 1500, 330, scale=1.55, opacity=0.07)]
    px, py, pw, ph = 520, 262, 880, 640
    b += [panel(px, py, pw, ph, None, 22), head(px, py, pw, 'SETTINGS', 84, 22, 50)]
    rows = [('SOUND', 'sound', False), ('MUSIC', 'music', True), ('HD GRAPHIC', 'hd', True), ('VIBRATION', 'vib', True), ('LANGUAGE', 'lang', None)]
    for i, (lb, ic, on) in enumerate(rows):
        ry = py + 112 + i * 104
        b += [set_icon(ic, px + 44, ry, on is not False), text(px + 134, ry + 46, lb, 40, 900, INK)]
        b.append(switch(px + pw - 250, ry + 2, on) if on is not None else lang_selector(px + pw - 364, ry + 2, 'ENGLISH'))
        if i < 4: b.append(f'<line x1="{px+40}" x2="{px+pw-40}" y1="{ry+84}" y2="{ry+84}" stroke="#B9B2A3" stroke-width="3" stroke-dasharray="10 8"/>')
    page('layer_setting', ''.join(b))

# ===================== LAYER: HEROES / GUNS =====================
def slot(y, kind, name, selected, sprite, sil, sc=0.58):
    x, w, h = 1420, 470, 206
    p = [poly(cham(x + 8, y + 8, w, h, 16), '#000', extra='opacity="0.6"'),
         poly(cham(x, y, w, h, 16), 'url(#g_panel)', HAZARD if selected else INK, 5 if selected else 4)]
    cx, cy = x + 190, y + h / 2
    if selected:
        p.append(f'<circle cx="{cx}" cy="{cy}" r="120" fill="url(#glow)"/>')
        iw, ih = size(sprite); p.append(img(sprite, cx - iw * sc / 2, cy - ih * sc / 2, scale=sc, flip=(kind == 'hero')))
        p.append(f'<circle cx="{x+40}" cy="{y+40}" r="22" fill="{TOXIC}" stroke="{INK}" stroke-width="4"/><polyline points="{x+30},{y+40} {x+38},{y+49} {x+52},{y+31}" fill="none" stroke="#fff" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>')
    else:
        iw, ih = size(sil); p.append(img(sil, cx - iw * sc / 2, cy - ih * sc / 2, scale=sc, opacity=0.55, flip=(kind == 'hero')))
        lx, ly = cx - 24, cy - 26
        p.append(f'<path d="M{lx+10},{ly+22} V{ly+12} a14,14 0 0 1 28,0 V{ly+22}" fill="none" stroke="#C9C3B5" stroke-width="7"/>{rect(lx, ly+20, 48, 38, "#C9C3B5", INK, 4, rx=5)}<circle cx="{lx+24}" cy="{ly+38}" r="5" fill="{INK}"/>')
    sx = x + w - 100
    p.append(poly([(sx, y), (x + w - 16, y), (x + w, y + 16), (x + w, y + h), (sx, y + h)], 'url(#g_red)' if selected else 'url(#g_dark)', INK, 4))
    p.append(f'<g transform="translate({sx+62},{y+h/2}) rotate(-90)">{text(0, 0, name, 44 if len(name) < 8 else 34, 900, "#fff", "middle")}</g>')
    return '<g>' + ''.join(p) + '</g>'

def stats_layer(file, tab, kind, name, tag, rows, sprite, sc, btn_label, slots, hint):
    b = [tabs(['HEROES', 'GUNS'], tab)]
    sx, sy, sw, sh = 70, 266, 450, 642
    b += [panel(sx, sy, sw, sh, 'url(#g_panel)', 22), rect(sx, sy, sw, sh, 'url(#dots)'), f'<circle cx="{sx+sw/2}" cy="{sy+300}" r="250" fill="url(#glow)"/>',
          f'<ellipse cx="{sx+sw/2}" cy="{sy+470}" rx="170" ry="22" fill="#000" opacity="0.55"/>']
    iw, ih = size(sprite)
    b.append(img(sprite, sx + sw / 2 - iw * sc / 2, sy + 290 - ih * sc / 2, scale=sc, flip=(kind == 'hero')))
    b += [btn(sx + 18, sy + 18, 160, 46, tag, 'yellow', 22, lip=5, c=10),
          poly(cham(sx, sy + sh - 100, sw, 100, 22, 'tl'), 'url(#g_red)', INK, 5), text(sx + sw / 2, sy + sh - 30, name, 64, 900, '#fff', 'middle', shadow=True)]
    kx, ky, kw, kh = 580, 266, 770, 470
    b += [panel(kx, ky, kw, kh, None, 22), head(kx, ky, kw, 'STATS', 62, 22, 36)]
    for i, (lb, ic, val, vmax, col) in enumerate(rows):
        ry = ky + 62 + 34 + i * 124
        b += [stat_icon(ic, kx + 30, ry, col), text(kx + 112, ry + 46, lb, 38, 900, INK), seg_bar(kx + 290, ry + 12, 330, 40, val, vmax, col),
              text(kx + kw - 28, ry + 48, str(val), 46, 900, INK, 'end')]
        if i < 2: b.append(f'<line x1="{kx+30}" x2="{kx+kw-30}" y1="{ry+90}" y2="{ry+90}" stroke="#B9B2A3" stroke-width="3" stroke-dasharray="10 8"/>')
    b.append(text(kx, 842, hint, 25, 700, '#A8A8AD'))
    b += [btn(kx + 390, 778, 380, 100, None, 'green', 44, lip=9, c=18), text(kx + 390 + 226, 842, btn_label, 42, 900, '#fff', 'middle', shadow=True), f'<circle cx="{kx+390+64}" cy="828" r="24" fill="#fff" stroke="{INK}" stroke-width="4"/>'
          f'<polyline points="{kx+390+53},{828} {kx+390+61},{838} {kx+390+76},{818}" fill="none" stroke="{TOXIC}" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>']
    b.append(f'<g id="list">{"".join(slots)}</g>')
    page(file, ''.join(b))

def layer_heroes():
    rows = [('HP', 'hp', 100, 200, '#E53935'), ('ATK', 'atk', 40, 100, '#FF8F00'), ('SPD', 'spd', 235, 300, HAZARD)]
    stats_layer('LAYER_HEROES', 0, 'hero', 'ALEKK', 'HERO 1 / 3', rows, 'hero_run', 1.15, 'SELECTED',
                [slot(266, 'hero', 'ALEKK', True, 'hero_run', 'sil_hero'), slot(492, 'hero', 'ERIKA', False, None, 'sil_hero'), slot(718, 'hero', 'HANK', False, None, 'sil_hero')],
                'Pick another hero from the list.')

def layer_guns():
    rows = [('DMG', 'dmg', 24, 100, '#FF8F00'), ('AMMO', 'ammo', 40, 100, HAZARD), ('F.RATE', 'frate', 250, 500, '#7CB518')]
    stats_layer('LAYERS_GUN', 1, 'gun', 'DOPH', 'GUN 1 / 5', rows, 'gun_doph', 1.3, 'EQUIPPED',
                [slot(266, 'gun', 'DOPH', True, 'gun_doph', 'sil_gun', 0.62), slot(492, 'gun', 'LOCKED', False, None, 'sil_gun', 0.62), slot(718, 'gun', 'LOCKED', False, None, 'sil_gun', 0.62)],
                'Pick another gun from the list.')

# ===================== MAIN MENU =====================
def hexagon(cx, cy, r):
    return [(cx + math.cos(math.radians(60 * i - 90)) * r, cy + math.sin(math.radians(60 * i - 90)) * r) for i in range(6)]

def mission(cx, cy, n, diff, icon, color, dark, accent, play=False):
    p = []
    if play:
        p += [f'<circle cx="{cx}" cy="{cy}" r="104" fill="url(#glowy)"/>']
        for r_, o in ((92, 0.5), (112, 0.28)): p.append(f'<circle cx="{cx}" cy="{cy}" r="{r_}" fill="none" stroke="{GOLD}" stroke-width="4" opacity="{o}"/>')
    p += [poly([(cx - 20, cy + 54), (cx + 20, cy + 54), (cx, cy + 92)], dark, INK, 5),
          poly(hexagon(cx + 5, cy + 7, 66), '#000', extra='opacity="0.55"'), poly(hexagon(cx, cy, 66), dark, INK, 6),
          poly(hexagon(cx, cy, 54), color, INK, 3), poly([(cx - 40, cy - 26), (cx + 0, cy - 48), (cx + 40, cy - 26), (cx + 40, cy - 6), (cx - 40, cy - 6)], '#fff', extra='opacity="0.22"')]
    iw, ih = size(icon); k = 76 / max(iw, ih)
    p.append(img(icon, cx - iw * k / 2, cy - ih * k / 2 + 2, scale=k))
    px, py, pw = cx - 150, cy - 128, 300
    p += [poly(cham(px + 4, py + 5, pw, 46, 10, 'tr-bl'), '#000', extra='opacity="0.6"'), poly(cham(px, py, pw, 46, 10, 'tr-bl'), 'url(#g_panel)'),
          poly([(px, py + 4), (px + 8, py + 4), (px + 8, py + 42), (px + 6, py + 42), (px, py + 36)], color), poly(cham(px, py, pw, 46, 10, 'tr-bl'), 'none', INK, 4), text(px + 22, py + 31, f'MISSION {n}', 22, 900, '#fff'), text(px + pw - 14, py + 31, diff, 22, 900, accent, 'end')]
    if play: p.append(btn(cx - 62, cy + 98, 124, 44, 'PLAY', 'yellow', 26, lip=5, c=10))
    return '<g>' + ''.join(p) + '</g>'

def layer_main_menu():
    b = [img('bg_map', 0, 0, W, H), rect(0, 100, W, 260, 'url(#topfade)'), rect(0, 700, W, 380, 'url(#botfade)')]
    route = 'M1222,810 C1040,800 900,760 768,690 C650,630 560,520 618,410 C700,330 900,360 1107,395 C1300,425 1450,470 1592,425'
    b += [f'<path d="{route}" fill="none" stroke="#000" stroke-width="16" stroke-linecap="round" stroke-dasharray="2 24" opacity="0.7"/>',
          f'<path d="{route}" fill="none" stroke="#fff" stroke-width="9" stroke-linecap="round" stroke-dasharray="2 24"/>']
    for n, cx, cy, d, ic, col, dk, ac in [(5, 1592, 425, 'NIGHTMARE', 'w_skull', '#FF5A5A', '#8A1A1A', '#FF8A8A'), (4, 1107, 395, 'EXPERT', 'w_scythe', '#6FC6FF', '#1F5A8A', '#8FD6FF'),
                                         (3, 618, 410, 'HARD', 'w_katana', '#B266F2', '#5A2A8A', '#CD94FF'), (2, 768, 690, 'NORMAL', 'w_rifle', '#A8E634', '#4A7A0A', '#C6F26B')]:
        b.append(mission(cx, cy, n, d, ic, col, dk, ac))
    b.append(mission(1222, 810, 1, 'EASY', 'w_knife', '#FFCB6B', '#8A5A0A', '#FFDD99', play=True))
    # DAILY
    b += [panel(40, 160, 250, 290, 'url(#g_panel)', 18), head(40, 160, 250, 'DAILY', 56, 18, 32), f'<circle cx="165" cy="282" r="86" fill="url(#glowy)" opacity="0.7"/>',
          icon_svg('gift', 105, 224, 120), btn(62, 372, 206, 56, 'CLAIM', 'green', 28, lip=7, c=12),
          f'<circle cx="276" cy="168" r="20" fill="{DARAH}" stroke="{INK}" stroke-width="4"/>' + text(276, 176, '!', 24, 900, '#fff', 'middle')]
    # GUNS & HEROES
    b += [panel(1330, 790, 210, 232, 'url(#g_panel)', 18), f'<circle cx="1435" cy="880" r="80" fill="url(#glow)"/>', img('gun_doph', 1345, 818, w=180), btn(1330, 948, 210, 62, 'GUNS', 'red', 34, lip=7, c=14)]
    b += [panel(1566, 690, 318, 320, 'url(#g_panel)', 18), img('heroes_art', 1572, 696, w=306, h=246), btn(1566, 944, 318, 66, 'HEROES', 'red', 38, lip=7, c=14)]
    page('main_menu', ''.join(b), bg='', ftr=False)

# ===================== GAMEPLAY & MODAL =====================
def hud(dim=False):
    p = []
    # panel pemain
    p += [panel(40, 30, 490, 190, 'url(#g_panel)', 18),
          poly(cham(56, 46, 150, 158, 12), '#101012', INK, 4), img('gun_rifle', 66, 80, w=130),
          f'<g transform="translate(150,164)">{poly([(0,0),(38,0),(38,30),(0,30)], "none")}</g>',
          text(192, 196, '30', 36, 900, '#fff', 'end', shadow=True),
          stat_icon('hp', 224, 56, '#E53935', 60), poly([(300, 62), (498, 62), (490, 104), (292, 104)], '#101012', INK, 4),
          poly([(304, 66), (492, 66), (486, 100), (298, 100)], 'url(#g_red)'), poly([(304, 66), (492, 66), (490, 78), (302, 78)], '#fff', extra='opacity="0.3"'),
          text(398, 94, '100', 30, 900, '#fff', 'middle', shadow=True),
          stat_icon('ammo', 224, 130, HAZARD, 60), text(300, 176, '30', 42, 900, '#fff', shadow=True), text(366, 176, 'AMMO', 22, 800, '#9A9AA0')]
    # objective
    p += [panel(650, 26, 620, 104, 'url(#g_panel)', 18), f'<circle cx="710" cy="78" r="36" fill="{DARAH}" stroke="{INK}" stroke-width="5"/>', img('w_skull', 692, 60, w=36, h=36),
          text(760, 70, 'KILL 20 ZOMBIE', 34, 900, '#fff', shadow=True), text(1244, 74, '0/20', 46, 900, GOLD, 'end', shadow=True),
          poly([(760, 90), (1150, 90), (1142, 112), (752, 112)], '#101012', INK, 3)]
    # timer
    p += [poly(cham(886, 140, 170, 60, 12, 'tr-bl'), 'url(#g_panel)', INK, 4), icon_svg('clock', 868, 132, 76), text(1030, 184, '90', 40, 900, '#fff', 'end', shadow=True)]
    # pause
    p.append(btn(1790, 34, 92, 92, None, 'red', lip=8, c=16, icon='pause', isz=48))
    return '<g id="hud">' + ''.join(p) + '</g>'

def hint_bar():
    p = [poly(cham(690, 996, 580, 64, 14, 'tr-bl'), '#000', extra='opacity="0.55"'), ''.join(keycap(704 + i * 52, 1004, 46, k, 'bone', 24, 40) for i, k in enumerate('WASD')),
         text(920, 1036, 'MOVE', 24, 900, '#fff'), btn(1010, 1004, 128, 40, 'CLICK', 'red', 20, lip=4, c=8), text(1152, 1036, 'SHOOT', 24, 900, '#fff')]
    return ''.join(p)

def scene(bg='bg_game'):
    b = [img(bg, 0, 0, W, H), f'<ellipse cx="520" cy="892" rx="170" ry="20" fill="#000" opacity="0.5"/>', img('hero_run', 334, 648, w=372, flip=True), hud(),
         btn(46, 912, 128, 128, None, 'dark', lip=9, c=20, icon='medkit', isz=76),
         f'<circle cx="168" cy="920" r="24" fill="{DARAH}" stroke="{INK}" stroke-width="4"/>' + text(168, 930, '2', 28, 900, '#fff', 'middle'), hint_bar()]
    return ''.join(b)

def layer_gameplay():
    page('gameplay', scene(), bg='', hdr=False, ftr=False)

def modal(file, kind):
    cfg = {'win': ('VICTORY', ('g_green', '#173B00', 'g_gold'), 'trophy', GOLD), 'lose': ('DEFEAT', ('g_red', '#3D0000', 'g_red'), None, '#fff'),
           'pause': ('GAME PAUSED', ('g_dark', '#0B0B0D', 'g_yellow'), 'pause', HAZARD)}[kind]
    title, (bg_g, _, badge_g), badge_icon, tcol = cfg
    x, y, w, h = 600, 200, 720, 760
    b = [scene(), rect(0, 0, W, H, '#000', extra='opacity="0.62"'), rect(0, 0, W, H, 'url(#vig)'),
         poly(cham(x + 14, y + 14, w, h, 28, 'all'), '#000', extra='opacity="0.6"'), poly(cham(x, y, w, h, 28, 'all'), 'url(#g_panel)', INK, 6),
         poly([(x + 28, y), (x + w - 28, y), (x + w, y + 28), (x + w, y + 104), (x, y + 178), (x, y + 28)], f'url(#{bg_g})', INK, 6),
         poly([(x + 40, y + 10), (x + w - 40, y + 10), (x + w - 10, y + 34), (x + w - 10, y + 60), (x + 10, y + 120), (x + 10, y + 36)], '#fff', extra='opacity="0.12"')]
    for i in range(5):  # garis diagonal dekor di banner
        o = i * 70
        b.append(f'<line x1="{x+60+o}" y1="{y+150-o*0.12}" x2="{x+110+o}" y2="{y+10}" stroke="#fff" stroke-width="8" opacity="0.1"/>')
    cx = x + w / 2
    b += [f'<circle cx="{cx}" cy="{y+12}" r="98" fill="url(#{"glowy" if kind=="win" else "glow"})"/>', f'<circle cx="{cx+5}" cy="{y+18}" r="76" fill="#000" opacity="0.6"/>',
          f'<circle cx="{cx}" cy="{y+12}" r="76" fill="url(#{badge_g})" stroke="{INK}" stroke-width="7"/>', f'<circle cx="{cx}" cy="{y+12}" r="62" fill="none" stroke="#fff" stroke-width="3" opacity="0.35"/>']
    b.append(icon_svg(badge_icon, cx - 40, y - 28, 80) if badge_icon else img('w_skull', cx - 38, y - 26, w=76, h=76))
    b.append(text(cx, y + 252, title, 84, 900, tcol, 'middle', shadow=True))
    def chip_obj(cy, done, prog):
        p = [poly(cham(cx - 250, cy, 500, 62, 12, 'tr-bl'), '#101012', INK, 4), text(cx - 226, cy + 41, 'KILL 20 ZOMBIE', 26, 900, '#fff'),
             text(cx + 226, cy + 41, '20/20' if done else '0/20', 30, 900, TOXIC if done else DARAH, 'end', shadow=True)]
        return ''.join(p)
    by = y + 480  # posisi tombol
    if kind == 'win':
        b += [chip_obj(y + 290, True, 1), poly(cham(cx - 250, y + 366, 500, 100, 14, 'tl-br'), '#0E0E10', INK, 4), f'<circle cx="{cx-120}" cy="{y+416}" r="60" fill="url(#glowy)" opacity="0.5"/>',
              IA.money(cx - 210, y + 372, 150), text(cx + 30, y + 438, '+100', 76, 900, GOLD, 'start', shadow=True)]
        btns = [('HOME', 'home', 'dark', 112), ('RETRY', 'retry', 'dark', 112), ('NEXT', 'next', 'green', 142)]
    elif kind == 'lose':
        b += [text(cx, y + 336, 'TRY AGAIN!', 52, 900, '#fff', 'middle', shadow=True), chip_obj(y + 366, False, 0),
              poly([(cx - 250, y + 444), (cx + 250, y + 444), (cx + 242, y + 464), (cx - 258, y + 464)], '#101012', INK, 3)]
        btns = [('HOME', 'home', 'dark', 112), ('RETRY', 'retry', 'red', 142)]
    else:
        b += [text(cx, y + 316, 'Take a breather, survivor.', 28, 600, '#C9C3B5', 'middle')]
        for i, (lb, ic, on) in enumerate([('SOUND', 'sound', False), ('MUSIC', 'music', True)]):
            qx = x + 70 + i * 310
            b += [f'<g transform="translate({qx},{y+348}) scale(0.9)">{set_icon(ic, 0, 0, on)}</g>', text(qx + 70, y + 392, lb, 22, 900, '#fff'),
                  f'<g transform="translate({qx+60},{y+400}) scale(0.62)">{switch(0, 0, on)}</g>']
        btns = [('HOME', 'home', 'dark', 112), ('RESTART', 'retry', 'dark', 112), ('RESUME', 'play', 'green', 142)]
    gap = 40; total = sum(bw for *_, bw in btns) + gap * (len(btns) - 1); bx = cx - total / 2
    for lb, ic, var, bw in btns:
        top = y + h - 56 - bw - 8 - 34
        b.append(btn(bx, top, bw, bw, None, var, lip=9, c=20, icon=ic, isz=bw * 0.5))
        b.append(text(bx + bw / 2, top + bw + 38, lb, 22, 900, '#fff', 'middle', shadow=True))
        bx += bw + gap
    page(file, ''.join(b), bg='', hdr=False, ftr=False)

if __name__ == '__main__':
    layer_main_menu(); layer_gameplay()
    modal('win_condition', 'win'); modal('LOSE_CONDITION', 'lose'); modal('pause_condition', 'pause')
    layer_how(); layer_about(); layer_settings(); layer_heroes(); layer_guns()
    print('selesai ->', sorted(os.listdir(OUT)))
