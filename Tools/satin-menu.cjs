// Run from the repository root with playwright-core and Chrome installed.
// Transparent 2x plates. Unity supplies labels and hit areas.
// Render the same corner glyphs and panel finish as the Web opening.
const template=require('node:fs').readFileSync('Assets/WebGLTemplates/Valley/index.html','utf8')
const satin=template.match(/<style id="satin">[\s\S]*?<\/style>/)[0]
const speaker=template.match(/<span class="satin speaker">[\s\S]*?<\/span>/)[0]
const {chromium}=require('playwright-core')
const styles=`${satin}
<style>
body{margin:0}
div{box-sizing:border-box;padding:12px}
b{display:block;position:relative;width:216px;height:68px;border-radius:15px;background:#ffd48a}
b svg{position:relative;fill:#97571d}
.navy{height:48px;border-radius:12px;background:#243e50}
.landing b{border-radius:17px;
  background:linear-gradient(153deg,#fff1bc,#a36024 22%,#ffd486 34%,#9a5521 64%,#ffc564 84%,#975927);
  box-shadow:0 1px 0 1px #46260f,0 4px 0 #804822,0 7px 7px #07111b90}
.landing b:before{content:"";position:absolute;inset:2px;border-radius:15px;
  background:linear-gradient(113deg,#ebba66,transparent 24%,#fff5ce80 37%,transparent 60%,#eabe70),linear-gradient(#fff5d5,#ffdb8d);
  box-shadow:inset 0 2px 2px #fffada,inset 0 -3px 4px #bc7628}
.landing b:after{content:"";position:absolute;inset:6px;border-radius:11px;border:1px solid #a369293e}
.landing:has(.navy){overflow:hidden}
.landing b.navy{height:48px;border-radius:13px;
  background:linear-gradient(147deg,#aa8453,#ffe6ab 25%,#ac824c 51%,#e0bc81 85%,#8c612d);
  box-shadow:0 1px 0 1px #172430,0 3px 0 #081621,0 5px 6px #02102385}
.landing b.navy:before{inset:1.35px;border-radius:12px;
  background:radial-gradient(ellipse at 48% -15%,#4a667b,transparent 77%),linear-gradient(#2c4254,#14283b);
  box-shadow:inset 0 1px 1px #ffffff42,inset 0 -3px 4px #07172680}
.landing b.navy:after{display:none}
.row{display:flex}
.row div{width:176px}
.row b{width:152px;height:48px;border-radius:13px}
.check{position:absolute;left:17px;top:17px;width:13px;height:7px;transform:rotate(-45deg);
 border:solid #644322;border-width:0 0 3px 3px}
aside{position:relative;height:456px}
.paths{position:absolute;left:50%;top:50%;transform:translate(-50%,-50%) translateY(52px);
 width:328px;height:172px;border-radius:14px;background:#0b2031a6;
 box-shadow:inset 0 2px 5px #06182765,0 1px 0 #ffffff24}
.paths:before{content:"";position:absolute;top:50%;left:14px;right:14px;height:1px;
 background:linear-gradient(90deg,transparent,#dfc18b88 17%,#dfc18b88 83%,transparent)}
.paths i{position:absolute;right:17px;top:37px;width:9px;height:9px;transform:rotate(45deg);
 border:solid #ffdf9a;border-width:2px 2px 0 0}
.icons{display:flex;gap:32px;padding:16px}
.paths i+i{top:128px}
</style>`
const html=`${styles}
<div class="landing"><b><svg viewBox="0 0 216 68">
<g id="star" transform="translate(0 34)">
<path d="M17 0L28 -1Q31 -2 32 -9Q33 -1 39 0Q33 1 32 9Q31 2 28 1Z"/><circle cx="42" r="1.4"/>
</g><use href="#star" transform="translate(216 0) scale(-1 1)"/>
</svg></b></div>
<div class="landing"><b></b></div>
<div class="landing"><b class="navy"></b></div>
<div class="icons"><span>${speaker}</span><span class="playing">${speaker}</span></div>
<section class="row"><div><b class="navy"></b></div><div><b><i class="check"></i></b></div></section>
<aside class="satin"><section class="paths"><i></i><i></i></section></aside>`

