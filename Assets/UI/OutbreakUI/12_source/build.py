# -*- coding: utf-8 -*-
"""
OUTBREAK - generator 5 layer UI (1920x1080) dalam format SVG.
Jalankan: python3 build.py  -> menulis file .svg ke folder out/
Semua ukuran/warna ada di bagian KONFIG supaya gampang diubah.
"""
import base64, random, math, os
from PIL import Image

W, H = 1920, 1080
OUT = 'out'
os.makedirs(OUT, exist_ok=True)

# ===================== KONFIG: PALET =====================
MARUN = '#700000'   # warna brand (header, tombol)
DARAH = '#B30000'   # merah terang untuk aksen
INK = '#0B0B0B'     # hitam untuk border
ASPAL = '#1D1D20'   # panel gelap
BONE = '#F2EEE6'    # panel terang
HAZARD = '#F2C200'  # kuning peringatan
TOXIC = '#5AA000'   # hijau (sama dengan tombol +)
FONT = "Inter, 'Helvetica Neue', Arial, sans-serif"

# ===================== HELPER DASAR =====================
_img_cache = {}
def b64(name):
    if name not in _img_cache:
        with open(f'assets/{name}.png', 'rb') as f:
            _img_cache[name] = base64.b64encode(f.read()).decode()
    return _img_cache[name]

def size(name):
    return Image.open(f'assets/{name}.png').size

def img(name, x, y, w=None, h=None, flip=False, opacity=1, scale=None):
    ow, oh = size(name)
    if scale:
        w, h = ow * scale, oh * scale
    if w and not h: h = w * oh / ow
    if h and not w: w = h * ow / oh
    if not w: w, h = ow, oh
    op = f' opacity="{opacity}"' if opacity != 1 else ''
    tf = f' transform="translate({x+w:.1f},{y:.1f}) scale(-1,1)"' if flip else f' x="{x:.1f}" y="{y:.1f}"'
    return (f'<image{tf} width="{w:.1f}" height="{h:.1f}"{op} '
            f'href="data:image/png;base64,{b64(name)}"/>')

def esc(s):
    return s.replace('&', '&amp;').replace('<', '&lt;')

def text(x, y, s, sz=32, wt=800, fill=INK, anchor='start', extra=''):
    return (f'<text x="{x}" y="{y}" font-family="{FONT}" font-size="{sz}" font-weight="{wt}" '
            f'fill="{fill}" text-anchor="{anchor}" {extra}>{esc(s)}</text>')

def rect(x, y, w, h, fill, stroke=None, sw=0, rx=0, extra=''):
    st = f' stroke="{stroke}" stroke-width="{sw}"' if stroke else ''
    return f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}" fill="{fill}"{st} {extra}/>'

def card(x, y, w, h, fill=BONE, shadow=MARUN, off=10, sw=5):
    """Kotak bergaya komik: bayangan offset solid + border hitam tebal."""
    return (rect(x + off, y + off, w, h, shadow, INK, 3) +
            rect(x, y, w, h, fill, INK, sw))

def button(x, y, w, h, label, fill=MARUN, fg='#fff', sz=34):
    return (card(x, y, w, h, fill, shadow='#000', off=6, sw=4) +
            rect(x + 4, y + 4, w - 8, 8, '#fff', extra='opacity="0.14"') +
            text(x + w / 2, y + h / 2 + sz * 0.36, label, sz, 900, fg, 'middle'))

