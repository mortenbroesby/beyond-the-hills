import test from 'node:test'
import assert from 'node:assert/strict'
import { trip, period } from './scene/trip.mjs'

test('three deliveries each move a single log through the bend and return empty', () => {
  let last = 0
  for (let n = 0; n < 3; n++) {
    const start = n * period
    assert.equal(trip(start).source, true)
    for (let i = 0; i < period * 60; i++) {
      const s = trip(start + i / 60)
      assert.equal(Number(s.source) + Number(s.loaded) + s.delivered, n + 1)
      assert.ok(s.delivered === last || s.delivered === last + 1)
      if (s.x > 335 && s.x < 870) assert.equal(s.loaded, s.direction === 1)
      last = s.delivered
    }
    assert.equal(last, n + 1)
    assert.equal(trip(start + 4).loaded, true)
    assert.ok(trip(start + 4).y > 420)
    assert.equal(trip(start + period).x, 330)
  }
})
