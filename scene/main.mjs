import { trip } from './trip.mjs'
import { renderer } from './art.mjs'

const canvas = document.querySelector('canvas'),
  draw = renderer(canvas)
const button = (id) => document.getElementById(id)
const clamp = (value, min, max) => Math.min(max, Math.max(min, value))
let x, y, zoom, target, start, last, follow, drag, scale
function reset() {
  start = last = performance.now()
  x = 640
  y = 360
  zoom = target = 1
  follow = false
}
function resize() {
  canvas.width = innerWidth
  canvas.height = innerHeight
  scale = Math.max(
    innerWidth / 1680,
    innerHeight / 1120,
    Math.min(innerWidth / 1280, innerHeight / 720),
  )
}
function frame(now) {
  const t = Math.max(0, now - start) / 1000,
    s = trip(t)
  const blend = 1 - Math.exp(-Math.max(0, now - last) / 125)
  last = now
  zoom += (target - zoom) * blend
  const z = scale * zoom
  if (follow) {
    x += (s.x - x) * blend
    y += (s.y - 30 - y) * blend
  }
  const w = innerWidth / 2 / z,
    h = innerHeight / 2 / z
  x = clamp(x, w - 200, 1480 - w)
  y = clamp(y, h - 200, 920 - h)
  draw(t, s, follow, x, y, z)
  button('follow').setAttribute('aria-pressed', String(follow))
  requestAnimationFrame(frame)
}
function magnify(factor) {
  target = clamp(target * factor, 1, 3.8)
}
canvas.onwheel = (e) => {
  e.preventDefault()
  magnify(Math.exp(-e.deltaY * 0.002))
}
canvas.onpointerdown = (e) => {
  canvas.setPointerCapture(e.pointerId)
  drag = { x: e.clientX, y: e.clientY, a: x, b: y, moved: false }
}
canvas.onpointermove = (e) => {
  if (!drag) return
  const dx = e.clientX - drag.x,
    dy = e.clientY - drag.y
  if (Math.hypot(dx, dy) > 4) {
    follow = false
    drag.moved = true
    x = drag.a - dx / (scale * zoom)
    y = drag.b - dy / (scale * zoom)
  }
}
canvas.onpointerup = (e) => {
  if (drag && !drag.moved) {
    const s = trip((performance.now() - start) / 1000)
    const a = x + (e.clientX - innerWidth / 2) / (scale * zoom)
    const b = y + (e.clientY - innerHeight / 2) / (scale * zoom)
    follow = Math.abs(s.x - a) < 30 && Math.abs(s.y - 30 - b) < 39
  }
  drag = null
}
canvas.onpointercancel = () => (drag = null)
button('in').onclick = () => magnify(1.5)
button('out').onclick = () => magnify(1 / 1.5)
button('follow').onclick = () => (follow = !follow)
button('reset').onclick = reset
window.onkeydown = (e) => {
  if (e.key.toLowerCase() === 'r') reset()
}
window.onresize = resize
resize()
reset()
requestAnimationFrame(frame)
