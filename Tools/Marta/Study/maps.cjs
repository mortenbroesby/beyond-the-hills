// Render paint layers and derive tangent normals. The resident shader addresses
// padded 512px tiles, so put the study material in slot zero of its own atlas.
const fs = require('node:fs');
const { Resvg } = require('@resvg/resvg-js');
const { PNG } = require('pngjs');
const dir = process.argv[2];
fs.mkdirSync(dir, { recursive: true });
function render(layer) {
  const img = new Resvg(fs.readFileSync(__dirname + '/Runa' + layer + '.svg')).render();
  if (img.width !== 512 || img.height !== 512) throw Error('Expected 512px face layer');
  fs.writeFileSync(dir + '/' + layer + '.png', img.asPng());
  return img.pixels;
}
const colour = render('Colour'),
  height = render('Height');
const normal = new PNG({ width: 512, height: 512 });
const clamp = (i) => Math.max(0, Math.min(511, i));
const h = (x, y) => height[(clamp(y) * 512 + clamp(x)) * 4] / 255;
for (let y = 0; y < 512; y++)
  for (let x = 0; x < 512; x++) {
    const dx = 2 * (h(x - 1, y) - h(x + 1, y)),
      dy = 2 * (h(x, y - 1) - h(x, y + 1));
    const scale = 127.5 / Math.hypot(dx, dy, 1);
    normal.data.set([dx, dy, 1].map((n) => Math.round(127.5 + n * scale)).concat(255), 4 * (y * 512 + x));
  }
fs.writeFileSync(dir + '/Normal.png', PNG.sync.write(normal));
for (const [name, data] of [
  ['Skin', colour],
  ['Relief', normal.data],
]) {
  const atlas = new PNG({ width: 1584, height: 1056 });
  for (let y = 0; y < 528; y++)
    for (let x = 0; x < 528; x++) {
      const src = 4 * (clamp(y - 8) * 512 + clamp(x - 8));
      atlas.data.set(data.subarray(src, src + 4), 4 * (y * 1584 + x));
    }
  fs.writeFileSync(dir + '/' + name + '.png', PNG.sync.write(atlas));
}
