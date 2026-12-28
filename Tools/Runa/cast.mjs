// The same bone indices address the T-pose, two-weight mesh and shared motion.
import assert from 'node:assert/strict';
import fs from 'node:fs';
import * as T from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
import { PNG } from 'pngjs';

const depths = { Marta: 1.095, Erik: 1.18, Liv: 1, Nils: 1.14, Signe: 1.04, Ida: 1.17, Oskar: 1.21, Freja: 1.055, Astrid: 1, Ingrid: 1.095, Leif: 1.245, Merchant: 1.095, Alva: 1.055, Tor: 1.175, Birk: 1.255, Rune: 1.18, Solveig: 1.095, Surveyor: 1.045 };
export const names = Object.keys(depths);
export const columns = 4;
export const rows = Math.ceil((9 + names.length) / columns);
// Runa stands .972 units high. Match her .953-unit body before the
// village applies its existing per-character stature factors.
const scale = .574, frames = 32;
// Both games and models face +Z. Reflect X into Unity's left-handed
// coordinates so the plait and pouch stay on their drawn sides.
function vector(buffer, p, depth = 1) {
  for (const value of [-p.x, p.y, p.z * depth]) buffer.push(Math.round(value * 10000 * scale));
}
function motion(scene, mixer, animations, bones) {
  const values = [frames, bones.length];
  for (const bone of bones) values.push(bones.indexOf(bone.parent));
  for (const name of ['Idle', 'Walk', 'Run']) {
    mixer.stopAllAction();
    const clip = animations.find(a => a.name === name);
    mixer.clipAction(clip).play();
    for (let i = 0; i < frames; i++) {
      mixer.setTime(i * clip.duration / frames);
      vector(values, bones[0].position);
      for (const { quaternion: q } of bones)
        for (const v of [q.x, -q.y, -q.z, q.w]) values.push(Math.round(32767 * v));
    }
  }
  mixer.stopAllAction();
  scene.updateMatrixWorld(true);
  const bytes = Buffer.alloc(values.length * 2);
  values.forEach((v, i) => bytes.writeInt16LE(v, 2 * i));
  return bytes;
}

export async function bakeCast(source, mixer, animations, output, copyTile) {
  const skeleton = source.getObjectByName('Hands').skeleton.bones;
  const shared = motion(source, mixer, animations, skeleton);
  fs.writeFileSync(output + 'VillageMotion.bytes', shared);
  for (const [slot, name] of names.entries()) {
    const file = fs.readFileSync('../../art/village-cast/' + name + '.glb');
    const { scene, parser, animations: clips } = await new GLTFLoader().parseAsync(Uint8Array.from(file).buffer, '');
    const bones = scene.getObjectByName('Hands').skeleton.bones;
    assert.deepEqual(bones.map(b => b.name), skeleton.map(b => b.name));
    assert.deepEqual(motion(scene, new T.AnimationMixer(scene), clips, bones), shared);
    const tile = 9 + slot;
    const doc = parser.json, material = doc.materials[0];
    const start = 28 + file.readUInt32LE(12);
    for (const [k, map] of [material.pbrMetallicRoughness.baseColorTexture, material.normalTexture].entries()) {
      const view = doc.bufferViews[doc.images[doc.textures[map.index].source].bufferView];
      const at = start + view.byteOffset;
      copyTile(tile, k, PNG.sync.read(file.subarray(at, at + view.byteLength)));
    }

    const vertices = [], indices = [], bind = [];
    // Preserve village depth in profile, especially Erik’s broad build.
    const depth = depths[name];
    for (const bone of bones) vector(bind, bone.getWorldPosition(new T.Vector3()), depth);
    scene.traverse(mesh => {
      if (!mesh.isMesh) return;
      const { position, uv, color, skinIndex, skinWeight } = mesh.geometry.attributes;
      const wool = ['Shirt', 'Sleeves', 'Panels'].includes(mesh.name) ||
        (['Nils', 'Ida', 'Oskar', 'Freja', 'Ingrid', 'Leif', 'Alva', 'Tor', 'Birk', 'Rune', 'Solveig', 'Surveyor'].includes(name) && ['Cuff', 'Collar'].includes(mesh.name));
      const base = vertices.length;
      for (let i = 0; i < position.count; i++) {
        const point = [];
        vector(point, new T.Vector3().fromBufferAttribute(position, i), depth);
        const c = new T.Color().fromBufferAttribute(color, i).convertLinearToSRGB();
        vertices.push({ point, c, u: uv.getX(i), v: uv.getY(i),
          primary: skinIndex.getX(i) | (wool ? 128 : 0),
          other: skinIndex.getY(i), weight: skinWeight.getY(i) });
      }
      const triangles = mesh.geometry.index.array;
      for (let i = 0; i < triangles.length; i += 3)
        indices.push(base + triangles[i], base + triangles[i + 2], base + triangles[i + 1]);
      // Keep the inside of a split tunic visible when bending. Unity rebuilds
      // normals, so the reverse faces need separate vertices on the same folds.
      if (mesh.name === 'Panels') {
        const lining = vertices.length;
        for (let i = base; i < lining; i++) {
          const v = vertices[i];
          vertices.push({ ...v, c: v.c.clone().multiplyScalar(.76) });
        }
        for (const index of triangles) indices.push(lining + index);
      }
    });
    assert(vertices.length <= 12000);
    const bytes = Buffer.alloc(12 + bind.length * 2 + vertices.length * 16 + indices.length * 2);
    let at = 0;
    for (const n of [vertices.length, indices.length, tile]) at = bytes.writeInt32LE(n, at);
    for (const n of bind) at = bytes.writeInt16LE(n, at);
    for (const { point, c, primary, other, weight, u, v } of vertices) {
      for (const n of point) at = bytes.writeInt16LE(n, at);
      for (const channel of c.toArray()) at = bytes.writeUInt8(Math.round(channel * 255), at);
      at = bytes.writeUInt8(primary, at);
      at = bytes.writeUInt8(other, at);
      at = bytes.writeUInt8(Math.round(weight * 255), at);
      for (const n of [u, v]) at = bytes.writeUInt16LE(Math.round(n * 65535), at);
    }
    for (const index of indices) at = bytes.writeUInt16LE(index, at);
    assert.equal(at, bytes.length);
    fs.writeFileSync(output + name + '.bytes', bytes);
    console.log(name, vertices.length, 'vertices', indices.length / 3, 'triangles', at, 'bytes');
  }
}
