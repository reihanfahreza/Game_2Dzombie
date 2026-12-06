# -*- coding: utf-8 -*-
"""
OUTBREAK UI v4 - layar SHOP dan DAILY (login reward) + komponennya.
Memakai komponen dari build2.py / build3.py. Jalankan: python3 build4.py -> out4/*.svg
Isi item/harga/hadiah adalah CONTOH (placeholder), ganti di bagian DATA.
"""
import os, math
import build2 as B
import build3 as B3
import items_art as IA
from build2 import (btn, panel, head, poly, cham, rect, text, img, size, icon_svg, INK, BONE, DARAH, HAZARD, TOXIC, GOLD, MARUN, W, H)

B.OUT = 'out4'; os.makedirs(B.OUT, exist_ok=True)
CASH = 100   # saldo contoh (sama dengan counter di header)

# ===================== ART ITEM (vektor, kotak 48x48) =====================
S = f'stroke="{INK}" stroke-width="3" stroke-linejoin="round"'
def glyph_shield():
    return (f'<path d="M24 3 L41 9 V24 C41 34 34 41 24 46 C14 41 7 34 7 24 V9 Z" fill="#6FC6FF" {S}/>'
            f'<path d="M24 3 L41 9 V24 C41 34 34 41 24 46 Z" fill="#3E9AD6"/><path d="M24 3 L41 9 V24 C41 34 34 41 24 46 C14 41 7 34 7 24 V9 Z" fill="none" {S}/>'
            + B.poly(B.star(24, 24, 9, 4, 5), '#fff', INK, 2))
def glyph_revive():
    return (f'<path d="M24 42 C6 28 4 14 14 9 C19 6.5 23 9 24 13 C25 9 29 6.5 34 9 C44 14 42 28 24 42Z" fill="#E53935" {S}/>'
            f'<rect x="21" y="17" width="6" height="16" fill="#fff"/><rect x="16" y="22" width="16" height="6" fill="#fff"/>')
def glyph_ammo():
    st = f'fill="{HAZARD}" {S}'
    return ''.join(f'<g transform="translate({dx},4) scale(0.52)"><path d="{B.BULLET}" {st}/></g>' for dx in (2, 16, 30)) + f'<rect x="3" y="30" width="42" height="8" {st}/>'
def glyph_chest():
    return (f'<path d="M5 22 C5 10 14 6 24 6 C34 6 43 10 43 22 Z" fill="#B5651D" {S}/><rect x="5" y="22" width="38" height="20" fill="#8B4A2B" {S}/>'
            f'<rect x="20" y="6" width="8" height="36" fill="{GOLD}" {S}/><rect x="5" y="22" width="38" height="5" fill="{GOLD}" {S}/>'
            f'<circle cx="24" cy="30" r="4.5" fill="#fff" {S}/>')

def vec(g, cx, cy, s):
    return f'<g transform="translate({cx - 24 * s:.1f},{cy - 24 * s:.1f}) scale({s})">{g()}</g>'
def art_money(cx, cy): return IA.money(cx - 80, cy - 55, 160)
def pile_art(piece, n):
    """Tumpukan n benda (lihat items_art.py): medkit x1/x3/x5, ammo box x1/x4."""
    return lambda cx, cy: IA.pile(piece, n, cx, cy - 4)
ART = {'medkit1': pile_art(IA.medkit, 1), 'medkit3': pile_art(IA.medkit, 3), 'medkit5': pile_art(IA.medkit, 5),
       'ammo1': pile_art(IA.ammo_box, 1), 'ammo3': pile_art(IA.ammo_box, 3), 'ammo4': pile_art(IA.ammo_box, 4),
       'shield': lambda cx, cy: vec(glyph_shield, cx, cy, 2.5), 'revive': pile_art(IA.revive, 1),
       'chest': lambda cx, cy: vec(glyph_chest, cx, cy, 2.9), 'money': pile_art(IA.cash, 1), 'money2': pile_art(IA.cash, 2), 'money3': pile_art(IA.cash, 3), 'ammo': pile_art(IA.ammo_box, 1)}

# ===================== SHOP =====================
ITEMS = [  # (nama, sub, harga, art, tag)  <- mengikuti isi Shop di Unity lu, ubah kalau ada perubahan
    ('MEDKIT', 'x1  ·  +50 HP', 60, 'medkit1', None), ('MEDKIT PACK', 'x3  ·  +50 HP each', 140, 'medkit3', 'SAVE 20%'),
    ('MEDKIT PACK', 'x5  ·  +50 HP each', 220, 'medkit5', 'BEST VALUE'), ('AMMO BOX', '+30 AMMO', 40, 'ammo1', None),
    ('AMMO PACK', '+120 AMMO', 120, 'ammo4', 'SAVE 25%'), ('REVIVE', '1 EXTRA LIFE  ·  MAX 1/GAME', 350, 'revive', 'MAX 1/GAME')]

