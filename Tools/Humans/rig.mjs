import * as T from 'three';
const V = (...a) => new T.Vector3(...a),
  Q = () => new T.Quaternion(),
  pos = (b) => b.getWorldPosition(V());
const { sin, cos, PI, sqrt } = Math,
  tau = PI * 2;
const relative = (a, b) => a.clone().multiply(b.clone().invert());
function rotate(b, q) {
  const parent = b.parent.getWorldQuaternion(Q());
  b.quaternion.premultiply(parent.clone().invert().multiply(q).multiply(parent));
}
function aim(b, child, axis) {
  rotate(b, Q().setFromUnitVectors(pos(child).sub(pos(b)).normalize(), axis.normalize()));
}
function tilt(b, x, y, z) {
  rotate(b, Q().setFromEuler(new T.Euler(x, y, z)));
}

// Read only motion from the existing Runa master. No source body is drawn.
export function motion({ scene, animations }) {
  const mixer = new T.AnimationMixer(scene);
  const walk = animations.find((a) => a.name.endsWith('|Walk'));
  mixer.clipAction(walk).play();
  const get = (name) => scene.getObjectByName(name);
  function sample(phase) {
    mixer.setTime(phase * walk.duration);
    const q = (name) => get(name).getWorldQuaternion(Q());
    const arms = ['L', 'R'].map((s) => {
      const p = (name) => pos(get(name + s));
      return [p('LowerArm').sub(p('UpperArm')).normalize(), p('Wrist').sub(p('LowerArm')).normalize()];
    });
    return { arms, chest: q('Chest'), head: q('Head'), foot: pos(get('FootL')).z };
  }
  const samples = Array.from({ length: 60 }, (_, i) => sample(i / 60));
  const start = samples.indexOf(samples.reduce((a, b) => (a.foot > b.foot ? a : b))) / 60;
  const rest = samples[0];
  return (phase) => {
    const m = sample((phase + start) % 1);
    return { arms: m.arms, chest: relative(m.chest, rest.chest), head: relative(m.head, rest.head) };
  };
}

export function rig(root) {
  const bone = (name) => {
    const b = root.getObjectByName(name);
    if (!b?.isBone) throw Error(name);
    return b;
  };
  const pelvis = bone('pelvis'),
    head = bone('Head'),
    spine = bone('spine_03');
  const limbs = ['l', 'r'].map((side, i) => {
    const find = (name) => bone(name + '_' + side);
    const [hip, knee, ankle, arm, elbow, hand] = [
      'thigh',
      'calf',
      'foot',
      'upperarm',
      'lowerarm',
      'hand',
    ].map(find);
    const s = i === 0 ? 1 : -1;
    for (const finger of ['index', 'middle', 'ring', 'pinky'])
      for (let j = 1; j <= 3; j++) {
        tilt(find(finger + '_0' + j), 0, 0, -s * (0.12 + j * 0.065));
      }
    return {
      hip,
      knee,
      ankle,
      arm,
      elbow,
      hand,
      s,
      sole: pos(ankle),
      level: ankle.getWorldQuaternion(Q()),
      upper: pos(hip).distanceTo(pos(knee)),
      lower: pos(knee).distanceTo(pos(ankle)),
    };
  });
  const bind = [];
  root.traverse((b) => {
    if (b.isBone) bind.push([b, b.position.clone(), b.quaternion.clone()]);
  });
  return (phase, m, attention = 0) => {
    for (const [b, p, q] of bind) {
      b.position.copy(p);
      b.quaternion.copy(q);
    }
    const turn = sin(tau * phase),
      sway = sin(tau * (phase + 0.02));
    // Weight moves over the planted side before midstance.
    const shift = V(0.029 * sway, -0.062 - 0.019 * cos(2 * tau * (phase - 0.035)), 0);
    pelvis.position.copy(pelvis.parent.worldToLocal(pos(pelvis).add(shift)));
    tilt(pelvis, 0, -0.074 * cos(tau * phase), -0.033 * turn);
    tilt(bone('spine_01'), 0.035, 0.058 * cos(tau * phase), 0.05 * turn);
    const chest = Q().slerp(m.chest, 0.72);
    rotate(spine, chest);
    tilt(bone('neck_01'), 0, attention * 0.35, 0);
    rotate(head, Q().slerp(relative(m.head, m.chest), 0.68));
    tilt(head, -0.03, attention * 0.65, -attention * 0.08);
    let error = 0;
    for (const [i, l] of limbs.entries()) {
      const { hip, knee, ankle, arm, elbow, hand, s, sole, upper, lower } = l;
      const t = (phase + 0.5 * i) % 1,
        support = 0.56,
        f = Math.max(0, (t - support) / (1 - support));
      const z = t < support ? 0.198 * (1 - (2 * t) / support) : 0.198 * (2 * f * f * (3 - 2 * f) - 1);
      const goal = sole.clone().add(V(-s * 0.024, 0.107 * sin(PI * f) * (1.23 - 0.46 * f), z));
      const delta = goal.clone().sub(pos(hip)),
        length = delta.length(),
        axis = delta.normalize();
      const pole = V(0.08 * s, 0, 1)
        .projectOnPlane(axis)
        .normalize();
      const along = (length * length + upper * upper - lower * lower) / (2 * length);
      aim(
        hip,
        knee,
        axis.multiplyScalar(along).addScaledVector(pole, sqrt(Math.max(0, upper * upper - along * along))),
      );
      aim(knee, ankle, goal.clone().sub(pos(knee)));
      ankle.quaternion.copy(ankle.parent.getWorldQuaternion(Q()).invert().multiply(l.level));
      tilt(ankle, 0.32 * sin(tau * f) * sin(PI * f), 0, 0);
      error = Math.max(error, pos(ankle).distanceTo(goal));
      const [a, b] = m.arms[i];
      // Retain shoulder breadth and a relaxed elbow across different sleeve cuts.
      aim(arm, elbow, V(0.23 * s, -1, a.z * 1.35 - 0.13));
      aim(elbow, hand, V(0.012 * s, -1, b.z * 1.32 + 0.25));
    }
    root.updateMatrixWorld(true);
    return { error, joints: bind.map(([b]) => pos(b)) };
  };
}
