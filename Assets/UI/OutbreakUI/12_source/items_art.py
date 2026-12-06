# -*- coding: utf-8 -*-
"""
Art item OUTBREAK (vektor): MEDKIT dan AMMO BOX + susunan tumpukan (pile) untuk paket di Shop.
Setiap benda digambar di kotak 96x96 (pusat 48,48). Dipakai oleh build2 (ikon), build3 (cara bermain), build4 (shop/daily).
Modul ini tidak mengimpor build2 supaya tidak melingkar; gradien g_red / g_dark berasal dari B.defs().
"""
INK, HAZARD = '#0B0B0B', '#F2C200'

def medkit():
    """Kotak P3K: badan merah, salib putih berkontur, gagang atas, dua kait kuning di samping."""
    return (
        # gagang
        f'<path d="M34 22 V16 Q34 10 40 10 H56 Q62 10 62 16 V22" fill="none" stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
        '<path d="M34 22 V16 Q34 10 40 10 H56 Q62 10 62 16 V22" fill="none" stroke="#7A7A80" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>'
        # badan + bayangan bawah + kilap atas
        f'<rect x="8" y="20" width="80" height="64" rx="12" fill="url(#g_red)" stroke="{INK}" stroke-width="5"/>'
        '<path d="M8 72 H88 V74 Q88 84 78 84 H18 Q8 84 8 74 Z" fill="#000" opacity="0.28"/>'
        '<path d="M16 31 Q16 25 22 25 H74 Q80 25 80 31 V35 H16 Z" fill="#fff" opacity="0.28"/>'
        # kait samping
        f'<rect x="3" y="48" width="11" height="18" rx="3" fill="{HAZARD}" stroke="{INK}" stroke-width="3"/>'
        f'<rect x="82" y="48" width="11" height="18" rx="3" fill="{HAZARD}" stroke="{INK}" stroke-width="3"/>'
        # salib
        f'<polygon points="39,32 57,32 57,45 70,45 70,63 57,63 57,76 39,76 39,63 26,63 26,45 39,45" fill="#fff" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/>')

def ammo_box():
    """Kotak amunisi besi: tutup, gagang, kait kuning, plat label kuning bergambar tiga peluru."""
    bullets = ''.join(f'<path d="M{x+4.5} 58 C{x+6.5} 60 {x+7.5} 62 {x+7.5} 64 V74 H{x+1.5} V64 C{x+1.5} 62 {x+2.5} 60 {x+4.5} 58Z" fill="{INK}"/>' for x in (28, 43, 58))
    return (
        f'<path d="M34 28 V21 Q34 14 41 14 H55 Q62 14 62 21 V28" fill="none" stroke="{INK}" stroke-width="10" stroke-linecap="round" stroke-linejoin="round"/>'
        '<path d="M34 28 V21 Q34 14 41 14 H55 Q62 14 62 21 V28" fill="none" stroke="#9AA0A8" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>'
        f'<rect x="9" y="40" width="78" height="46" rx="7" fill="url(#g_dark)" stroke="{INK}" stroke-width="5"/>'
        '<line x1="16" y1="47" x2="16" y2="80" stroke="#0E0E10" stroke-width="3" opacity="0.8"/><line x1="80" y1="47" x2="80" y2="80" stroke="#0E0E10" stroke-width="3" opacity="0.8"/>'
        f'<rect x="6" y="24" width="84" height="18" rx="6" fill="#6B7078" stroke="{INK}" stroke-width="5"/>'
        '<rect x="12" y="28" width="72" height="5" rx="2.5" fill="#fff" opacity="0.28"/>'
        f'<rect x="39" y="35" width="18" height="15" rx="3" fill="{HAZARD}" stroke="{INK}" stroke-width="3"/><rect x="46" y="40" width="4" height="6" fill="{INK}"/>'
        f'<rect x="20" y="53" width="56" height="26" rx="4" fill="{HAZARD}" stroke="{INK}" stroke-width="3"/>' + bullets)