def price_btn(x, y, w, h, price, afford):
    """Tombol harga: ikon uang + angka. Hijau kalau cukup, gelap + angka merah kalau saldo kurang."""
    var = 'green' if afford else 'dark'
    return (btn(x, y, w, h, None, var, lip=7, c=12) + IA.money(x + w / 2 - 78, y + h / 2 - 22, 66) +
            text(x + w / 2 + 12, y + h / 2 + 13, str(price), 38, 900, '#fff' if afford else '#FF6A6A', 'start', shadow=True))

def shop_card(x, y, w, h, name, sub, price, art, tag=None, selected=False):
    afford = price <= CASH
    p = [panel(x, y, w, h, 'url(#g_panel)', 20)]
    if selected:
        p.append(poly(cham(x, y, w, h, 20), 'none', HAZARD, 7))
    p += [f'<circle cx="{x+w/2}" cy="{y+98}" r="104" fill="url(#{"glowy" if selected else "glow"})" opacity="0.85"/>', ART[art](x + w / 2, y + 98),
          text(x + w / 2, y + 196, name, 30, 900, '#fff', 'middle', shadow=True), text(x + w / 2, y + 222, sub, 20, 700, '#9A9AA0', 'middle')]
    if not afford: p.append(text(x + w / 2, y + 244, 'NOT ENOUGH CASH', 16, 900, '#FF6A6A', 'middle'))
    p.append(price_btn(x + 30, y + h - 66, w - 60, 52, price, afford))
    if tag: p.append(btn(x + 20, y - 20, 170 if len(tag) > 9 else 140, 40, tag, 'red' if tag in ('BEST VALUE', 'MAX 1/GAME') else 'yellow', 20, lip=4, c=8))
    return '<g>' + ''.join(p) + '</g>'

def stepper(x, y, val=1):
    return (btn(x, y, 60, 60, '−', 'dark', 44, lip=6, c=10) + poly(cham(x + 68, y, 90, 60, 10, 'tr-bl'), '#101012', INK, 4) + text(x + 113, y + 44, str(val), 38, 900, '#fff', 'middle') +
            btn(x + 166, y, 60, 60, '+', 'green', 44, lip=6, c=10))

def shop_detail(x, y, w, h, name='MEDKIT', owned=2, price=60):
    p = [panel(x, y, w, h, 'url(#g_panel)', 20), head(x, y, w, name, 62, 20, 36), f'<circle cx="{x+w/2}" cy="{y+190}" r="150" fill="url(#glowy)" opacity="0.7"/>', IA.pile(IA.medkit, 1, x + w / 2, y + 190, 210),
         text(x + w / 2, y + 340, 'Restores 50 HP instantly.', 26, 700, '#DAD5CA', 'middle'), text(x + w / 2, y + 374, 'Use it during a mission (H / E).', 26, 700, '#DAD5CA', 'middle'),
         B3.info_row(x + 30, y + 400, w - 60, 'EFFECT', '+50 HP', '#fff', stat_hp(x + 36, y + 406)), B3.info_row(x + 30, y + 464, w - 60, 'OWNED', f'x{owned}', GOLD, None),
         text(x + 34, y + 556, 'QUANTITY', 24, 900, '#9A9AA0'), stepper(x + w - 260, y + 520, 1),
         btn(x + 30, y + h - 96, w - 60, 78, None, 'green', lip=9, c=16), IA.money(x + w / 2 - 150, y + h - 80, 84),
         text(x + w / 2 - 50, y + h - 40, 'BUY', 40, 900, '#fff', 'start', shadow=True), text(x + w / 2 + 60, y + h - 40, str(price), 40, 900, GOLD, 'start', shadow=True)]
    return '<g>' + ''.join(p) + '</g>'

def stat_hp(x, y):
    return f'<g transform="translate({x},{y}) scale(0.6)">' + poly(cham(0, 0, 64, 64, 10), 'url(#g_dark)', INK, 4) + f'<g transform="translate(8,8)"><path d="M24 42 C6 28 4 14 14 9 C19 6.5 23 9 24 13 C25 9 29 6.5 34 9 C44 14 42 28 24 42Z" fill="#E53935" {S}/></g></g>'

