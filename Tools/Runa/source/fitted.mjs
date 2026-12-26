import * as T from 'three';
import fs from 'node:fs';
const dye = JSON.parse(fs.readFileSync('../wardrobe.json'));
function shade(key, reference, original) {
  const gain = new T.Color(dye[key]),
    base = new T.Color(reference);
  return new T.Color(original).multiply(gain.setRGB(gain.r / base.r, gain.g / base.g, gain.b / base.b));
}
export function dress(obj) {
  const V = (...x) => new T.Vector3(...x),
    pi = Math.PI,
    { sin, cos } = Math;
  const sk = obj.getObjectByName('Formal_Body_1').skeleton;
  function mount(name) {
    let i = sk.bones.findIndex((b) => b.name === name),
      g = new T.Group();
    sk.bones[i].add(g);
    let m = sk.boneInverses[i]
      .clone()
      .multiply(new T.Matrix4().makeRotationX(pi / 2))
      .scale(V(0.01, 0.01, 0.01));
    m.decompose(g.position, g.quaternion, g.scale);
    return g;
  }
  let base = mount('Chest'),
    cloak = new T.Group();
  base.add(cloak);
  const wool = (color) => new T.MeshStandardMaterial({ color, roughness: 0.92, side: T.DoubleSide });
  const palette = {
    Formad_Head_2: dye.hair,
    Formal_Body_2: 0x33597d,
    Formal_Body_3: 0xbc8535,
    Formal_Feet_1: 0x693821,
    Formal_Feet_2: 0x502e20,
    Formal_Legs_1: 0x283547,
    Formal_Legs_2: 0x33597d,
  };
  obj.traverse((o) => {
    if (!o.isMesh) return;
    o.material = o.material.clone();
    o.material.roughness = 0.91;
    o.material.metalness = 0;
    if (palette[o.name]) o.material.color.set(palette[o.name]);
    if (o.name === 'Formal_Body_1' || o.name === 'Formal_Legs_1' || o.name === 'Formad_Head_2') {
      let p = o.geometry.attributes.position,
        arr = [];
      for (let i = 0; i < p.count; i++) {
        let x = Math.abs(p.getX(i)) * 100,
          y = p.getZ(i) * 100,
          z = -p.getY(i) * 100,
          c = o.material.color.clone();
        if (o.name === 'Formal_Body_1' && x > 0.078 && x < 0.45) c.set(x > 0.409 ? 0xbc8535 : 0xfff6df);
        if (o.name === 'Formal_Legs_1' && y < 0.354) c.set(y > 0.323 ? 0xac693b : 0x693821);
        if (o.name === 'Formad_Head_2')
          c.multiplyScalar(0.94 + 1.6 * (y - 1.68) + 0.09 * sin(65 * x + 12 * z));
        arr.push(...c.toArray());
      }
      o.geometry.setAttribute('color', new T.Float32BufferAttribute(arr, 3));
      o.material.color.set(0xffffff);
      o.material.vertexColors = true;
    }
  });
  function mesh(g, m, parent = cloak) {
    let o = new T.Mesh(g, m);
    parent.add(o);
    return o;
  }
  function bead(parent, p, s, c, rot = 0) {
    let o = mesh(new T.SphereGeometry(1, 12, 8), wool(c), parent);
    o.position.copy(p);
    o.scale.set(...s);
    o.rotation.z = rot;
    return o;
  }
  const red = wool(0xb22d27),
    edge = wool(dye.border),
    dark = wool(shade('cape', 0xaf2c25, 0x81201c)),
    cream = wool(0xffdf8f);
  function cape(a, t, off = 0) {
    let f = cos(a),
      back = Math.max(0, -f),
      r = Math.sin((Math.min(1, t * 1.22) * pi) / 2);
    let y =
      1.536 +
      0.047 * sin(pi * t) -
      0.235 * t -
      0.375 * t * back ** 2 +
      0.041 * t * Math.max(0, f) ** 5 +
      0.011 * t * sin(6 * a);
    let fold = (0.009 * cos(12 * a) + 0.005 * sin(17 * a)) * (0.24 + 0.76 * t);
    let w = 0.086 + 0.157 * r + 0.018 * sin(pi * t) + fold + off;
    let d = 0.079 + 0.102 * r + fold + off;
    let z = 0.061 + d * f;
    if (back > 0) {
      let depth =
        0.084 +
        0.013 * T.MathUtils.smoothstep(1.48 - y, 0, 0.17) +
        0.031 * T.MathUtils.smoothstep(1.21 - y, 0, 0.25);
      let side = 0.041 * Math.pow(1 - back * back, 2);
      z =
        0.061 -
        (depth + fold + off + side) * back -
        0.065 *
          Math.exp(-(((y - 1.285) / 0.106) ** 2)) *
          T.MathUtils.smoothstep(Math.abs(w * sin(a)), 0.105, 0.18) *
          T.MathUtils.smoothstep(back, 0, 0.47);
      w *= 1 - 0.16 * T.MathUtils.smoothstep(1.32 - y, 0, 0.35);
    }
    return V(w * sin(a), y, z);
  }
  function surface(n, k, fn, mat) {
    let a = [],
      idx = [];
    for (let j = 0; j <= k; j++)
      for (let i = 0; i <= n; i++) {
        a.push(...fn(i / n, j / k).toArray());
        let p = j * (n + 1) + i;
        if (i < n && j < k) idx.push(p, p + n + 1, p + 1, p + 1, p + n + 1, p + n + 2);
      }
    let g = new T.BufferGeometry();
    g.setAttribute('position', new T.Float32BufferAttribute(a, 3));
    g.setIndex(idx);
    g.computeVertexNormals();
    return mesh(g, mat);
  }
  surface(144, 26, (u, v) => cape(2 * pi * u, v), red);
  for (let [lo, hi, m] of [
    [0.98, 1, dark],
    [0.951, 0.979, edge],
    [0.802, 0.819, edge],
    [0.04, 0.105, dark],
  ])
    surface(144, 2, (u, v) => cape(2 * pi * u, lo + v * (hi - lo), 0.0025), m);
  for (let dir of [-1, 1])
    surface(
      288,
      1,
      (u, v) =>
        cape(
          2 * pi * u,
          0.875 + dir * 0.046 * ((2 * Math.acos(cos(36 * pi * u))) / pi - 1) + v * 0.018,
          0.004,
        ),
      edge,
    );
  bead(cloak, V(0, 1.496, 0.058), [0.126, 0.047, 0.124], shade('cape', 0xaf2c25, 0x95231e));
  for (let [z, r, c] of [
    [0.205, 0.042, 0x85451c],
    [0.214, 0.036, 0xeab54e],
    [0.223, 0.022, 0x805429],
    [0.232, 0.014, 0xffd77f],
  ])
    bead(cloak, V(-0.043, 1.468, z), [r, r, 0.012], c);
  let braid = new T.Group();
  base.add(braid);
  braid.position.set(0, 1.621, -0.042);
  for (let i = 0; i < 14; i++) {
    let t = i / 13,
      s = i % 2 ? 1 : -1,
      w = 1 - 0.43 * t;
    bead(
      braid,
      V(0.017 * s * w + 0.047 * t, -0.036 * i, -0.014 - 0.038 * Math.sin(t * 1.88)),
      [0.034 * w, 0.059 * w, 0.037 * w],
      shade('hair', 0xe9b04f, i % 2 ? 0xf2bc59 : 0xd29139),
      -s * 0.55,
    );
  }
  bead(braid, V(0.05, -0.494, -0.061), [0.033, 0.018, 0.033], 0x325d82);
  bead(braid, V(0.054, -0.536, -0.065), [0.028, 0.047, 0.027], shade('hair', 0xe9b04f, 0xe8a947), 0.17);
  return { cloak, braid };
}
