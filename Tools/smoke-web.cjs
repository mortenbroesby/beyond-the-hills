// The Unity menu and settings are painted on the canvas. Save both for inspection.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')

async function check(browser, phone) {
  const name = phone ? 'phone' : 'desktop'
  const viewport = phone ? {width:390,height:844} : {width:1000,height:660}
  const page = await browser.newPage({viewport, isMobile:phone, hasTouch:phone})
  const errors = []
  page.on('pageerror', e => errors.push(e.message))
  page.on('console', m => { if (m.type()==='error') errors.push(m.text()) })
  const capture = step => page.screenshot({path:'proof/'+name+'-'+step+'.png'})
  const base = 'http://127.0.0.1:8800/'
  let resume
  const gate = new Promise(resolve => { resume=resolve })
  await page.route('**/Web.data*', async route => { await gate; await route.continue() })
  await page.goto(base,{waitUntil:'domcontentloaded'})
  const {version,commit} = await (await page.request.get(base+'version.json')).json()
  const number = version.split('-')[1]
  assert.equal(version,'valley-'+number+'-'+commit.slice(0,8))
  assert.equal(await page.locator('.version').innerText(),'v1.0.'+number)
  await capture('loading')
  resume()
  await page.locator('output').waitFor({state:'detached',timeout:180000})
  await page.waitForTimeout(2500)
  const menu = await capture('menu')
  if (phone) await page.touchscreen.tap(195,730)
  else await page.mouse.click(196,515,{delay:400})
  await page.waitForTimeout(2500)
  const settings = await capture('settings')
  assert.ok(menu.length>50000 && settings.length>50000 && !menu.equals(settings))
  assert.deepEqual(errors,[])
  console.log(name,version,'loaded')
  await page.close()
}

async function main() {
  fs.mkdirSync('proof',{recursive:true})
  const browser = await chromium.launch({channel:'chrome', args:['--enable-unsafe-swiftshader']})
  try { await check(browser,false); await check(browser,true) }
  finally { await browser.close() }
}
main().catch(e=>{ console.error(e); process.exitCode=1 })