# susunan tumpukan: (offset_x, offset_y, rotasi) dalam satuan lebar benda; cols = jumlah kolom terlebar
LAYOUT = {
    1: ([(0, 0, 0)], 1),
    2: ([(-0.5, 0, -2), (0.5, 0, 2)], 2),
    3: ([(-0.5, 0.28, -3), (0.5, 0.28, 3), (0, -0.32, 0)], 2),                       # piramida 2 + 1
    4: ([(-0.5, 0.3, -2), (0.5, 0.3, 2), (-0.5, -0.3, 2), (0.5, -0.3, -2)], 2),      # 2 x 2
    5: ([(-1, 0.3, -3), (0, 0.3, 1), (1, 0.3, 3), (-0.5, -0.3, -2), (0.5, -0.3, 2)], 3),  # 3 + 2
}
TARGET_W = {1: 140, 2: 190, 3: 190, 4: 210, 5: 230}   # lebar total tumpukan (px)

def pile(piece, n, cx, cy, width=None, shadow=True):
    """Susun n benda (piece = fungsi medkit/ammo_box) berpusat di (cx, cy). Baris bawah digambar dulu, baris atas menimpa."""
    pos, cols = LAYOUT[n]
    w = width or TARGET_W[n]
    s = w / (96 * cols)
    out = []
    if shadow:
        lowest = max(oy for _, oy, _ in pos)
        out.append(f'<ellipse cx="{cx}" cy="{cy + (lowest + 0.5) * 96 * s - 4:.1f}" rx="{w * 0.52:.1f}" ry="{14 * max(s, 0.6):.1f}" fill="#000" opacity="0.45"/>')
    for ox, oy, rot in sorted(pos, key=lambda p: -p[1]):   # y terbesar (paling bawah) dulu
        tx, ty = cx + ox * 96 * s - 48 * s, cy + oy * 96 * s - 48 * s
        out.append(f'<g transform="translate({tx:.1f},{ty:.1f}) scale({s:.4f}) rotate({rot} 48 48)">{piece()}</g>')
    return ''.join(out)


# ===================== REVIVE (hati bergaya medkit) =====================
def revive():
    """Item REVIVE: hati merah berkilap, salib putih berkontur, petir kuning (kejutan listrik) di kanan bawah."""
    heart = 'M48 88 C10 58 6 28 27 17 C38 11 46 17 48 26 C50 17 58 11 69 17 C90 28 86 58 48 88Z'
    return (f'<path d="{heart}" fill="url(#g_red)" stroke="{INK}" stroke-width="5" stroke-linejoin="round"/>'
            '<path d="M20 30 C20 22 27 19 33 21 C28 22 24 26 24 33 C24 39 26 43 29 46 C22 43 19 37 20 30Z" fill="#fff" opacity="0.38"/>'
            f'<polygon points="42,28 54,28 54,38 64,38 64,50 54,50 54,60 42,60 42,50 32,50 32,38 42,38" fill="#fff" stroke="{INK}" stroke-width="4" stroke-linejoin="round"/>'
            f'<polygon points="73,52 60,76 69,76 63,94 84,66 74,66 80,52" fill="{HAZARD}" stroke="{INK}" stroke-width="3.5" stroke-linejoin="round"/>')

