# -*- coding: utf-8 -*-
"""
OUTBREAK UI KIT - merapikan semua layar & komponen jadi satu paket siap import ke Figma lalu Unity.
Jalankan: python3 build_kit.py  -> folder OUTBREAK_UI_KIT/
Tiap komponen = 1 file SVG (vektor, untuk Figma) + PNG 1x dan 2x (untuk Unity).
Pola <pattern> (hazard, bintik, garis) diubah jadi gambar tertanam supaya tidak hilang saat di-import ke Figma.
"""
import os, re, io, base64, shutil, math, glob
import numpy as np
import cairosvg
from PIL import Image
import build2 as B
import build3 as B3
import splash_rrby as SP
import build4 as B4
import build5 as B5
import items_art as IA
from build2 import INK, BONE, DARAH, HAZARD, TOXIC, GOLD, MARUN, W, H

KIT = 'OUTBREAK_UI_KIT'
CATS = {'buttons': '04_buttons', 'panels': '05_panels_cards', 'icons': '06_icons_ui', 'hud': '08_hud_gameplay', 'pins': '09_mission_pins', 'shop': '13_shop_komponen', 'daily': '14_daily_komponen', 'states': '15_button_states', 'popups': '16_popups'}
shutil.rmtree(KIT, ignore_errors=True)
for d in ['01_screens/svg', '01_screens/png', '02_background', '03_navbar_garis', '07_stats_bars', '10_game_art_png', '11_pola_tile_png', '12_source', '_SHEETS_import_sekali_klik']:
    os.makedirs(f'{KIT}/{d}', exist_ok=True)
for c in CATS.values():
    for sub in ('svg', 'png', 'png_2x'): os.makedirs(f'{KIT}/{c}/{sub}', exist_ok=True)

# =============== 1. FLATTEN PATTERN -> GAMBAR (Figma tidak mendukung <pattern>) ===============
def diag(w, h, period, width, on, off, ss=4):
    y, x = np.mgrid[0:h * ss, 0:w * ss]
    m = ((x + y) % (period * ss)) < width * ss
    a = np.empty((h * ss, w * ss, 4), np.uint8); a[:] = off; a[m] = on
    return Image.fromarray(a, 'RGBA').resize((w, h), Image.LANCZOS)

