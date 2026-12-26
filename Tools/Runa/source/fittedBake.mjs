import * as T from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import fs from 'node:fs';
import { dress } from './fitted.mjs';
let g = await new GLTFLoader().parseAsync(new Uint8Array(fs.readFileSync('AnimatedWoman.glb')).buffer, '');
let { cloak, braid } = dress(g.scene);
g.scene.updateMatrixWorld(true);
for (let o of [cloak, braid]) console.log(new T.Box3().setFromObject(o));
import { GLTFExporter } from 'three/addons/exporters/GLTFExporter.js';
globalThis.FileReader = class {
  async readAsArrayBuffer(blob) {
    this.result = await blob.arrayBuffer();
    this.onloadend();
  }
};
cloak.name = 'Mantle';
braid.name = 'Braid';
import { fabric, cuffs } from './fabric.mjs';
fabric(g.scene, cloak);
cuffs(g.scene);
import { drape } from './drape.mjs';
drape(g.scene, cloak, g.animations);
fs.writeFileSync(
  'cloth.glb',
  Buffer.from(await new GLTFExporter().parseAsync(g.scene, { binary: true, animations: g.animations })),
);
