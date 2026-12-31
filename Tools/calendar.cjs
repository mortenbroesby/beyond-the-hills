// Run from the repository root with ProfileMac, or serve ProfileWeb on loopback port 8818.
const { execFileSync } = require('node:child_process')
const { mkdirSync, readFileSync, writeFileSync, mkdtempSync, rmSync, unlinkSync, existsSync } = require('node:fs')
const { tmpdir } = require('node:os')
const { join, resolve } = require('node:path')
const assert = require('node:assert/strict')
const phases = ['calendar', 'week', 'crowd', 'winter']
const sizes = [[1280,720], [390,844], [844,390]]
const output = resolve('Builds/Calendar')

function mac(folder, phase, width, height) {
  const log = join(folder,phase+'.log')
  execFileSync('Tools/unity-batch.sh', [
    'Builds/ProfileMac/Valley.app/Contents/MacOS/Beyond the Hills', '-checkpoint', phase,
    '-screen-width', width, '-screen-height', height, '-screen-fullscreen', '0', '-logFile', log
  ], { env: {...process.env, VALLEY_CALENDAR_SHOTS: folder}, timeout: 240000, stdio: 'ignore' })
  return readFileSync(log,'utf8').split(/\r?\n/)
}

async function web(folder, phase, width, height, directory) {
  const { chromium } = require('playwright-core')
  const browser = await chromium.launchPersistentContext(directory, {
    channel: 'chrome', headless: false, viewport: {width,height}, hasTouch: width !== 1280
  })
  try {
    const page = await browser.newPage()
    const lines = []
    const done = new Promise((resolve, reject) => {
      page.on('crash', () => reject(new Error('Calendar tab crashed')))
      page.on('pageerror', reject)
      page.on('console', message => {
        const text = message.text()
        if (message.type() === 'error' || /Exception:/.test(text)) reject(new Error(text))
        for (const line of text.split('\n')) {
          if (line.startsWith('CALENDAR ')) lines.push(line.trim())
          if (line.startsWith('CALENDAR PASS ')) resolve()
        }
      })
    })
    let timer
    try {
      await Promise.race([
        Promise.all([done, page.goto('http://127.0.0.1:8818/?checkpoint='+phase)]),
        new Promise((_,reject) => {timer=setTimeout(()=>reject(new Error('Incomplete '+phase)),240000)})
      ])
    } finally { clearTimeout(timer) }
    // Let the browser finish the frame and flush IndexedDB before closing Chrome.
    await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => resolve())))
    await page.waitForTimeout(2000)
    if (phase !== 'calendar') await page.screenshot({path:join(folder,phase+'.png')})
    writeFileSync(join(folder,phase+'.log'), lines.join('\n')+'\n')
    return lines
  } finally { await browser.close() }
}

async function run(platform) {
  assert.ok(['mac','web'].includes(platform), 'Supply mac or web')
  const results = []
  let build
  for (const [width,height] of sizes) {
    const folder = join(output,platform+'-'+width)
    mkdirSync(folder,{recursive:true})
    const directory = platform === 'web' && mkdtempSync(join(tmpdir(),'valley-calendar-'))
    let expected
    try {
      for (const phase of phases) {
        const picture = join(folder,phase+'.png')
        if (existsSync(picture)) unlinkSync(picture)
        const lines = platform === 'mac' ? mac(folder,phase,width,height)
          : await web(folder,phase,width,height,directory)
        const failure = lines.find(line => line.includes('Exception:'))
        assert.ok(!failure, failure)
        const pass = lines.find(line => line.startsWith('CALENDAR PASS '))
        assert.ok(pass && pass.startsWith('CALENDAR PASS '+phase+' '+width+'x'+height+' '),
          'Missing or wrong dimensions '+pass)
        build ??= pass.split(' ').at(-1)
        assert.equal(pass.split(' ').at(-1),build)
        console.log(platform,pass)
        if (phase !== 'calendar') {
          assert.ok(existsSync(picture), 'Missing '+picture)
          assert.ok(lines.includes('CALENDAR resume '+expected), 'Changed across restart '+phase)
          assert.ok(lines.includes('CALENDAR fallback 1 foreign rejected '+phase))
          const final = lines.find(line=>line.startsWith('CALENDAR continued '+phase+' '))
          assert.ok(final)
          results.push(expected,final)
        }
        expected = lines.find(line=>line.startsWith('CALENDAR stored '))?.slice('CALENDAR stored '.length)
      }
    } finally { if (directory) rmSync(directory,{recursive:true,force:true}) }
  }
  for (let i=6;i<results.length;i++) assert.equal(results[i],results[i%6])
  const report = results.slice(0,6).join('\n')+'\n'
  writeFileSync(join(output,platform+'.txt'),report)
  if (platform==='web') assert.equal(report,readFileSync(join(output,'mac.txt'),'utf8'))
}
run(process.argv[2]).catch(error=>{console.error(error);process.exitCode=1})