# ===================== DEFS & BACKGROUND =====================
def defs():
    return f'''<defs>
  <pattern id="dots" width="16" height="16" patternUnits="userSpaceOnUse">
    <circle cx="8" cy="8" r="2.2" fill="#fff" opacity="0.05"/></pattern>
  <pattern id="hz" width="40" height="40" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
    <rect width="20" height="40" fill="{HAZARD}"/><rect x="20" width="20" height="40" fill="#111"/></pattern>
  <pattern id="hdrlines" width="22" height="22" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
    <rect width="7" height="22" fill="#000" opacity="0.14"/></pattern>
  <linearGradient id="sky" x1="0" y1="0" x2="0" y2="1">
    <stop offset="0" stop-color="#0E0E10"/><stop offset="0.6" stop-color="#1A0B0D"/>
    <stop offset="1" stop-color="#4A0707"/></linearGradient>
  <radialGradient id="vig" cx="0.5" cy="0.5" r="0.75">
    <stop offset="0.55" stop-color="#000" stop-opacity="0"/>
    <stop offset="1" stop-color="#000" stop-opacity="0.65"/></radialGradient>
  <radialGradient id="glow" cx="0.5" cy="0.5" r="0.5">
    <stop offset="0" stop-color="#D01414" stop-opacity="0.75"/>
    <stop offset="0.6" stop-color="#8A0000" stop-opacity="0.28"/>
    <stop offset="1" stop-color="#700000" stop-opacity="0"/></radialGradient>
  <linearGradient id="hdr" x1="0" y1="0" x2="0" y2="1">
    <stop offset="0" stop-color="#8A0000"/><stop offset="1" stop-color="{MARUN}"/></linearGradient>
</defs>'''

def splat(cx, cy, s, seed):
    """Cipratan darah: 1 noda utama + tetesan kecil + beberapa 'drip' ke bawah."""
    r = random.Random(seed)
    g = [f'<circle cx="{cx}" cy="{cy}" r="{44*s:.1f}"/>']
    for _ in range(14):
        a = r.uniform(0, 2 * math.pi); d = r.uniform(55, 130) * s
        g.append(f'<circle cx="{cx+math.cos(a)*d:.1f}" cy="{cy+math.sin(a)*d:.1f}" r="{r.uniform(3,15)*s:.1f}"/>')
    for _ in range(4):
        dx = r.uniform(-30, 30) * s; l = r.uniform(50, 140) * s
        g.append(f'<rect x="{cx+dx-5*s:.1f}" y="{cy}" width="{10*s:.1f}" height="{l:.1f}" rx="{5*s:.1f}"/>')
    return f'<g fill="#8A0000" opacity="0.5">{"".join(g)}</g>'

def background():
    r = random.Random(7)
    parts = [rect(0, 0, W, H, 'url(#sky)')]
    # dua lapis siluet kota: jauh (merah gelap) dan dekat (hitam)
    for col, hmin, hmax, op in (('#2A0A0C', 160, 420, 1), ('#09090B', 70, 280, 1)):
        x = -20
        while x < W:
            bw = r.randint(60, 150); bh = r.randint(hmin, hmax)
            parts.append(rect(x, H - bh, bw, bh, col, extra=f'opacity="{op}"'))
            if col == '#09090B':  # jendela menyala
                for _ in range(r.randint(0, 5)):
                    wx = x + r.randint(8, bw - 18); wy = H - bh + r.randint(10, bh - 20)
                    parts.append(rect(wx, wy, 8, 12, HAZARD, extra=f'opacity="{r.choice([0.25,0.4,0.6])}"'))
            x += bw + r.randint(-10, 10)
    parts.append(rect(0, 0, W, H, 'url(#dots)'))
    parts += [splat(40, 300, 1.1, 1), splat(1880, 330, 0.9, 2), splat(1860, 900, 1.3, 3), splat(70, 880, 0.8, 4)]
    parts.append(rect(0, 0, W, H, 'url(#vig)'))
    return '<g id="background">' + ''.join(parts) + '</g>'

