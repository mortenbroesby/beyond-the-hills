# /// script
# dependencies = ["numpy==2.5.5", "pillow==13.0.0"]
# ///
"""Generate the original study landscape with uv run Tools/study-hills.py."""
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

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
