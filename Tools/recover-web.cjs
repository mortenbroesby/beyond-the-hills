// The packaged smoke test uses a historical release. Exercise today's template
// separately, controlling Unity's startup promise and browser lifecycle.
const { chromium } = require('playwright-core')
const assert = require('node:assert/strict')
const fs = require('node:fs')

async function check(browser) {
  const page = await browser.newPage({viewport:{width:390,height:844},isMobile:true,hasTouch:true})
  page.setDefaultTimeout(10000)
  await page.clock.install()
  const base = 'http://127.0.0.1:8800/'
  const template = fs.readFileSync('Assets/WebGLTemplates/Valley/index.html','utf8')
  const names = {PRODUCT_VERSION:'1.0.39', LOADER_FILENAME:'Web.loader.js',
    DATA_FILENAME:'Web.data', FRAMEWORK_FILENAME:'Web.framework.js', CODE_FILENAME:'Web.wasm'}
  const manuscript=fs.readFileSync('Assets/Resources/Roadmap.txt','utf8')
  const body = template.replace('<!--VALLEY_GUIDE-->',()=>manuscript.replaceAll('&','&amp;').replaceAll('<','&lt;')).replace(/\{\{\{ (\w+) \}\}\}/g, (_,name) => names[name])
  await page.route(base, route => route.fulfill({contentType:'text/html',body}))
  let attempts = 0
  await page.route('**/Web.loader.js', route => {
    if (++attempts === 1) return route.abort()
    return route.fulfill({contentType:'application/javascript',body:`
      function createUnityInstance(canvas, options, report) {
        report(.14)
        return new Promise((resolve,reject) => {
          window.finish = resolve
          window.fail = () => reject(new TypeError("r.subarray"))
          window.report = report
        })
      }`})
  })
  const retry = page.getByRole('button',{name:'Try again'})
  const tap = name => page.getByRole('button',{name,exact:true}).tap()
  const visibility = hidden => page.evaluate(value => {
    Object.defineProperty(document,'hidden',{configurable:true,value})
    document.dispatchEvent(new Event('visibilitychange'))
  },hidden)
  await page.goto(base)
  await retry.waitFor()
  await page.evaluate(() => localStorage.setItem('save-probe','kept'))
  await retry.tap()
  await page.waitForFunction(() => window.fail)
  await tap('About & roadmap')
  const chapters=page.getByRole('combobox',{name:'Chapter'})
  await chapters.selectOption({label:'Choosing a home'})
  await page.getByRole('heading',{name:'River Meadow'}).waitFor()
  await tap('Back')
  await tap('Play')
  await tap('Easy')
  await tap('Start as Runa')
  await tap('Change choice')
  await tap('Back')
  await visibility(true)
  await page.evaluate(() => window.fail())
  await retry.waitFor()
  assert.equal(attempts,2)
  await Promise.all([page.waitForEvent('load'), visibility(false)])
  await page.waitForFunction(() => window.fail && !document.hidden)
  await visibility(true)
  await page.evaluate(() => window.fail())
  await retry.waitFor()
  await visibility(false)
  await page.evaluate(() => window.report(.5))
  await page.setViewportSize({width:844,height:390})
  await retry.waitFor()
  assert.equal(attempts,3)
  assert.equal(await page.locator('.version').innerText(),'v1.0.39')
  assert.doesNotMatch(await page.locator('output').innerText(),/TypeError|subarray|50%/)
  await page.screenshot({path:'proof/launch-interrupted.png'})
  await retry.tap()
  await page.waitForFunction(() => window.finish)
  await page.clock.fastForward(46000)
  await retry.waitFor()
  assert.match(await page.locator('output').innerText(),/Still loading/)
  await page.evaluate(() => window.report(.55))
  await retry.waitFor({state:'hidden'})
  await tap('Play')
  await tap('Easy')
  await page.evaluate(() => window.finish())
  await tap('Start with a village')
  await page.locator('output').waitFor({state:'detached'})
  await visibility(true)
  await visibility(false)
  assert.equal(await page.locator('canvas').evaluate(c=>c.valleyOpening),2)
  assert.equal(attempts,4)
  assert.equal(await page.evaluate(() => localStorage.getItem('save-probe')),'kept')
  console.log('Web startup recovery passed')
}

async function main() {
  fs.mkdirSync('proof',{recursive:true})
  const browser = await chromium.launch({channel:'chrome'})
  try { await check(browser) } finally { await browser.close() }
}
main().catch(error => { console.error(error); process.exitCode = 1 })
