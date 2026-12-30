// Run against a packaged numbered Web export served on loopback. Keep the
// engine download pending to inspect the animated loading screen.
const {chromium}=require('playwright-core')
const assert=require('node:assert/strict')
const fs=require('node:fs')
const output=process.argv[2] || 'Builds/OpeningEvidence'
const base=process.argv[3] || 'http://127.0.0.1:8819/'

async function exercise(browser) {
  const page=await browser.newPage({viewport:{width:390,height:844},isMobile:true,hasTouch:true,serviceWorkers:"block"})
  const errors=[],sheets=[]
  const requested=new Set()
  const scenery=['Harvest','Nordic','Yard','Riverside']
  page.on('request',req=>{
    const key=req.url().match(/\/Build\/Art\/(\w+)-/)?.[1]
    if(key) requested.add(key)
  })
  let bundles=0
  page.on('request',req=>{if(req.url().includes('residentdetail_assets_all_')) bundles++})
  page.setDefaultTimeout(90000)
  page.on('pageerror',err=>errors.push(err.message))
  page.on('console',m=>{ if(/Exception:|RuntimeError|Keeping the local preview/.test(m.text())) errors.push(m.text()) })
  page.on('response',r=>{
    if(r.url().includes('/Build/Art/')){
      if(!r.ok()) errors.push(r.url())
      sheets.push(r.url().split('/').pop().split('-')[0])
    }
  })
  async function tap(x,y){
    await page.touchscreen.tap(x,y)
    await page.waitForTimeout(900)
  }
  const shot=async name=>{
    await page.screenshot({path:output+'/'+name+'.png'})
    console.log(name,Math.round(await page.evaluate(()=>performance.now())),sheets.join(','))
  }
  async function visit(name){
    sheets.length=0
    requested.clear()
    bundles=0
    let release
    const gate=new Promise(done=>{release=done})
    await page.route('**/Web.data*',async route=>{await gate;await route.continue()},{times:1})
    await page.goto(base,{waitUntil:'domcontentloaded'})
    await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.endsWith('Dusk.jpg')))
    assert.equal(await page.locator('output img, output .wordmark').count(),0)
    assert.deepEqual(sheets,[])
    assert.equal(bundles,0)
    assert.equal(await page.locator('output nav').count(),0)
    assert(await page.locator('canvas').evaluate(c=>c.inert))
    if(name==='village'){
      await shot('opening')
      if(await page.locator('audio').evaluate(a=>a.paused)) await page.locator('#music').tap()
      await page.waitForFunction(()=>document.querySelector('audio').currentTime>.1)
      await page.setViewportSize({width:844,height:390})
      await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.endsWith('DuskWide.jpg')))
      await shot('wide')
      await page.setViewportSize({width:1280,height:720})
      await shot('desktop')
      await page.setViewportSize({width:390,height:844})
    }
    release()
    await page.locator('output').waitFor({state:'detached'})
    // A first tap over the still-hidden Play choice should reveal it.
    // The following tap must open setup, just like waiting through the intro.
    if(name==='village') await tap(195,702)
    else await page.waitForTimeout(4200)
    assert(await page.locator('canvas').evaluate(c=>c.valleyReady && !c.inert))
    await shot('title-'+name)
    for(const key of [...scenery,'RibbonMill','RibbonHome','RibbonMillWide','RibbonHomeWide','WorkplaceArt','Grass','Clover','Toolbar','FjordActions'])
      assert(!requested.has(key),key+' requested on title')
    assert(!sheets.includes('Knowledge') && !sheets.includes('FjordCast') && !sheets.some(key=>key.startsWith('FjordStories')))
    assert.equal(bundles,0,'Resident group belongs to the world')
    if(name==='village'){
      assert(await page.locator('audio').evaluate(a=>!a.paused))
      await tap(195,702) // Play
      await shot('normal')
      await tap(195,300) // River Meadow
      await tap(110,305) // Easy
      await shot('choices')
      for(const [width,height] of [[844,390],[1280,720],[390,844]]){
        await page.setViewportSize({width,height})
        await page.waitForTimeout(900)
        await shot('journey-'+width)
      }
      for(const key of [...scenery,'Grass','Clover','WorkplaceArt'])
        assert(!requested.has(key),key+' requested before world entry')
      await tap(195,517) // Start with a village
      await page.waitForFunction(()=>document.querySelector('audio').paused)
      await shot(name)
      assert(sheets.includes('Grass'))
      assert(scenery.some(key=>requested.has(key)),'No scenery requested on entry')
      assert(!requested.has('WorkplaceArt'),'Workplace detail before inspection')
      assert.equal(bundles,1)
    }else{
      await tap(115,766) // New valley
      await shot(name)
      assert(!sheets.includes('Grass'))
    }
    assert.deepEqual(errors,[])
  }
  await visit('village')
  await visit('existing-save')
  // Decline replacement and reopen the saved village through the normal title.
  await page.keyboard.press('Escape',{delay:200})
  await page.waitForTimeout(800)
  await shot('continue')
  // Confirmation opens setup and still allows backing out.
  await page.touchscreen.tap(115,766)
  await page.waitForTimeout(800)
  await page.touchscreen.tap(270,500)
  await page.waitForTimeout(1200)
  await shot('setup-after-cancel')
  assert(!sheets.includes('Grass'),'Cancelled opening leaked into ordinary setup')
  await tap(195,684) // Back
  await page.touchscreen.tap(195,702)
  await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.includes('/Build/Art/Grass-')))
  await page.waitForTimeout(1200)
  await shot('restored')
  await visit('confirm-replacement')
  await tap(270,500) // Confirm replacement
  await tap(195,300) // River Meadow
  const applied=page.waitForEvent('console',{predicate:m=>m.text().includes('Resident detail ready'),timeout:30000})
  await Promise.all([applied,page.touchscreen.tap(195,431)]) // Start as Runa
  await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.includes('/Build/Art/Grass-')),null,{timeout:15000})
  await page.waitForTimeout(1200)
  await shot('replaced')
  assert.equal(bundles,1)
  assert.deepEqual(errors,[])
  console.log('Opening, deferred art and saved village recovery passed')
  await page.context().close()
}
async function main(){
  fs.mkdirSync(output,{recursive:true})
  const browser=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader']})
  try { await exercise(browser) } finally { await browser.close() }
}
main().catch(e=>{ console.error(e);process.exitCode=1 })
