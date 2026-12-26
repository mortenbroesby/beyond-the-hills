import * as T from 'three';
export function fabric(obj, cloak) {
  const names = {
    Formal_Body_1: 'linen',
    Formal_Body_2: 'bodice',
    Formal_Legs_2: 'skirt',
    Formal_Legs_1: 'legging',
    Formal_Feet_1: 'hide',
    Formal_Feet_2: 'hide',
  };
  obj.traverse((o) => {
    if (!o.isMesh) return;
    let kind = names[o.name];
    if (o === cloak.children[0]) kind = 'mantle';
    if (!kind) return;
    let g = o.geometry.index ? o.geometry.toNonIndexed() : o.geometry,
      p = g.attributes.position;
    o.geometry = g;
    g.deleteAttribute('color');
    o.material = new T.MeshStandardMaterial({
      name: kind,
      roughness: kind === 'hide' ? 0.67 : 0.89,
      side: T.DoubleSide,
    });
    let uv = [];
    for (let i = 0; i < p.count; i += 3) {
      let tri = [];
      for (let j = i; j < i + 3; j++) {
        let x = p.getX(j) * 100,
          y = p.getZ(j) * 100,
          z = -p.getY(j) * 100,
          a = Math.abs(x);
        let turn = (t, d) => 0.5 + Math.atan2(t, d) / (2 * Math.PI);
        if (kind === 'linen') tri.push([turn(y - 1.446, z - 0.06), Math.min(0.635, a)]);
        else if (kind === 'legging' || kind === 'hide') tri.push([turn(a - 0.095, z - 0.05), y]);
        else if (kind === 'mantle') tri.push([turn(x, -p.getZ(j) * 100 + 6.1), 1.58 - p.getY(j)]);
        else tri.push([turn(x, z - 0.063), kind === 'skirt' ? 1.2 - y : 1.6 - y]);
      }
      if (Math.max(...tri.map((v) => v[0])) - Math.min(...tri.map((v) => v[0])) > 0.5)
        for (let v of tri) if (v[0] < 0.5) v[0]++;
      if (kind === 'linen' || kind === 'legging') for (let v of tri) v[0] *= 0.32;
      for (let v of tri) uv.push(...v);
    }
    g.setAttribute('uv', new T.Float32BufferAttribute(uv, 2));
  });
}
export function cuffs(obj) {
  const source = obj.getObjectByName('Formal_Body_1'),
    geo = source.geometry,
    p = geo.attributes.position;
  for (let side of [-1, 1]) {
    const pos = [],
      uv = [],
      ids = [],
      weights = [],
      faces = [];
    const profile = [
      [0.282, 0.032],
      [0.287, 0.05],
      [0.293, 0.054],
      [0.3, 0.055],
      [0.312, 0.055],
      [0.318, 0.054],
      [0.323, 0.05],
      [0.326, 0.029],
    ];
    for (let [j, [x, r]] of profile.entries())
      for (let i = 0; i <= 24; i++) {
        let a = (i / 24) * Math.PI * 2,
          v = [x * side, -0.057 + r * Math.cos(a), 1.443 + r * Math.sin(a)];
        pos.push(...v.map((q) => q / 100));
        uv.push((i / 24) * 0.32, 0.709 + j * 0.0068);
        let best = Infinity,
          index = 0;
        for (let k = 0; k < p.count; k++) {
          let d =
            (p.getX(k) * 100 - v[0]) ** 2 + (p.getY(k) * 100 - v[1]) ** 2 + (p.getZ(k) * 100 - v[2]) ** 2;
          if (d < best) {
            best = d;
            index = k;
          }
        }
        for (let k = 0; k < 4; k++) {
          ids.push(geo.attributes.skinIndex.getComponent(index, k));
          weights.push(geo.attributes.skinWeight.getComponent(index, k));
        }
        if (i < 24 && j) {
          let b = j * 25 + i;
          faces.push(b - 25, b - 24, b, b, b - 24, b + 1);
        }
      }
    let g = new T.BufferGeometry();
    for (let [name, arr, size] of [
      ['position', pos, 3],
      ['uv', uv, 2],
      ['skinWeight', weights, 4],
    ])
      g.setAttribute(name, new T.Float32BufferAttribute(arr, size));
    g.setAttribute('skinIndex', new T.Uint16BufferAttribute(ids, 4));
    g.setIndex(side === 1 ? faces : faces.reverse());
    g.computeVertexNormals();
    let m = source.clone(false);
    m.geometry = g;
    m.name = side === 1 ? 'CuffL' : 'CuffR';
    source.parent.add(m);
  }
}
