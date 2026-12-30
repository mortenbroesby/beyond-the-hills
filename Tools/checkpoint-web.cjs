// Serve Builds/ProfileWeb on 127.0.0.1:8818. Each phase starts a new Chrome
// process with the same temporary profile, including the damaged-slot restart.
const { chromium } = require('playwright-core')
const { mkdtemp, rm } = require('node:fs/promises')
const { tmpdir } = require('node:os')
const { join } = require('node:path')

async function launch(directory, phase) {
  const context = await chromium.launchPersistentContext(directory, {
    channel: 'chrome', headless: false, viewport: { width: 1280, height: 720 }
  })
  try {
    const page = await context.newPage()
    page.on('console', message => {
      if (/CHECKPOINT|PROFILE metric/.test(message.text())) console.log(message.text().trim())
    })
    const done = page.waitForEvent('console', {
      timeout: 120000,
      predicate: message => message.type() === 'error' ||
        /Exception:/.test(message.text()) || message.text().includes('CHECKPOINT PASS ' + phase)
    })
    const [result] = await Promise.all([done, page.goto('http://127.0.0.1:8818/?checkpoint=' + phase)])
    if (!result.text().includes('CHECKPOINT PASS ' + phase)) throw new Error(result.text())
    // Unity logs inside the frame. Under load it can hold the browser thread
    // longer than the entire persistence delay, before IndexedDB even starts.
    await page.evaluate(() => new Promise(resolve => requestAnimationFrame(() => resolve())))
    // The following cold launch verifies that the write reached storage.
    await page.waitForTimeout(2000)
  } finally { await context.close() }
}

async function run() {
  const directory = await mkdtemp(join(tmpdir(), 'valley-checkpoint-'))
  try {
    for (const phase of ['write', 'latest', 'backup', 'stress', 'cost']) await launch(directory, phase)
  } finally { await rm(directory, { recursive: true, force: true }) }
}

run().catch(error => { console.error(error); process.exitCode = 1 })
