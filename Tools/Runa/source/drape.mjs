import * as T from 'three';
export function drape(scene, cloak, clips) {
  const V = (...v) => new T.Vector3(...v),
    N = 9,
    H = 9,
    dx = 0.05,
    dy = 0.065,
    points = [],
    links = [];
  const at = (x, y) => points[y * N + x];
  for (let j = 0; j < H; j++)
    for (let i = 0; i < N; i++) {
      let home = V((i - 4) * dx, 1.445 - j * dy, -0.044 - 0.054 * T.MathUtils.smoothstep(j, 3.8, 7.8));
      let bone = new T.Bone();
      bone.name = 'Wool_' + i + '_' + j;
      cloak.add(bone);
      let p = { home, x: home.clone(), prev: home.clone(), bone, w: j === 0 ? 0 : 1, track: [] };
      points.push(p);
      for (let [a, b, k] of [
        [1, 0, 0.82],
        [0, 1, 0.95],
        [1, 1, 0.36],
        [-1, 1, 0.36],
        [0, 2, 0.29],
        [2, 0, 0.18],
      ])
        if (i >= a && i - a < N && j >= b) {
          let q = at(i - a, j - b);
          if (p.w + q.w > 0) links.push([p, q, p.home.distanceTo(q.home), k / (p.w + q.w)]);
        }
    }
  scene.updateMatrixWorld(true);
  let skeleton = new T.Skeleton(points.map((p) => p.bone));
  for (let [n, o] of cloak.children.slice(0, 7).entries()) {
    let geo = o.geometry,
      pos = geo.attributes.position,
      ids = [],
      weights = [];
    for (let i = 0; i < pos.count; i++) {
      let x = T.MathUtils.clamp(pos.getX(i) / dx + 4, 0, 7.999),
        y = T.MathUtils.clamp((1.445 - pos.getY(i)) / dy, 0, 7.999);
      let back = T.MathUtils.smoothstep(0.04 - pos.getZ(i), 0, 0.068);
      y *= back;
      let k = Math.floor(x) + N * Math.floor(y),
        u = x % 1,
        v = y % 1;
      ids.push(k, k + 1, k + N, k + N + 1);
      weights.push((1 - u) * (1 - v), u * (1 - v), (1 - u) * v, u * v);
    }
    geo.setAttribute('skinWeight', new T.Float32BufferAttribute(weights, 4));
    geo.setAttribute('skinIndex', new T.Uint16BufferAttribute(ids, 4));
    let skin = new T.SkinnedMesh(geo, o.material);
    skin.name = 'Drape' + n;
    skin.bind(skeleton, cloak.matrixWorld);
    cloak.remove(o);
    cloak.add(skin);
  }
  let mix = new T.AnimationMixer(scene);
  for (let clip of clips.filter((a) => /\|(Idle|Walk)$/.test(a.name))) {
    let walk = clip.name.endsWith('Walk'),
      samples = Math.round(clip.duration * 60),
      dt = clip.duration / samples;
    mix.clipAction(clip).play();
    for (let p of points) {
      p.track = [];
      p.prev.copy(p.home);
      p.x.copy(p.home);
    }
    function pose(t) {
      mix.setTime((t + 6 * clip.duration) % clip.duration);
      scene.updateMatrixWorld(true);
      return cloak.localToWorld(V(0, 1.34, -0.03));
    }
    let older = pose(-2 * dt),
      last = pose(-dt),
      times = [],
      delta = V();
    for (let frame = -samples * 3; frame < samples; frame++) {
      let origin = pose(frame * dt),
        inv = cloak.getWorldQuaternion(new T.Quaternion()).invert();
      let acc = last
        .clone()
        .multiplyScalar(2)
        .sub(older)
        .sub(origin)
        .multiplyScalar(0.52)
        .add(V(0, -9.81 * dt * dt, 0))
        .applyQuaternion(inv);
      older = last;
      last = origin;
      let hips = scene
        .getObjectByName('Hips')
        .getWorldPosition(V())
        .applyMatrix4(cloak.matrixWorld.clone().invert());
      for (let p of points)
        if (p.w) {
          let vel = delta.subVectors(p.x, p.prev).multiplyScalar(0.951);
          p.prev.copy(p.x);
          p.x.add(vel).add(acc);
          p.x.z -= walk ? 0.00019 : 0;
          p.x.addScaledVector(delta.subVectors(p.home, p.x), 0.004);
        }
      for (let iter = 0; iter < 10; iter++) {
        for (let [p, q, len, k] of links) {
          delta.subVectors(q.x, p.x);
          delta.multiplyScalar(k * (1 - len / Math.max(0.00001, delta.length())));
          p.x.addScaledVector(delta, p.w);
          q.x.addScaledVector(delta, -q.w);
        }
        for (let p of points)
          if (p.w) {
            let h = T.MathUtils.smoothstep(1.24 - p.x.y, 0, 0.28);
            let z =
              -0.034 + h * (hips.z - 0.17) - 0.017 * T.MathUtils.smoothstep(Math.abs(p.x.x), 0.08, 0.16);
            p.x.z = Math.min(z, p.x.z);
          }
      }
      if (frame >= 0 && frame % 2 === 0) {
        times.push(frame * dt);
        for (let p of points) {
          let rise = T.MathUtils.smoothstep(1.46 - p.home.y, 0, 0.26),
            hem = T.MathUtils.smoothstep(1.15 - p.home.y, 0, 0.17);
          let inward =
            rise *
            (0.035 - (walk ? 0.028 : 0.007) * hem) *
            (1 - 0.7 * T.MathUtils.smoothstep(Math.abs(p.home.x), 0.075, 0.155));
          delta.subVectors(p.x, p.home);
          delta.z += inward;
          p.track.push(...delta.toArray());
        }
      }
    }
    times.push(clip.duration);
    for (let p of points)
      if (p.w) {
        p.track.push(...p.track.slice(0, 3));
        clip.tracks.push(new T.VectorKeyframeTrack(p.bone.name + '.position', times, p.track));
      }
    mix.stopAllAction();
  }
  scene.updateMatrixWorld(true);
}