def layer_shop():
    b = [B.tabs(['SHOP'], 0), text(520, 196, 'Buy supplies for your missions', 26, 700, '#B5B0A6')]
    cw, ch, gap = 390, 316, 34
    for i, (name, sub, price, art, tag) in enumerate(ITEMS):
        b.append(shop_card(40 + (i % 3) * (cw + gap), 270 + (i // 3) * (ch + 40), cw, ch, name, sub, price, art, tag, selected=(i == 0)))
    b.append(shop_detail(1330, 250, 550, 690))
    B.page('shop', ''.join(b))

# ===================== DAILY =====================
DAYS = [  # (hari, label jumlah, sub, art)  <- DATA CONTOH
    (1, '+50', 'CASH', 'money'), (2, '+100', 'CASH', 'money'), (3, 'x1', 'MEDKIT', 'medkit1'), (4, '+150', 'CASH', 'money2'),
    (5, 'x30', 'AMMO', 'ammo'), (6, 'x2', 'MEDKIT', 'medkit3'), (7, 'MYSTERY', 'BONUS CHEST', 'chest')]
TODAY = 3

def day_card(x, y, w, h, day, amount, sub, art, state):
    """state: claimed | today | upcoming  (hari ke-7 otomatis bergaya bonus emas)."""
    bonus = day == 7
    p = [panel(x, y, w, h, 'url(#g_panel)', 18)]
    hg = 'g_dark' if state == 'claimed' else ('g_gold' if bonus else ('g_yellow' if state == 'today' else 'g_red'))
    fg = INK if (bonus or state == 'today') else '#fff'
    p += [poly(cham(x, y, w, 56, 18, 'tl'), f'url(#{hg})', INK, 5), text(x + w / 2, y + 40, f'DAY {day}', 32, 900, fg, 'middle', shadow=(fg == '#fff'))]
    cx, cy = x + w / 2, y + 168
    if state == 'today': p.append(f'<circle cx="{cx}" cy="{cy}" r="110" fill="url(#glowy)"/>')
    elif bonus: p.append(f'<circle cx="{cx}" cy="{cy}" r="100" fill="url(#glowy)" opacity="0.55"/>')
    else: p.append(f'<circle cx="{cx}" cy="{cy}" r="90" fill="url(#glow)" opacity="0.6"/>')
    p += [ART[art](cx, cy), text(cx, y + h - 52, amount, 36 if len(amount) < 8 else 28, 900, GOLD if state != 'claimed' else '#8C8C90', 'middle', shadow=True),
          text(cx, y + h - 22, sub, 18, 800, '#9A9AA0', 'middle')]
    if state == 'claimed':
        p += [poly([(x + 2, y + 58), (x + w - 2, y + 58), (x + w - 2, y + h - 18), (x + w - 18, y + h - 2), (x + 2, y + h - 2)], '#000', extra='opacity="0.55"'),
              f'<circle cx="{cx}" cy="{cy}" r="38" fill="{TOXIC}" stroke="{INK}" stroke-width="5"/>',
              f'<polyline points="{cx-18},{cy} {cx-5},{cy+14} {cx+20},{cy-14}" fill="none" stroke="#fff" stroke-width="9" stroke-linecap="round" stroke-linejoin="round"/>']
    if state == 'today':
        p += [poly(cham(x, y, w, h, 18), 'none', HAZARD, 8), btn(cx - 56, y - 36, 112, 38, 'TODAY', 'yellow', 22, lip=4, c=8)]
    elif bonus:
        p += [poly(cham(x, y, w, h, 18), 'none', GOLD, 5), btn(cx - 62, y - 36, 124, 38, 'BONUS', 'red', 22, lip=4, c=8)]
    return '<g>' + ''.join(p) + '</g>'

def streak_banner(x, y, w, h, streak=3):
    p = [panel(x, y, w, h, 'url(#g_panel)', 20), '<circle cx="%d" cy="%d" r="70" fill="url(#glowy)" opacity="0.7"/>' % (x + 90, y + h / 2), icon_svg('gift', x + 40, y + h / 2 - 50, 100),
         text(x + 170, y + 50, 'LOGIN STREAK', 22, 900, '#9A9AA0'), text(x + 170, y + 104, f'DAY {streak}', 58, 900, GOLD, 'start', shadow=True),
         text(x + 560, y + 48, f'STREAK  {streak} / 7', 22, 900, '#9A9AA0'), B.seg_bar(x + 560, y + 62, 520, 36, streak, 7, HAZARD, n=7, gap=8)]
    return '<g>' + ''.join(p) + '</g>'

def countdown_pill(x, y, time='12:34:56'):
    return (poly(cham(x, y, 430, 70, 14, 'tr-bl'), '#101012', INK, 4) + icon_svg('clock', x + 14, y + 8, 54) + text(x + 82, y + 30, 'NEXT REWARD IN', 17, 900, '#9A9AA0') +
            text(x + 82, y + 60, time, 36, 900, '#fff', 'start', shadow=True))

def layer_daily():
    b = [B.tabs(['DAILY REWARD'], 0), text(570, 196, 'Log in every day for bigger rewards', 26, 700, '#B5B0A6')]
    b.append(streak_banner(40, 250, 1840, 130, TODAY))
    b.append(countdown_pill(1410, 280))
    cw = 245; gap = (1840 - 7 * cw) / 6
    for i, (d, amt, sub, art) in enumerate(DAYS):
        st = 'claimed' if d < TODAY else ('today' if d == TODAY else 'upcoming')
        b.append(day_card(40 + i * (cw + gap), 430, cw, 340, d, amt, sub, art, st))
    b += [btn(700, 810, 520, 92, f'CLAIM DAY {TODAY}', 'green', 42, lip=9, c=18), text(960, 946, 'Come back tomorrow for Day 4', 22, 700, '#9A9AA0', 'middle')]
    B.page('daily', ''.join(b))

# ===================== REGISTRASI KOMPONEN (dipanggil build_kit.py) =====================
def register(comp):
    # --- shop ---
    cw, ch = 390, 316
    cw, ch = 390, 316
    comp('shop', 'shop_card_normal', shop_card(30, 36, cw, ch, 'AMMO BOX', '+30 AMMO', 40, 'ammo1'), cw + 60, ch + 70)
    comp('shop', 'shop_card_selected', shop_card(30, 36, cw, ch, 'MEDKIT', 'x1  ·  +50 HP', 60, 'medkit1', None, True), cw + 60, ch + 70)
    comp('shop', 'shop_card_not_enough_cash', shop_card(30, 36, cw, ch, 'REVIVE', '1 EXTRA LIFE  ·  MAX 1/GAME', 350, 'revive', 'MAX 1/GAME'), cw + 60, ch + 70)
    comp('shop', 'shop_card_tag_bestvalue', shop_card(30, 36, cw, ch, 'MEDKIT PACK', 'x5  ·  +50 HP each', 220, 'medkit5', 'BEST VALUE'), cw + 60, ch + 70)
    comp('shop', 'shop_detail_panel', shop_detail(20, 20, 550, 690), 590, 730)
    comp('shop', 'shop_stepper_quantity', stepper(4, 4, 1), 234, 72)
    comp('shop', 'shop_price_button_ok', price_btn(4, 4, 330, 56, 60, True), 342, 74); comp('shop', 'shop_price_button_broke', price_btn(4, 4, 330, 56, 220, False), 342, 74)
    # art item: benda tunggal (96 px, tanpa bayangan) dan tumpukan untuk paket
    comp('shop', 'artitem_medkit_single', IA.medkit(), 96, 96)
    comp('shop', 'artitem_ammobox_single', IA.ammo_box(), 96, 96)
    comp('shop', 'artitem_cash_single', IA.cash(), 96, 96); comp('shop', 'artitem_revive_single', IA.revive(), 96, 96)
    for nm, a in [('cash_x1', 'money'), ('cash_x2', 'money2'), ('cash_x3', 'money3'), ('medkit_x1', 'medkit1'), ('medkit_x3', 'medkit3'), ('medkit_x5', 'medkit5'), ('ammo_x1', 'ammo1'), ('ammo_x4', 'ammo4'), ('revive', 'revive'), ('chest', 'chest')]:
        comp('shop', f'artitem_{nm}', ART[a](130, 100), 260, 200)
    # --- daily ---
    for st in ('claimed', 'today', 'upcoming'):
        comp('daily', f'daycard_{st}', day_card(30, 40, 245, 340, 3 if st != 'upcoming' else 4, 'x1' if st != 'upcoming' else '+150', 'MEDKIT' if st != 'upcoming' else 'CASH', 'medkit1' if st != 'upcoming' else 'money', st), 305, 410)
    comp('daily', 'daycard_bonus_day7', day_card(30, 40, 245, 340, 7, 'MYSTERY', 'BONUS CHEST', 'chest', 'upcoming'), 305, 410)
    comp('daily', 'daily_streak_banner', streak_banner(10, 10, 1840, 130, 3), 1870, 160)
    comp('daily', 'daily_countdown_pill', countdown_pill(4, 4), 440, 82)
    comp('daily', 'daily_claim_button', btn(4, 4, 520, 92, 'CLAIM DAY 3', 'green', 42, lip=9, c=18), 528, 108)

if __name__ == '__main__':
    layer_shop(); layer_daily()
    print('selesai ->', sorted(os.listdir(B.OUT)))
