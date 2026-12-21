// Serve Builds/Web on 127.0.0.1:8819. Exercise the normal player without a test bridge.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')
const output = process.argv[2] || 'Builds/SettingsEvidence'

async function exercise(browser, phone) {
  const name = phone ? 'phone' : 'desktop'
  const viewport = phone ? {width:390,height:844} : {width:1280,height:720}
  const page = await browser.newPage({viewport, isMobile:phone, hasTouch:phone})
  const errors = []
  page.on('pageerror', e => errors.push(e.message))
  page.on('console', message => {
    if (message.type()==='error' || /Exception:/.test(message.text())) errors.push(message.text())
  })
  const settle = () => page.waitForTimeout(600)
  const click = async (x,y) => {
    if (phone) await page.touchscreen.tap(x,y)
    else {
      await page.mouse.click(x,y,{delay:180})
      await settle()
      await page.mouse.move(1,1)
    }
    await settle()
  }
  const snap = label => page.screenshot({path:output+'/'+name+label+'.png'})
  const scale = phone?1:720/560
  const width = phone?330:450
  const at = (x,y) => click(viewport.width/2+x*scale,viewport.height/2+y*scale)
  const rows = [-115,-69,5,51,125]
  // Compare only the switch interior, excluding hover labels and the painting.
  const read = i => page.screenshot({clip:{
    x:Math.round(viewport.width/2+(width/2-92)*scale),
    y:Math.round(viewport.height/2+(rows[i]-9)*scale),
    width:Math.round(65*scale),height:Math.round(18*scale)}})
  const readAll = async () => {
    const values=[]
    for(let i=0;i<rows.length;i++) values.push(await read(i))
    return values
  }
  const check = async expected => {
    const values=await readAll()
    values.forEach((v,i)=>assert.ok(v.equals(expected[i]),name+' unexpected switch '+i))
  }
  const open = () => click(phone?195:243,phone?730:560)
  const load = async () => {
    await page.goto('http://127.0.0.1:8819/')
    await page.locator('output').waitFor({state:'detached',timeout:180000})
    await settle()
    await open()
  }
  try {
    await load()
    await snap('')
    const start=await readAll()
    const changed=start.slice()
    for (let i=0;i<5;i++) {
      await at(i%2===0 ? -65 : width/2-60, rows[i])
      changed[i]=await read(i)
      assert.ok(!changed[i].equals(start[i]),name+' unchanged switch '+i)
    }
    await check(changed)
    await snap('-changed')
    await at(-width/4,196)
    assert.ok(!(await read(0)).equals(changed[0]),'roadmap did not open')
    await at((phone?336:626)/2-22,-(phone?768:484)/2+24)
    await check(changed)
    if (!phone) {
      await page.mouse.move(viewport.width/2+width/4*scale,viewport.height/2+196*scale)
      await page.mouse.down()
      await settle()
      await snap('-held')
      await page.mouse.move(2,2,{steps:10})
      await page.mouse.up()
      await settle()
      await check(changed)
    }
    for (const close of [()=>at(width/4,196),()=>at(width/2-32,-202),
      ...phone?[]:[async()=>{await page.keyboard.press('Escape',{delay:180});await settle()}]]) {
      await close()
      assert.ok(!(await read(0)).equals(changed[0]),'Settings did not close')
      await open()
      await check(changed)
    }
    await page.setViewportSize(phone ? {width:844,height:390} : {width:320,height:640})
    await page.waitForTimeout(1000)
    await snap('-resized')
    await page.setViewportSize(viewport)
    await page.waitForTimeout(1000)
    await check(changed)
    await load()
    changed[4]=start[4]
    await check(changed)
    assert.deepEqual(errors,[])
    console.log(name,'PASS')
  } catch(error) {
    await snap('-failure')
    console.error(errors)
    throw error
  } finally { await page.close() }
}

async function run() {
  fs.mkdirSync(output,{recursive:true})
  const browser = await chromium.launch({channel:'chrome',headless:false})
  try {
    for (const phone of [false,true]) await exercise(browser,phone)
  } finally { await browser.close() }
}
run().catch(error=>{console.error(error);process.exitCode=1})
