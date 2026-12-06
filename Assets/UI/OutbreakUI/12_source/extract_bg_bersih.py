# -*- coding: utf-8 -*-
"""Mengganti background lama (hasil inpaint yang rusak) dengan background bersih dari tim.
 - Rectangle.png                    -> peta main menu (bg_map) + versi gelap-blur untuk layer menu (bg_menu_dark)
 - city4-revisi_1.png               -> gameplay map 1 (bg_game)
 - Kota_Runtuh_Menjelang_Senja_4.png -> gameplay map 2 (bg_game2)
Juga menyimpan versi resolusi asli (JPEG) untuk dipakai di Unity: bg_*_hires.jpg"""
from PIL import Image, ImageFilter, ImageEnhance
U = '/mnt/user-data/uploads/'; A = 'assets2/'
def load(n): return Image.open(U + n).convert('RGB')
def to1080(im): return im.resize((1920, 1080), Image.LANCZOS)
src = {'bg_map': 'Rectangle.png', 'bg_game': 'city4-revisi_1.png', 'bg_game2': 'Kota_Runtuh_Menjelang_Senja_4.png'}
for name, f in src.items():
    im = load(f)
    to1080(im).save(f'{A}{name}.jpg', quality=88)                                   # untuk layar 1920x1080 (dipakai SVG)
    im.save(f'{A}{name}_hires.jpg', quality=92)                                     # resolusi asli (dipakai Unity)
dark = to1080(load('Rectangle.png')).filter(ImageFilter.GaussianBlur(7))
dark = ImageEnhance.Color(ImageEnhance.Brightness(dark).enhance(0.42)).enhance(0.8)
dark.save(A + 'bg_menu_dark.jpg', quality=80)
print('ok')
