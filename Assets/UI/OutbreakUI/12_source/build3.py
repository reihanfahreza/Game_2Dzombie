# -*- coding: utf-8 -*-
"""
OUTBREAK UI v3 - 4 layar: main menu (baru), loading screen, top up cash, cara bermain (baru).
Memakai komponen dari build2.py (btn, panel, head, tabs, keycap, icon_svg, dll.)
Jalankan: python3 build3.py -> out3/*.svg
"""
import os, math
import build2 as B
import items_art as IA
from build2 import (btn, panel, head, poly, cham, rect, text, img, size, keycap, icon_svg, stat_icon,
                    INK, BONE, DARAH, HAZARD, TOXIC, GOLD, MARUN, W, H)

B.OUT = 'out3'            # page() menulis ke folder ini
os.makedirs(B.OUT, exist_ok=True)

DIFF = {1: ('EASY', '#FFCB6B', '#8A5A0A', '#FFDD99', 'w_knife'), 2: ('NORMAL', '#A8E634', '#4A7A0A', '#C6F26B', 'w_rifle'),
        3: ('HARD', '#B266F2', '#5A2A8A', '#CD94FF', 'w_katana'), 4: ('EXPERT', '#6FC6FF', '#1F5A8A', '#8FD6FF', 'w_scythe'),
        5: ('NIGHTMARE', '#FF5A5A', '#8A1A1A', '#FF8A8A', 'w_skull')}
POS = {1: (1222, 810), 2: (768, 690), 3: (618, 410), 4: (1107, 395), 5: (1592, 425)}

def info_row(x, y, w, label, value, vcol='#fff', icon=None, vsz=28):
    """Baris info: kotak gelap miring, label abu di kiri, nilai di kanan."""
    p = [poly(cham(x, y, w, 54, 10, 'tr-bl'), '#101012', INK, 4)]
    if icon: p.append(icon)
    p += [text(x + 70, y + 35, label, 16, 800, '#9A9AA0'), text(x + w - 18, y + 37, value, vsz, 900, vcol, 'end', shadow=True)]
    return ''.join(p)

# ===================== 1. MAIN MENU (baru) =====================
def layer_main_menu():
    b = [img('bg_map', 0, 0, W, H), rect(0, 100, W, 260, 'url(#topfade)'), rect(0, 640, W, 440, 'url(#botfade)')]
    route = 'M1222,810 C1040,800 900,760 768,690 C650,630 560,520 618,410 C700,330 900,360 1107,395 C1300,425 1450,470 1592,425'
    b += [f'<path d="{route}" fill="none" stroke="#000" stroke-width="16" stroke-linecap="round" stroke-dasharray="2 24" opacity="0.7"/>',
          f'<path d="{route}" fill="none" stroke="#fff" stroke-width="9" stroke-linecap="round" stroke-dasharray="2 24"/>']
    for n in (5, 4, 3, 2):
        d, col, dk, ac, ic = DIFF[n]; cx, cy = POS[n]
        b.append(B.mission(cx, cy, n, d, ic, col, dk, ac))
    d, col, dk, ac, ic = DIFF[1]
    b.append(B.mission(*POS[1], 1, d, ic, col, dk, ac, play=True))
    # ---- kolom kiri: DAILY + SHOP ----
    b += [panel(40, 150, 250, 290, 'url(#g_panel)', 18), head(40, 150, 250, 'DAILY', 56, 18, 32), '<circle cx="165" cy="272" r="86" fill="url(#glowy)" opacity="0.7"/>',
          icon_svg('gift', 105, 214, 120), btn(62, 362, 206, 56, 'CLAIM', 'green', 28, lip=7, c=12),
          f'<circle cx="276" cy="158" r="20" fill="{DARAH}" stroke="{INK}" stroke-width="4"/>' + text(276, 166, '!', 24, 900, '#fff', 'middle')]
    b += [btn(40, 462, 250, 78, None, 'yellow', lip=8, c=16), icon_svg('medkit', 54, 476, 50), text(168, 516, 'SHOP', 36, 900, INK, 'middle')]
    # ---- panel detail misi terpilih (kiri bawah) ----
    x, y, w, h = 40, 590, 470, 360
    b += [panel(x, y, w, h, 'url(#g_panel)', 18), head(x, y, w, 'MISSION 1', 62, 18, 36),
          btn(x + w - 196, y + 10, 150, 42, 'EASY', 'yellow', 24, lip=4, c=8),
          info_row(x + 26, y + 80, w - 52, 'OBJECTIVE', 'KILL 20 ZOMBIE', '#fff', img('w_skull', x + 36, y + 86, w=42, h=42), 24),
          info_row(x + 26, y + 144, w - 52, 'TIME', '90 SEC', '#fff', icon_svg('clock', x + 34, y + 148, 44)),
          info_row(x + 26, y + 208, w - 52, 'REWARD', '+100', GOLD, IA.money(x + 28, y + 212, 56)),
          btn(x + 26, y + 276, w - 52, 66, 'PLAY', 'green', 42, lip=8, c=16)]
    # ---- kanan bawah: GUNS + HEROES ----
    b += [panel(1330, 790, 210, 232, 'url(#g_panel)', 18), '<circle cx="1435" cy="880" r="80" fill="url(#glow)"/>', img('gun_doph', 1345, 818, w=180), btn(1330, 948, 210, 62, 'GUNS', 'red', 34, lip=7, c=14)]
    b += [panel(1566, 690, 318, 320, 'url(#g_panel)', 18), img('heroes_art', 1572, 696, w=306, h=246), btn(1566, 944, 318, 66, 'HEROES', 'red', 38, lip=7, c=14)]
    B.page('main_menu', ''.join(b), bg='', ftr=False)

