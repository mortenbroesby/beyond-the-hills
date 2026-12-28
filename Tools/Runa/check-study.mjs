// Run from Tools/Runa after npm ci. Textures stay embedded, no GPU required.
import assert from 'node:assert/strict';
import fs from 'node:fs';
import { AnimationMixer, LoopOnce, Quaternion, Vector3 } from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

const folder = new URL('../../art/runa-study/', import.meta.url);
globalThis.self = globalThis;
globalThis.createImageBitmap = async () => ({ width: 1, height: 1 });
for (const file of ['Runa-rig.glb', 'Runa-low-rig.glb']) {
  const bytes = fs.readFileSync(new URL(file, folder));
  const { scene, animations, parser } = await new GLTFLoader().parseAsync(Uint8Array.from(bytes).buffer, '');
  assert(parser.json.images.every(image => image.bufferView !== undefined && !image.uri));
  const node = name => scene.getObjectByName(name);
  const position = name => node(name).getWorldPosition(new Vector3());
  let vertices = 0;
  let triangles = 0;
  scene.traverse(mesh => {
    if (!mesh.isMesh) return;
    assert(mesh.isSkinnedMesh && mesh.material.map && mesh.material.normalMap, mesh.name);
    const { position, skinWeight, skinIndex } = mesh.geometry.attributes;
    vertices += position.count;
    triangles += mesh.geometry.index.count / 3;
    for (let i = 0; i < position.count; i++) {
      let sum = 0;
      for (let j = 0; j < 4; j++) {
        const weight = skinWeight.getComponent(i, j);
        assert(weight >= 0 && skinIndex.getComponent(i, j) < mesh.skeleton.bones.length);
        sum += weight;
      }
      assert(Math.abs(sum - 1) < 1e-5);
    }
  });
  if (file.includes('low')) assert(vertices < 12000);
  for (const side of ['L', 'R']) {
    for (const digit of ['Thumb', 'Index', 'Middle', 'Ring', 'Little']) {
      assert.equal(node(digit + side).parent, node('Wrist' + side));
      assert.equal(node(digit + 'Tip' + side).parent, node(digit + side));
    }
    const wrist = position('Wrist' + side);
    assert(Math.abs(wrist.y - position('Upper' + side).y) < .005);
    assert((side === 'L' ? wrist.x : -wrist.x) > .55);
  }
  const mixer = new AnimationMixer(scene);
  const clips = Object.fromEntries(animations.map(clip => [clip.name, clip]));
  assert(clips.Run.duration < clips.Walk.duration);
  for (const name of ['Idle', 'Walk', 'Run', 'Wave']) {
    const clip = clips[name];
    assert(clip && clip.duration > 0);
    for (const track of clip.tracks) {
      assert(track.values.every(Number.isFinite));
      if (name === 'Wave') continue;
      const n = track.getValueSize();
      for (let j = 0; j < n; j++) {
        assert(Math.abs(track.values[j] - track.values[track.values.length - n + j]) < 1e-5, track.name);
      }
    }
    const action = mixer.clipAction(clip).reset().setLoop(LoopOnce, 1);
    action.clampWhenFinished = true;
    action.play();
    const support = new Set();
    let raised = false;
    let flights = 0;
    const sway = [], roll = [], lean = [];
    const hands = [[], []];
    const boots = node('Boots');
    for (let frame = 0; frame < 32; frame++) {
      mixer.setTime(clip.duration * frame / 32);
      scene.updateMatrixWorld(true);
      if (name === 'Wave' && position('WristL').y > position('Head').y) {
        raised ||= ['Index', 'Middle', 'Ring', 'Little'].every(digit =>
          Math.abs(node(digit + 'TipL').quaternion.z) < .02);
      }
      if (frame === 0 && (name === 'Idle' || name === 'Run')) {
        assert(Math.abs(node('LittleTipL').quaternion.z) > Math.abs(node('IndexTipL').quaternion.z));
      }
      if (name === 'Run' && frame === 12) {
        // A fingertip weighted to the thumb produces a spike as the fist closes.
        const hand = node('Hands');
        const index = hand.geometry.index.array;
        const rest = hand.geometry.attributes.position;
        const posed = Array.from({ length: rest.count }, (_, i) => hand.getVertexPosition(i, new Vector3()));
        const a = new Vector3(), b = new Vector3();
        for (let i = 0; i < index.length; i++) {
          const u = index[i], v = index[i % 3 === 2 ? i - 2 : i + 1];
          if (Math.abs(rest.getX(u)) < .72) continue;
          const length = a.fromBufferAttribute(rest, u).distanceTo(b.fromBufferAttribute(rest, v));
          assert(posed[u].distanceTo(posed[v]) < length * 2 + .006, 'stretched fingertip');
        }
      }
      if (name === 'Wave') continue;
      if (name === 'Run') {
        for (const [i, side] of ['L', 'R'].entries()) {
          const direction = position('Middle' + side).sub(position('Wrist' + side));
          hands[i].push(Math.atan2(direction.z, -direction.y));
        }
      }
      sway.push(position('Pelvis').x);
      roll.push(node('AnkleL').getWorldQuaternion(new Quaternion()).x);
      lean.push(position('Throat').z - position('Spine').z);
      const soles = [Infinity, Infinity];
      const p = new Vector3();
      for (let i = 0; i < boots.geometry.attributes.position.count; i++) {
        boots.getVertexPosition(i, p);
        const side = boots.geometry.attributes.position.getX(i) > 0 ? 1 : 0;
        soles[side] = Math.min(soles[side], p.y);
      }
      const clearance = Math.min(...soles);
      assert(clearance > -.006, name + ' below ground ' + soles);
      if (name === 'Run' && clearance > .006) {
        flights++;
        continue;
      }
      assert(clearance <= .006, name + ' ground ' + soles);
      if (name === 'Idle') assert(Math.max(...soles) < .006);
      if (Math.abs(soles[0] - soles[1]) > .025) support.add(soles[0] < soles[1] ? 'R' : 'L');
      if (name === 'Walk' && (frame === 0 || frame === 16)) {
        const span = joint => position(joint + 'L').z - position(joint + 'R').z;
        assert(span('Ankle') * span('Wrist') < 0);
      }
    }
    if (name === 'Run') {
      assert.equal(support.size, 2);
      // Compare profile swing against the other hand half a stride later.
      const [left, right] = hands;
      assert(Math.max(...left) - Math.min(...left) > .8);
      for (let i = 0; i < left.length; i++) {
        assert(Math.abs(left[i] - right[(i + left.length / 2) % left.length]) < .1);
      }
      assert(flights >= 2 && flights < 24);
      assert(Math.min(...lean) > .05);
    }
    if (name === 'Walk') {
      assert(Math.min(...sway) < -.01 && Math.max(...sway) > .01);
      assert(Math.min(...roll) < -.1 && Math.max(...roll) > .2);
      assert.equal(support.size, 2);
      for (const bone of ['Plait2', 'MantleBack']) {
        const track = clip.tracks.find(track => track.name === bone + '.quaternion');
        assert(track.values.some((x, i) => Math.abs(x - track.values[i % 4]) > .005));
      }
    }
    if (name === 'Wave') assert(raised);
    mixer.stopAllAction();
  }
  console.log(file, { vertices, triangles, clips: Object.keys(clips) });
}
