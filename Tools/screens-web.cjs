// Run the ordinary Web player from port 8819 in isolated Chrome contexts.
// Check visible control regions, without a test bridge into the simulation.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')
const output = process.argv[2] || 'Builds/ScreenEvidence'
async function journey(browser,phone) {
  const width=phone?390:1280, height=phone?844:720, scale=phone?1:height/560
  const w=width/scale, h=height/scale
  const page=await browser.newPage({viewport:{width,height},isMobile:phone,hasTouch:phone})
  const errors=[]
  page.on('pageerror', e=>errors.push(e.message))
  page.on('console', m=>{if(m.type()==='error'||/Exception:/.test(m.text())) errors.push(m.text())})
  const wait=()=>page.waitForTimeout(700)
  const snap=name=>page.screenshot({path:output+'/'+width+'-'+name+'.png'})
  const region=(x,y,a,b)=>page.screenshot({clip:{x:Math.round(x*scale),y:Math.round(y*scale),
    width:Math.round(a*scale),height:Math.round(b*scale)}})
  const click=async(x,y)=>{
    if(phone) await page.touchscreen.tap(x*scale,y*scale)
    else {
      await page.mouse.click(x*scale,y*scale,{delay:180})
      await wait()
      await page.mouse.move(1,1)
    }
    await wait()
  }
  const scroll=async()=>{
    if(!phone) {
      await page.mouse.move(width/2,height/2)
      await page.mouse.wheel(0,480)
    } else {
      const session=await page.context().newCDPSession(page)
      const touch=(type,y)=>session.send('Input.dispatchTouchEvent',{type,
        touchPoints:y?[{x:width/2,y}]:[]})
      await touch('touchStart',height/2+74)
      for(let i=1;i<=8;i++) {
        await touch('touchMove',height/2+74-i*20)
        await page.waitForTimeout(60)
      }
      await touch('touchEnd')
      await session.detach()
    }
    await wait()
  }
  try {
    await page.goto('http://127.0.0.1:8819/')
    await page.locator('output').waitFor({state:'detached',timeout:180000})
    await wait()
    await snap('title')
    const cx=phone?w/2:w*.19, top=phone?h-258:h*.38+80
    await click(cx,top+90) // Settings
    const footer=phone?204:121, side=phone?82:166
    await click(w/2-side,h/2+footer) // About & roadmap
    await snap('guide')
    const reading=()=>region(w/2-100,h/2-60,200,120)
    const start=await reading()
    await scroll()
    assert.ok(!start.equals(await reading()),'guide scroll')
    await snap('read')
    await click(w/2+(phone?168:313)-22,38+24)
    await click(w/2+side,h/2+footer) // Back from Settings
    await click(cx,top+26)
    await page.waitForTimeout(1800)
    await snap('setup')
    await click(w/2-85,h/2-10) // Easy
    await click(w/2+50,h/2+112) // Start as Runa
    await page.waitForTimeout(3400)
    await snap('arrival')
    await click(w/2+141,h-46) // Tools
    await click(w/2,h-140) // Settle here
    await click(w/2+72,h-41) // Build shelter
    await page.waitForTimeout(8000)
    await snap('shelter')
    await click(w/2+45,h-46) // Letter
    await click(w/2+70,h-42) // Send for them
    await page.waitForTimeout(20000)
    await click(w/2+45,h-46) // Raise hall
    await snap('founding')
    await click(w/2-90,h-97) // I’ll plan
    await page.waitForTimeout(20000)
    await snap('resident')
    // Check the lettering independently of hover and the animated world.
    const lettering=sourceImage=>page.evaluate(async source=>{
      const image=new Image()
      image.src='data:image/png;base64,'+source
      await image.decode()
      const canvas=document.createElement('canvas')
      canvas.width=image.width
      canvas.height=image.height
      const ctx=canvas.getContext('2d')
      ctx.drawImage(image,0,0)
      const pixels=ctx.getImageData(0,0,image.width,image.height).data
      const letters=[]
      for(let i=0;i<pixels.length;i+=4)
        letters.push(pixels[i]>165 && pixels[i+1]>165)
      return letters
    },sourceImage.toString('base64'))
    const header=async()=>lettering(await region(w-228,24,66,23))
    const hero=await header()
    const matches=async expected=>{
      const actual=await header()
      const ink=expected.filter(Boolean).length
      return ink>0 && expected.filter((pixel,i)=>pixel!==actual[i]).length<ink*.2
    }
    assert.ok(hero.some(Boolean),'resident HUD')
    await click(phone?w/2+110:w-100,h-44)
    await snap('pack')
    const pack=await reading()
    await click(w/2+(phone?145:298),h/2-222)
    assert.ok(!pack.equals(await reading()),'close pack')
    assert.ok(await matches(hero),'return from pack')
    await click(w-194,37)
    assert.ok(!await matches(hero),'switch to village')
    const village=await header()
    await snap('village')
    // The former icon column now belongs to the text-only day control.
    await click(31,35)
    await snap('daily')
    assert.ok(!await matches(village),'day report from left edge')
    await click(w/2+(phone?141:282),h/2-220)
    assert.ok(await matches(village),'return from day report')
    const title=()=>region(w/2-64,h/2-235,128,31)
    let shortcutTitle
    if(!phone) {
      await page.keyboard.press('b',{delay:180})
      await wait()
      assert.ok(!await matches(village),'B opens the build catalog')
      await snap('shortcut')
      shortcutTitle=await lettering(await title())
      await page.keyboard.press('Escape',{delay:180})
      await wait()
      assert.ok(await matches(village),'Escape restores the village')
    }
    const slot=(Math.min(500,w-16)-18)/4
    await click(w/2-1.5*slot,h-46)
    await snap('build')
    assert.ok(!await matches(village),'open catalog')
    const catalog=await title(), cards=await reading()
    if(!phone) {
      assert.ok(shortcutTitle.some(Boolean),'B shows a catalog heading')
      assert.deepEqual(shortcutTitle,await lettering(catalog),'B and Build open the same catalog')
    }
    await scroll()
    assert.ok(catalog.equals(await title()),'drag selected a building')
    assert.ok(!cards.equals(await reading()),'catalog scroll')
    await snap('scrolled')
    await click(w/2+(phone?141:282),h/2-220)
    await click(w/2-1.5*slot,h-46)
    await click(w/2-(phone?0:145),h/2-140)
    await snap('preview')
    assert.ok(await matches(village),'return to map for placement')
    assert.ok(!catalog.equals(await title()),'project preview')
    await click(w/2+105,h-37)
    await click(w/2+1.5*slot,h-46)
    await snap('services')
    const services=await region(w/2-145,h-134,122,34)
    await click(w/2-80,h-113)
    await snap('knowledge')
    assert.ok(!services.equals(await region(w/2-145,h-134,122,34)),'open knowledge')
    assert.deepEqual(errors,[])
    console.log(width,'PASS')
  } catch(e) {
    await snap('failure')
    console.error(errors)
    throw e
  } finally {await page.close()}
}
async function run(){
  fs.mkdirSync(output,{recursive:true})
  const browser=await chromium.launch({channel:'chrome',headless:false})
  try {for(const phone of [false,true]) await journey(browser,phone)}
  finally {await browser.close()}
}
run().catch(e=>{console.error(e);process.exitCode=1})
