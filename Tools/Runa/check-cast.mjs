// Run from Tools/Runa after npm ci. Compare editable masters with Runa's rig.
import assert from 'node:assert/strict';
import fs from 'node:fs';
import { names } from './cast.mjs';
import { AnimationMixer, Vector3 } from 'three';
import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';

globalThis.self = globalThis;
globalThis.createImageBitmap = async () => ({ width: 1, height: 1 });
function read(path) {
  const bytes = fs.readFileSync(new URL('../../art/' + path + '.glb', import.meta.url));
  return new GLTFLoader().parseAsync(Uint8Array.from(bytes).buffer, '');
}
const runa = await read('runa-study/Runa-low-rig');
const hierarchy = mesh => mesh.skeleton.bones.map(b => [b.name, b.parent.isBone ? b.parent.name : null]);
const rig = hierarchy(runa.scene.getObjectByName('Hands'));
for (const name of names) {
  const { scene, animations, parser } = await read('village-cast/' + name);
  const node = id => scene.getObjectByName(id);
  assert(parser.json.images.every(image => image.bufferView !== undefined && !image.uri));
  let vertices = 0;
  scene.traverse(mesh => {
    if (!mesh.isMesh) return;
    assert(mesh.isSkinnedMesh && mesh.material.map && mesh.material.normalMap, mesh.name);
    assert.deepEqual(hierarchy(mesh), rig);
    const { position, skinWeight, skinIndex } = mesh.geometry.attributes;
    vertices += position.count;
    for (let i = 0; i < position.count; i++) {
      let sum = 0;
      for (let j = 0; j < 4; j++) {
        const weight = skinWeight.getComponent(i, j);
        assert(weight >= 0 && skinIndex.getComponent(i, j) < rig.length);
        if (j >= 2) assert.equal(weight, 0);
        sum += weight;
      }
      assert(Math.abs(sum - 1) < 1e-5);
    }
  });
  assert(vertices <= 12000);
  const hand = node('Hands');
  const rest = hand.geometry.attributes.position;
  for (const side of ['L', 'R']) {
    const joint = part => node(part + side).getWorldPosition(new Vector3());
    assert(Math.abs(joint('Upper').y - joint('Wrist').y) < .005);
    // Measure both palm pads in a narrow section halfway to the knuckles.
    const center = joint('Wrist').lerp(joint('Middle'), .55);
    const heights = [];
    for (let i = 0; i < rest.count; i++) {
      if (Math.abs(rest.getX(i) - center.x) < .012 && Math.abs(rest.getZ(i)) < .032)
        heights.push(rest.getY(i));
    }
    const depth = Math.max(...heights) - Math.min(...heights);
    // Marta retains the traveller's flatter open hand in the bind pose.
    const flat = name === 'Marta';
    assert(depth > (flat ? .03 : .05) && depth < .065, name + side + ' palm thickness');
    if (!flat) assert(joint('Index').y - joint('Little').y > .008, name + side + ' palm arch');
  }
  const mixer = new AnimationMixer(scene);
  for (const id of ['Idle', 'Walk', 'Run', 'Wave']) {
    const clip = animations.find(c => c.name === id);
    const source = runa.animations.find(c => c.name === id);
    assert.equal(clip.duration, source.duration);
    assert.deepEqual(clip.tracks, source.tracks.filter(t => t.name.endsWith('.quaternion') || t.name.endsWith('.position')));
    const action = mixer.clipAction(clip).play();
    const sole = node('Soles');
    const posed = Array.from({ length: rest.count }, () => new Vector3());
    const a = new Vector3(), b = new Vector3();
    const index = hand.geometry.index.array;
    const p = new Vector3();
    for (let frame = 0; frame < 32; frame++) {
      mixer.setTime(clip.duration * frame / 32);
      scene.updateMatrixWorld(true);
      let floor = Infinity;
      for (let i = 0; i < sole.geometry.attributes.position.count; i++)
        floor = Math.min(floor, sole.getVertexPosition(i, p).y);
      assert(floor > -.006 && (id === 'Run' || floor < .006), [name, id, frame, floor].join(' '));
      // Check both hands for stretched triangles as fingers close and reopen.
      posed.forEach((v, i) => hand.getVertexPosition(i, v));
      for (let i = 0; i < index.length; i++) {
        const u = index[i], v = index[i % 3 === 2 ? i - 2 : i + 1];
        if (Math.abs(rest.getX(u)) < .67) continue;
        const length = a.fromBufferAttribute(rest, u).distanceTo(b.fromBufferAttribute(rest, v));
        assert(posed[u].distanceTo(posed[v]) < length * 2 + .006, name + ' ' + id + ' stretched finger');
      }
    }
    action.stop();
  }
  console.log(name, vertices, rig.length);
}
