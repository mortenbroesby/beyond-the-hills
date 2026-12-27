import * as T from 'three';
const V = (...a) => new T.Vector3(...a),
  C = (c) => new T.Color(c);
const { abs, cos, sin, PI, exp } = Math,
  bell = (x, w) => exp(-((x / w) ** 2));
function mesh(parent, geo, color) {
  const obj = new T.Mesh(
    geo,
    new T.MeshStandardMaterial({
      color: color ?? 0xffffff,
      vertexColors: color === null,
      roughness: 0.86,
      side: T.DoubleSide,
    }),
  );
  parent.add(obj);
  return obj;
}
function sphere(parent, color, at, size) {
  const o = mesh(parent, new T.SphereGeometry(1, 28, 18), color);
  o.position.set(...at);
  o.scale.set(...size);
  return o;
}
function cord(parent, color, w, pts) {
  return mesh(
    parent,
    new T.TubeGeometry(new T.CatmullRomCurve3(pts.map((p) => V(...p))), 24, w, 8, false),
    color,
  );
}
function surface(parent, pts, colors, tris) {
  const geo = new T.BufferGeometry();
  geo.setAttribute('position', new T.Float32BufferAttribute(pts, 3));
  geo.setAttribute('color', new T.Float32BufferAttribute(colors, 3));
  geo.setIndex(tris);
  geo.computeVertexNormals();
  return mesh(parent, geo, null);
}
export async function dress(root, name) {
  const [vertices, tris, blink, smile] = await (await fetch(name + '.json')).json();
  const male = name === 'Erik',
    runa = name === 'Runa';
  const face = new T.Group();
  root.add(face);
  const hair = runa ? 0x874317 : male ? 0x49271c : 0x492113;
  const highlight = runa ? 0xbb7831 : male ? 0x603322 : 0x71391d;
  const skin = male ? 0xbb7650 : runa ? 0xe3a177 : 0xc78160;
  const colors = [];
  for (const point of vertices) {
    const [x, y, z] = point,
      u = abs(x);
    const blush = bell(u - 0.436, 0.21) * bell(y + 0.25, 0.22);
    const lip = bell(u, 0.213) * bell(y + (male ? 0.71 : 0.62), 0.068);
    const shadow = bell(u - 0.3, 0.2) * bell(y - 0.06, 0.13);
    const beard =
      male && z > -0.55
        ? T.MathUtils.smoothstep(-y, 0.57 - u * 0.66, 0.93 - u * 0.8) *
          (1 - bell(u, 0.23) * bell(y + 0.68, 0.155))
        : 0;
    const dye = C(skin);
    if (z > -0.18) {
      dye
        .lerp(C(0xca513a), 0.56 * blush)
        .lerp(C(0x753727), shadow * 0.64)
        .lerp(C(0x8e3932), Math.min(1, lip * 1.29));

      point[0] *= 1 + 0.13 * bell(y + 0.62, 0.14);
      point[1] +=
        (male ? 0.024 : runa ? 0.029 : 0.025) * bell(u - 0.204, 0.12) * bell(y + (male ? 0.71 : 0.62), 0.154);
    }
    colors.push(...dye.lerp(C(hair), beard).toArray());
  }
  const head = surface(face, vertices.flat(), colors, tris);
  head.geometry.morphTargetsRelative = true;
  head.geometry.morphAttributes.position = [blink, smile].map(
    (delta) => new T.Float32BufferAttribute(delta.flat(), 3),
  );
  head.updateMorphTargets();
  const eyes = [];
  function expression(time) {
    const cycle = (time + (male ? 0.67 : runa ? 0 : 0.32)) % 1;
    const blinkWeight = 1 - T.MathUtils.smoothstep(abs(cycle - 0.2), 0.006, 0.052);
    head.morphTargetInfluences[0] = blinkWeight;
    head.morphTargetInfluences[1] = (male ? 0.3 : runa ? 0.34 : 0.33) * (0.5 + 0.5 * cos(2 * PI * cycle));
    for (const eye of eyes) eye.scale.y = 1 - 0.965 * blinkWeight;
  }
  head.updateMatrixWorld(true);
  const front = (x, y) => {
    const ray = new T.Raycaster(V(x, y, 1), V(0, 0, -1));
    return ray.intersectObject(head)[0]?.point.z ?? 0;
  };
  for (const s of [-1, 1]) {
    const x = s * (male ? 0.294 : 0.289);
    const eye = new T.Group();
    face.add(eye);
    eyes.push(eye);
    sphere(eye, 0xe9ddd1, [x, 0, 0.002], [0.152, 0.152, 0.156]);
    sphere(eye, runa ? 0x2d5157 : 0x43291c, [x, 0, 0.151], [0.064, 0.064, 0.012]);
    sphere(eye, 0x170f0b, [x, 0, 0.163], [0.033, 0.033, 0.005]);
    sphere(eye, 0xf6e9d8, [x - 0.02, 0.02, 0.168], [0.011, 0.011, 0.004]);
    sphere(eye, 0xfff0d7, [x + 0.025, 0.003, 0.164], [0.005, 0.005, 0.002]);
    const brow = Array.from({ length: 10 }, (_, i) => {
      const a = s * (0.129 + i * 0.041),
        b = 0.166 + 0.048 * sin(i * 0.36) - i * 0.006 + s * 0.014;
      return [a, b, front(a, b) + 0.004];
    });
    cord(face, runa ? 0x6f371f : hair, male ? 0.03 : 0.018, brow);
  }
  // A swept crown, following the skull to the nape.
  const pts = [],
    dyes = [],
    ids = [];
  for (let j = 0; j <= 32; j++)
    for (let i = 0; i <= 96; i++) {
      const a = (i * PI) / 48,
        edge = 1.56 - 0.55 * cos(a) + 0.21 * Math.max(0, -cos(a)) + 0.075 * cos(3 * a);
      const t = (edge * j) / 32,
        wave = 0.022 * cos(24 * a + 3 * t);
      pts.push(
        ((male ? 0.916 : 0.822) + wave) * sin(t) * sin(a),
        0.018 + 1.184 * cos(t),
        -0.7 + ((male ? 1.251 : 1.174) + wave) * sin(t) * cos(a),
      );
      dyes.push(
        ...C(hair)
          .lerp(C(highlight), 0.32 + wave * 11)
          .toArray(),
      );
      const k = j * 97 + i;
      if (i && j) ids.push(k - 98, k - 1, k, k - 98, k, k - 97);
    }
  surface(face, pts, dyes, ids);
  if (male) {
    for (let i = 0; i < 8; i++) {
      const h = i * 0.054;
      cord(face, i % 2 ? hair : highlight, 0.074, [
        [-0.62, 0.31 + h * 0.58, -0.12],
        [-0.44, 0.423 + h, 0.174 - h * 0.26],
        [0.08, 0.56 + h, 0.247 - h * 0.45],
        [0.52, 0.62 + h * 0.7, -0.002 - h * 0.43],
        [0.782, 0.36 + h * 0.53, -0.42],
      ]);
    }
    for (const s of [-1, 1])
      cord(face, hair, 0.051, [
        [-s * 0.024, -0.535, 0.32],
        [s * 0.17, -0.56, 0.299],
        [s * 0.265, -0.61, 0.229],
      ]);
  } else {
    sphere(face, hair, [0, -0.23, -1.62], [0.49, 0.47, 0.42]);
    for (const s of [-1, 1]) {
      for (let i = 0; i < 5; i++) {
        const y = 0.6 + i * 0.076;
        cord(face, i % 2 ? hair : highlight, 0.071, [
          [-0.156, y + 0.14, 0.06 - i * 0.045],
          [-0.15 + s * 0.06, y, 0.257 - i * 0.054],
          [s * 0.39, y - 0.082 + 0.087 * s, 0.199 - i * 0.053],
          [s * 0.65, 0.422 + i * 0.068, -0.041 - i * 0.069],
          [s * 0.735, 0.14 + i * 0.066, -0.47 - i * 0.09],
          [s * 0.66, -0.19, -1.03],
        ]);
      }
      cord(face, hair, 0.039, [
        [s * 0.61, 0.39, -0.098],
        [s * 0.705, 0.122, -0.153],
        [s * 0.642, -0.25, -0.107],
        [s * 0.68, -0.46, -0.22],
      ]);
    }
    if (!runa) {
      const wrap = sphere(face, 0x822523, [0, 0.36, -0.96], [0.889, 0.918, 1.04]);
      wrap.rotation.x = -0.26;
      cord(face, 0xbd5040, 0.106, [
        [-0.77, -0.064, -0.6],
        [-0.65, 0.685, -0.39],
        [0, 1.107, -0.28],
        [0.65, 0.685, -0.39],
        [0.77, -0.064, -0.6],
      ]);
    }
  }
  face.scale.set(male ? 0.125 : 0.121, male ? 0.12 : 0.122, 0.118);
  face.position.set(0, male ? 1.69 : 1.64, 0.073);
  root.getObjectByName('Head').attach(face);
  if (!runa) {
    const collar = new T.Group();
    root.add(collar);
    collar.position.set(0, male ? 1.532 : 1.487, -0.012);
    const fabric = [],
      pigment = [],
      seams = [];
    for (let j = 0; j <= 32; j++)
      for (let i = 0; i <= 64; i++) {
        const a = (i * PI) / 32,
          t = j / 32,
          f = cos(a),
          dip = Math.max(0, cos(a - 0.43));
        const fold = 0.006 * sin(13 * t + 2 * sin(a * 2) + a);
        const r = 0.092 + 0.04 * sin(t * PI * 0.72) + fold;
        fabric.push(
          sin(a) * r,
          0.042 - 0.083 * t - 0.094 * dip ** 2 * t - 0.025 * sin(a + t * 4),
          f * (r + 0.048 * t * dip),
        );
        const thread = j === 29 || j === 31;
        pigment.push(
          ...C(thread ? 0xc99354 : male ? 0x2a5259 : 0xa3572e)
            .multiplyScalar(0.92 + fold * 19)
            .toArray(),
        );
        const k = j * 65 + i;
        if (i && j) seams.push(k - 66, k - 1, k, k - 66, k, k - 65);
      }
    surface(collar, fabric, pigment, seams);
    root.getObjectByName('neck_01').attach(collar);
    return (_, time) => expression(time);
  }
  const wrap = new T.Group();
  root.add(wrap);
  wrap.position.set(0, 1.472, -0.016);
  const wool = [],
    rgb = [],
    index = [];
  for (let j = 0; j <= 52; j++)
    for (let i = 0; i <= 96; i++) {
      const t = j / 52,
        a = (i * PI) / 48,
        f = cos(a),
        back = Math.max(0, -f),
        fold = 0.008 * t * sin(12 * a + t);
      const width = 0.138 + 0.17 * (1 - (1 - t) ** 5) + 0.122 * back * t + fold;
      const depth = 0.098 + 0.12 * (1 - (1 - t) ** 2) + fold + 0.095 * back * (1 - t) + 0.063 * back;
      wool.push(
        width * sin(a),
        0.052 - 0.217 * t - 0.404 * t * back ** 1.63 - 0.045 * t * Math.max(0, f),
        f * (depth + 0.026 * t * back),
      );
      const hem = j === 48 || j === 51 || (j === 49 && i % 3 === 0);
      rgb.push(
        ...C(hem ? 0xd69c46 : 0x93231e)
          .multiplyScalar(0.96 + fold * 17 - 0.18 * t)
          .toArray(),
      );
      const k = j * 97 + i;
      if (i && j) index.push(k - 98, k - 1, k, k - 98, k, k - 97);
    }
  const cape = surface(wrap, wool, rgb, index);
  for (let i = 0; i < 3; i++) {
    const ring = mesh(
      wrap,
      new T.TorusGeometry(0.117 + i * 0.009, 0.025, 12, 52),
      [0x671415, 0x852120, 0xa22d24][i],
    );
    ring.rotation.x = 1.79 + i * 0.05;
    ring.position.y = 0.044 - i * 0.015;
  }
  sphere(wrap, 0xe5a344, [0.054, -0.058, 0.175], [0.028, 0.028, 0.012]);
  // Three locks follow a shoulder curve, crossing alternately above and below.
  const line = new T.CatmullRomCurve3(
    [
      [0.014, 0.14, -0.132],
      [0.098, 0.089, -0.096],
      [0.147, 0.052, 0.016],
      [0.149, 0.002, 0.107],
      [0.131, -0.096, 0.167],
      [0.088, -0.19, 0.205],
      [0.082, -0.276, 0.176],
    ].map((a) => V(...a)),
  );
  for (let j = 0; j < 3; j++) {
    const path = [];
    for (let i = 0; i <= 96; i++) {
      const t = i / 96,
        u = t * PI * 11 + (j * PI * 2) / 3;
      const pt = line.getPoint(t);
      pt.x += 0.016 * sin(u);
      pt.z += 0.008 * sin(2 * u);
      path.push(pt);
    }
    mesh(
      wrap,
      new T.TubeGeometry(new T.CatmullRomCurve3(path), 128, 0.014, 9, false),
      [hair, highlight, 0xaa6426][j],
    );
  }
  sphere(wrap, 0x552015, [0.082, -0.271, 0.176], [0.031, 0.016, 0.024]);
  sphere(wrap, highlight, [0.082, -0.299, 0.173], [0.022, 0.032, 0.018]);
  root.getObjectByName('spine_03').attach(wrap);
  const p = cape.geometry.attributes.position;
  return (phase, time) => {
    expression(time);
    // Let each swept elbow push back its own side of the cloak.
    const clearance = ['r', 'l'].map((side) => {
      const elbow = root.getObjectByName('lowerarm_' + side).getWorldPosition(V());
      return Math.max(0, -wrap.worldToLocal(elbow).z - 0.05);
    });
    for (let i = 0; i < p.count; i++) {
      const side = wool[3 * i] < 0 ? 0 : 1;
      const push =
        clearance[side] *
        T.MathUtils.smoothstep(-wool[i * 3 + 2], 0.01, 0.185) *
        T.MathUtils.smoothstep(-wool[i * 3 + 1], 0.04, 0.26);
      const w = Math.max(0, -wool[i * 3 + 1] - 0.179);
      p.setZ(i, wool[i * 3 + 2] - push - w * w * (0.19 + 0.13 * sin(phase * 4 * PI + w * 6)));
    }
    p.needsUpdate = true;
    cape.geometry.computeVertexNormals();
  };
}
