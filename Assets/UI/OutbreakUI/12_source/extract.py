# Memotong aset (ikon, karakter, senjata, logo) dari 5 layer asli supaya bisa dipakai ulang
from PIL import Image, ImageFilter
import numpy as np
from scipy import ndimage as ndi

U = '/mnt/user-data/uploads/'
S = 1928 / 1920  # gambar asli 1928 px, koordinat yang gw baca basis 1920

def load(name):
    return Image.open(U + name).convert('RGB')

def crop(im, box):
    x0, y0, x1, y1 = box
    return im.crop((int(x0*S), int(y0*S), int(x1*S), int(y1*S)))

def key_flood(im, tol=40, grow=1):
    """Hapus warna latar yang tersambung ke tepi gambar (flood fill), sisanya tetap."""
    a = np.array(im).astype(int)
    # warna latar = rata-rata piksel tepi
    edge = np.concatenate([a[0], a[-1], a[:, 0], a[:, -1]])
    bg = np.median(edge, axis=0)
    diff = np.abs(a - bg).max(axis=2)
    cand = diff < tol
    lab, n = ndi.label(cand)
    border_labels = set(np.unique(np.concatenate([lab[0], lab[-1], lab[:, 0], lab[:, -1]]))) - {0}
    bgmask = np.isin(lab, list(border_labels))
    if grow:
        bgmask = ndi.binary_dilation(bgmask, iterations=grow)
    alpha = np.where(bgmask, 0, 255).astype(np.uint8)
    alpha = np.array(Image.fromarray(alpha).filter(ImageFilter.GaussianBlur(0.6)))
    out = Image.fromarray(a.astype(np.uint8)).convert('RGBA')
    out.putalpha(Image.fromarray(alpha))
    return out


def clean(im, min_px=60):
    """Hapus komponen kecil (bintik) dari alpha supaya sprite bersih."""
    al = np.array(im.split()[3]) > 40
    lab, n = ndi.label(al)
    sizes = ndi.sum(al, lab, range(1, n + 1))
    keep = np.isin(lab, [i + 1 for i, s in enumerate(sizes) if s >= min_px])
    a = np.array(im.split()[3]); a[~keep] = 0
    im.putalpha(Image.fromarray(a)); return im

def tint_white(im, invert=True):
    """Gambar hitam di atas putih -> putih transparan (untuk tengkorak di panel gelap)."""
    g = np.array(im.convert('L')).astype(float)
    alpha = (255 - g) if invert else g
    out = Image.new('RGBA', im.size, (255, 255, 255, 0))
    out.putalpha(Image.fromarray(alpha.astype(np.uint8)))
    return out

how, about, gun, hero = (load('layer_CARA_BERMAIN.png'), load('layer_ABOUT.png'),
                         load('LAYERS_GUN.png'), load('LAYER_HEROES.png'))
A = 'assets/'
key_flood(crop(how, (428, 425, 562, 552)), 40, 2).save(A + 'ic_move.png')
key_flood(crop(how, (1015, 425, 1145, 552)), 40, 2).save(A + 'ic_shoot.png')
key_flood(crop(how, (424, 730, 566, 850)), 40, 2).save(A + 'ic_medkit.png')
key_flood(crop(how, (998, 748, 1158, 858)), 40, 2).save(A + 'ic_money.png')
crop(about, (213, 823, 310, 919)).convert('RGBA').save(A + 'soc_fb.png')
crop(about, (385, 823, 482, 919)).convert('RGBA').save(A + 'soc_dc.png')
crop(about, (557, 823, 654, 919)).convert('RGBA').save(A + 'soc_mail.png')
tint_white(crop(about, (310, 322, 525, 562))).save(A + 'skull_big.png')
tint_white(crop(about, (248, 558, 625, 624))).save(A + 'logo_word.png')
clean(key_flood(crop(hero, (142, 440, 420, 692)), 22, 1)).save(A + 'hero_alek.png')
clean(key_flood(crop(hero, (1398, 232, 1768, 464)), 22, 1)).save(A + 'hero_run.png')
clean(key_flood(crop(gun, (142, 458, 414, 690)), 22, 1)).save(A + 'gun_doph.png')
# header: logo tengkorak+judul (latar merah marun), roda gigi
key_flood(crop(how, (178, 22, 562, 102)), 30, 1).save(A + 'logo_head.png')
key_flood(crop(how, (1733, 14, 1832, 112)), 30, 1).save(A + 'gear.png')

# siluet hitam untuk slot terkunci
for n in ['hero_run', 'gun_doph']:
    im = Image.open(A + n + '.png')
    sil = Image.new('RGBA', im.size, (8, 8, 10, 255)); sil.putalpha(im.split()[3])
    sil.save(A + 'sil_' + n.split('_')[0] + '.png')

# kontak sheet untuk dicek mata
names = ['ic_move','ic_shoot','ic_medkit','ic_money','soc_fb','soc_dc','soc_mail','skull_big','logo_word','hero_alek','hero_run','gun_doph','logo_head','gear']
sheet = Image.new('RGBA', (1500, 700), (90, 40, 90, 255))
x = y = 10; rowh = 0
for n in names:
    im = Image.open(A + n + '.png')
    if x + im.width > 1490: x = 10; y += rowh + 10; rowh = 0
    sheet.alpha_composite(im, (x, y)); x += im.width + 10; rowh = max(rowh, im.height)
sheet.save('sheet.png')
for n in names: print(n, Image.open(A+n+'.png').size)
