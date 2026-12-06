# -*- coding: utf-8 -*-
"""
OUTBREAK UI v5 - paket POPUP / DIALOG: konfirmasi beli, konfirmasi keluar, saldo tidak cukup, pembelian berhasil.
Dialog = bingkai (banner diagonal + lencana ikon) + isi + 1-2 tombol. Semua komponen memakai build2/items_art.
Jalankan: python3 build5.py -> out5/*.svg
"""
import os, math
import build2 as B
import items_art as IA
from build2 import (btn, poly, cham, rect, text, img, icon_svg, INK, BONE, DARAH, HAZARD, TOXIC, GOLD, W, H)

B.OUT = 'out5'; os.makedirs(B.OUT, exist_ok=True)
DX, DY, DW, DH = 550, 230, 820, 520        # posisi dan ukuran dialog di layar 1920x1080

# jenis dialog: (gradien banner, gradien lencana, ikon lencana, warna judul)
KINDS = {'info': ('g_dark', 'g_yellow', 'question', '#fff'), 'warning': ('g_yellow', 'g_red', 'exclaim', '#fff'),
         'danger': ('g_red', 'g_red', 'exclaim', '#fff'), 'success': ('g_green', 'g_gold', 'check', '#fff'), 'cash': ('g_yellow', 'g_green', 'cash', '#fff')}  # judul selalu putih: letaknya di badan panel yang gelap

def badge_icon(kind, cx, cy):
    if kind == 'question': return text(cx, cy + 26, '?', 84, 900, INK, 'middle')
    if kind == 'exclaim': return text(cx, cy + 26, '!', 84, 900, '#fff', 'middle', shadow=True)
    if kind == 'check': return f'<polyline points="{cx-30},{cy+2} {cx-10},{cy+24} {cx+32},{cy-22}" fill="none" stroke="{INK}" stroke-width="16" stroke-linecap="round" stroke-linejoin="round"/><polyline points="{cx-30},{cy+2} {cx-10},{cy+24} {cx+32},{cy-22}" fill="none" stroke="#fff" stroke-width="8" stroke-linecap="round" stroke-linejoin="round"/>'
    if kind == 'cash': return IA.money(cx - 46, cy - 32, 92)
    return ''

def frame(kind, x=DX, y=DY, w=DW, h=DH):
    """Bingkai dialog tanpa teks & tombol: panel, banner diagonal berwarna, lencana ikon di atas."""
    bg_g, badge_g, ic, _ = KINDS[kind]
    cx = x + w / 2
    p = [poly(cham(x + 14, y + 14, w, h, 28, 'all'), '#000', extra='opacity="0.6"'), poly(cham(x, y, w, h, 28, 'all'), 'url(#g_panel)', INK, 6),
         poly([(x + 28, y), (x + w - 28, y), (x + w, y + 28), (x + w, y + 84), (x, y + 138), (x, y + 28)], f'url(#{bg_g})', INK, 6),
         poly([(x + 40, y + 10), (x + w - 40, y + 10), (x + w - 10, y + 34), (x + w - 10, y + 56), (x + 10, y + 100), (x + 10, y + 36)], '#fff', extra='opacity="0.14"'),
         f'<circle cx="{cx}" cy="{y+6}" r="86" fill="url(#{"glowy" if kind in ("success", "info") else "glow"})"/>', f'<circle cx="{cx+5}" cy="{y+12}" r="66" fill="#000" opacity="0.6"/>',
         f'<circle cx="{cx}" cy="{y+6}" r="66" fill="url(#{badge_g})" stroke="{INK}" stroke-width="7"/>', f'<circle cx="{cx}" cy="{y+6}" r="53" fill="none" stroke="#fff" stroke-width="3" opacity="0.35"/>',
         badge_icon(ic, cx, y + 6)]
    return ''.join(p)