def dots(w, h, ss=8):
    t = 16 * ss; y, x = np.mgrid[0:t, 0:t]
    m = ((x - t / 2) ** 2 + (y - t / 2) ** 2) <= (2.2 * ss) ** 2
    tile = np.zeros((t, t, 4), np.uint8); tile[..., :3] = 255; tile[m, 3] = 255
    tile = np.array(Image.fromarray(tile, 'RGBA').resize((16, 16), Image.LANCZOS))
    tile[..., 3] = (tile[..., 3] * 0.05).astype(np.uint8)
    big = np.tile(tile, (h // 16 + 1, w // 16 + 1, 1))[:h, :w]
    return Image.fromarray(big, 'RGBA')

_pc = {}
def pat_png(kind, w, h):
    k = (kind, w, h)
    if k not in _pc:
        im = {'hz': lambda: diag(w, h, 57, 28.5, (242, 194, 0, 255), (17, 17, 17, 255)),
              'hdrlines': lambda: diag(w, h, 34, 11, (0, 0, 0, 36), (0, 0, 0, 0)),
              'dots': lambda: dots(w, h)}[kind]()
        bio = io.BytesIO(); im.save(bio, 'PNG', optimize=True); _pc[k] = base64.b64encode(bio.getvalue()).decode()
    return _pc[k]

RECT = re.compile(r'<rect ([^>]*?)fill="url\(#(hz|dots|hdrlines)\)"([^>]*?)/>')
def flatten(svg):
    def repl(m):
        a = m.group(1) + m.group(3)
        g = lambda k: float(re.search(rf'\b{k}="(-?[\d.]+)"', a).group(1))
        x, y, w, h = g('x'), g('y'), max(1, round(g('width'))), max(1, round(g('height')))
        extra = ''.join(' ' + mm.group(0) for mm in re.finditer(r'(clip-path|opacity)="[^"]*"', a))
        return (f'<image x="{x}" y="{y}" width="{w}" height="{h}" preserveAspectRatio="none"{extra} '
                f'href="data:image/png;base64,{pat_png(m.group(2), w, h)}"/>')
    svg = RECT.sub(repl, svg)
    return re.sub(r'<pattern .*?</pattern>', '', svg, flags=re.S)

def write_svg(path, svg, png_paths=()):
    svg = flatten(svg)
    open(path, 'w', encoding='utf-8').write(svg)
    for p, scale in png_paths:
        cairosvg.svg2png(bytestring=svg.encode(), write_to=p, scale=scale)

# =============== 2. LAYAR PENUH ===============
SCR = f'{KIT}/01_screens'
B.OUT = f'{SCR}/svg'
B3.layer_main_menu(); B3.layer_loading(); B3.layer_topup(); B3.layer_how(); SP.build()
B4.layer_shop(); B4.layer_daily(); B5.scenes()
B.layer_about(); B.layer_settings(); B.layer_heroes(); B.layer_guns(); B.layer_gameplay()
B.modal('win_condition', 'win'); B.modal('LOSE_CONDITION', 'lose'); B.modal('pause_condition', 'pause')
B.page('gameplay_map2', B.scene('bg_game2'), bg='', hdr=False, ftr=False)   # contoh gameplay di map ke-2 (senja)
for f in sorted(glob.glob(f'{SCR}/svg/*.svg')):
    n = os.path.basename(f)[:-4]
    write_svg(f, open(f, encoding='utf-8').read(), [(f'{SCR}/png/{n}.png', 1)])

# =============== 3. KOMPONEN ===============
REG = []
def comp(cat, name, body, w, h, x0=0, y0=0):
    REG.append((cat, name, body, w, h, x0, y0))

def wrap(name, body, w, h, x0, y0):
    return (f'<svg xmlns="http://www.w3.org/2000/svg" width="{w}" height="{h}" viewBox="0 0 {w} {h}">{B.defs()}'
            f'<g id="{name}" transform="translate({-x0},{-y0})">{body}</g></svg>')

# ---- tombol (kosong = tanpa teks, untuk 9-slice di Unity; berlabel = contoh teks bisa diedit) ----
SIZES = {'S': (160, 56), 'M': (260, 66), 'L': (380, 84)}
for var in B.VARIANTS:
    for s, (w, h) in SIZES.items():
        comp('buttons', f'btn_{var}_{s}_blank', B.btn(4, 4, w, h, None, var, lip=8, c=14), w + 8, h + 16)
for lab, var, w, h, sz in [('BACK', 'red', 230, 66, 34), ('PLAY', 'green', 418, 66, 42), ('CLAIM', 'green', 206, 56, 28), ('SELECTED', 'green', 380, 100, 42),
                           ('EQUIPPED', 'green', 380, 100, 42), ('SHOP', 'yellow', 250, 78, 36), ('HEROES', 'red', 318, 66, 38), ('GUNS', 'red', 210, 62, 34),
                           ('Rp 35.000', 'green', 448, 54, 32), ('EASY', 'yellow', 150, 42, 24), ('TIP', 'yellow', 110, 66, 34)]:
    comp('buttons', f'btn_label_{lab.replace(" ", "").replace(".", "")}', B.btn(4, 4, w, h, lab, var, sz, lip=8 if h > 60 else 6, c=14), w + 8, h + 16)
for var, ic, s in [('dark', 'home', 112), ('dark', 'retry', 112), ('red', 'retry', 128), ('green', 'next', 128), ('green', 'play', 128), ('red', 'pause', 92), ('dark', 'medkit', 128)]:
    comp('buttons', f'btnicon_{var}_{ic}_{s}', B.btn(4, 4, s, s, None, var, lip=9, c=20, icon=ic, isz=s * 0.5), s + 8, s + 17)
for var in ('dark', 'red', 'green', 'yellow'):
    comp('buttons', f'btnicon_{var}_blank_112', B.btn(4, 4, 112, 112, None, var, lip=9, c=20), 120, 129)
comp('buttons', 'btn_help_yellow', B.btn(4, 4, 76, 72, '?', 'yellow', 52, lip=7, c=12), 84, 83)
comp('buttons', 'btn_plus_green', B.btn(4, 4, 74, 72, None, 'green', lip=7, c=12) + B.rect(29, 36, 24, 8, '#fff') + B.rect(37, 28, 8, 24, '#fff'), 82, 83)
comp('buttons', 'btn_gear_dark', B.btn(4, 4, 76, 72, None, 'dark', lip=7, c=12) + B.img('gear', 18, 14, w=48), 84, 83)
for lb in ('W', 'A', 'S', 'D'): comp('buttons', f'keycap_{lb}_big', B.btn(4, 4, 104, 100, lb, 'bone', 56, lip=8, c=14), 112, 116)
for lb in ('W', 'A', 'S', 'D'): comp('buttons', f'keycap_{lb}_small', B.keycap(4, 4, 52, lb), 60, 58)
comp('buttons', 'keycap_leftclick', B.btn(4, 4, 170, 46, 'LEFT CLICK', 'red', 22, lip=5, c=8), 178, 59)
comp('buttons', 'switch_ON', B.switch(4, 4, True), 212, 72); comp('buttons', 'switch_OFF', B.switch(4, 4, False), 212, 72)
comp('buttons', 'selector_language', B.lang_selector(4, 4, 'ENGLISH'), 332, 72)

def tab(label, on, w=300):
    x, y = 6, 6
    shape = [(x + 22, y), (x + w, y), (x + w - 22, y + 66), (x, y + 66)]
    p = [B.soft_shadow(shape, dy=4, dx=3, spread=2), B.poly(shape, 'url(#g_red)' if on else 'url(#g_dark)', INK, 5),
         B.poly([(x + 26, y + 6), (x + w - 4, y + 6), (x + w - 10, y + 26), (x + 18, y + 26)], '#fff', extra=f'opacity="{0.18 if on else 0.07}"')]
    if on: p.append(B.poly([(x + 12, y + 54), (x + w - 14, y + 54), (x + w - 18, y + 62), (x + 8, y + 62)], HAZARD))
    if label: p.append(B.text(x + w / 2, y + 48, label, 42, 900, '#fff' if on else '#9A9AA0', 'middle', shadow=on))
    return ''.join(p)
comp('buttons', 'tab_active_blank', tab(None, True), 320, 84); comp('buttons', 'tab_inactive_blank', tab(None, False), 320, 84)
comp('buttons', 'tab_active_HEROES', tab('HEROES', True), 320, 84); comp('buttons', 'tab_inactive_GUNS', tab('GUNS', False), 320, 84)

# ---- panel & kartu ----
for nm, w, h, fill in [('bone_570x274', 570, 274, None), ('bone_880x640', 880, 640, None), ('dark_470x360', 470, 360, 'url(#g_panel)'), ('dark_450x642', 450, 642, 'url(#g_panel)'), ('dark_250x290', 250, 290, 'url(#g_panel)')]:
    comp('panels', f'panel_{nm}_blank', B.panel(6, 6, w, h, fill, 18), w + 24, h + 24)
    comp('panels', f'panel_{nm}_with_head', B.panel(6, 6, w, h, fill, 18) + B.head(6, 6, w, 'TITLE', 62, 18), w + 24, h + 24)
comp('panels', 'head_red_strip_570', B.head(6, 6, 570, 'TITLE', 62, 18), 590, 76)
comp('panels', 'section_strip_890', B.section(6, 6, 890, 'SECTION'), 906, 56)
comp('panels', 'chip_name_430', B.chip(6, 6, 430, 'Nama Pemain'), 450, 76); comp('panels', 'chip_role_430', B.chip(6, 6, 430, 'Nama Pemain', 'ROLE'), 450, 84)
comp('panels', 'inforow_418', B3.info_row(6, 6, 418, 'LABEL', 'VALUE', '#fff', None), 436, 72)
comp('panels', 'goal_banner_hazard', f'<g>{B.rect(6,6,1166,44,"url(#hz)")}{B.rect(6,6,1166,44,"none",INK,4)}{B.poly([(185,10),(993,10),(993,46),(185,46)], HAZARD, INK, 3)}{B.text(589,40,"GOAL TEXT",25,900,INK,"middle")}</g>', 1180, 58)
for tier, (amt, price, tag, bonus) in {1: (100, 'Rp 5.000', None, None), 2: (1000, 'Rp 35.000', 'POPULAR', None), 3: (5000, 'Rp 150.000', 'BEST VALUE', '+20%')}.items():
    comp('panels', f'card_topup_tier{tier}', B3.pack_card(30, 36, 520, 300, amt, price, tag, bonus, tier), 580, 360)
comp('panels', 'card_daily', B.panel(6, 6, 250, 290, 'url(#g_panel)', 18) + B.head(6, 6, 250, 'DAILY', 56, 18, 32) + '<circle cx="131" cy="128" r="86" fill="url(#glowy)" opacity="0.7"/>' + B.icon_svg('gift', 71, 70, 120) + B.btn(28, 218, 206, 56, 'CLAIM', 'green', 28, lip=7, c=12), 276, 316)
comp('panels', 'card_heroes', B.panel(6, 6, 318, 320, 'url(#g_panel)', 18) + B.img('heroes_art', 12, 12, w=306, h=246) + B.btn(6, 260, 318, 66, 'HEROES', 'red', 38, lip=7, c=14), 344, 346)
comp('panels', 'card_guns', B.panel(6, 6, 210, 232, 'url(#g_panel)', 18) + '<circle cx="111" cy="96" r="80" fill="url(#glow)"/>' + B.img('gun_doph', 21, 34, w=180) + B.btn(6, 164, 210, 62, 'GUNS', 'red', 34, lip=7, c=14), 236, 252)
for kind, spr, sil in [('hero', 'hero_run', 'sil_hero'), ('gun', 'gun_doph', 'sil_gun')]:
    for sel in (True, False):
        comp('panels', f'slot_{kind}_{"selected" if sel else "locked"}', B.slot(0, kind, 'NAME' if sel else 'LOCKED', sel, spr, sil), 500, 236, 1414, -8)
comp('panels', 'loading_bar_68', ''.join([B.poly(B.cham(16, 16, 1200, 84, 18, 'tr-bl'), '#000', extra='opacity="0.6"'), B.poly(B.cham(6, 6, 1200, 84, 18, 'tr-bl'), '#101012', INK, 6)] +
     [B.poly([(26 + i * 29 + 7, 22), (26 + i * 29 + 35, 22), (26 + i * 29 + 28, 74), (26 + i * 29, 74)], HAZARD if i == 26 else ('url(#g_red)' if i < 27 else '#2A2A2E')) for i in range(40)]), 1230, 112)
comp('panels', 'money_counter', B.poly(B.cham(10, 12, 360, 70, 16, 'tr-bl'), '#141416', INK, 4) + IA.money(-26, -6, 160) + B.text(344, 64, '100', 46, 900, GOLD, 'end', shadow=True), 420, 100, -40, 0)

# modal: frame kosong (banner diagonal + lencana), tanpa teks & tombol
def modal_frame(kind):
    bg_g, badge_g, icon, glow = {'win': ('g_green', 'g_gold', 'trophy', 'glowy'), 'lose': ('g_red', 'g_red', None, 'glow'), 'pause': ('g_dark', 'g_yellow', 'pause', 'glow')}[kind]
    x, y, w, h = 20, 100, 720, 760; cx = x + w / 2
    p = [B.poly(B.cham(x + 14, y + 14, w, h, 28, 'all'), '#000', extra='opacity="0.6"'), B.poly(B.cham(x, y, w, h, 28, 'all'), 'url(#g_panel)', INK, 6),
         B.poly([(x + 28, y), (x + w - 28, y), (x + w, y + 28), (x + w, y + 104), (x, y + 178), (x, y + 28)], f'url(#{bg_g})', INK, 6),
         B.poly([(x + 40, y + 10), (x + w - 40, y + 10), (x + w - 10, y + 34), (x + w - 10, y + 60), (x + 10, y + 120), (x + 10, y + 36)], '#fff', extra='opacity="0.12"'),
         f'<circle cx="{cx}" cy="{y+12}" r="98" fill="url(#{glow})"/>', f'<circle cx="{cx+5}" cy="{y+18}" r="76" fill="#000" opacity="0.6"/>',
         f'<circle cx="{cx}" cy="{y+12}" r="76" fill="url(#{badge_g})" stroke="{INK}" stroke-width="7"/>', f'<circle cx="{cx}" cy="{y+12}" r="62" fill="none" stroke="#fff" stroke-width="3" opacity="0.35"/>']
    p.append(B.icon_svg(icon, cx - 40, y - 28, 80) if icon else B.img('w_skull', cx - 38, y - 26, w=76, h=76))
    return ''.join(p)
for k in ('win', 'lose', 'pause'): comp('panels', f'modal_frame_{k}_blank', modal_frame(k), 780, 890)

# ---- HUD gameplay ----
comp('hud', 'hud_player_panel', B.panel(40, 30, 490, 190, 'url(#g_panel)', 18) + B.poly(B.cham(56, 46, 150, 158, 12), '#101012', INK, 4) + B.img('gun_rifle', 66, 80, w=130) + B.text(192, 196, '30', 36, 900, '#fff', 'end', shadow=True) + B.stat_icon('hp', 224, 56, '#E53935', 60) +
     B.poly([(300, 62), (498, 62), (490, 104), (292, 104)], '#101012', INK, 4) + B.poly([(304, 66), (492, 66), (486, 100), (298, 100)], 'url(#g_red)') + B.text(398, 94, '100', 30, 900, '#fff', 'middle', shadow=True) +
     B.stat_icon('ammo', 224, 130, HAZARD, 60) + B.text(300, 176, '30', 42, 900, '#fff', shadow=True) + B.text(366, 176, 'AMMO', 22, 800, '#9A9AA0'), 520, 215, 30, 20)
comp('hud', 'hud_objective_panel', B.panel(650, 26, 620, 104, 'url(#g_panel)', 18) + f'<circle cx="710" cy="78" r="36" fill="{DARAH}" stroke="{INK}" stroke-width="5"/>' + B.img('w_skull', 692, 60, w=36, h=36) +
     B.text(760, 70, 'KILL 20 ZOMBIE', 34, 900, '#fff', shadow=True) + B.text(1244, 74, '0/20', 46, 900, GOLD, 'end', shadow=True) + B.poly([(760, 90), (1150, 90), (1142, 112), (752, 112)], '#101012', INK, 3), 652, 130, 640, 16)
comp('hud', 'hud_timer_pill', B.poly(B.cham(886, 140, 170, 60, 12, 'tr-bl'), 'url(#g_panel)', INK, 4) + B.icon_svg('clock', 868, 132, 76) + B.text(1030, 184, '90', 40, 900, '#fff', 'end', shadow=True), 220, 84, 860, 126)
comp('hud', 'hud_pause_button', B.btn(4, 4, 92, 92, None, 'red', lip=8, c=16, icon='pause', isz=48), 100, 108)
comp('hud', 'hud_medkit_button', B.btn(4, 4, 128, 128, None, 'dark', lip=9, c=20, icon='medkit', isz=76) + f'<circle cx="126" cy="12" r="24" fill="{DARAH}" stroke="{INK}" stroke-width="4"/>' + B.text(126, 22, '2', 28, 900, '#fff', 'middle'), 160, 166, 0, -16)
comp('hud', 'hud_controls_hint', B.hint_bar(), 600, 80, 680, 990)

# ---- pin misi ----
for n in range(1, 6):
    d, col, dk, ac, ic = B3.DIFF[n]
    comp('pins', f'pin_mission{n}_{d.lower()}', B.mission(160, 140, n, d, ic, col, dk, ac, play=False), 320, 270)
comp('pins', 'pin_mission1_easy_PLAY', B.mission(160, 140, 1, 'EASY', 'w_knife', '#FFCB6B', '#8A5A0A', '#FFDD99', play=True), 320, 300)

# ---- ikon UI (putih bergaris) ----
for ic in ('home', 'retry', 'next', 'play', 'pause', 'clock', 'gift', 'trophy', 'medkit'):
    comp('icons', f'uiicon_{ic}', B.icon_svg(ic, 0, 0, 48), 48, 48)

# ---- state tombol: normal / hover / pressed / disabled (kanvas sama, tinggal ditukar di Unity) ----
STATES = ('normal', 'hover', 'pressed', 'disabled')
for var in B.VARIANTS:
    for sz, (w, h) in SIZES.items():
        for st in STATES:
            comp('states', f'btn_{var}_{sz}_{st}_blank', B.btn(4, 4, w, h, None, var, lip=8, c=14, state=st), w + 8, h + 16)
for var in ('dark', 'red', 'green', 'yellow'):
    for st in STATES:
        comp('states', f'btnicon_{var}_112_{st}_blank', B.btn(4, 4, 112, 112, None, var, lip=9, c=20, state=st), 120, 129)
for st in STATES:
    comp('states', f'btn_label_PLAY_{st}', B.btn(4, 4, 418, 66, 'PLAY', 'green', 42, lip=8, c=14, state=st), 426, 82)

# ---- popup / dialog ----
for kd in B5.KINDS: comp('popups', f'dialog_frame_{kd}_blank', B5.frame(kd), 880, 650, B5.DX - 30, B5.DY - 100)
for nm in B5.DIALOGS: comp('popups', f'dialog_{nm}', B5.dialog(nm), 880, 650, B5.DX - 30, B5.DY - 100)
for lb, var in [('CANCEL', 'dark'), ('BUY', 'green'), ('STAY', 'dark'), ('LEAVE', 'red'), ('TOP UP', 'green'), ('OK', 'green')]:
    comp('popups', f'dialogbtn_{lb.replace(" ", "")}_{var}', B.btn(4, 4, 320, 76, lb, var, 32, lip=8, c=14), 328, 92)

B4.register(comp)   # komponen Shop dan Daily

# tulis semua komponen + sheet per kategori
def sheet(cat, items, path):
    pad, x, y, rowh, maxw = 40, 40, 70, 0, 2000
    parts = []
    for cat_, name, body, w, h, x0, y0 in items:
        cw = max(w, len(name) * 9)   # lebar sel minimal selebar label supaya tidak tumpang tindih
        if x + cw + pad > maxw: x = 40; y += rowh + 60; rowh = 0
        parts.append(f'<text x="{x}" y="{y-12}" font-family="{B.FONT}" font-size="16" font-weight="700" fill="#9A9AA0">{name}</text>'
                     f'<g id="{name}" transform="translate({x - x0},{y - y0})">{body}</g>')
        x += cw + pad; rowh = max(rowh, h)
    total_h = y + rowh + 60
    s = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{maxw}" height="{total_h}" viewBox="0 0 {maxw} {total_h}">{B.defs()}'
         f'<rect id="sheet_bg" width="{maxw}" height="{total_h}" fill="#2A2A2E"/>{"".join(parts)}</svg>')
    write_svg(path, s, [(path.replace('.svg', '.png'), 1)])

for cat, folder in CATS.items():
    items = [r for r in REG if r[0] == cat]
    for _, name, body, w, h, x0, y0 in items:
        write_svg(f'{KIT}/{folder}/svg/{name}.svg', wrap(name, body, w, h, x0, y0),
                  [(f'{KIT}/{folder}/png/{name}.png', 1), (f'{KIT}/{folder}/png_2x/{name}@2x.png', 2)])
    sheet(cat, items, f'{KIT}/_SHEETS_import_sekali_klik/sheet_{folder}.svg')

# =============== 4. SALIN ASET LAIN ===============
def cp(src, dst):
    os.makedirs(dst, exist_ok=True)
    for f in glob.glob(src):
        if os.path.isfile(f): shutil.copy(f, dst)

# background (4 layer + foto)
for f in glob.glob('komponen/bg_*') + glob.glob('assets2/bg_*.jpg'):
    n = os.path.basename(f)
    if f.endswith('.svg'): write_svg(f'{KIT}/02_background/{n}', open(f, encoding='utf-8').read())
    elif not f.endswith('berlapis.png'): shutil.copy(f, f'{KIT}/02_background/{n}')
shutil.copy('komponen/bg_menu_berlapis.png', f'{KIT}/02_background/bg_menu_berlapis.png')
for f in glob.glob('komponen/navbar_*.svg') + glob.glob('komponen/tabs_*.svg'):
    write_svg(f'{KIT}/03_navbar_garis/{os.path.basename(f)}', open(f, encoding='utf-8').read(), [(f'{KIT}/03_navbar_garis/{os.path.basename(f)[:-4]}.png', 1)])
# garis & bintik: SVG yang memakai <pattern> dilewati (PNG saja), sisanya disalin
for f in glob.glob('aset_bintik_garis/*.svg'):
    s = open(f, encoding='utf-8').read()
    if '<pattern' not in s: shutil.copy(f, f'{KIT}/03_navbar_garis/')
for f in glob.glob('aset_bintik_garis/*.png'):
    if 'tile' in f: shutil.copy(f, f'{KIT}/11_pola_tile_png/')
    elif '_preview' not in f: shutil.copy(f, f'{KIT}/03_navbar_garis/')
# bar stats + ikon stat
for sub in ('bar', 'ikon'):
    cp(f'aset_bar_ikon/{sub}/*', f'{KIT}/07_stats_bars/{sub}')
# sprite
cp('assets/*.png', f'{KIT}/10_game_art_png'); cp('assets2/*.png', f'{KIT}/10_game_art_png')
for junk in glob.glob(f'{KIT}/10_game_art_png/_t.png'): os.remove(junk)
# source
cp('*.py', f'{KIT}/12_source'); shutil.copytree('assets', f'{KIT}/12_source/assets'); shutil.copytree('assets2', f'{KIT}/12_source/assets2')
print('komponen:', len(REG), '| layar:', len(os.listdir(f'{KIT}/01_screens/svg')))

# pembersihan akhir: buang definisi <pattern> yang tidak terpakai di semua SVG (Figma tidak membacanya)
for f in glob.glob(f'{KIT}/**/*.svg', recursive=True):
    t = open(f, encoding='utf-8').read()
    t2 = re.sub(r'<pattern .*?</pattern>', '', t, flags=re.S)
    if t2 != t: open(f, 'w', encoding='utf-8').write(t2)
