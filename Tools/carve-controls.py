# /// script
# dependencies = ["numpy==2.5.5", "pillow==13.0.0"]
# ///
"""uv run Tools/carve-controls.py — original atlas for Carving.cs, in top-down pixels."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

rng = np.random.default_rng(716)
sheet = Image.new("RGBA", (1024, 1024))


def noise(w, h, dx, dy):
    # Interpolate a coarse field so paint chips form islands along the fibres.
    field = rng.standard_normal((h // dy + 1, w // dx + 1)).astype("f")
    return np.asarray(Image.fromarray(field).resize((w, h), Image.Resampling.BICUBIC))


def wood(w, h, color):
    y, x = np.indices((h, w))
    v = y + 2.4 * np.sin(.021*x + .04*y) + noise(w, h, 75, 38)
    for _ in range(1 + w*h//24000):
        a, b = x-rng.integers(w), y-rng.integers(h)
        v += 2*b * np.exp(-((a/42)**2 + (b/11)**2))
    grain = 6*np.sin(v*1.1) + 3*np.sin(v*2.9) - 13*np.maximum(0, np.cos(v*.46))**9
    grain += 9*noise(w,h,57,4) + 6*noise(w,h,16,1) + 4*noise(w,h,1,1)
    return color + grain[...,None] * [1,.86,.63]


def paste(rgb, left, top, mask):
    image = Image.fromarray(np.uint8(rgb.clip(0,255)))
    image.putalpha(Image.fromarray(np.uint8(mask*255)))
    sheet.paste(image, (left,top))


def carve(w, base, bright, well=False):
    h = 96
    y,x = np.indices((h,w))
    a,b = np.minimum(x,w-1-x), np.minimum(y,h-1-y)
    d = np.minimum(np.minimum(a,b), (a+b-11)*.71)
    d += noise(w,h,12,4)*.68
    light = np.where(y < h/2, 1., -1.)
    speck = noise(w,h,5,2)
    edge = noise(w,h,18,6)
    board = wood(w,h,base)
    # Rub through the paint, mostly on the bevel and at the ends.
    worn = (speck + edge*.72 > .6 + abs(d-9)*.26) & (d<19)
    board[worn] = wood(w,h,[166,105,52])[worn]
    board += (np.exp(-abs(d-9)/3)*light*44)[...,None]
    brass = [191,133,61] + (edge*17 + speck*10 + light*32)[...,None]*[1,.9,.68]
    if well:
        # Age the leather lining differently in each compartment.
        board += noise(w,h,21,19)[...,None]*7
        board *= (1-.56*np.exp(-np.maximum(0,d-8)/9))[...,None]
        board += (np.exp(-abs(d-9)/2)*(-light)*36)[...,None]
    board[d<8] = [41,20,10]
    rim = (d>=3) & (d<(7 if bright else 6))
    board[rim] = brass[rim]*(1.21 if bright else .76)
    board[d<2] = [18,9,6]
    if well:
        # Gleaming corner cuts distinguish the selected compartment.
        if not bright:
            seam = (abs(d-11)<1) & (((x+y)//5)%2==0)
            board[seam] += [43,27,13]
        if bright:
            board[(a+b<24)&(d>=3)&(d<9)] = [255,227,137]
    else:
        cut = (abs(d-13)<1) & (edge>-.75)
        board[cut] *= .66
        if w>190:
            # Faceted end nails with a hand-cut diamond recess.
            diamond = abs(a-19)+abs(y-48)
            board[diamond<11] = [31,17,10]
            board[diamond<8] = brass[diamond<8]
            board[diamond<4] = [244,202,120]
    return board,d>=0


# Four states for controls and a fifth row for dark recesses.
for row, color in enumerate(([29,73,58],[67,105,72],[233,181,96],[63,42,29],[39,24,16])):
    for offset,width in (() if row==4 else ((0,100),(104,190),(298,384))):
        rgb,mask = carve(width,color,row==2)
        paste(rgb,offset+2,100*row+2,mask)
    if row==2:  # Reserved for the amber action below.
        continue
    for variant in range(3):
        rgb,mask = carve(100,color,row==1,True)
        paste(rgb,688+variant*112,100*row+2,mask)

# A raised amber action, cut on a two-pixel grid. Only its centre stretches.
# The last seven rows are the foot, hidden as the face is pressed down.
amber = Image.new("RGBA",(162,48))
pen = ImageDraw.Draw(amber)


def bevel(inset, top, bottom, cut, color):
    for line in range(top,bottom+1):
        step = max(0,cut-min(line-top,bottom-line))
        pen.line((inset+step,line,161-inset-step,line),color)


bevel(0,0,47,7,"#251511")
bevel(2,3,45,5,"#653424")
bevel(3,5,43,5,"#844026")
bevel(1,0,41,6,"#4e291c")
bevel(2,1,39,5,"#ba6327")
bevel(3,1,37,5,"#ffd78a")
bevel(4,3,36,5,"#ec982c")
bevel(6,5,34,4,"#ed9f32")
pen.line((10,2,151,2),"#ffe699")
pen.line((10,35,151,35),"#f8b952")
pen.line((9,42,152,42),"#9c5028")
for x,y,dx,dy in [(6,11,1,-1),(155,31,-1,1),(150,2,1,1),(18,36,-1,-1)]:
    for i in range(5):
        u,v = x+i*dx,y+i*dy
        pen.rectangle((u,v,u+1,v+1),"#a45522")
        pen.point((u-dx,v),"#ffda80")
for x,y in [(4,21),(15,2),(142,36),(156,15),(10,36)]:
    pen.rectangle((x,y,x+2,y+1),"#bc6b29")
    pen.line((x,y+2,x+2,y+2),"#ffd786")
sheet.paste(amber.resize((324,96), Image.Resampling.NEAREST),(688,202))

# A carved lintel with two sprays of gold leaf, inspired by Nordic
# painted furniture. The centre is left quiet for the live title.
y,x = np.indices((96,676))
a,b = np.minimum(x,675-x),np.minimum(y,95-y)
edge = np.minimum(b, np.minimum(a, .7*(a+b-20)))
lintel = wood(676,96,[22,49,39])
lintel[edge<10] *= .45
lintel[(edge>3)&(edge<7)] = wood(676,96,[157,104,50])[(edge>3)&(edge<7)]
lintel[edge==4] += [58,42,19]
paste(lintel,2,402,edge>=0)
pen = ImageDraw.Draw(sheet)
for side in (1,-1):
    def line(points, color, width=2):
        pen.line([(340+side*(x-338),402+y) for x,y in points],color,width,joint="curve")

    def leaf(x,y,dx,dy):
        # Tapered leaves with a raised vein on the lit edge.
        vx,vy = dy*.23,-dx*.23
        mid = x+dx*.5,y+dy*.5
        end = x+dx,y+dy
        for sign,tint in ((1,"#e4b46a"),(-1,"#99602c")):
            points = [(x,y),(mid[0]+sign*vx,mid[1]+sign*vy),end]
            pen.polygon([(340+side*(u-338),402+v) for u,v in points],tint)
        line([(x,y),end],"#f1cb85",1)

    stem = [(20,47),(42,58),(60,59),(76,54),(99,38),(121,36)]
    line(stem,"#100e0a",7)
    line(stem,"#c18a48",4)
    for args in [(31,52,-7,-24),(46,58,-4,-27),(61,58,8,-33),
                 (78,53,18,14),(94,42,23,11),(108,37,29,-12),(48,61,23,14)]:
        leaf(*args)
    line([(14,47),(22,38),(30,47),(22,56),(14,47)],"#f1cb85",3)
    line([(84,76),(121,69),(163,69),(230,73),(331,73)],"#b17b3d",2)
    for u,v in ((50,25),(58,31),(104,64)):
        cx = 340+side*(u-338)
        pen.ellipse((cx-5,402+v-5,cx+5,402+v+5),"#992e1c","#ecad61")
        pen.point((cx-1,401+v),"#ffefcc")

# Stained backing boards. Leave the field subdued behind the labels.
for i in range(8):
    panel = wood(1024,65,[57,33,19]+rng.integers(-4,5))*.81
    panel[:2] *= .35
    panel[2:4] += [22,13,6]
    panel[-3:] *= .6
    y,x = np.indices((65,1024))
    # Fade into the stone surround and keep its projecting corner carvings.
    edge = np.minimum.reduce((x,1023-x,y+i*65,519-y-i*65))
    paste(panel,0,502+i*65,np.clip(edge/16,0,1))
sheet.save(Path(__file__).resolve().parents[1]/"Assets/Resources/Carved.png")
