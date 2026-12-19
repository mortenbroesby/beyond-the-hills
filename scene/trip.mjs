export const period = 13
export const pathY = (x) =>
  320 + (x - 330) * 0.14 + 85 * Math.sin((Math.PI * (x - 330)) / 550)
export function trip(time) {
  const t = time % period
  const returning = t >= 7.5
  const progress = returning
    ? 1 - (t - 7.5) / 5.5
    : Math.min(1, Math.max(0, (t - 1) / 5.5))
  const x = 330 + 550 * progress
  return {
    x,
    y: pathY(x),
    direction: returning ? -1 : 1,
    source: t < 0.45,
    loaded: t >= 0.45 && t < 7.1,
    delivered: Math.floor(time / period) + Number(t >= 7.1),
    bend:
      t < 1
        ? Math.min(t / 0.45, (1 - t) / 0.55)
        : Math.max(0, Math.min((t - 6.5) / 0.6, (7.5 - t) / 0.4)),
    stride: Math.PI * 22 * progress,
  }
}
