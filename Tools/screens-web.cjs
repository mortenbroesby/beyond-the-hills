// Run the ordinary Web player from port 8819 in isolated Chrome contexts.
// Check visible control regions, without a test bridge into the simulation.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')
const {title: titleControls,controls} = require('./title-web.cjs')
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
  const scroll=async(x=w/2,y=h/2)=>{
    if(!phone) {
      await page.mouse.move(x*scale,y*scale)
      await page.mouse.wheel(0,480)
    } else {
      const session=await page.context().newCDPSession(page)
      const touch=(type,row)=>session.send('Input.dispatchTouchEvent',{type,
        touchPoints:row?[{x,y:row}]:[]})
      await touch('touchStart',y+74)
      for(let i=1;i<=8;i++) {
        await touch('touchMove',y+74-i*20)
        await page.waitForTimeout(60)
      }
      await touch('touchEnd')
      await session.detach()
    }
    await wait()
  }
  const {ink,fraction,navy,headingVisible,similar}=controls(page)
  const waitForPanel=async (name,sample)=>{
    const deadline=Date.now()+90000
    while(!await headingVisible(await sample())) {
      assert.ok(Date.now()<deadline,'waiting for '+name)
      await wait()
    }
  }
  try {
    const menu=titleControls(page,phone,(x,y)=>click(x/scale,y/scale))
    await menu.load()
    await snap('title')
    await menu.settings()
    const footer=phone?208:125, side=phone?82:166
    await click(w/2-side,h/2+footer) // About & roadmap
    await snap('guide')
    const reading=()=>region(w/2-100,h/2-60,200,120)
    const start=await reading()
    await scroll()
    assert.ok(!start.equals(await reading()),'guide scroll')
    await snap('read')
    await click(w/2+(phone?168:313)-22,38+24)
    await click(w/2+side,h/2+footer) // Back from Settings
    await menu.play()
    await page.waitForTimeout(1800)
    await snap('setup')
    await click(phone?w/2:w/2-160,phone?h/2-120:h/2) // River Meadow
    await snap('choices')
    const setupX=phone?w/2:w*.21
    await click(setupX-82,h/2-116) // Easy
    await Promise.all([
      page.waitForEvent('console',{predicate:m=>m.text().includes('Resident detail ready'),timeout:90000}),
      click(setupX,h/2+95) // Start as Runa
    ])
    await wait()
    await snap('river-intro')
    await click(w-62,37) // Skip the solo prologue
    await wait()
    await snap('arrival')
    const dock=Math.max(140,w-302)
    const actions=dock+(phone?79:91)
    const actionLabel=async()=>ink(await region(actions-23,h-38,46,19))
    const idleLabel=await actionLabel()
    assert.ok(idleLabel.some(Boolean),'Actions visible at arrival')
    await click(actions,h-46) // Actions
    await click(w-313,h-278) // Build
    await click(w-195,h-111) // Shelter
    await click(w/2+72,h-41) // Build shelter
    // Cancel work also has pale text on navy. Match the actual idle label.
    const shelterDeadline=Date.now()+90000
    while(!similar(idleLabel,await actionLabel())) {
      assert.ok(Date.now()<shelterDeadline,'waiting for Actions after building shelter')
      await wait()
    }
    await snap('shelter')
    await click(actions,h-46)
    await click(w-195,h-135) // Found village
    await click(w/2+100,h-41) // Confirm site
    await click(w/2+72,h-41) // Call the cart

    // The planner heading appears above the cart progress bar on arrival.
    await waitForPanel('planner',()=>region(w/2-70,h-206,140,26))
    await snap('founding')
    await click(w/2-90,h-49) // I’ll build
    await snap('resident')

    // Compare the icon inside the role button, away from hover and animated scenery.
    const header=async()=>ink(await region(w-210,20,32,32))
    const hero=await header()
    const matches=async expected=>similar(expected,await header())
    assert.ok(hero.some(Boolean),'resident HUD')
    await click(dock+(phone?29:33),h-44)
    await snap('pack')
    assert.ok(await headingVisible(await region(w/2-70,h/2-236,140,24)),'pack heading')
    assert.ok(!await matches(hero),'open pack')
    await click(w/2+(phone?145:298),h/2-222)
    assert.ok(await matches(hero),'return from pack')
    await click(w-194,37)
    assert.ok(!await matches(hero),'switch to village')
    const village=await header()
    await snap('village')
    await click(31,35) // Clock
    await click(90,248) // Daily report
    await snap('daily')
    assert.ok(await headingVisible(await region(w/2-70,h/2-229,140,28)),'day heading')
    assert.ok(!await matches(village),'day report')
    const closeDialog=()=>click(w/2+(phone?141:282),h/2-220)
    await closeDialog()
    assert.ok(await matches(village),'return from day report')

    const slot=(Math.min(500,w-16)-18)/4
    const build=()=>click(w/2-1.5*slot,h-46)
    const bookX=phone?w/2:w-240, bookY=phone?h-660:6
    const heading=()=>region(bookX-46,bookY+12,92,32)
    const cards=()=>region(bookX,bookY+125,120,165)
    const paper=async()=>fraction(await ink(await cards()))>.40
    // Build shows a hall progress dialog until the workers finish. Close
    // it between attempts so time can advance and the catalog can open.
    const readyBy=Date.now()+90000
    await build()
    while(!await paper()) {
      assert.ok(Date.now()<readyBy,'waiting for completed hall and Build catalog')
      await closeDialog()
      assert.ok(await matches(village),'return from hall progress')
      await page.waitForTimeout(4000)
      await build()
    }
    await snap('build')
    const catalog=await heading()
    const titleInk=await ink(catalog)
    assert.ok(titleInk.some(Boolean),'Build shows a heading')
    if(!phone) {
      await page.keyboard.press('Escape',{delay:180})
      await wait()
      assert.ok(await matches(village),'Escape restores the village')
      await page.keyboard.press('b',{delay:180})
      await wait()
      await snap('shortcut')
      assert.deepEqual(await ink(await heading()),titleInk,'B and Build open the same catalog')
    }
    await click(bookX-(phone?15:40),h-42) // All projects
    const before=await cards()
    await scroll(bookX+52,bookY+260)
    assert.ok(catalog.equals(await heading()),'drag selected a building')
    assert.ok(!before.equals(await cards()),'catalog scroll')
    await snap('scrolled')
    await click(w-41,bookY+29)
    await build()
    await click(bookX+44,bookY+140) // Preview turf cottage directly
    await snap('preview')
    assert.ok(await navy(await region(w/2-102,h-105,204,44))>.55,'project preview')
    await click(w/2+135,h-40) // Cancel
    assert.ok(await matches(village),'cancel returns to village')
    await click(w/2+1.5*slot,h-46)
    await snap('services')
    await click(w-266,h-256) // Research
    await snap('knowledge')
    const knowledge=await region(w/2-80,phone?122:50,160,29)
    assert.ok(await headingVisible(knowledge),'Book of Knowledge')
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
