const fs = require('node:fs')
const esbuild = require('esbuild')

// These three modules carry the same MIT notice. Ship it with the local worker.
const license = fs.readFileSync('node_modules/workbox-core/LICENSE', 'utf8')
esbuild.buildSync({
  entryPoints: ['worker.js'],
  outfile: '../valley-cache.js',
  bundle: true,
  minify: true,
  target: 'es2020',
  banner: {js: '/*! Workbox\n' + license + '*/'}
})
