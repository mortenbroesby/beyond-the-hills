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
    # Consume the same noise fields for each face so the rest of the atlas stays stable.
    roughness = noise(w,h,12,4)*.26
    if well:
        d += roughness
    light = np.where(y < h/2, 1., -1.)
    # Rub through the slate paint along the bevel. Leave the label clear.
    edge = noise(w,h,18,6)
    board = .36*wood(w,h,base) + .64*np.array(base)
    worn = (noise(w,h,5,2) + edge*.68 > 1.25 + abs(d-9)*.26) & (d<15)
    if not well:
        # A painted inset behind a narrow, uninterrupted brass fillet.
        # The corner lozenges stay within the fixed end caps at every width.
        board *= (1-.73*np.exp(-np.maximum(0,d-8)/5))[...,None]
        board += (edge*2 + 5*np.sin(y*.033))[...,None]
        board[d<9] = [10,23,29]
        trim = [213,184,126] if bright else [161,144,106]
        rim = (d>=3) & (d<7)
        board[rim] = (trim+(edge*5+light*9)[...,None])[rim]
        board[(a+b<24)&(d>=3)&(d<7)] = [232,209,156]
        board[(abs(a-14)+abs(b-13))<=3] = trim
        return board,d>=0
    board[worn] += [48,42,33]
    board += (np.exp(-abs(d-9)/3)*light*32)[...,None]
    board += noise(w,h,21,19)[...,None]*5
    board *= (1-.6*np.exp(-np.maximum(0,d-8)/9))[...,None]
    board += (np.exp(-abs(d-9)/2)*(-light)*36)[...,None]
    board[d<8] = [19,26,38]
    rim = (d>=3) & (d<(7 if bright else 6))
    metal = [231,163,66] if bright else [96,122,147]
    board[rim] = (metal+(edge*8+light*25)[...,None])[rim]
    board[d<2] = [11,16,24]
    if bright:
        board[(a+b<24)&(d>=3)&(d<9)] = [255,227,137]
    else:
        seam = (abs(d-11)<1) & (((x+y)//5)%2==0)
        board[seam] += [24,30,35]
    return board,d>=0


# Four states for controls and a fifth row for dark recesses.
for row, color in enumerate(([55,83,111],[64,100,132],[233,181,96],[43,51,66],[25,32,45])):
    for offset,width in (() if row==4 else ((0,100),(104,190),(298,384))):
        paint = ([42,73,92],[54,95,115],[45,101,115],[114,57,53])[row]
        rgb,mask = carve(width,paint,row in (1,2))
        paste(rgb,offset+2,100*row+2,mask)
    if row==2:  # Inventory wells use the highlight row for selection.
        continue
    for variant in range(3):
        rgb,mask = carve(100,color,row==1,True)
        paste(rgb,688+variant*112,100*row+2,mask)

# Village day marker. The progress bar beside the dial shows elapsed time.
dial = Image.new("RGBA", (96,96))
pen = ImageDraw.Draw(dial)
for inset, color in [(1,"#0d161c"),(4,"#9d7342"),(7,"#efd298"),(11,"#253845"),(15,"#f8eaca")]:
    pen.ellipse((inset,inset,95-inset,95-inset),color)
pen.arc((5,5,90,90),190,315,"#ffedb7",4)
for hour in range(12):
    angle = np.pi*hour/6
    def mark(radius):
        return round(48+radius*np.sin(angle)), round(48-radius*np.cos(angle))
    pen.line((mark(23 if hour%3==0 else 26),mark(30)),"#815531",4 if hour%3==0 else 3)
pen.line([(33,38),(48,48),(64,30)],"#203747",7,joint="curve")
pen.ellipse((43,43,53,53),"#a25b35")
sheet.paste(dial,(688,202))

# A carved lintel with two sprays of gold leaf, inspired by Nordic
# painted furniture. The centre is left quiet for the live title.
y,x = np.indices((96,676))
a,b = np.minimum(x,675-x),np.minimum(y,95-y)
edge = np.minimum(b, np.minimum(a, .7*(a+b-20)))
lintel = wood(676,96,[26,45,67])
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
    panel = wood(1024,65,[42,52,71]+rng.integers(-3,4))*.52
    panel[:2] *= .35
    panel[2:4] += [6,9,13]
    panel[-3:] *= .6
    y,x = np.indices((65,1024))
    # Fade into the stone surround and keep its projecting corner carvings.
    edge = np.minimum.reduce((x,1023-x,y+i*65,519-y-i*65))
    paste(panel,0,502+i*65,np.clip(edge/16,0,1))
sheet.save(Path(__file__).resolve().parents[1]/"Assets/Resources/Carved.png")

# A painted dusk landscape behind the live scholar. Render the ridges and
# individual fir branches at twice the destination size before filtering.
def study_hills():
    rng = np.random.default_rng(358)
    w,h = 1536,768
    y,x = np.indices((h,w))
    t = np.clip(y/550,0,1)[...,None]
    sky = (1-t)*[25,46,80]+t*[246,163,91]
    sun = ((x-w*.5)**2+(y-h*.53)**2)**.5
    sky += np.exp(-sun[...,None]/320)*[88,61,24]
    sky += (noise(w,h,180,18)*4 + noise(w,h,35,3)*2)[...,None]
    sky[sun<262] = sky[sun<262]*.61 + [101,85,40]
    sky[abs(sun-278)<2.5] = [255,213,128]
    for _ in range(72):
        u,v = rng.integers(10,w-10),rng.integers(10,265)
        sky[v-1:v+2,u-1:u+2] += [97,95,84]
    scene = Image.fromarray(np.uint8(sky.clip(0,255)))
    brush = ImageDraw.Draw(scene)

    def spruce(x,y,size,color):
        brush.line((x,y,x,y-size),color,max(1,int(size*.016)))
        for j in range(17):
            t = (j+1)/18
            for sign in (-1,1):
                reach = sign*size*(.025+t*.18)*rng.uniform(.62,1.12)
                v = y-size*(1-t*.84)
                brush.polygon([(x,v-size*.07),(x+reach,v+size*.12),
                               (x+reach*.57,v+size*.11),(x+reach*.74,v+size*.15),
                               (x,v+size*.11)],color)

    for layer,color in enumerate(("#a37970","#775e63","#4e495d","#303950","#15283d")):
        ridge = np.zeros(w)
        for span in (260,105,46,17,6):
            ridge += np.interp(np.arange(w),np.arange(0,w+span,span),
                               rng.uniform(-1,1,w//span+1+(w%span!=0)))*span*.31
        ridge += 453+layer*66-220*abs(np.linspace(-1,1,w))**1.4
        brush.polygon([(0,h),*enumerate(ridge),(w,h)],color)
        if layer>=2:
            for u in rng.integers(0,w,340):
                spruce(u,ridge[u]+14,rng.uniform(14,32)*(layer-1),color)
    for u,size in ((40,550),(137,382),(224,260),(1310,269),(1420,446),(1515,596)):
        spruce(u,h,size,"#101e31")
    fade = np.clip((y-h*.68)/(h*.32),0,1)[...,None]
    rgb = np.asarray(scene)*(1-fade) + fade*[30,44,63]
    return Image.fromarray(np.uint8(rgb)).resize((768,384),Image.Resampling.LANCZOS)


study_hills().save(Path(__file__).resolve().parents[1]/"Assets/Resources/StudyHills.png")
