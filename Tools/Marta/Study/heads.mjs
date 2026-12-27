import * as T from 'three';
import { sculpt } from './sculpt.mjs';
import { mergeGeometries } from 'three/addons/utils/BufferGeometryUtils.js';

const { sin, cos, abs, PI, exp } = Math;
const bell = (x, w) => exp(-((x / w) ** 2));
const V = (...a) => new T.Vector3(...a);
const variants = [
  {
    skin: 0xe29b70,
    smileLift: 0.053,
    wide: 0.98,
    chin: 0.94,
    eyes: 0.98,
    nose: 1,
    height: 1,
    hair: 0xbb6727,
  },
  {
    skin: 0xc5855d,
    smileLift: 0.018,
    wide: 0.92,
    chin: 1.02,
    eyes: 0.77,
    nose: 1.24,
    height: 1.09,
    hair: 0x9d5424,
  },
  {
    skin: 0xf4a476,
    smileLift: 0.088,
    wide: 1.045,
    chin: 0.81,
    eyes: 1.22,
    nose: 1,
    height: 0.94,
    hair: 0xc17726,
  },
];

export function headFor(index) {
  const male = index === 3,
    v = male ? { ...variants[1], hair: 0x572c19, skin: 0xcc8050, wide: 1.04 } : variants[index];
  const head = sculpt(
    {
      ...v,
      name: male ? 'Erik' : 'Runa',
      shape: [1, 1, 1, 1, 1],
      style: male ? 'beard' : 'plait',
      red: 0x244854,
      tilt: 0,
    },
    true,
  );
  head.position.set(0, 0, 0);
  head.rotation.set(0, 0, 0);
  const parts = [];
  head.updateMatrixWorld(true);
  head.traverse((obj) => {
    if (!obj.isMesh) return;
    const g = obj.geometry;
    // Lift the hairline off the brows.
    if (obj.scale.x === 0.457) g.scale(1, 0.93, 0.91).translate(0, 0.1, -0.068);
    g.applyMatrix4(obj.matrixWorld);
    g.deleteAttribute('uv');
    const p = g.attributes.position,
      c = g.attributes.color;
    for (let i = 0; i < p.count; i++) {
      let x = p.getX(i),
        y = p.getY(i),
        z = p.getZ(i),
        h = abs(x);
      const front = T.MathUtils.smoothstep(z, 0.08, 0.28),
        cheek = bell(y + 0.125, 0.145);
      const eye = front * bell(h - 0.174, 0.16) * bell(y, 0.102);
      const colour = new T.Color().fromBufferAttribute(c, i);
      if (eye > 0.6 && colour.r < 0.18 && colour.r > 0.034 && colour.g < 0.08 && !male) colour.set(0x304656);
      if (y > 0.064 && y < 0.19 && z > 0.28 && h < 0.312 && colour.g < 0.28) colour.set(0x653419);
      if (index === 1 && front > 0.8 && h < 0.34 && y < 0.18 && y > -0.39) {
        const age =
          bell(h - 0.183, 0.085) * bell(y + 0.071, 0.012) +
          bell(h - 0.178 + 0.35 * (y + 0.28), 0.012) * bell(y + 0.25, 0.069);
        const line = bell(y + 0.026 + 0.18 * (h - 0.26), 0.004) * bell(h - 0.282, 0.047);
        colour.lerp(new T.Color(0x743c26), 0.32 * age + 0.26 * line);
        colour.multiplyScalar(1 + 0.024 * sin(531 * x + 60 * y) * cos(141 * y - 3 * x));
        z -= 0.007 * age;
      }
      if (!male && y > 0.21 && colour.r < 0.75 && colour.g < 0.38) colour.lerp(new T.Color(0xf1ad48), 0.17);
      c.setXYZ(i, colour.r, colour.g, colour.b);
      const lower = T.MathUtils.smoothstep(-y, 0.1, 0.51);
      const w = v.wide + (v.chin - v.wide) * lower;
      z +=
        front *
        ((v.nose - 1) * 0.142 * bell(x, 0.084) * bell(y + 0.122, 0.11) +
          0.017 * cheek * bell(h - 0.214, 0.13));
      const dx = (x - Math.sign(x) * 0.174) * (v.eyes - 1) * eye;
      p.setXYZ(i, (x + dx) * w, (y + y * (v.eyes - 1) * eye) * v.height, z);
    }
    g.computeVertexNormals();
    parts.push(g);
  });
  const joined = mergeGeometries(parts);
  const face = new T.Mesh(
    joined,
    new T.MeshStandardMaterial({ vertexColors: true, side: T.DoubleSide, roughness: 0.79 }),
  );
  const model = new T.Group();
  model.add(face);
  if (!male) {
    locks(model, v.hair);
    // Three interlaced locks from the nape, forward over the shoulder.
    const spine = new T.CatmullRomCurve3([
      V(-0.25, -0.17, -0.28),
      V(-0.39, -0.45, -0.03),
      V(-0.455, -0.58, 0.58),
      V(-0.44, -0.78, 0.84),
      V(-0.4, -1.15, 0.966),
      V(-0.42, -1.45, 0.888),
    ]);
    const frames = spine.computeFrenetFrames(120, false);
    for (let strand = 0; strand < 3; strand++) {
      const points = Array.from({ length: 121 }, (_, j) => {
        const t = j / 120,
          a = t * PI * 7 + (strand * 2 * PI) / 3;
        return spine
          .getPointAt(t)
          .addScaledVector(frames.normals[j], 0.066 * sin(a * 2) * (1 - 0.32 * t))
          .addScaledVector(frames.binormals[j], 0.098 * cos(a) * (1 - 0.31 * t));
      });
      const tube = new T.TubeGeometry(new T.CatmullRomCurve3(points), 120, 0.056, 9, false);
      const tints = [];
      for (let i = 0; i < tube.attributes.position.count; i++) {
        const t = i / 10;
        const sun = 0.21 + 0.16 * cos(t * PI * 8) + 0.09 * cos(t * PI * 13);
        tints.push(...new T.Color(v.hair).lerp(new T.Color(0xffc15b), sun + strand * 0.13).toArray());
      }
      tube.setAttribute('color', new T.Float32BufferAttribute(tints, 3));
      const shade = new T.Color(v.hair).lerp(new T.Color(0xffc15b), 0.07 + strand * 0.15);
      model.add(new T.Mesh(tube, new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.68 })));
    }
    const tie = new T.Mesh(
      new T.SphereGeometry(0.11, 16, 10),
      new T.MeshStandardMaterial({ color: 0x9a3127 }),
    );
    tie.position.copy(spine.getPointAt(0.99));
    tie.scale.y = 0.57;
    model.add(tie);
  }
  return model;
}

