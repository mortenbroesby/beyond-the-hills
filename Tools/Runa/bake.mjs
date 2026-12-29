import { bakeCast, columns, rows } from './cast.mjs';
import fs from 'node:fs';
import * as T from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import jpeg from 'jpeg-js';
import { PNG } from 'pngjs';

// Decode embedded artwork without a browser. Three handles the rig and animation.
const file = fs.readFileSync('../../art/runa-study/Runa-low-rig.glb');
const end = 20 + file.readUInt32LE(12);
const doc = JSON.parse(file.subarray(20, end));
const images = doc.images.map(({ bufferView, mimeType }) => {
  const { byteOffset, byteLength } = doc.bufferViews[bufferView];
  const bytes = file.subarray(end + 8 + byteOffset, end + 8 + byteOffset + byteLength);
  return mimeType === 'image/jpeg' ? jpeg.decode(bytes) : PNG.sync.read(bytes);
});
globalThis.self = globalThis;
globalThis.createImageBitmap = async () => ({ width: 1, height: 1 });
const { scene, animations } = await new GLTFLoader().parseAsync(Uint8Array.from(file).buffer, '');
const mixer = new T.AnimationMixer(scene);
function play(name) {
  mixer.stopAllAction();
  const clip = animations.find((a) => a.name === name);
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
if (Math.max(columns, rows) * side > 4096) throw Error('Resident atlas exceeds the Unity import limit');
const atlases = ['Colour', 'Relief'].map(() => new PNG({ width: side * columns, height: side * rows }));
// The equipment renderer substitutes the mantle tile with wool or leather.
const fabrics = ['Mantle', 'Face', 'Tunic', 'Boots', 'Mane', 'Hands', 'Neck', 'Brass', 'Skirt'];
const slots = new Map(fabrics.map((name, i) => [scene.getObjectByName(name).material, i]));
const copied = new Set();
function slot(material) {
  const id = slots.get(material);
  if (id === undefined) throw Error('Missing fabric ' + material.name);
  if (copied.has(id)) return id;
  copied.add(id);
  const index = doc.materials.findIndex((m) => m.name === material.name);
  const m = doc.materials[index];
  for (const [k, map] of [m.pbrMetallicRoughness.baseColorTexture, m.normalTexture].entries()) {
    copyTile(id, k, images[doc.textures[map.index].source]);
  }
  return id;
}
function copyTile(id, k, src) {
  const dst = atlases[k];
  for (let y = -pad; y < tile + pad; y++)
    for (let x = -pad; x < tile + pad; x++) {
      const u = Math.floor((((x + tile) % tile) * src.width) / tile);
      const v = Math.floor((((y + tile) % tile) * src.height) / tile);
      const from = 4 * (u + src.width * v);
      const to = 4 * ((id % columns) * side + x + pad + dst.width * (Math.floor(id / columns) * side + y + pad));
      dst.data.writeUInt32LE(src.data.readUInt32LE(from), to);
    }
}
const vertices = [],
  indices = [];
// Signed distances are the shared work rig's shoulder, elbow, wrist, palm and tip markers.
function armMark(mesh, x) {
  if (!['Sleeves', 'Hands', 'Nails'].includes(mesh.name)) return 0;
  const px = Math.abs(x) / .00175;
  const anchors = [[62, .08], [86, .16], [212, .35], [346, .58], [407, .68], [451, .81]];
  for (let j = 1; j < anchors.length; j++) {
    const [start, a] = anchors[j - 1], [end, b] = anchors[j];
    if (px <= end) return Math.sign(x) * T.MathUtils.mapLinear(px, start, end, a, b);
  }
  return Math.sign(x) * .81;
}

// Shape the rest face in bind-space metres, then export only the vertices
// that move in a smile. Both use the same lip seam and painted freckles.
const smile = [];
function sculptFace(position, base) {
  for (let i = 0; i < position.count; i++) {
    const x = position.getX(i), y = position.getY(i), z = position.getZ(i);
    if (z < .06) continue;
    const mask = (cx, cy, width, height) =>
      Math.exp(-(((Math.abs(x) - cx) / width) ** 2 + ((y - cy) / height) ** 2));
    const corner = mask(.025, 1.482, .012, .015);
    const cheek = mask(.037, 1.517, .019, .021);
    const brow = mask(.016, 1.562, .019, .013);
    const lid = mask(.032, 1.537, .017, .008);
    const side = Math.sign(x);
    position.setXYZ(i, x + side * .001 * corner,
      y + .0013 * corner + .0065 * brow, z + .001 * cheek);

    const shift = [side * .0024 * corner,
      .0036 * corner + .0027 * cheek + .0016 * lid,
      .0022 * cheek - .001 * corner].map(v => Math.round(v * 5600));
    if (shift.some(Boolean)) smile.push([base + i, ...shift]);
  }
}

scene.traverse((o) => {
  if (!o.isMesh) return;
  const { position, uv, color } = o.geometry.attributes;
  if (o.name === 'Face') sculptFace(position, vertices.length);
  const map = slot(o.material);
  const base = vertices.length;
  for (let i = 0; i < position.count; i++) {
    const c = o.material.color.clone();
    if (color) c.multiply(new T.Color().fromBufferAttribute(color, i));
    vertices.push({ o, i, u: uv.getX(i), v: uv.getY(i), map,
      c: c.convertLinearToSRGB(), arm: armMark(o, position.getX(i)) });
  }
  for (const id of o.geometry.index.array) indices.push(base + id);
});
console.log(vertices.length, 'vertices', indices.length / 3, 'triangles');
if (vertices.length > 12000) throw Error('Exceeds resident vertex budget');
const frames = 20;
const buf = Buffer.alloc(12 + 36 + vertices.length * (16 + 6 * (2 * frames + 1)) + indices.length * 2 + 2 + smile.length * 8);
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
  for (const joint of ['Upper', 'Elbow', 'Middle']) {
    const p = scene.getObjectByName(joint + side).getWorldPosition(new T.Vector3());
    short(p.x * 5600);
    short(p.y * 5600);
    short(p.z * 5600);
  }
for (const { u, v, map, c, arm } of vertices) {
  float(u);
  float(v);
  float(arm);
  for (const n of c.toArray()) byte(Math.round(255 * T.MathUtils.clamp(n, 0, 1)));
  byte(map + 1);
}
for (const i of indices) short(i);
// Keep the source shoulder beat and the slightly later wrist reversal.
// Aim the bones before skinning so the sleeve, hand and nails move together.
function runningArms() {
  const restore = [];
  for (const side of ['L', 'R']) {
    const upper = scene.getObjectByName('Upper' + side);
    const elbow = scene.getObjectByName('Elbow' + side);
    const wrist = scene.getObjectByName('Wrist' + side);
    const sign = side === 'L' ? 1 : -1;
    const position = (bone) => bone.getWorldPosition(new T.Vector3());
    const pitch = (v) => Math.atan2(v.z, -v.y);
    const swing = pitch(position(elbow).sub(position(upper)));
    const follow = pitch(position(wrist).sub(position(elbow)));
    function aim(bone, end, angle, outward) {
      restore.push([bone, bone.quaternion.clone()]);
      const from = position(end).sub(position(bone)).normalize();
      const to = new T.Vector3(sign * outward, -Math.cos(angle), Math.sin(angle)).normalize();
      const turn = new T.Quaternion().setFromUnitVectors(from, to);
      const parent = bone.parent.getWorldQuaternion(new T.Quaternion());
      bone.quaternion.premultiply(parent.clone().invert().multiply(turn).multiply(parent));
    }
    const forward = T.MathUtils.smoothstep(swing, -1.35, .18);
    aim(upper, elbow, .75 * swing + .22, .29 - .09 * forward);
    aim(elbow, wrist, 1.28 * follow + .70, .04 - .38 * forward);
  }
  scene.updateMatrixWorld(true);
  return () => {
    for (const [bone, rotation] of restore) bone.quaternion.copy(rotation);
  };
}
function sample() {
  const p = new T.Vector3();
  for (const { o, i } of vertices) {
    o.getVertexPosition(i, p).applyMatrix4(o.matrixWorld);
    short(p.x * 5600);
    short(p.y * 5600);
    short(p.z * 5600);
  }
}
sample();
for (const name of ['Walk', 'Run']) {
  const duration = play(name);
  for (let i = 0; i < frames; i++) {
    pose((duration * i) / frames);
    const restore = name === 'Run' ? runningArms() : null;
    sample();
    restore?.();
  }
}
short(smile.length);
for (const delta of smile) for (const n of delta) short(n);
if (offset !== buf.length) throw Error('Unexpected mesh layout');
fs.writeFileSync(output + 'Runa.bytes', buf);
await bakeCast(scene, mixer, animations, output, copyTile);
for (const [i, name] of ['Colour', 'Relief'].entries())
  fs.writeFileSync(output + 'Runa' + name + '.png', PNG.sync.write(atlases[i]));