# ===================== 2. LOADING SCREEN =====================
def layer_loading(pct=68):
    b = [img('bg_game', 0, 0, W, H), rect(0, 0, W, H, '#000', extra='opacity="0.62"'), rect(0, 0, W, H, 'url(#vig)'),
         B.splat(90, 190, 1.2, 11), B.splat(1840, 250, 1.0, 12), B.splat(1800, 930, 1.3, 13), B.splat(110, 900, 0.9, 14)]
    for yy in (0, 1052):  # pita hazard atas & bawah
        b += [rect(0, yy, W, 28, 'url(#hz)'), rect(0, yy + (28 if yy == 0 else -4), W, 4, INK)]
    # logo
    b += ['<circle cx="960" cy="300" r="320" fill="url(#glow)"/>', img('skull_big', 960 - 216 * 0.95 / 2, 100, scale=0.95),
          img('logo_word', 960 - 378 * 1.5 / 2, 356, scale=1.5),
          text(960, 520, 'Survive in a city that fell apart.', 30, 700, '#DAD5CA', 'middle', shadow=True)]
    # bar loading
    bx, by, bw, bh, n = 360, 700, 1200, 84, 40
    step = (bw - 40) / n; k = round(pct / 100 * n)
    b += [poly(cham(bx + 10, by + 10, bw, bh, 18, 'tr-bl'), '#000', extra='opacity="0.6"'), poly(cham(bx, by, bw, bh, 18, 'tr-bl'), '#101012', INK, 6)]
    for i in range(n):
        sx = bx + 20 + i * step; on = i < k; head_seg = i == k - 1
        col = HAZARD if head_seg else ('url(#g_red)' if on else '#2A2A2E')
        b.append(poly([(sx + 7, by + 16), (sx + step - 1 + 7, by + 16), (sx + step - 1, by + bh - 16), (sx, by + bh - 16)], col))
        if on: b.append(poly([(sx + 7, by + 16), (sx + step - 1 + 7, by + 16), (sx + step - 2 + 7, by + 32), (sx + 3, by + 32)], '#fff', extra='opacity="0.28"'))
    tipx = bx + 20 + k * step
    b += [f'<ellipse cx="{tipx-20}" cy="{by-6}" rx="64" ry="9" fill="#000" opacity="0.5"/>', img('hero_run', tipx - 120, by - 128, w=186, flip=True),
          text(bx, by - 28, 'LOADING', 36, 900, '#fff', shadow=True), text(bx + 190, by - 28, '...', 36, 900, HAZARD, shadow=True),
          text(bx + bw, by - 20, f'{pct}%', 64, 900, GOLD, 'end', shadow=True)]
    # tips
    b += [poly(cham(bx + 8, 858, bw, 110, 16, 'tl-br'), '#000', extra='opacity="0.55"'), poly(cham(bx, 850, bw, 110, 16, 'tl-br'), 'url(#g_panel)', INK, 5),
          btn(bx + 24, 872, 110, 66, 'TIP', 'yellow', 34, lip=6, c=12), icon_svg('medkit', bx + 156, 880, 56),
          text(bx + 236, 898, 'Buy medkits in the SHOP and use them during a mission', 29, 700, '#fff'),
          text(bx + 236, 938, 'to restore your health.', 29, 700, '#fff'),
          text(1880, 1038, 'OUTBREAK  v0.1', 22, 800, '#8C8C90', 'end')]
    B.page('loading_screen', ''.join(b), bg='', hdr=False, ftr=False)

