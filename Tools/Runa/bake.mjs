import fs from 'node:fs';
import * as T from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { MeshoptSimplifier as simplify } from 'meshoptimizer';
import { PNG } from 'pngjs';

// Decode embedded artwork without a browser. Three handles the rig and animation.
const file = fs.readFileSync('Runa.glb');
const end = 20 + file.readUInt32LE(12);
const doc = JSON.parse(file.subarray(20, end));
const images = doc.images.map(({ bufferView }) => {
  const { byteOffset, byteLength } = doc.bufferViews[bufferView];
  return PNG.sync.read(file.subarray(end + 8 + byteOffset, end + 8 + byteOffset + byteLength));
});
globalThis.self = globalThis;
globalThis.createImageBitmap = async () => ({ width: 1, height: 1 });
const { scene, animations } = await new GLTFLoader().parseAsync(Uint8Array.from(file).buffer, '');
const mixer = new T.AnimationMixer(scene);
function play(name) {
  mixer.stopAllAction();
  const clip = animations.find((a) => a.name.endsWith('|' + name));
  mixer.clipAction(clip).play();
  return clip.duration;
}
function pose(time) {
  mixer.setTime(time);
  scene.updateMatrixWorld(true);
}
play('Idle');
pose(0);
const output = '../../Assets/Resources/';
const tile = 512,
  pad = 8,
  side = tile + pad * 2;
const atlases = ['Colour', 'Relief'].map(() => new PNG({ width: side * 3, height: side * 2 }));
const slots = new Map();
function slot(material) {
  if (!material.map) return -1;
  const index = doc.materials.findIndex((m) => m.name === material.name);
  if (slots.has(index)) return slots.get(index);
  const id = slots.size;
  if (id >= 6) throw Error('More than six mapped fabrics');
  slots.set(index, id);
  const m = doc.materials[index];
  for (const [k, map] of [m.pbrMetallicRoughness.baseColorTexture, m.normalTexture].entries()) {
    const src = images[doc.textures[map.index].source],
      dst = atlases[k];
    for (let y = -pad; y < tile + pad; y++)
      for (let x = -pad; x < tile + pad; x++) {
        const u = Math.floor((((x + tile) % tile) * src.width) / tile);
        const v = Math.floor((((y + tile) % tile) * src.height) / tile);
        const from = 4 * (u + src.width * v);
        const to = 4 * ((id % 3) * side + x + pad + dst.width * (Math.floor(id / 3) * side + y + pad));
        dst.data.writeUInt32LE(src.data.readUInt32LE(from), to);
      }
  }
  return id;
}
const vertices = [],
  indices = [];
await simplify.ready;
scene.traverse((o) => {
  if (!o.isMesh) return;
  const { position, uv, color } = o.geometry.attributes;
  const dye = o.material.color,
    map = slot(o.material);
  const unique = new Map(),
    local = [],
    xyz = [];
  const ids = Uint32Array.from(
    o.geometry.index?.array ?? Array.from({ length: position.count }, (_, i) => i),
    (i) => {
      const point = o.getVertexPosition(i, new T.Vector3()).applyMatrix4(o.matrixWorld);
      const u = map < 0 ? 0 : uv.getX(i),
        v = map < 0 ? 0 : uv.getY(i);
      const key = [...point, u, v].map((x) => Math.round(x * 1e5)).join(',');
      if (!unique.has(key)) {
        unique.set(key, local.length);
        const c = dye.clone();
        if (color) c.multiply(new T.Color().fromBufferAttribute(color, i));
        // The master is in centimetres, with arms extended along X in bind position.
        const arm = o.material.name === 'linen' ? position.getX(i) * 100 : 0;
        local.push({ o, i, u, v, map, c: c.convertLinearToSRGB(), arm });
        xyz.push(...point);
      }
      return unique.get(key);
    },
  );
  // Keep the outline and trim, simplify the densely sampled cloth and plait.
  const ratio = o.name === 'Drape0' ? 0.32 : o.name.startsWith('mesh_') ? 0.3 : 1;
  const triangles =
    ratio === 1
      ? ids
      : simplify.simplify(ids, new Float32Array(xyz), 3, Math.floor((ids.length * ratio) / 3) * 3, 0.01)[0];
  const lookup = new Map();
  for (const id of triangles) {
    if (!lookup.has(id)) {
      lookup.set(id, vertices.length);
      vertices.push(local[id]);
    }
    indices.push(lookup.get(id));
  }
});
console.log(vertices.length, 'vertices', indices.length / 3, 'triangles');
if (vertices.length > 12000) throw Error('Exceeds resident vertex budget');
const frames = 20;
const buf = Buffer.alloc(12 + 36 + vertices.length * (16 + 6 * (frames + 1)) + indices.length * 2);
let offset = 0;
function byte(n) {
  buf.writeUInt8(n, offset++);
}
function short(n) {
  buf.writeInt16LE(Math.round(n), offset);
  offset += 2;
}
function float(n) {
  buf.writeFloatLE(n, offset);
  offset += 4;
}
for (const n of [vertices.length, indices.length, frames]) {
  buf.writeInt32LE(n, offset);
  offset += 4;
}
for (const side of ['R', 'L'])
  for (const joint of ['UpperArm', 'LowerArm', 'Middle1']) {
    const p = scene.getObjectByName(joint + side).getWorldPosition(new T.Vector3());
    short(p.x * 5600);
    short(p.y * 5600);
    short((p.z - 0.07) * 5600);
  }
for (const { u, v, map, c, arm } of vertices) {
  float(u);
  float(v);
  float(arm);
  for (const n of c.toArray()) byte(Math.round(255 * T.MathUtils.clamp(n, 0, 1)));
  byte(map + 1);
}
for (const i of indices) short(i);
function sample() {
  const p = new T.Vector3();
  for (const { o, i } of vertices) {
    o.getVertexPosition(i, p).applyMatrix4(o.matrixWorld);
    short(p.x * 5600);
    short(p.y * 5600);
    short((p.z - 0.07) * 5600);
  }
}
sample();
const duration = play('Walk');
for (let i = 0; i < frames; i++) {
  pose((duration * i) / frames);
  sample();
}
if (offset !== buf.length) throw Error('Unexpected mesh layout');
fs.writeFileSync(output + 'Runa.bytes', buf);
for (const [i, name] of ['Colour', 'Relief'].entries())
  fs.writeFileSync(output + 'Runa' + name + '.png', PNG.sync.write(atlases[i]));
