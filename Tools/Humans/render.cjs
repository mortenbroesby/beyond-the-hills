const { chromium } = require('playwright-core'),
  fs = require('fs'),
  path = require('path');
(async () => {
  const browser = await chromium.launch({ channel: 'chrome', headless: true });
  try {
    const p = await browser.newPage();
    p.on('pageerror', (e) => console.error(e));
    p.on('console', (m) => {
      if (m.type() === 'error') console.error(m.text());
    });
    await p.route('**/*', (r) => {
      const url = new URL(r.request().url()),
        file = path.resolve('.' + decodeURIComponent(url.pathname));
      if (
        url.host !== 'localhost' ||
        !['view', 'node_modules'].some((dir) => file.startsWith(path.resolve(dir) + '/')) ||
        !fs.existsSync(file)
      )
        return r.abort();
      return r.fulfill({ path: file });
    });
    await p.goto('http://localhost/view/index.html');
    await p.waitForFunction(() => !!window.show, null, { timeout: 90000 });
    async function shot(name, ...args) {
      const data = await p.evaluate((a) => show(...a), args);
      fs.writeFileSync(name + '.png', Buffer.from(data, 'base64'));
      console.log(name);
    }
    const width = +process.env.WIDTH || 1440;
    await shot('Faces', width, 0.32, 1.56, 0.418, 0.05, 0.04, 0);
    for (const [name, angle] of [
      ['Front', 0.28],
      ['Rear', 3.04],
      ['Side', 1.57],
    ])
      await shot(name, width, 1.025, 0.91, 1.12, angle, 0.1, 0.16);
    await shot('Play', width, 2.85, 0.89, 1.28, -0.48, 0.615, 0.15);
    if (process.env.FRAMES)
      for (let i = 0; i < 60; i++) {
        await shot(
          'Frame' + String(i).padStart(2, '0'),
          960,
          1.03,
          0.91,
          1.19,
          0.46 + 0.75 * Math.sin((i * Math.PI) / 30),
          0.13,
          i / 30,
          i / 60,
        );
        await shot('Look' + String(i).padStart(2, '0'), 960, 0.32, 1.56, 0.418, 0.04, 0.04, 0.04, i / 60);
      }
  } finally {
    await browser.close();
  }
})();