# ===================== 3. TOP UP CASH =====================
PACKS = [(100, 'Rp 5.000', None, None, 1), (500, 'Rp 20.000', None, '+10%', 1), (1000, 'Rp 35.000', 'POPULAR', None, 2),
         (2500, 'Rp 80.000', None, '+15%', 2), (5000, 'Rp 150.000', 'BEST VALUE', '+20%', 3), (10000, 'Rp 280.000', None, '+25%', 3)]

def pack_card(x, y, w, h, amount, price, tag, bonus, tier):
    hot = tag is not None
    p = [panel(x, y, w, h, 'url(#g_panel)', 20, sw=5), f'<circle cx="{x+w/2}" cy="{y+92}" r="110" fill="url(#{"glowy" if hot else "glow"})" opacity="0.8"/>']
    # tumpukan uang: makin besar paket, makin banyak tumpukan
    # tumpukan uang: paket besar = lebih banyak tumpukan (pile dari items_art.py)
    p.append(IA.pile(IA.cash, tier, x + w / 2, y + 84, {1: 120, 2: 170, 3: 190}[tier]))
    p += [text(x + w / 2, y + 188, f'+{amount:,}'.replace(',', '.'), 56, 900, GOLD, 'middle', shadow=True), text(x + w / 2, y + 212, 'CASH', 20, 800, '#9A9AA0', 'middle')]
    if bonus: p.append(btn(x + w - 150, y + 18, 124, 40, f'{bonus} BONUS', 'green', 19, lip=4, c=8))
    if tag: p.append(btn(x + 24, y - 20, 170 if tag == 'BEST VALUE' else 150, 42, tag, 'red' if tag == 'BEST VALUE' else 'yellow', 21, lip=4, c=8))
    p.append(btn(x + 36, y + h - 70, w - 72, 54, price, 'green', 32, lip=6, c=12))
    return '<g>' + ''.join(p) + '</g>'

