// Run from the repository root with playwright-core and Chrome installed.
// Three transparent 2x plates. Unity supplies the labels and input targets.
const {chromium}=require('playwright-core')
const html=`
<style>
body{margin:0}
div{box-sizing:border-box;padding:12px}
b{display:block;position:relative;width:216px;height:68px;border-radius:17px;
  background:linear-gradient(153deg,#fff1bc,#a36024 22%,#ffd486 34%,#9a5521 64%,#ffc564 84%,#975927);
  box-shadow:0 1px 0 1px #46260f,0 4px 0 #804822,0 7px 7px #07111b90}
b:before{content:"";position:absolute;inset:2px;border-radius:15px;
  background:linear-gradient(113deg,#ebba66,transparent 24%,#fff5ce80 37%,transparent 60%,#eabe70),linear-gradient(#fff5d5,#ffdb8d);
  box-shadow:inset 0 2px 2px #fffada,inset 0 -3px 4px #bc7628}
b:after{content:"";position:absolute;inset:6px;border-radius:11px;border:1px solid #a369293e}
svg{position:relative;fill:#97571d}
.navy{height:48px;border-radius:13px;
  background:linear-gradient(147deg,#aa8453,#ffe6ab 25%,#ac824c 51%,#e0bc81 85%,#8c612d);
  box-shadow:0 1px 0 1px #172430,0 3px 0 #081621,0 5px 6px #02102385}
.navy:before{inset:1.35px;border-radius:12px;
  background:radial-gradient(ellipse at 48% -15%,#4a667b,transparent 77%),linear-gradient(#2c4254,#14283b);
  box-shadow:inset 0 1px 1px #ffffff42,inset 0 -3px 4px #07172680}
.navy:after{display:none}
</style>
<div><b><svg viewBox="0 0 216 68">
<g id="star" transform="translate(0 34)">
<path d="M17 0L28 -1Q31 -2 32 -9Q33 -1 39 0Q33 1 32 9Q31 2 28 1Z"/><circle cx="42" r="1.4"/>
</g><use href="#star" transform="translate(216 0) scale(-1 1)"/>
</svg></b></div>
<div><b></b></div>
<div><b class="navy"></b></div>`

async function render(){
  const browser=await chromium.launch({channel:'chrome'})
  try{
    const page=await browser.newPage({viewport:{width:240,height:256},deviceScaleFactor:2})
    await page.setContent(html)
    await page.screenshot({path:'Assets/Resources/SatinMenu.png',omitBackground:true})
  }finally{await browser.close()}
}
render().catch(error=>{console.error(error);process.exitCode=1})
