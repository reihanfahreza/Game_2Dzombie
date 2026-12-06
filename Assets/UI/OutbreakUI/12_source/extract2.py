# Ekstrak background & aset baru dari main_menu / gameplay (inpaint area UI lama)
import cv2, numpy as np
from PIL import Image, ImageFilter, ImageEnhance
from scipy import ndimage as ndi
U = '/mnt/user-data/uploads/'
A = 'assets2/'

def load(n):
    return Image.open(U + n).convert('RGB').resize((1920, 1080), Image.LANCZOS)

def inpaint(im, boxes, r=6):
    a = cv2.cvtColor(np.array(im), cv2.COLOR_RGB2BGR)
    m = np.zeros(a.shape[:2], np.uint8)
    for x0, y0, x1, y1 in boxes: m[y0:y1, x0:x1] = 255
    out = cv2.inpaint(a, m, r, cv2.INPAINT_TELEA)
    return Image.fromarray(cv2.cvtColor(out, cv2.COLOR_BGR2RGB))

def key_flood(im, tol=40, grow=1):
    a = np.array(im.convert('RGB')).astype(int)
    edge = np.concatenate([a[0], a[-1], a[:, 0], a[:, -1]])
    bg = np.median(edge, axis=0)
    cand = np.abs(a - bg).max(axis=2) < tol
    lab, n = ndi.label(cand)
    bl = set(np.unique(np.concatenate([lab[0], lab[-1], lab[:, 0], lab[:, -1]]))) - {0}
    m = np.isin(lab, list(bl))
    if grow: m = ndi.binary_dilation(m, iterations=grow)
    al = Image.fromarray(np.where(m, 0, 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.6))
    out = Image.fromarray(a.astype(np.uint8)).convert('RGBA'); out.putalpha(al); return out


def clean(im, min_px=90):
    al = np.array(im.split()[3]) > 40
    lab, n = ndi.label(al)
    sizes = ndi.sum(al, lab, range(1, n + 1))
    keep = np.isin(lab, [i + 1 for i, v in enumerate(sizes) if v >= min_px])
    a = np.array(im.split()[3]); a[~keep] = 0
    im.putalpha(Image.fromarray(a)); return im

mm, gp = load('main_menu.png'), load('gameplay.png')

# --- background peta (hapus header, kartu DAILY/HEROES, bendera misi & label) ---
mm_boxes = [(0, 0, 1920, 132), (44, 220, 330, 484), (1530, 630, 1890, 1020),
            (444, 246, 790, 304), (538, 298, 700, 502), (915, 242, 1296, 302), (1026, 294, 1190, 484),
            (1368, 272, 1820, 332), (1512, 322, 1676, 512), (572, 532, 964, 592), (686, 580, 852, 782),
            (1050, 660, 1390, 720), (1140, 708, 1304, 898)]
bg_map = inpaint(mm, mm_boxes, 7)
bg_map.save(A + 'bg_map.jpg', quality=82)
# versi gelap + blur untuk layer menu
dark = bg_map.filter(ImageFilter.GaussianBlur(7))
dark = ImageEnhance.Brightness(dark).enhance(0.42)
dark = ImageEnhance.Color(dark).enhance(0.8)
dark.save(A + 'bg_menu_dark.jpg', quality=80)

# --- background gameplay (hapus HUD lama) ---
gp_boxes = [(52, 36, 490, 232), (598, 30, 1272, 186), (1732, 56, 1866, 176)]
bg_game = inpaint(gp, gp_boxes, 7)
bg_game.save(A + 'bg_game.jpg', quality=82)

# --- ikon senjata dari bendera misi ---
for name, box in {'w_knife': (1160, 740, 1280, 852), 'w_ak': (706, 612, 826, 736),
                  'w_katana': (558, 332, 676, 452), 'w_scythe': (1046, 326, 1164, 468),
                  'w_skull': (1534, 358, 1650, 474)}.items():
    clean(key_flood(mm.crop(box), 36, 2)).save(A + name + '.png')
# kartu HEROES (ilustrasi anime)
mm.crop((1546, 650, 1864, 906)).save(A + 'heroes_art.png')
# senjata AK di HUD gameplay
key_flood(gp.crop((72, 78, 226, 166)), 26, 1).save(A + 'hud_ak.png')

sheet = Image.new('RGBA', (1000, 330), (80, 40, 80, 255)); x = 10
for n in ['w_knife', 'w_ak', 'w_katana', 'w_scythe', 'w_skull', 'hud_ak']:
    im = Image.open(A + n + '.png'); sheet.alpha_composite(im, (x, 10)); x += im.width + 10
Image.open(A + 'heroes_art.png').convert('RGBA').resize((250, 200)).save(A + '_t.png')
sheet.alpha_composite(Image.open(A + '_t.png'), (10, 130))
sheet.save('sheet3.png')
