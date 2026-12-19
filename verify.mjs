import { chromium } from 'playwright-core'
import { writeFile } from 'node:fs/promises'
import assert from 'node:assert/strict'
import { trip } from './scene/trip.mjs'
const browser = await chromium.launch({
  channel: 'chrome',
  args: ['--disable-background-networking'],
})
try {
  const page = await browser.newPage({ viewport: { width: 1280, height: 720 } })
  const errors = []
  page.on('pageerror', (e) => errors.push(e.message))
  await page.goto('http://127.0.0.1:8731')
  await page.waitForSelector('canvas')
  const reset = () =>
    page.evaluate(() => {
      document.querySelector('#reset').click()
      window.epoch = performance.now()
    })
  const waitUntil = (ms) =>
    page.waitForFunction((ms) => performance.now() - window.epoch >= ms, ms)
  for (const [name, z] of [
    ['far', 1],
    ['middle', 1.65],
    ['near', 3.3],
  ]) {
    await reset()
    await page.mouse.wheel(0, -Math.log(z) * 500)
    await waitUntil(3800)
    await page.screenshot({ path: 'evidence/' + name + '.png' })
    const t = await page.evaluate(
      () => (performance.now() - window.epoch) / 1000,
    )
    const { x, y } = trip(t)
    await page.mouse.click(640 + (x - 640) * z, 360 + (y - 390) * z)
    await page.waitForSelector('#follow[aria-pressed=true]', { timeout: 2000 })
    await page.mouse.move(640, 360)
    await page.mouse.down()
    await page.mouse.move(530, 339, { steps: 4 })
    await page.mouse.up()
    await page.waitForSelector('#follow[aria-pressed=false]', { timeout: 2000 })
    console.log(name, 'selection and pan OK')
  }
  await reset()
  const stats = await page.evaluate(async () => {
    const frames = []
    let last = performance.now()
    const canvas = document.querySelector('canvas')
    for (let i = 0; i < 180; i++) {
      if (i % 30 === 0)
        canvas.dispatchEvent(
          new WheelEvent('wheel', { deltaY: i < 90 ? -200 : 200 }),
        )
      const now = await new Promise(requestAnimationFrame)
      if (i > 0) frames.push(now - last)
      last = now
    }
    frames.sort((a, b) => a - b)
    return [frames.length, frames[89], frames[170], frames.at(-1)]
  })
  console.log('zoom samples, median, p95, max ms', stats)
  await reset()
  const clip = await page.evaluate(async () => {
    const recorder = new MediaRecorder(
      document.querySelector('canvas').captureStream(24),
      { mimeType: 'video/webm;codecs=vp8' },
    )
    const parts = []
    recorder.ondataavailable = (e) => parts.push(e.data)
    const stopped = new Promise((resolve) => (recorder.onstop = resolve))
    recorder.start()
    await new Promise((resolve) => setTimeout(resolve, 13000))
    recorder.stop()
    await stopped
    const reader = new FileReader()
    reader.readAsDataURL(new Blob(parts))
    return new Promise(
      (resolve) => (reader.onload = () => resolve(reader.result.split(',')[1])),
    )
  })
  await writeFile('evidence/delivery.webm', Buffer.from(clip, 'base64'))
  assert.deepEqual(errors, [])
} finally {
  console.log("Closing Chrome")
  await browser.close()
}
console.log('Verification finished')
