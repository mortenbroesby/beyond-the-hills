// Run against a packaged numbered Web export served on loopback. Keep the
// engine download pending until a real player action has been recorded.
const {chromium}=require('playwright-core')
const assert=require('node:assert/strict')
const fs=require('node:fs')
const output=process.argv[2] || 'Builds/OpeningEvidence'
const base=process.argv[3] || 'http://127.0.0.1:8819/'

async function exercise(browser) {
  const page=await browser.newPage({viewport:{width:390,height:844},isMobile:true,hasTouch:true,serviceWorkers:"block"})
  const errors=[],sheets=[]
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
  const tap=name=>page.getByRole('button',{name,exact:true}).tap()
  const shot=async name=>{
    await page.screenshot({path:output+'/'+name+'.png'})
    console.log(name,Math.round(await page.evaluate(()=>performance.now())),sheets.join(','))
  }
  async function visit(name){
    sheets.length=0
    bundles=0
    let release
    const gate=new Promise(done=>{release=done})
    await page.route('**/Web.data*',async route=>{await gate;await route.continue()},{times:1})
    await page.goto(base,{waitUntil:'domcontentloaded'})
    await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.endsWith('Dusk.jpg')))
    assert.equal(sheets.length,0)
    assert.equal(bundles,0)
    if(name==='village'){
      await shot('opening')
      await tap('About & roadmap')
      await page.waitForFunction(()=>document.querySelector('audio').currentTime>.1)
      await shot('guide')
      await tap('Back')
    }
    await tap('Play')
    await tap('Easy')
    if(name==='village'){
      await shot('choices')
      await page.setViewportSize({width:844,height:390})
      await shot('wide')
      await page.setViewportSize({width:1280,height:720})
      await shot('desktop')
      await page.setViewportSize({width:390,height:844})
    }
    await tap(name==='village'?'Start with a village':'Start as Runa')
    await shot('pending-'+name)
    release()
    await page.locator('output').waitFor({state:'detached'})
    await page.waitForTimeout(2800)
    if(name==='village') await page.waitForFunction(()=>document.querySelector('audio').paused)
    await shot(name)
    assert.equal(await page.locator('canvas').evaluate(c=>c.valleyOpening),name==='village'?2:4)
    assert.equal(sheets.includes('Grass'),name==='village','Existing save must keep a second entry out of the world')
    assert(!sheets.includes('Knowledge') && !sheets.includes('FjordArrivals'))
    assert.equal(bundles,name==='village'?1:0,'Resident group belongs to the world')
    assert.deepEqual(errors,[])
  }
  await visit('village')
  await visit('existing-save')
  // Decline replacement and reopen the saved village through the normal title.
  await page.keyboard.press('Escape',{delay:200})
  await page.waitForTimeout(800)
  await shot('continue')
  // An ordinary New valley confirmation must now return to setup, not start Runa.
  await page.touchscreen.tap(195,674)
  await page.waitForTimeout(800)
  await page.touchscreen.tap(270,500)
  await page.waitForTimeout(1200)
  await shot('setup-after-cancel')
  assert(!sheets.includes('Grass'),'Cancelled opening leaked into ordinary setup')
  await page.keyboard.press('Escape',{delay:200})
  await page.waitForTimeout(800)
  await page.touchscreen.tap(195,610)
  await page.waitForFunction(()=>performance.getEntriesByType('resource').some(r=>r.name.includes('/Build/Art/Grass-')))
  await page.waitForTimeout(1200)
  await shot('restored')
  await visit('confirm-replacement')
  const applied=page.waitForEvent('console',{predicate:m=>m.text().includes('Resident detail ready'),timeout:30000})
  await Promise.all([applied,page.touchscreen.tap(270,500)])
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
