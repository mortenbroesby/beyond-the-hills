const { chromium } = require('playwright-core'),
  fs = require('fs'),
  path = require('path');
(async () => {
  const browser = await chromium.launch({
    channel: 'chrome',
    headless: true,
    args: ['--use-angle=swiftshader'],
  });
  try {
    const p = await browser.newPage({ viewport: { width: 1600, height: 920 } });
    p.on('console', (m) => console.log(m.text().slice(0, 155)));
    p.on('pageerror', (e) => console.log(e.message.slice(0, 260)));
    await p.route('**/*', async (r) => {
      const url = new URL(r.request().url()),
        file = path.resolve('.' + decodeURIComponent(url.pathname));
      if (
        url.hostname !== 'localhost' ||
        !['view', 'node_modules'].some((d) => file.startsWith(path.resolve(d) + '/')) ||
        !fs.existsSync(file)
      )
        return r.abort();
      await r.fulfill({ path: file });
    });
    await p.goto('http://localhost/view/index.html' + (process.argv[2] ? '?outfits' : ''));
    await p.waitForFunction(() => window.ready, {}, { timeout: 240000 });
    for (const [name, args] of process.argv[2]
      ? [['outfits', [1.05, 0.89, 0.12, 0.84]]]
      : [
          ['directions', [0.296, 1.62, 0.059, 0.342]],
          ['full', [1.04, 0.89, 0.12, 1]],
          ['scale', [2.3, 0.86, 0.615, 1.07]],
        ]) {
      await p.evaluate((a) => show(...a), args);
      const png = await p.evaluate(() => document.querySelector('canvas').toDataURL('image/png'));
      fs.writeFileSync(name + '.png', Buffer.from(png.split(',')[1], 'base64'));
      console.log(name);
    }
  } finally {
    await browser.close();
  }
})();
