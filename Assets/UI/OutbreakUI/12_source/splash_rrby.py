# -*- coding: utf-8 -*-
"""
Splash screen RRBY PROJECT (logo studio) dalam gaya OUTBREAK v2/v3.
Jalankan: python3 splash_rrby.py -> out3/rrby_studio.svg
"""
import os
import build2 as B
from build2 import poly, cham, rect, text, img, size, W, H, INK, DARAH, MARUN, HAZARD, BONE

B.OUT = 'out3'; os.makedirs(B.OUT, exist_ok=True)

def bar(y, top):
    """Pita merah marun atas/bawah (seperti desain asli), diberi garis miring + tepi hitam + pita hazard tipis."""
    ey = y + 90 if top else y            # sisi dalam bar
    p = [rect(0, y, W, 90, 'url(#g_hdr)'), rect(0, y, W, 90, 'url(#hdrlines)'),
         rect(0, ey - (8 if top else 0), W, 8, INK)]
    hy = y + 66 if top else y + 14
    p += [f'<clipPath id="c{int(top)}"><rect x="0" y="{hy}" width="{W}" height="10"/></clipPath>',
          f'<rect x="0" y="{hy}" width="{W}" height="10" fill="url(#hz)" clip-path="url(#c{int(top)})"/>']
    return ''.join(p)

def build():
    b = [B.bg_menu(), rect(0, 0, W, H, '#000', extra='opacity="0.35"'), '<circle cx="960" cy="470" r="420" fill="url(#glow)"/>', bar(0, True), bar(990, False)]
    # logo RRBY (stiker krem + bayangan)
    lw = 760; ow, oh = size('rrby_logo'); lh = lw * oh / ow; lx, ly = 960 - lw / 2, 262
    b += [img('rrby_logo', lx, ly, w=lw)]
    # PROJECT: huruf diletakkan satu per satu (jarak lebar seperti desain asli)
    centers = [572, 708, 850, 982, 1108, 1238, 1366]
    off = 960 - (centers[0] + centers[-1]) / 2
    for ch, cx in zip('PROJECT', centers):
        b.append(text(cx + off, 724, ch, 146, 900, BONE, 'middle', shadow=True))
    # garis pemisah dengan belah ketupat
    b += [rect(520, 770, 880, 5, DARAH), poly([(960, 752), (982, 772), (960, 792), (938, 772)], HAZARD, INK, 4)]
    B.page('rrby_studio', ''.join(b), bg='', hdr=False, ftr=False)

if __name__ == '__main__':
    build()
