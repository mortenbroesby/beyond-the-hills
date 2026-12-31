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
  const body = template.replace(/\{\{\{ (\w+) \}\}\}/g, (_,name) => names[name])
  await page.route(base, route => route.fulfill({contentType:'text/html',body}))
  await page.route('**/Build/Dusk.jpg', route => route.fulfill({path:'Assets/Editor/Dusk.jpg'}))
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
  const visibility = hidden => page.evaluate(value => {
    Object.defineProperty(document,'hidden',{configurable:true,value})
    document.dispatchEvent(new Event('visibilitychange'))
  },hidden)
  await page.goto(base)
  await retry.waitFor()
  await page.evaluate(() => localStorage.setItem('save-probe','kept'))
  await retry.tap()
  await page.waitForFunction(() => window.fail)
  assert.equal(await page.locator('output nav').count(),0,'No temporary menu')
  assert.match(await page.locator('output').innerText(),/14%/)
  assert(await page.locator('.aurora').evaluate(e=>e.getAnimations().length>0))
  // Compare both extremes of the nine-second sweep on the actual phone painting.
  await page.evaluate(async () => {
    const sky = new Image()
    sky.src = 'Build/Dusk.jpg'
    await sky.decode()
  })
  async function skyAt(time) {
    await page.locator('.aurora').evaluate((sky,ms) => {
      const [sweep] = sky.getAnimations()
      sweep.pause()
      sweep.currentTime = ms
    },time)
    const strip = await page.screenshot({clip:{x:130,y:100,width:130,height:160}})
    return strip.toString('base64')
  }
  const [light,join] = await page.evaluate(async frames => {
    const canvas = document.createElement('canvas')
    canvas.width = 130
    canvas.height = 160
    const ctx = canvas.getContext('2d')
    const [a,b] = await Promise.all(frames.map(async frame => {
      const image = new Image()
      image.src = 'data:image/png;base64,'+frame
      await image.decode()
      ctx.drawImage(image,0,0)
      return ctx.getImageData(0,0,130,160).data
    }))
    // Allow channel rounding while comparing the sweep and the join at y=253.
    const delta = y => a.slice(y*130*4,(y+12)*130*4)
      .reduce((max,value,i)=>Math.max(max,Math.abs(value-b[y*130*4+i])),0)
    return [delta(5),delta(147)]
  },[await skyAt(0),await skyAt(9000)])
  assert(light>5,'Keep the upper aurora moving')
  assert(join<=2,'Moving light reaches the horizontal crop edge')
  const lamp = page.locator('.lamp')
  for (const [width,height] of [[390,844],[844,390],[1280,720],[320,568],[768,1024],[430,932]]) {
    await page.setViewportSize({width,height})
    const [w,h,x,y] = width<=height ? [852,1846,480,1043] : [1774,887,941,422]
    const scale = Math.max(width/w,height/h)
    const shift = width/height<=2/3 && height>=660 ? height*.1 : 0
    const flies = await page.locator('.firefly').evaluateAll(nodes=>nodes.map(e=>e.getBoundingClientRect().x))
    assert(flies.some(x=>x>0 && x<width*.45) && flies.some(x=>x>width*.55 && x<width),
      'Fireflies missing from one bank at '+width+'×'+height)
    const box = await lamp.boundingBox()
    assert(box && Math.abs(box.x+box.width/2-width/2-(x-w/2)*scale)<1 &&
      Math.abs(box.y+box.height/2-height/2-(y-h/2)*scale-shift)<1, 'Lamp missed the flame at '+width+'×'+height)
  }
  await page.setViewportSize({width:390,height:844})
  assert.deepEqual(await lamp.evaluate(e=>e.getAnimations({subtree:true}).map(a=>a.animationName)),
    ['flicker'], 'Only the halo should animate at the lamp')
  assert(await page.locator('.firefly').first().evaluate(e=>e.getAnimations().some(a=>a.animationName==='wander')))
  await page.emulateMedia({reducedMotion:'reduce'})
  assert.equal(await page.locator('output').evaluate(e=>e.getAnimations({subtree:true}).length),0)
  assert.equal(await page.locator('.firefly:visible').count(),0)
  assert(await lamp.evaluate(e=>getComputedStyle(e,'::before').backgroundImage.includes('radial-gradient')))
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
  await page.evaluate(() => window.finish())
  await page.locator('output').waitFor({state:'detached'})
  await visibility(true)
  await visibility(false)
  assert.equal(await page.locator('canvas').evaluate(c=>c.valleyReady),true)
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