# ===================== KOMPONEN BERSAMA =====================
def header():
    p = [rect(0, 0, W, 125, 'url(#hdr)'), rect(0, 0, W, 125, 'url(#hdrlines)'),
         rect(0, 119, W, 8, INK)]
    # tombol ?
    p += [rect(58, 28, 78, 78, '#000', rx=0), rect(52, 22, 78, 78, HAZARD, INK, 5), rect(56, 26, 70, 9, '#fff', extra='opacity="0.35"'),
          text(91, 82, '?', 56, 900, INK, 'middle')]
    p.append(img('logo_head', 178, 22, w=384))
    # counter uang
    p += [rect(1334, 27, 227, 76, '#000'), rect(1330, 23, 227, 76, BONE, INK, 4),
          text(1530, 80, '100', 46, 900, INK, 'end'),
          rect(1566, 27, 75, 76, '#000'), rect(1562, 23, 75, 76, TOXIC, INK, 4),
          rect(1583, 57, 34, 8, '#fff'), rect(1596, 44, 8, 34, '#fff')]
    p.append(img('ic_money', 1250, 8, w=165))
    p.append(img('gear', 1735, 14, w=99))
    return '<g id="header">' + ''.join(p) + '</g>'

def tabs(labels, active, first_w=296):
    """labels: list teks tab; active: index tab aktif. Sisa strip diisi pita hazard."""
    p = [rect(0, 125, W, 100, '#141416'), rect(0, 125, W, 100, 'url(#dots)')]
    x = 4
    for i, lb in enumerate(labels):
        w = first_w if len(labels) > 1 else 456
        on = i == active
        p.append(rect(x + 5, 136, w, 90, '#000'))
        p.append(rect(x, 131, w, 90, MARUN if on else '#2A2A2D', INK, 4))
        p.append(rect(x + 4, 135, w - 8, 10, '#fff', extra=f'opacity="{0.16 if on else 0.07}"'))
        if on: p.append(rect(x + 4, 209, w - 8, 8, HAZARD))
        p.append(text(x + w / 2, 193, lb, 54, 900, '#fff' if on else '#9A9AA0', 'middle'))
        x += w + 2
    # pita hazard di sisa strip
    p.append(f'<clipPath id="tapeclip"><rect x="{x+10}" y="205" width="{W-x-10}" height="16"/></clipPath>')
    p.append(f'<rect x="{x+10}" y="205" width="{W-x-10}" height="16" fill="url(#hz)" clip-path="url(#tapeclip)"/>')
    p.append(rect(0, 221, W, 6, INK))
    return '<g id="tabs">' + ''.join(p) + '</g>'

def footer():
    p = [rect(0, 960, W, 8, INK),
         button(80, 1003, 205, 52, 'BACK', sz=34),
         text(1840, 1038, 'OUTBREAK  v0.1', 22, 800, '#8C8C90', 'end')]
    return '<g id="footer">' + ''.join(p) + '</g>'

def page(name, body):
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{W}" height="{H}" viewBox="0 0 {W} {H}">'
           f'{defs()}{background()}{body}{header()}{footer()}</svg>')
    with open(f'{OUT}/{name}.svg', 'w', encoding='utf-8') as f:
        f.write(svg)

# ===================== IKON VEKTOR =====================
def star(cx, cy, ro, ri, n):
    pts = []
    for i in range(n * 2):
        a = math.pi * i / n - math.pi / 2; r = ro if i % 2 == 0 else ri
        pts.append(f'{cx+math.cos(a)*r:.1f},{cy+math.sin(a)*r:.1f}')
    return ' '.join(pts)

BULLET = 'M24 3 C31 9 33 16 33 22 L33 40 L15 40 L15 22 C15 16 17 9 24 3Z'

def stat_icon(kind, x, y, color):
    """Ikon 48x48 di dalam chip gelap 64x64 (komik: fill warna + outline hitam)."""
    st = f'fill="{color}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'hp':
        s = f'<path d="M24 42 C6 28 4 14 14 9 C19 6.5 23 9 24 13 C25 9 29 6.5 34 9 C44 14 42 28 24 42Z" {st}/>'
    elif kind == 'atk':
        s = f'<path d="{BULLET}" {st}/><rect x="13" y="40" width="22" height="5" {st}/>'
    elif kind == 'spd':
        s = f'<polygon points="28,2 9,28 21,28 17,46 39,18 27,18" {st}/>'
    elif kind == 'dmg':
        s = f'<polygon points="{star(24,24,22,11,8)}" {st}/>'
    elif kind == 'ammo':
        s = ''.join(f'<g transform="translate({dx},4) scale(0.52)"><path d="{BULLET}" {st}/></g>'
                    for dx in (2, 16, 30)) + f'<rect x="3" y="30" width="42" height="8" {st}/>'
    else:  # frate
        s = ''.join(f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
                    f'<polyline points="{a},8 {a+14},24 {a},40" fill="none" stroke="{color}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>'
                    for a in (6, 22))
    return (f'<g transform="translate({x},{y})">{rect(0,0,64,64,"#2A2A2D",INK,4)}'
            f'<g transform="translate(8,8)">{s}</g></g>')

