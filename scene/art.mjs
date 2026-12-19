import { pathY } from './trip.mjs'
let c, seed
function random(n = 1) {
  seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0
  return (seed / 4294967296) * n
}
const pick = (a) => a[Math.floor(random(a.length))]
function dot(x, y, w, h, color, angle = 0) {
  c.fillStyle = color
  c.beginPath()
  c.ellipse(x, y, w, h, angle, 0, Math.PI * 2)
  c.fill()
}
function box(x, y, w, h, color) {
  c.fillStyle = color
  c.fillRect(x, y, w, h)
}
function line(color, width, ...p) {
  c.beginPath()
  for (let i = 0; i < p.length; i += 2) c.lineTo(p[i], p[i + 1])
  c.lineWidth = width
  c.strokeStyle = color
  c.stroke()
}
function poly(color, ...p) {
  c.beginPath()
  for (let i = 0; i < p.length; i += 2) c.lineTo(p[i], p[i + 1])
  c.fillStyle = color
  c.fill()
}
function at(x, y, s, draw) {
  c.save()
  c.translate(x, y)
  c.scale(s, s)
  draw()
  c.restore()
}
const wood = '#583426',
  shade = '#26212a',
  sun = '#ffc878'
function timber(x, y, u, v, w) {
  line(wood, w, x, y, u, v)
  line('#b76a36', w * 0.55, x - 1, y - 1, u - 1, v - 1)
  line(sun, w * 0.13, x - 2, y - 2, u - 2, v - 2)
}
function log(x, y, s = 1) {
  at(x, y, s, () => {
    line(shade, 20, -28, -5, 28, 5)
    line('#834023', 17, -28, -6, 28, 4)
    line('#bf6832', 6, -28, -10, 28, 0)
    line(sun, 2, -28, -13, 28, -3)
    line(wood, 5, -12, -6, -17, -18)
    line(wood, 2, -23, -4, 9, 2)
    for (const [r, col] of [
      [11, wood],
      [9, '#ffd582'],
      [6, '#bb6a39'],
      [5, '#ffb957'],
      [2, wood],
    ])
      dot(28, 5, r * 0.76, r, col, -0.2)
  })
}
export function tree(x, y, s, variant) {
  seed = variant
  at(x, y, s, () => {
    dot(25, 2, 70, 19, '#233c3555')
    poly(wood, -17, 5, -8, -16, -6, -90, 8, -90, 9, -14, 23, 5, 4, 0, -2, 7)
    line('#ab6635', 4, -9, 0, -3, -26, -4, -74)
    for (let i of [-1, 1]) timber(0, -38, i * 35, -78, 9)
    const palette =
      variant % 3 === 0
        ? ['#234442', '#276052', '#408151', '#67a148', '#9ebd47', '#d6d962']
        : ['#254737', '#43672d', '#689130', '#92b634', '#bad53e', '#f3e75b']
    for (const [a, b, r] of [
      [0, -84, 49],
      [35, -78, 27],
      [-34, -79, 31],
      [17, -111, 34],
      [-23, -111, 30],
      [-5, -133, 23],
    ]) {
      for (let j = 0; j < 6; j++) {
        const w = r * (1 - j * 0.14)
        const x = a - j * 2,
          y = b - j * r * 0.17
        dot(x, y, w, w * 0.8, palette[j])
        for (let i = 0; i < 24; i++) {
          const angle = random(6.28),
            d = w * (0.6 + random(0.5))
          dot(
            x + Math.cos(angle) * d,
            y + Math.sin(angle) * d * 0.77,
            3 + random(6),
            2 + random(5),
            palette[j],
            random(3),
          )
        }
      }
    }
  })
}
const bank = (y) => 1035 + 66 * Math.sin(y * 0.009) - 0.04 * y
function ground() {
  seed = 17
  box(-200, -200, 1680, 1120, '#8eb447')
  for (let i = 0; i < 5500; i++) {
    const x = random(1680) - 200,
      y = random(1120) - 200
    dot(
      x,
      y,
      random(100),
      random(30),
      pick(['#38694220', '#fff06e26', '#416c3520', '#e9d44420']),
      0.13 * Math.sin(y / 90),
    )
  }
  for (let i = 0; i < 20000; i++) {
    const x = random(1550) - 150,
      y = random(1000) - 150
    line(
      pick(['#284f3450', '#ffe87690', '#f6ff9870']),
      1.4,
      x,
      y,
      x + random(6) - 3,
      y - random(6),
    )
  }
  for (let j = 0; j < 210; j++) {
    const x = random(1280),
      y = random(800)
    for (let i = 0; i < 12; i++) {
      const a = x + random(42),
        b = y + random(20)
      dot(a, b, 3, 2, '#49692780')
      dot(
        a,
        b - 2,
        1.8,
        1.5,
        pick(['#fff9ce', '#ffbd27', '#fffbde', '#fb8543']),
      )
    }
  }
  for (let k = 0; k < 3; k++)
    for (let x = 248; x < 899; x += 2) {
      let y = pathY(x)
      if (k === 0) dot(x, y, 32, 27 + random(6), '#b2aa49')
      if (k === 1) dot(x, y, 30, 22 + random(4), '#d09950')
      if (k === 2) dot(x, y, 28, 19 + random(3), '#f1c170')
    }
  for (let i = 0; i < 2000; i++) {
    const x = 250 + random(645),
      y = pathY(x) + random(51) - 25
    dot(x, y, random(5), random(2), pick(['#9b562644', '#fff5a978']))
  }
  for (let y = -200; y < 920; y++) {
    const x = bank(y)
    box(x - 6, y, 162, 2, '#6c6341')
    box(x, y, 148, 2, '#276e70')
    box(x + 11, y, 123, 2, '#42a49e')
    box(x + 30, y, 88, 2, '#338b91')
    if (y % 5 === 0) box(x + random(110), y, random(34), 2, '#a4edd955')
  }
  for (let i = 0; i < 360; i++) {
    const y = random(980) - 130,
      x = bank(y) + (random() > 0.5 ? 148 : 0) + random(16) - 8,
      r = random(12) + 2
    dot(x, y, r, r * 0.75, '#364c44')
    dot(x - 1, y - 4, r * 0.92, r * 0.6, '#85927b')
    dot(x - 3, y - 6, r * 0.67, r * 0.34, '#c7c498')
  }
  for (let x = 0; x < 1300; x += 44)
    if (x < 1010 || x > 1250)
      tree(x, random(144) - 10, 0.7 + random(0.65), x + 27)
  for (const [x, y, s] of [
    [38, 296, 1.5],
    [123, 330, 1],
    [336, 177, 1],
    [385, 277, 0.92],
    [550, 377, 1.08],
    [684, 221, 0.8],
    [716, 263, 0.6],
    [131, 469, 0.9],
    [37, 510, 1.34],
    [1270, 425, 1.45],
    [1187, 514, 0.8],
    [1207, 678, 1.4],
    [299, 741, 1.35],
    [180, 695, 1.1],
    [56, 734, 1.7],
    [886, 764, 1.6],
    [778, 792, 1.3],
  ])
    tree(x, y, s, x)
  for (const [x, y, n] of [
    [433, 239, 3],
    [672, 308, 5],
    [165, 409, 4],
    [473, 570, 6],
    [714, 546, 3],
  ]) {
    for (let i = 0; i < n; i++) {
      const a = x + i * 32,
        b = y + i * 6
      if (i < n - 1)
        for (const h of [9, 20]) timber(a, b - h, a + 32, b - h + 6, 5)
      timber(a, b, a, b - 29, 7)
    }
  }
  for (let i = 0; i < 130; i++) {
    const y = random(980) - 130,
      x = bank(y) + (random() > 0.5 ? 155 : -10)
    for (let j = 0; j < 9; j++) {
      const a = x + random(15),
        h = random(22) + 5
      line(
        pick(['#305d37', '#719438', '#c7ca49']),
        2,
        a,
        y,
        a + random(14) - 7,
        y - h,
      )
    }
  }
  for (const [x, y, s] of [
    [59, 375, 1.3],
    [480, 118, 1],
    [622, 156, 1.2],
    [132, 624, 1.1],
    [1208, 773, 1.5],
    [333, 805, 1.3],
  ]) {
    at(x, y, s, () => {
      timber(0, 0, 0, -80, 13)
      for (let j = 0; j < 6; j++) {
        const w = 56 - j * 7,
          b = -15 - j * 23
        for (let k = 0; k < 3; k++) {
          for (let i = 0; i < 18; i++) {
            const a = (random(2) - 1) * w * (1 - k * 0.13)
            poly(
              ['#173f34', '#286449', '#619542'][k],
              0,
              b - 65,
              a - 9,
              b - 11 * k - random(13),
              a + 9,
              b - 16 - 11 * k,
            )
          }
        }
      }
    })
  }
  house(231, 280, 0.87, false)
  house(875, 344, 1.16, true)
  for (let i = 0; i < 3; i++) log(169 + (i % 2) * 13, 312 - i * 8, 0.76)
  for (let i = 0; i < 6; i++) timber(739, 371 - i * 5, 799, 382 - i * 5, 8)
}
function house(x, y, s, mill) {
  at(x, y, s, () => {
    dot(12, -5, 142, 39, '#1f392766')
    poly(wood, -100, -103, 26, -76, 26, 10, -100, -16)
    poly('#fae1a3', -96, -96, 21, -73, 21, 2, -96, -22)
    poly('#b67742', 26, 10, 26, -78, 66, -154, 106, -95, 106, -16)
    for (let i = -98; i < 27; i += 40)
      timber(i, -22 + (i + 98) * 0.21, i, -98 + (i + 98) * 0.21, 8)
    for (let h of [-20, -29, -79]) timber(-100, h, 26, h + 26, 7)
    for (let i = 26; i <= 106; i += 20)
      timber(i, 6 - (i - 26) * 0.3, i, -80 - (i - 26) * 0.3, 7)
    box(-46, -62, 36, 55, shade)
    if (!mill) for (let i = -43; i < -12; i += 6) box(i, -58, 5, 51, '#95522d')
    for (let i = 0; i < 10; i++) {
      const a = i * 12 - 98,
        b = -16 + i * 2.6
      box(a, b, 11, 7, pick(['#79716b', '#968779', '#b2a28a']))
      box(a, b, 10, 2, '#dac8a4')
    }
    timber(26, -75, 105, -99, 7)
    timber(26, -75, 64, -142, 6)
    timber(64, -142, 104, -99, 6)
    timber(65, -140, 65, -89, 7)
    timber(26, -12, 64, -85, 6)
    timber(66, -85, 104, -31, 6)
    for (let a of [-83, -3]) {
      box(a, -66 + (a + 83) * 0.22, 17, 23, wood)
      box(a + 2, -64 + (a + 83) * 0.22, 13, 18, '#ffbd50')
      line(wood, 2, a + 8, -66 + (a + 83) * 0.22, a + 8, -43 + (a + 83) * 0.22)
    }
    poly(
      '#663126',
      -119,
      -83,
      -60,
      -190,
      69,
      -160,
      124,
      -90,
      104,
      -85,
      66,
      -143,
      32,
      -50,
      -119,
      -77,
    )
    for (let j = 0; j < 11; j++)
      for (let i = 0; i < 12; i++) {
        const a = -61 + i * 11.7 - j * 5.2,
          b = -186 + i * 2.6 + j * 9.3
        poly(
          pick(['#b73f21', '#d85625', '#c14920', '#ee732d']),
          a,
          b,
          a + 12,
          b + 2.6,
          a + 6,
          b + 14,
          a - 6,
          b + 11,
        )
        line('#883421', 1.5, a, b, a - 6, b + 11, a + 5, b + 13)
        line('#ffad47', 1.5, a - 5, b + 10, a + 5, b + 12)
      }
    timber(-60, -188, 72, -159, 9)
    timber(72, -159, 122, -90, 10)
    timber(72, -159, 22, -58, 10)
    box(-50, -198, 21, 44, '#813e2d')
    box(-50, -198, 14, 44, '#ca7544')
    box(-54, -201, 29, 8, wood)
    if (mill) {
      for (let i = 0; i < 9; i++) {
        let a = -49 + i * 5
        poly(
          i % 2 ? '#cc4926' : '#ffe6aa',
          a,
          -74,
          a + 5,
          -73,
          a + 1,
          -53,
          a - 4,
          -54,
        )
      }
      timber(-50, -52, -50, -4, 5)
      timber(-10, -50, -10, 4, 5)
    }
  })
}
function wheel(t) {
  at(993, 339, 1, () => {
    c.scale(0.82, 1)
    c.rotate(-t * 0.72)
    for (let i = 0; i < 12; i++) {
      c.rotate(Math.PI / 6)
      timber(0, 0, 0, 54, 6)
      box(-10, -60, 22, 10, wood)
      box(-10, -60, 22, 4, '#db9247')
    }
    for (const [r, w, col] of [
      [47, 11, wood],
      [46, 5, '#c98341'],
      [10, 12, wood],
    ]) {
      c.beginPath()
      c.arc(0, 0, r, 0, 7)
      c.strokeStyle = col
      c.lineWidth = w
      c.stroke()
    }
    dot(0, 0, 8, 8, sun)
  })
}
function worker(s, selected) {
  at(s.x, s.y, 1, () => {
    dot(4, 0, 20, 6, '#392b2655')
    if (selected) {
      c.beginPath()
      c.ellipse(0, 0, 24, 9, 0, 0, 7)
      c.strokeStyle = '#fff8b6'
      c.lineWidth = 2
      c.stroke()
    }
    c.scale(s.direction, 1)
    const step = Math.sin(s.stride) * s.direction
    const bend = s.bend
    for (const side of [-1, 1]) {
      // A triangle wave cancels horizontal travel during the planted half-step.
      const x = (Math.asin(step * side) * 550) / (22 * Math.PI)
      const y =
        pathY(s.x + x * s.direction) -
        s.y -
        4 -
        Math.max(0, side * Math.cos(s.stride)) * 7
      line('#283141', 9, 0, -21, x, y)
      dot(x + 2, y, 7, 4, shade)
    }
    c.translate(5 * bend, 9 * bend - Math.abs(step) * 2)
    dot(0, -29, 12, 16, shade)
    dot(0, -31, 11, 14, '#146794')
    box(-10, -24, 20, 4, wood)
    box(2, -24, 5, 4, sun)
    dot(1, -48, 12, 12, wood)
    dot(5, -48, 10, 10, '#ffc075')
    dot(13, -46, 4, 3, '#ec9056')
    dot(9, -49, 1.6, 2, shade)
    dot(0, -56, 13, 9, '#b0211c')
    dot(-3, -60, 10, 6, '#ff5530')
    dot(3, -54, 16, 3, '#e33920')
    dot(-11, -60, 4, 4, sun)
    if (s.loaded) log(25 * bend, -34 + 22 * bend)
    const hand = (s.loaded ? 7 : -step * 11) * (1 - bend) + 25 * bend
    const wrist = -24 + 20 * bend
    c.lineJoin = 'round'
    line(shade, 10, -7, -33, -9 + 15 * bend, -22, hand, wrist)
    line('#fff2cd', 7, -7, -33, -9 + 15 * bend, -22, hand, wrist)
    dot(hand, wrist, 5, 5, '#ffb665')
  })
}
export function renderer(canvas) {
  const layer = document.createElement('canvas')
  layer.width = 3360
  layer.height = 2240
  c = layer.getContext('2d')
  c.scale(2, 2)
  c.translate(200, 200)
  ground()
  c = canvas.getContext('2d')
  c.lineCap = 'round'
  return (time, s, selected, x, y, z) => {
    c.setTransform(
      z,
      0,
      0,
      z,
      canvas.width / 2 - x * z,
      canvas.height / 2 - y * z,
    )
    c.drawImage(layer, -200, -200, 1680, 1120)
    for (let i = 0; i < 115; i++) {
      const b = ((i * 67 + time * (32 + (i % 8))) % 1120) - 200,
        a = bank(b) + 15 + ((i * 29) % 112)
      line('#c4ffea99', 1.8, a, b, a + 8, b - 2, a + 15, b)
    }
    wheel(time)
    for (let i = 0; i < 45; i++) {
      const t = (time * 1.6 + i * 0.137) % 1
      dot(
        1002 + Math.sin(i * 42) * 23 + t * 9,
        393 - 13 * Math.sin(t * 3.14) + t * 18,
        4 * (1 - t),
        3 * (1 - t),
        '#e1fff4cd',
      )
    }
    for (let i = 0; i < 2; i++) {
      const a = i ? 830 : 202,
        b = i ? 112 : 106
      for (let j = 0; j < 7; j++) {
        const d = (time * 17 + j * 10) % 70
        dot(
          a + d * 0.48 + 4 * Math.sin(d / 9),
          b - d,
          4 + d * 0.17,
          6 + d * 0.13,
          'rgba(255,244,218,' + (0.45 - d * 0.006) + ')',
        )
      }
    }
    if (s.source) log(360, 317)
    // Older timber slides up the mill ramp as a new log arrives.
    const arrival = s.loaded && s.x === 880 ? s.bend : 0
    for (let i = Math.min(5, s.delivered) - 1; i >= 0; i--)
      log(910, 394 - (i + arrival) * 8)
    worker(s, selected)
  }
}