def title(kind, s, x=DX, y=DY, w=DW):
    return text(x + w / 2, y + 196, s, 54, 900, KINDS[kind][3], 'middle', shadow=(KINDS[kind][3] == '#fff'))

def buttons(specs, x=DX, y=DY, w=DW, h=DH):
    """specs: daftar (label, variant). 1 tombol = lebar 380, 2 tombol = lebar 320 berdampingan."""
    bw = 380 if len(specs) == 1 else 320; bh, gap = 76, 40
    total = len(specs) * bw + (len(specs) - 1) * gap; bx = x + w / 2 - total / 2; by = y + h - 112
    out = ''
    for lb, var in specs:
        out += btn(bx, by, bw, bh, lb, var, 32, lip=8, c=14); bx += bw + gap
    return out

# ---------- isi tiap dialog ----------
def body_buy(x=DX, y=DY, w=DW):
    cx = x + w / 2
    return (IA.pile(IA.medkit, 1, x + 190, y + 302, 130) + text(x + 330, y + 285, 'MEDKIT', 38, 900, '#fff', shadow=True) +
            text(x + 330, y + 316, 'x1  ·  +50 HP', 22, 700, '#9A9AA0') + IA.money(x + 326, y + 330, 66) + text(x + 410, y + 372, '60', 44, 900, GOLD, shadow=True))
def body_quit(x=DX, y=DY, w=DW):
    cx = x + w / 2
    return text(cx, y + 292, 'Leave the mission?', 34, 800, '#fff', 'middle') + text(cx, y + 336, 'Your progress in this mission will be lost.', 26, 600, '#B5B0A6', 'middle')
def body_cash(x=DX, y=DY, w=DW):
    cx = x + w / 2
    return (text(cx, y + 276, 'You need 120 more cash for this item.', 28, 700, '#fff', 'middle') +
            B.seg_bar(x + 160, y + 308, w - 320, 28, 100, 220, GOLD, n=22, gap=4) + text(x + 160, y + 372, 'YOUR CASH  100', 20, 800, '#9A9AA0') + text(x + w - 160, y + 372, 'PRICE  220', 20, 800, '#9A9AA0', 'end'))
def body_ok(x=DX, y=DY, w=DW):
    cx = x + w / 2
    return IA.pile(IA.medkit, 1, x + 215, y + 302, 130) + text(x + 340, y + 292, 'MEDKIT x1', 36, 900, '#fff', shadow=True) + text(x + 340, y + 328, 'was added to your items.', 24, 600, '#B5B0A6')

DIALOGS = {  # nama: (jenis, judul, fungsi isi, tombol)
    'confirm_buy': ('info', 'BUY ITEM?', body_buy, [('CANCEL', 'dark'), ('BUY', 'green')]),
    'confirm_quit': ('warning', 'BACK TO MENU?', body_quit, [('STAY', 'dark'), ('LEAVE', 'red')]),
    'not_enough_cash': ('cash', 'NOT ENOUGH CASH', body_cash, [('CANCEL', 'dark'), ('TOP UP', 'green')]),
    'purchase_success': ('success', 'PURCHASED!', body_ok, [('OK', 'green')]),
}

def dialog(name, x=DX, y=DY):
    kind, ttl, body, btns = DIALOGS[name]
    return frame(kind, x, y) + title(kind, ttl, x, y) + body(x, y) + buttons(btns, x, y)

SCENE_BG = {'confirm_buy': 'scr_shop', 'not_enough_cash': 'scr_shop', 'purchase_success': 'scr_shop', 'confirm_quit': 'scr_gameplay'}
def scenes():
    for n in DIALOGS:
        body = img(SCENE_BG[n], 0, 0, W, H) + rect(0, 0, W, H, '#000', extra='opacity="0.62"') + rect(0, 0, W, H, 'url(#vig)') + dialog(n)
        B.page('popup_' + n, body, bg='', hdr=False, ftr=False)

if __name__ == '__main__':
    scenes(); print('selesai ->', sorted(os.listdir(B.OUT)))