def seg_bar(x, y, w, h, value, vmax, color, n=20, gap=3):
    """Bar bersegmen. Isi = value/vmax (min 1 segmen). Tiap segmen punya highlight tipis."""
    sw = (w - gap * (n - 1)) / n
    k = max(1, round(value / vmax * n))
    p = [rect(x - 5, y - 5, w + 10, h + 10, INK)]
    for i in range(n):
        sx = x + i * (sw + gap)
        if i < k:
            p.append(rect(f'{sx:.1f}', y, f'{sw:.1f}', h, color) +
                     rect(f'{sx:.1f}', y, f'{sw:.1f}', round(h * 0.32), '#fff', extra='opacity="0.28"'))
        else:
            p.append(rect(f'{sx:.1f}', y, f'{sw:.1f}', h, '#333337'))
    return ''.join(p)

# ===================== LAYER 1: HOW TO PLAY =====================
def keycap(x, y, w, label, fill=BONE, fg=INK, sz=26, h=46):
    return (rect(x, y + 5, w, h, INK, rx=7) + rect(x, y, w, h, fill, INK, 3, rx=7) +
            text(x + w / 2, y + h / 2 + sz * 0.36, label, sz, 900, fg, 'middle'))

def how_card(x, y, title, icon, lines, extra_fn):
    w, h = 567, 274
    p = [card(x, y, w, h), rect(x, y, w, 66, MARUN, INK, 5)]
    p.append(text(x + 30, y + 47, title, 38, 900, '#fff'))
    # tiga garis miring di ujung header
    for i in range(3):
        px = x + w - 80 + i * 22
        p.append(f'<polygon points="{px},{y+10} {px+12},{y+10} {px-8},{y+58} {px-20},{y+58}" fill="{DARAH}"/>')
    cx, cy = x + 114, y + 66 + 104
    p.append(f'<circle cx="{cx}" cy="{cy}" r="86" fill="#1E1E21" stroke="{INK}" stroke-width="5"/>')
    p.append(f'<circle cx="{cx}" cy="{cy}" r="80" fill="url(#glow)"/>')
    iw, ih = size(icon); k = 118 / max(iw, ih)
    p.append(img(icon, cx - iw * k / 2, cy - ih * k / 2, scale=k))
    for i, ln in enumerate(lines):
        p.append(text(x + 212, y + 120 + i * 33, ln, 25, 700, '#161616'))
    p.append(extra_fn(x + 212, y + 212))
    return '<g>' + ''.join(p) + '</g>'

def layer_how():
    body = [tabs(['HOW TO PLAY'], 0)]
    body.append(f'<g transform="rotate(-1 964 275)">{rect(381,252,1166,48,HAZARD,INK,4)}'
                f'{text(964,286,"GOAL: SURVIVE THE HORDE AND CLEAR ALL MISSIONS.",27,900,INK,"middle")}</g>')
    body.append(how_card(381, 330, 'MOVE', 'ic_move', ['Press A to move left', 'and D to move right.'],
                         lambda x, y: keycap(x, y, 52, 'A') + keycap(x + 64, y, 52, 'D')))
    body.append(how_card(980, 330, 'SHOOT', 'ic_shoot', ['Click the left mouse', 'button to shoot the', 'zombies in front of you.'],
                         lambda x, y: keycap(x, y, 170, 'LEFT CLICK', MARUN, '#fff', 23)))
    body.append(how_card(381, 636, 'HEAL', 'ic_medkit', ['Buy medkits in the SHOP.', 'Use them during mission', 'to restore your health.'],
                         lambda x, y: keycap(x, y, 110, 'SHOP', HAZARD, INK, 25)))
    body.append(how_card(980, 636, 'GET PAID', 'ic_money', ['Complete missions to earn', 'money, or top it up with', 'the + button.'],
                         lambda x, y: keycap(x, y, 56, '+', TOXIC, '#fff', 38)))
    page('layer_CARA_BERMAIN', ''.join(body))