# ===================== CASH (tumpukan uang isometrik) =====================
import math as _m
_A, _B, _H = 50, 34, 18          # panjang, lebar, tebal tumpukan uang (satuan mentah)
def _P(a, b, h): return ((a - b) * 0.866, (a + b) * 0.5 - h)
_TOP = [_P(0, 0, _H), _P(_A, 0, _H), _P(_A, _B, _H), _P(0, _B, _H)]
_LEFT = [_P(0, _B, _H), _P(_A, _B, _H), _P(_A, _B, 0), _P(0, _B, 0)]      # sisi panjang (kiri-depan)
_RIGHT = [_P(_A, 0, _H), _P(_A, _B, _H), _P(_A, _B, 0), _P(_A, 0, 0)]     # sisi pendek (kanan-depan)
_xs = [p[0] for f in (_TOP, _LEFT, _RIGHT) for p in f]; _ys = [p[1] for f in (_TOP, _LEFT, _RIGHT) for p in f]
_MINX, _MINY, _BW, _BH = min(_xs), min(_ys), max(_xs) - min(_xs), max(_ys) - min(_ys)

def _pts(f): return ' '.join(f'{x:.2f},{y:.2f}' for x, y in f)
def _cash_raw(s):
    """Isi tumpukan uang dalam satuan mentah; s = skala akhir (supaya tebal garis tetap ~3 px)."""
    sw = 3.2 / s; thin = 1.3 / s
    band_a1, band_a2 = _A * 0.40, _A * 0.58
    band_top = [_P(band_a1, 0, _H), _P(band_a2, 0, _H), _P(band_a2, _B, _H), _P(band_a1, _B, _H)]
    band_left = [_P(band_a1, _B, _H), _P(band_a2, _B, _H), _P(band_a2, _B, 0), _P(band_a1, _B, 0)]
    emblem = [_P(_A / 2 + 8.5 * _m.cos(t / 12 * 2 * _m.pi), _B / 2 + 8.5 * _m.sin(t / 12 * 2 * _m.pi), _H) for t in range(12)]
    inner = [_P(5, 5, _H), _P(_A - 5, 5, _H), _P(_A - 5, _B - 5, _H), _P(5, _B - 5, _H)]
    lines = ''
    for i in (1, 2, 3):                                  # garis tepi lembaran di dua sisi depan
        h = _H * i / 4
        lines += (f'<polyline points="{_pts([_P(0, _B, h), _P(_A, _B, h)])}" stroke="#2C6012" stroke-width="{thin}" fill="none"/>'
                  f'<polyline points="{_pts([_P(_A, 0, h), _P(_A, _B, h)])}" stroke="#235010" stroke-width="{thin}" fill="none"/>')
    st = f'stroke="{INK}" stroke-width="{sw}" stroke-linejoin="round"'
    return (f'<polygon points="{_pts(_LEFT)}" fill="#4E9A1F" {st}/><polygon points="{_pts(_RIGHT)}" fill="#3A7A14" {st}/>' + lines +
            f'<polygon points="{_pts(_TOP)}" fill="#A6E34F" {st}/>'
            f'<polygon points="{_pts(inner)}" fill="none" stroke="#5E9A1E" stroke-width="{thin}"/>'
            f'<polygon points="{_pts(emblem)}" fill="#D2F58C" stroke="#5E9A1E" stroke-width="{thin * 1.2}"/>'
            f'<polygon points="{_pts(band_left)}" fill="#E8CE8D" {st}/><polygon points="{_pts(band_top)}" fill="#F3DDA2" {st}/>')

def cash():
    """Satu tumpukan uang di kotak 96x96 (untuk pile)."""
    s = 88 / _BW
    return f'<g transform="translate({48 - (_MINX + _BW / 2) * s:.2f},{48 - (_MINY + _BH / 2) * s:.2f}) scale({s:.4f})">{_cash_raw(s)}</g>'

def money(x, y, w):
    """Pengganti ikon uang lama: muat di kotak (x, y, w, 0.6875*w) seperti gambar aslinya, aspek terjaga, di tengah."""
    bh = w * 0.6875
    s = min(w / _BW, bh / _BH)
    tx = x + (w - _BW * s) / 2 - _MINX * s
    ty = y + (bh - _BH * s) / 2 - _MINY * s
    return f'<g transform="translate({tx:.2f},{ty:.2f}) scale({s:.4f})">{_cash_raw(s)}</g>'
