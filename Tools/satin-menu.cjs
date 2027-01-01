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
<div><b><svg viewBox="0 0 216 68">
<g id="star" transform="translate(0 34)">
<path d="M17 0L28 -1Q31 -2 32 -9Q33 -1 39 0Q33 1 32 9Q31 2 28 1Z"/><circle cx="42" r="1.4"/>
</g><use href="#star" transform="translate(216 0) scale(-1 1)"/>
</svg></b></div>
<div><b></b></div>
<div><b class="navy"></b></div>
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

async function render(){
  const browser=await chromium.launch({channel:'chrome'})
  try{
    const page=await browser.newPage({viewport:{width:352,height:852},deviceScaleFactor:2})
    if(process.argv.includes('--inspector')) return await inspector(page)
    if(process.argv.includes('--controls')) return await controls(page)
    await page.setContent(html)
    await page.screenshot({path:'Assets/Resources/SatinMenu.png',omitBackground:true})
  }finally{await browser.close()}
}
render().catch(error=>{console.error(error);process.exitCode=1})
