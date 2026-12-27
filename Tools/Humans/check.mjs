import { rig, motion } from './view/rig.mjs';
let sample;
import assert from 'node:assert/strict';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import fs from 'node:fs';
globalThis.self = globalThis;
globalThis.createImageBitmap = async () => ({ width: 1, height: 1 });
globalThis.ProgressEvent = class {};
const l = new GLTFLoader();
for (const path of ['Runa.glb', 'Female_Ranger.gltf', 'Female_Peasant.gltf', 'Male_Peasant.gltf']) {
  let data = fs.readFileSync('view/' + path);
  if (path !== 'Runa.glb') {
    const doc = JSON.parse(data);
    for (let b of doc.buffers)
      b.uri = 'data:application/octet-stream;base64,' + fs.readFileSync('view/' + b.uri).toString('base64');
    for (let i of doc.images) i.uri = 'data:image/png;base64,QQ==';
    data = JSON.stringify(doc);
  }
  let { scene, animations } = await l.parseAsync(
    typeof data === 'string' ? data : Uint8Array.from(data).buffer,
    '',
  );
  scene.updateMatrixWorld(true);
  if (animations.length) {
    sample = motion({ scene, animations });
    continue;
  }
  const pose = rig(scene);
  let first,
    prev,
    max = 0,
    jump = 0;
  const stance = [null, null];
  for (let i = 0; i <= 120; i++) {
    const p = i / 120;
    const { error, joints } = pose(p, sample(p), 0.33 * Math.sin(p * 2 * Math.PI));
    max = Math.max(error, max);
    if (i === 0) first = joints;
    if (prev) jump = Math.max(jump, ...prev.map((v, k) => v.distanceTo(joints[k])));
    prev = joints;
    for (const [k, side] of ['l', 'r'].entries()) {
      const t = (p + k * 0.5) % 1;
      if (t > 0.56) {
        stance[k] = null;
        continue;
      }
      const foot = scene.getObjectByName('foot_' + side).matrixWorld.elements;
      const planted = foot[14] + (t * 0.396) / 0.56;
      if (stance[k] !== null) assert(Math.abs(planted - stance[k]) < 0.00001);
      stance[k] = planted;
    }
    if (i === 120) {
      const closure = Math.max(...first.map((v, k) => v.distanceTo(joints[k])));
      console.log(path, { max, closure, jump });
      assert(max < 0.00001 && closure < 0.00001 && jump < 0.05);
    }
  }
}