// Render the same finishes without text or icons for UI Toolkit nine-slicing.
// Keep the clear insets used by SatinTarget and the focus and press cues.
async function controls(page){
  await page.setContent(styles+`
  <style>
  #kit{position:absolute;inset:0;}
  #kit>*{display:block;position:relative;box-sizing:border-box;margin-bottom:16px}
  #kit section{width:156px;height:46px}
  #kit b{position:absolute;inset:1px 2px 5px;width:auto;height:auto;border-radius:12px}
  #Quiet b{background:#28465b}
  #Frame{width:200px;height:200px;border-radius:19px;border:1px solid transparent;
   background:linear-gradient(#223f54,#10283a 33%,#0b1c2b 82%,#183145) padding-box,
    linear-gradient(140deg,#9d703c,#ffe3a2 19%,#996638 46%,#f2cd84 72%,#92683e) border-box;
   box-shadow:inset 0 0 12px #030e1744}
  #Dial{width:32px;height:32px;border-radius:50%;background:#ffd48a}
  #Socket{width:86px;height:39px;border-radius:22px;background:#081b2a}
  </style>
  <main id="kit">
    <article id="Frame"></article>
    <section id="Midnight"><b class="navy"></b></section>
    <section id="Honey"><b></b></section>
    <article id="Dial"></article><article id="Socket"></article>
    <section id="Quiet"><b class="navy"></b></section>
  </main>`)
  for(const name of ['Frame','Midnight','Honey','Dial','Socket','Quiet']){
    await page.locator('#'+name).screenshot({path:'Assets/Resources/Satin'+name+'.png',omitBackground:true})
  }
}

// Inspector keys retain their own slice margins and warning state.
async function inspector(page){
  await page.setContent(`<style>
    body{margin:0}
    section{width:156px;height:46px;position:relative}
    section:before{content:"";position:absolute;inset:1px 1px 3px;border-radius:11px;background:#243e50}
    #Gold:before{background:#ffd48a}
    #Red:before{background:#783c40}
  </style><section id="Blue"></section><section id="Gold"></section><section id="Red"></section>`)
  for(const name of ['Blue','Red','Gold']){
    await page.locator('#'+name).screenshot({path:'Assets/Resources/Inspector'+name+'.png',omitBackground:true})
  }
}

// The travelling kit is separate from both the front door and the flat menu controls.
// At 2x, Command has the same 2/1/2/4 clear margins as the compact field hit area.
async function field(page){
  const rays='repeating-conic-gradient(from 6deg,#fff8c214 0 6deg,transparent 6deg 18deg)'
  const brass='linear-gradient(142deg,#fff2bd 5%,#bf792d 24%,#ffda82 45%,#97501c 71%,#ffdd8b 94%)'
  const amber='linear-gradient(103deg,#ffc66050,transparent 32%,#fff5cd50 47%,transparent 71%,#d98a2826),linear-gradient(#fff0b7,#ffda88 54%,#edaf54)'
  await page.setContent(`<style>
    body{margin:0}
    section{position:relative;margin:0 0 8px}
    i,b{position:absolute;display:block;box-sizing:border-box}
    #Command{width:218px;height:59px}
    #Command i{inset:1px 2px 4px;border-radius:11px;background:${brass};box-shadow:0 1px 0 #79401a,0 2px 2px #02132299}
    #Command b{inset:1.5px;border-radius:10px;background:${amber};
      box-shadow:inset 0 1px 1px #fffbd9,inset 0 -2px 2px #b75e2188}
    #Command b:after{content:"";position:absolute;inset:3px;border:1px solid #91441645;border-radius:7px}
    #Badge,#Medallion{width:80px;height:80px}
    #Badge i,#Medallion i{inset:1px;border-radius:50%;background:${brass};
      box-shadow:inset 0 1px #fff3c9,0 1px #05131e}
    #Badge b,#Medallion b{inset:3px;border-radius:50%;background:${rays},radial-gradient(ellipse at 50% 25%,#3b827e,#103d49 66%,#061f35);
      box-shadow:inset 0 0 0 2px #3a260f,inset 0 3px 6px #030e1580,inset 0 -2px 4px #b3ffe773}
    #Medallion b{inset:2px;background:${rays},${amber};
      box-shadow:inset 0 0 0 1px #8b4617,inset 0 0 0 3px #fff2bd,inset 0 0 0 4px #b97831}
    #Spark{width:28px;height:16px}
  </style><section id="Spark"><svg width="28" height="16" fill="#9b551f">
    <path d="M14 0Q15 7 21 8Q15 9 14 16Q13 9 7 8Q13 7 14 0"/>
    <circle cx="3" cy="8" r="1.5"/><circle cx="25" cy="8" r="1.5"/>
  </svg></section>`+['Command','Badge','Medallion'].map(id=>`<section id="${id}"><i><b></b></i></section>`).join(''))
  for(const name of ['Command','Badge','Medallion','Spark']){
    await page.locator('#'+name).screenshot({path:'Assets/Resources/Field'+name+'.png',omitBackground:true})
  }
}

async function render(){
  const browser=await chromium.launch({channel:'chrome'})
  try{
    const page=await browser.newPage({viewport:{width:352,height:852},deviceScaleFactor:2})
    if(process.argv.includes('--field')) return await field(page)
    if(process.argv.includes('--inspector')) return await inspector(page)
    if(process.argv.includes('--controls')) return await controls(page)
    await page.setContent(html)
    await page.screenshot({path:'Assets/Resources/SatinMenu.png',omitBackground:true})
  }finally{await browser.close()}
}
render().catch(error=>{console.error(error);process.exitCode=1})
