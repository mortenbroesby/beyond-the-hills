// Serve the SettingsWeb trial at 127.0.0.1:8819. Each mode gets a clean browser context.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')
const output = process.argv[2] || 'Builds/SettingsEvidence'

async function exercise(browser, phone, toolkit) {
  const name = (toolkit ? 'toolkit' : 'original') + (phone ? '-phone' : '-desktop')
  const viewport = phone ? {width:390,height:844} : {width:1280,height:720}
  const page = await browser.newPage({viewport, isMobile:phone, hasTouch:phone})
  const errors = []
  let state, sample
  page.on('pageerror', e => errors.push(e.message))
  page.on('console', message => {
    const line = message.text().trim()
    if (message.type()==='error' || /Exception:/.test(line)) errors.push(line)
    if (line.startsWith('SETTINGS state ')) state = line.split('\n')[0].slice(15)
    if (line.startsWith('SETTINGS sample ')) sample = line.split('\n')[0]
  })
  const wait = async (test, expected) => {
    for (let i=0; i<200 && !test() && !errors.length; i++) await page.waitForTimeout(100)
    assert.deepEqual(errors, [])
    assert.ok(test(), name+' expected '+expected+' got '+state)
    await page.waitForTimeout(250)
  }
  let flags = [true,true,false,false,true]
  const panel = async name => {
    const expected = name+' '+flags.map(v => v?'True':'False').join(' ')
    await wait(()=>state===expected,expected)
  }
  const click = async (x,y) => {
    if (phone) await page.touchscreen.tap(x,y)
    else await page.mouse.click(x,y,{delay:180})
  }
  const snap = label => page.screenshot({path:output+'/'+name+label+'.png'})
  const open = async () => {
    await panel('Title')
    await click(phone?195:243,phone?730:560)
    await panel('Settings')
  }
  try {
    await page.goto('http://127.0.0.1:8819/?ui='+(toolkit?'toolkit':'original'))
    await page.locator('output').waitFor({state:'detached',timeout:180000})
    await open()
    await wait(()=>!!sample,'120 warmed frames')
    console.log(name,sample)
    await snap('')
    const scale = phone?1:720/560
    const width = phone?330:toolkit?450:440
    const at = (x,y) => click(viewport.width/2+x*scale,viewport.height/2+y*scale)
    const rows = toolkit ? [-115,-69,5,51,125] : [-97,-53,-9,35,79]
    for (let i=0;i<5;i++) {
      await at(i%2===0 ? -65 : width/2-60, rows[i])
      flags[i]=!flags[i]
      await panel('Settings')
    }
    await snap('-changed')
    await at(-width/4,toolkit?196:133)
    await panel('Roadmap')
    await at((phone?336:626)/2-22,-(phone?768:484)/2+24)
    await panel('Settings')
    await at(width/4,toolkit?196:133)
    await panel('Title')
    await open()
    await at(width/2-(toolkit?32:24),toolkit?-202:-151)
    await panel('Title')
    await open()
    if (!phone) {
      await page.keyboard.press('Escape',{delay:180})
      await panel('Title')
      await open()
    }
    await page.setViewportSize(phone ? {width:844,height:390} : {width:320,height:640})
    await page.waitForTimeout(1000)
    await snap('-resized')
    await page.setViewportSize(viewport)
    await page.waitForTimeout(1000)
    state=null
    await page.reload()
    await page.locator('output').waitFor({state:'detached',timeout:180000})
    flags[4]=true
    await open()
    assert.deepEqual(errors,[])
    console.log(name,'PASS')
  } catch(error) {
    await snap('-failure')
    throw error
  } finally { await page.close() }
}

async function run() {
  fs.mkdirSync(output,{recursive:true})
  const browser = await chromium.launch({channel:'chrome',headless:false})
  try {
    for (const phone of [false,true])
      for (const toolkit of [false,true]) await exercise(browser,phone,toolkit)
  } finally { await browser.close() }
}
run().catch(error=>{console.error(error);process.exitCode=1})