# ===================== LAYER 2: ABOUT =====================
def chip(x, y, w, name, role=None):
    h = 62 if role else 50
    p = [rect(x + 4, y + 4, w, h, INK), rect(x, y, w, h, '#fff', INK, 3),
         rect(x, y, 10, h, MARUN)]
    if role:
        p.append(text(x + 26, y + 22, role, 15, 800, DARAH))
        p.append(text(x + 26, y + 49, name, 23, 800, INK))
    else:
        p.append(text(x + 26, y + 34, name, 23, 800, INK))
    return ''.join(p)

def section(x, y, w, title):
    return rect(x, y, w, 44, MARUN, INK, 4) + text(x + 18, y + 32, title, 25, 900, '#fff')

def layer_about():
    b = [tabs(['OPTIONS', 'ABOUT'], 1)]
    # panel kiri (gelap)
    b += [card(40, 262, 810, 680, ASPAL, MARUN, 10, 5),
          text(84, 338, 'ABOUT', 62, 900, '#fff'),
          f'<circle cx="445" cy="450" r="150" fill="url(#glow)"/>',
          img('skull_big', 445 - 216 * 0.72 / 2, 360, scale=0.72),
          img('logo_word', 445 - 378 * 0.85 / 2, 538, scale=0.85),
          rect(445 - 92 + 4, 614 + 4, 184, 46, INK), rect(445 - 92, 614, 184, 46, HAZARD, INK, 3),
          text(445, 648, 'Version 0.1', 28, 900, INK, 'middle')]
    for i, ln in enumerate(['Survive in a city that fell apart.', 'Complete 5 missions, earn money,', 'and upgrade your weapons.']):
        b.append(text(445, 710 + i * 34, ln, 26, 600, '#DAD5CA', 'middle'))
    for i, n in enumerate(['soc_fb', 'soc_dc', 'soc_mail']):
        x = 445 - 50 + (i - 1) * 130
        b += [rect(x + 6, 828 + 6, 100, 96, MARUN, INK, 3), img(n, x, 828, w=100, h=96)]
    # panel kanan (terang) - credits
    b += [card(890, 262, 990, 680), text(940, 338, 'CREDITS', 62, 900, INK),
          section(940, 372, 890, 'GAME DESIGN & PROGRAMMING')]
    names = ['M. Reihan Fahreza', 'M. ARROYAN', 'Bintang Raffi Pasha Islami', 'zahara Febriani Ahmad']
    for i, n in enumerate(names):
        b.append(chip(940 + (i % 2) * 450, 436 + (i // 2) * 62, 430, n))
    b.append(section(940, 580, 890, 'ART & ASSETS'))
    art = [('UI & LAYERS', 'Bintang Raffi Pasha Islami'), ('CHARACTERS', 'M. ARROYAN'), ('ZOMBIES', 'Eby')]
    for i, (rl, n) in enumerate(art):
        b.append(chip(940 + (i % 2) * 450, 640 + (i // 2) * 74, 430, n, rl))
    b.append(section(940, 806, 890, 'ENGINE'))
    b.append(chip(940, 868, 430, 'UNITY 6'))
    page('layer_ABOUT', ''.join(b))

# ===================== LAYER 3: SETTINGS =====================
def toggle(x, y, on):
    """Dua setengah: ON (hijau) | OFF (merah). Sisi aktif berwarna, sisi non-aktif abu."""
    w, h = 220, 60
    g_on = TOXIC if on else '#2A2A2D'; g_off = '#2A2A2D' if on else DARAH
    return (rect(x + 5, y + 5, w, h, INK) + rect(x, y, 110, h, g_on, INK, 4) + rect(x + 110, y, 110, h, g_off, INK, 4) +
            rect(x + 4, y + 4, 102, 8, '#fff', extra='opacity="0.14"') + rect(x + 114, y + 4, 102, 8, '#fff', extra='opacity="0.14"') +
            text(x + 55, y + 42, 'ON', 30, 900, '#fff' if on else '#6E6E74', 'middle') +
            text(x + 165, y + 42, 'OFF', 30, 900, '#6E6E74' if on else '#fff', 'middle'))

def lang_btn(x, y, label):
    w, h = 220, 60
    return (rect(x + 5, y + 5, w, h, INK) + rect(x, y, w, h, '#2A2A2D', INK, 4) +
            f'<polygon points="{x+16},{y+30} {x+32},{y+18} {x+32},{y+42}" fill="{HAZARD}"/>'
            f'<polygon points="{x+204},{y+30} {x+188},{y+18} {x+188},{y+42}" fill="{HAZARD}"/>' +
            text(x + 110, y + 40, label, 26, 900, '#fff', 'middle'))

def set_icon(kind, x, y, on=True):
    c = BONE if on else DARAH
    st = f'fill="{c}" stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
    if kind == 'sound':
        s = (f'<polygon points="6,18 16,18 28,8 28,40 16,30 6,30" {st}/>' +
             (f'<path d="M34 16 Q40 24 34 32" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/>'
              f'<path d="M39 10 Q49 24 39 38" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round"/>' if on else
              f'<path d="M34 16 L46 32 M46 16 L34 32" stroke="{INK}" stroke-width="5" stroke-linecap="round"/>'))
    elif kind == 'music':
        s = f'<ellipse cx="15" cy="36" rx="9" ry="7" {st}/><path d="M23 36 V8 L40 13 V18 L28 15" {st}/>'
    elif kind == 'hd':
        s = rect(3, 9, 42, 30, c, INK, 3, rx=5) + text(24, 31, 'HD', 19, 900, INK, 'middle')
    elif kind == 'vib':
        s = (rect(15, 4, 18, 40, c, INK, 3, rx=4) +
             f'<path d="M8 14 L4 24 L8 34 M40 14 L44 24 L40 34" fill="none" stroke="{INK}" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>')
    else:
        s = (f'<circle cx="24" cy="24" r="19" {st}/><ellipse cx="24" cy="24" rx="8" ry="19" fill="none" stroke="{INK}" stroke-width="3"/>'
             f'<path d="M5 24 H43 M8 14 H40 M8 34 H40" stroke="{INK}" stroke-width="3" fill="none"/>')
    return (f'<g transform="translate({x},{y})">{rect(0,0,64,64,"#2A2A2D",INK,4)}'
            f'<g transform="translate(8,8)">{s}</g></g>')

def layer_settings():
    b = [tabs(['OPTIONS', 'ABOUT'], 0)]
    b += [img('skull_big', 60, 330, scale=1.55, opacity=0.07), img('skull_big', 1500, 330, scale=1.55, opacity=0.07)]
    px, py, pw, ph = 520, 262, 880, 640
    b += [card(px, py, pw, ph), rect(px, py, pw, 84, MARUN, INK, 5), text(px + 40, py + 60, 'SETTINGS', 52, 900, '#fff')]
    for i in range(3):
        qx = px + pw - 110 + i * 26
        b.append(f'<polygon points="{qx},{py+12} {qx+14},{py+12} {qx-10},{py+72} {qx-24},{py+72}" fill="{DARAH}"/>')
    rows = [('SOUND', 'sound', False), ('MUSIC', 'music', True), ('HD GRAPHIC', 'hd', True),
            ('VIBRATION', 'vib', True), ('LANGUAGE', 'lang', None)]
    for i, (lb, ic, on) in enumerate(rows):
        ry = py + 112 + i * 104
        b.append(set_icon(ic, px + 44, ry, on is not False))
        b.append(text(px + 134, ry + 46, lb, 40, 900, INK))
        b.append(toggle(px + pw - 270, ry + 2, on) if on is not None else lang_btn(px + pw - 270, ry + 2, 'ENGLISH'))
        if i < 4:
            b.append(f'<line x1="{px+40}" x2="{px+pw-40}" y1="{ry+84}" y2="{ry+84}" stroke="#B9B2A3" stroke-width="3" stroke-dasharray="10 8"/>')
    page('layer_setting', ''.join(b))

# ===================== LAYER 4 & 5: HEROES / GUNS =====================
def slot(y, kind, name, selected, sprite, sil, locked_label=None, sprite_scale=0.58):
    x, w, h = 1420, 470, 206
    p = [rect(x + 8, y + 8, w, h, MARUN if selected else '#000', INK, 3),
         rect(x, y, w, h, ASPAL, HAZARD if selected else INK, 5 if selected else 4)]
    cx, cy = x + 190, y + h / 2
    if selected:
        p.append(f'<circle cx="{cx}" cy="{cy}" r="120" fill="url(#glow)"/>')
        iw, ih = size(sprite); p.append(img(sprite, cx - iw * sprite_scale / 2, cy - ih * sprite_scale / 2, scale=sprite_scale, flip=(kind == 'hero')))
        # lencana centang
        p.append(f'<circle cx="{x+36}" cy="{y+36}" r="22" fill="{TOXIC}" stroke="{INK}" stroke-width="4"/>'
                 f'<polyline points="{x+26},{y+36} {x+34},{y+45} {x+48},{y+27}" fill="none" stroke="#fff" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>')
    else:
        iw, ih = size(sil); p.append(img(sil, cx - iw * sprite_scale / 2, cy - ih * sprite_scale / 2, scale=sprite_scale, opacity=0.55, flip=(kind == 'hero')))
        # gembok
        lx, ly = cx - 24, cy - 26
        p.append(f'<path d="M{lx+10},{ly+22} V{ly+12} a14,14 0 0 1 28,0 V{ly+22}" fill="none" stroke="#C9C3B5" stroke-width="7"/>'
                 f'{rect(lx, ly+20, 48, 38, "#C9C3B5", INK, 4, rx=5)}<circle cx="{lx+24}" cy="{ly+38}" r="5" fill="{INK}"/>')
    # strip nama vertikal
    sx = x + w - 100
    p.append(rect(sx, y, 100, h, MARUN if selected else '#3A3A3D', INK, 4))
    p.append(f'<g transform="translate({sx+62},{y+h/2}) rotate(-90)">{text(0, 0, name, 44 if len(name) < 8 else 34, 900, "#fff", "middle")}</g>')
    return '<g>' + ''.join(p) + '</g>'

def stats_layer(file, active_tab, kind, name, tag, rows, sprite, sprite_scale, btn_label, slots, hint):
    b = [tabs(['HEROES', 'GUNS'], active_tab)]
    # --- panggung preview ---
    sx, sy, sw, sh = 70, 266, 450, 642
    b += [card(sx, sy, sw, sh, ASPAL, MARUN, 10, 5), rect(sx, sy, sw, sh, 'url(#dots)'),
          f'<circle cx="{sx+sw/2}" cy="{sy+300}" r="250" fill="url(#glow)"/>',
          f'<ellipse cx="{sx+sw/2}" cy="{sy+470}" rx="170" ry="22" fill="#000" opacity="0.55"/>']
    iw, ih = size(sprite)
    b.append(img(sprite, sx + sw / 2 - iw * sprite_scale / 2, sy + 290 - ih * sprite_scale / 2, scale=sprite_scale, flip=(kind == 'hero')))
    b += [rect(sx + 14, sy + 14, 150, 44, HAZARD, INK, 3), text(sx + 89, sy + 46, tag, 24, 900, INK, 'middle'),
          rect(sx, sy + sh - 100, sw, 100, MARUN, INK, 5), text(sx + sw / 2, sy + sh - 30, name, 64, 900, '#fff', 'middle')]
    # --- kartu stats ---
    kx, ky, kw, kh = 580, 266, 770, 470
    b += [card(kx, ky, kw, kh), rect(kx, ky, kw, 62, MARUN, INK, 5), text(kx + 30, ky + 45, 'STATS', 36, 900, '#fff')]
    for i in range(3):
        qx = kx + kw - 80 + i * 22
        b.append(f'<polygon points="{qx},{ky+8} {qx+12},{ky+8} {qx-8},{ky+54} {qx-20},{ky+54}" fill="{DARAH}"/>')
    for i, (lb, ic, val, vmax, col) in enumerate(rows):
        ry = ky + 62 + 34 + i * 124
        b.append(stat_icon(ic, kx + 30, ry, col))
        b.append(text(kx + 112, ry + 46, lb, 38, 900, INK))
        b.append(seg_bar(kx + 290, ry + 12, 330, 40, val, vmax, col))
        b.append(text(kx + kw - 28, ry + 48, str(val), 46, 900, INK, 'end'))
        if i < 2:
            b.append(f'<line x1="{kx+30}" x2="{kx+kw-30}" y1="{ry+90}" y2="{ry+90}" stroke="#B9B2A3" stroke-width="3" stroke-dasharray="10 8"/>')
    # --- tombol + hint ---
    b.append(text(kx, 842, hint, 25, 700, '#A8A8AD'))
    b += [rect(kx + 390 + 8, 778 + 8, 380, 100, INK),
          rect(kx + 390, 778, 380, 100, MARUN, INK, 5), rect(kx + 394, 782, 372, 10, '#fff', extra='opacity="0.14"'),
          f'<circle cx="{kx+390+66}" cy="828" r="24" fill="{TOXIC}" stroke="{INK}" stroke-width="4"/>'
          f'<polyline points="{kx+390+55},{828} {kx+390+63},{838} {kx+390+79},{818}" fill="none" stroke="#fff" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>',
          text(kx + 390 + 232, 846, btn_label, 44, 900, '#fff', 'middle')]
    # --- daftar kanan ---
    b.append(f'<g id="list">{"".join(slots)}</g>')
    page(file, ''.join(b))

def layer_heroes():
    rows = [('HP', 'hp', 100, 200, '#E53935'), ('ATK', 'atk', 40, 100, '#FF8F00'), ('SPD', 'spd', 235, 300, HAZARD)]
    slots = [slot(266, 'hero', 'ALEKK', True, 'hero_run', 'sil_hero'),
             slot(492, 'hero', 'ERIKA', False, None, 'sil_hero'),
             slot(718, 'hero', 'HANK', False, None, 'sil_hero')]
    stats_layer('LAYER_HEROES', 0, 'hero', 'ALEKK', 'HERO 1 / 3', rows, 'hero_run', 1.15, 'SELECTED', slots,
                'Pick another hero from the list.')

def layer_guns():
    rows = [('DMG', 'dmg', 24, 100, '#FF8F00'), ('AMMO', 'ammo', 40, 100, HAZARD), ('F.RATE', 'frate', 250, 500, '#7CB518')]
    slots = [slot(266, 'gun', 'DOPH', True, 'gun_doph', 'sil_gun', sprite_scale=0.62),
             slot(492, 'gun', 'LOCKED', False, None, 'sil_gun', sprite_scale=0.62),
             slot(718, 'gun', 'LOCKED', False, None, 'sil_gun', sprite_scale=0.62)]
    stats_layer('LAYERS_GUN', 1, 'gun', 'DOPH', 'GUN 1 / 5', rows, 'gun_doph', 1.3, 'EQUIPPED', slots,
                'Pick another gun from the list.')

if __name__ == '__main__':
    layer_how(); layer_about(); layer_settings(); layer_heroes(); layer_guns()
    print('selesai ->', os.listdir(OUT))
