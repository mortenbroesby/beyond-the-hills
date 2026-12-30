// Run against the local ProfileWeb build with the same viewport as ProfileMac.
const { chromium } = require('playwright-core')

async function run() {
  const browser = await chromium.launch({ channel: 'chrome', headless: false })
  try {
    console.log('Chrome', browser.version())
    const page = await browser.newPage({ viewport: { width: 1280, height: 720 } })
    const done = new Promise((resolve, reject) => {
      page.on('pageerror', reject)
      page.on('crash', () => reject(new Error('Profile tab crashed')))
      page.on('console', message => {
        const text = message.text()
        if (message.type() === 'error' || /Exception:/.test(text)) {
          reject(new Error(text))
          return
        }
        for (const line of text.split('\n')) {
          if (!line.startsWith('PROFILE ')) continue
          console.log(line)
          if (line.trim() === 'PROFILE done') resolve()
        }
      })
    })
    const profile = process.argv.includes('--deliveries') ? '?deliveryProfile'
      : process.argv.includes('--villages') ? '?villageProfile'
      : process.argv.includes('--frames') ? '?frameProfile'
      : process.argv.includes('--decisions') ? '?decisionProfile' : ''
    let timer
    try {
      await Promise.race([
        Promise.all([page.goto('http://127.0.0.1:8800/' + profile), done]),
        new Promise((_, reject) => {
          timer = setTimeout(() => reject(new Error('Incomplete profile')), 900000)
        })
      ])
    } finally { clearTimeout(timer) }
  } finally { await browser.close() }
}

run().catch(error => { console.error(error); process.exitCode = 1 })