// Tapered locks with lengthwise highlights. Keep their roots below the crown.
function locks(model, base) {
  const pieces = [];
  function sweep(points, radius, baseColor) {
    const curve = new T.CatmullRomCurve3(points.map(([x, y, z]) => V(x, y, z)));
    const g = new T.TubeGeometry(curve, 36, 1, 16),
      p = g.attributes.position;
    const colors = [];
    for (let i = 0; i < p.count; i++) {
      const t = Math.floor(i / 17) / 36,
        angle = ((i % 17) * PI) / 8;
      const c = curve.getPointAt(t),
        n = V().fromBufferAttribute(p, i).sub(c);
      const r = radius * (0.02 + 0.98 * Math.pow(sin(PI * t), 0.55));
      const v = c.addScaledVector(n, r * (1 + 0.045 * cos(angle * 6 + t * 3)));
      p.setXYZ(i, ...v);
      const dye = new T.Color(baseColor).lerp(
        new T.Color(0xffcd6b),
        0.22 + 0.15 * cos(angle * 4 + t * 4) + 0.09 * sin(7 * angle - t) + 0.1 * sin(PI * t),
      );
      colors.push(...dye.toArray());
    }
    g.deleteAttribute('uv');
    g.setAttribute('color', new T.Float32BufferAttribute(colors, 3));
    g.computeVertexNormals();
    pieces.push(g);
  }
  for (const s of [-1, 1]) {
    for (let j = 0; j < 6; j++) {
      let b = 0.048 * j;
      sweep(
        [
          [0.018, 0.325 + b, 0.233 - b],
          [0.016 + s * 0.117, 0.354 + b * 0.87, 0.44 - b * 0.61],
          [s * 0.265, 0.253 + b * 0.97, 0.366 - b * 0.61],
          [s * 0.414, 0.167 + b * 0.71, 0.237 - b * 0.74],
          [s * 0.449, 0.016 + b * 0.49, 0.091 - b],
          [s * 0.392, -0.072 + b * 0.4, -0.17 - b * 0.45],
        ],
        0.061 + (j % 3) * 0.008,
        base,
      );
    }
    sweep(
      [
        [s * 0.292, 0.31, 0.334],
        [s * 0.368, 0.145, 0.32],
        [s * 0.345, 0.03, 0.287],
        [s * 0.387, -0.085, 0.25],
        [s * 0.401, -0.209, 0.233],
        [s * 0.354, -0.283, 0.266],
      ],
      0.025,
      base,
    );
    sweep(
      [
        [s * 0.288, 0.31, 0.329],
        [s * 0.375, 0.146, 0.325],
        [s * 0.35, 0.03, 0.292],
        [s * 0.39, -0.08, 0.256],
        [s * 0.418, -0.211, 0.245],
        [s * 0.367, -0.301, 0.281],
      ],
      0.007,
      0xf5c773,
    );
  }
  sweep(
    [
      [0.048, 0.295, 0.319],
      [0.004, 0.368, 0.412],
      [-0.111, 0.342, 0.427],
      [-0.235, 0.262, 0.414],
      [-0.329, 0.225, 0.347],
      [-0.405, 0.158, 0.277],
    ],
    0.043,
    base,
  );
  sweep(
    [
      [0.025, 0.38, 0.288],
      [0.085, 0.356, 0.436],
      [0.228, 0.282, 0.428],
      [0.292, 0.238, 0.401],
      [0.367, 0.146, 0.299],
    ],
    0.052,
    base,
  );
  sweep(
    [
      [0.09, 0.34, 0.324],
      [0.026, 0.428, 0.418],
      [-0.126, 0.396, 0.464],
      [-0.262, 0.283, 0.406],
      [-0.34, 0.235, 0.393],
      [-0.39, 0.104, 0.322],
    ],
    0.052,
    base,
  );
  sweep(
    [
      [0.076, 0.425, 0.376],
      [-0.046, 0.379, 0.498],
      [-0.16, 0.311, 0.471],
      [-0.26, 0.251, 0.416],
      [-0.344, 0.225, 0.4],
      [-0.383, 0.178, 0.393],
    ],
    0.012,
    0xf2bc68,
  );
  model.add(
    new T.Mesh(mergeGeometries(pieces), new T.MeshStandardMaterial({ vertexColors: true, roughness: 0.72 })),
  );
}