def layer_topup():
    b = [B.tabs(['TOP UP'], 0)]
    b.append(text(520, 196, 'Choose a cash pack', 26, 700, '#B5B0A6'))
    cw, ch, gap = 520, 300, 44
    x0 = (W - (3 * cw + 2 * gap)) / 2
    for i, (amt, price, tag, bonus, tier) in enumerate(PACKS):
        b.append(pack_card(x0 + (i % 3) * (cw + gap), 268 + (i // 3) * (ch + 28), cw, ch, amt, price, tag, bonus, tier))
    # metode pembayaran
    b.append(text(x0, 936, 'PAY WITH', 20, 900, '#9A9AA0'))
    for m, mx, mw in [('QRIS', 120, 154), ('E-WALLET', 290, 154), ('BANK TRANSFER', 460, 220)]:
        b.append(btn(x0 + mx, 910, mw, 36, m, 'dark', 19, lip=4, c=8))
    B.page('topup_cash', ''.join(b))

# ===================== 4. CARA BERMAIN (baru) =====================
def mouse(cx, cy):
    """Mouse vektor: tombol kiri merah (tekan untuk menembak)."""
    x, y, w, h = cx - 48, cy - 68, 96, 136
    return (f'<rect x="{x+5}" y="{y+6}" width="{w}" height="{h}" rx="46" fill="#000" opacity="0.55"/>'
            f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="46" fill="url(#g_bone)" stroke="{INK}" stroke-width="5"/>'
            f'<path d="M{x+2.5} {y+48} A45.5 45.5 0 0 1 {cx} {y+2.5} V{y+60} H{x+2.5} Z" fill="{DARAH}"/>'
            f'<rect x="{x}" y="{y}" width="{w}" height="{h}" rx="46" fill="none" stroke="{INK}" stroke-width="5"/>'
            f'<path d="M{x+3} {y+60} H{x+w-3} M{cx} {y+3} V{y+60}" stroke="{INK}" stroke-width="4"/>'
            f'<rect x="{cx-6}" y="{y+16}" width="12" height="24" rx="6" fill="#2A2A2D" stroke="{INK}" stroke-width="3"/>')

def wasd_key(x, y, letter, cap):
    """Tombol keyboard besar dengan huruf dan keterangan arah kecil di bawahnya."""
    return btn(x, y, 78, 74, None, 'bone', lip=6, c=12) + text(x + 39, y + 40, letter, 36, 900, INK, 'middle') + text(x + 39, y + 62, cap, 12, 800, '#6A6A70', 'middle')

def vis_move(cx, cy):
    """Kontrol W A S D (naik, kiri, turun, kanan), sesuai versi di Unity."""
    p = [wasd_key(cx - 39, cy - 92, 'W', 'UP'), wasd_key(cx - 125, cy - 10, 'A', 'LEFT'), wasd_key(cx - 39, cy - 10, 'S', 'DOWN'), wasd_key(cx + 47, cy - 10, 'D', 'RIGHT')]
    return ''.join(p)

def vis_shoot(cx, cy):
    return mouse(cx - 64, cy - 6) + img('ic_shoot', cx + 2, cy - 64, w=110) + text(cx - 64, cy + 92, 'LEFT CLICK', 20, 900, '#fff', 'middle')

def vis_heal(cx, cy):
    return IA.pile(IA.medkit, 1, cx, cy - 8, 150) + btn(cx - 52, cy + 62, 104, 40, 'SHOP', 'yellow', 22, lip=5, c=8)

def vis_pay(cx, cy):
    return IA.money(cx - 92, cy - 76, 184) + btn(cx - 29, cy + 62, 58, 44, '+', 'green', 34, lip=5, c=8)

def how_card(x, y, w, h, title, vis, lines):
    p = [panel(x, y, w, h), head(x, y, w, title, 62)]
    bx, by, bw, bh = x + 22, y + 82, 268, h - 82 - 22
    p += [poly(cham(bx, by, bw, bh, 14), 'url(#g_panel)', INK, 4), f'<circle cx="{bx+bw/2}" cy="{by+bh/2}" r="110" fill="url(#glow)"/>', vis(bx + bw / 2, by + bh / 2 - 8)]
    for i, ln in enumerate(lines):
        p.append(text(x + 314, y + 150 + i * 38, ln, 26, 700, '#161616'))
    return '<g>' + ''.join(p) + '</g>'

def layer_how():
    b = [B.tabs(['HOW TO PLAY'], 0)]
    # panel GOAL (kiri)
    gx, gy, gw, gh = 40, 250, 520, 690
    b += [panel(gx, gy, gw, gh, 'url(#g_panel)', 20), head(gx, gy, gw, 'GOAL', 62, 20, 36), rect(gx, gy, gw, gh, 'url(#dots)'),
          '<circle cx="300" cy="500" r="200" fill="url(#glow)"/>', '<ellipse cx="300" cy="690" rx="150" ry="20" fill="#000" opacity="0.55"/>',
          img('hero_run', 300 - 223, 430, w=446, flip=True),
          stat_icon('hp', 80, 330, '#E53935', 56), poly([(150, 338), (480, 338), (472, 376), (142, 376)], '#101012', INK, 4), poly([(154, 342), (476, 342), (470, 372), (148, 372)], 'url(#g_red)'),
          text(315, 369, '100', 26, 900, '#fff', 'middle', shadow=True),
          poly(cham(80, 716, 400, 56, 12, 'tr-bl'), '#101012', INK, 4), text(100, 753, 'KILL 20 ZOMBIE', 26, 900, '#fff'), text(462, 755, '0/20', 30, 900, GOLD, 'end', shadow=True),
          poly(cham(80, 782, 400, 56, 12, 'tr-bl'), '#101012', INK, 4), icon_svg('clock', 90, 786, 46), text(150, 819, 'TIME LIMIT', 22, 900, '#9A9AA0'), text(462, 821, '90 SEC', 30, 900, '#fff', 'end', shadow=True),
          text(300, 880, 'Survive the horde and', 26, 700, '#DAD5CA', 'middle'), text(300, 912, 'clear all missions.', 26, 700, '#DAD5CA', 'middle')]
    # kartu kontrol 2x2 (kanan)
    cw, chh = 620, 325
    b.append(how_card(600, 250, cw, chh, 'MOVE', vis_move, ['Press W, A, S, D', 'to move up, down,', 'left, and right.']))
    b.append(how_card(1260, 250, cw, chh, 'SHOOT', vis_shoot, ['Click the left mouse', 'button to shoot the', 'zombies in front', 'of you.']))
    b.append(how_card(600, 615, cw, chh, 'HEAL', vis_heal, ['Buy medkits in the', 'SHOP. Use them during', 'mission to restore', 'your health.']))
    b.append(how_card(1260, 615, cw, chh, 'GET PAID', vis_pay, ['Complete missions to', 'earn money, or top it', 'up with the + button.']))
    B.page('layer_CARA_BERMAIN', ''.join(b))

if __name__ == '__main__':
    layer_main_menu(); layer_loading(); layer_topup(); layer_how()
    print('selesai ->', sorted(os.listdir(B.OUT)))
