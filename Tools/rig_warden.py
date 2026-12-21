"""Bake Mint's CC0 Cave Troll for the vault. Python 3, no dependencies.

Download https://mint.gg/free-3d-models/download/cave-troll.glb and run
python3 Tools/rig_warden.py cave-troll.glb
Source and licence: https://mint.gg/free-3d-models/cave-troll
"""
from collections import defaultdict
from hashlib import sha256
import json
from pathlib import Path
import struct
import sys

DIGEST = '3d9c0763ec317148788d766013548c0fe160fb9db8f37d4f4348a6019d0fede2'
OUT = Path(__file__).resolve().parents[1] / 'Assets' / 'World' / 'Resources'


def region(p):
    # Source coordinates, before handedness conversion. The weapon is fused
    # to the negative-X hand. Keep the hanging belt flap on the pelvis.
    x, y, z = p
    side = x - .04
    if x < -.45 and z > -.14 and y < 0:
        return 5
    if abs(side) > .36 + max(0, .22 - y) * .22 and y < .70:
        if y > .16:
            return 3 if side < 0 else 6
        if side > 0:
            return 7
        return 5 if y < -.22 or z > -.17 else 4
    if y > .26 and z > -.18:
        return 2
    if y > .04:
        return 1
    if y > -.21 or (abs(side) < .14 and z > -.23):
        return 0
    return (8 if side < 0 else 10) + int(y < -.52)


def weights(points, faces):
    # Weld UV splits for smoothing only. Diffuse along edges so the club,
    # fingers and knees don't influence nearby but disconnected surfaces.
    edges = defaultdict(set)
    for a, b, c in faces:
        for i, j in ((a, b), (b, c), (c, a)):
            edges[points[i]].add(points[j])
            edges[points[j]].add(points[i])
    skin = {p: {region(p): 1.0} for p in edges}
    for _ in range(6):
        result = {}
        for p, near in edges.items():
            mix = defaultdict(float)
            for q in sorted(near | {p}):
                for bone, amount in skin[q].items():
                    mix[bone] += amount
            total = sum(mix.values())
            result[p] = {k: v / total for k, v in mix.items()}
        skin = result
    for p in points:
        top = sorted(skin[p].items(), key=lambda item: -item[1])[:4]
        total = sum(v for _, v in top)
        top += [(0, 0)] * (4 - len(top))
        ids, values = zip(*top)
        encoded = [round(v * 255 / total) for v in values]
        encoded[0] += 255 - sum(encoded)
        yield struct.pack('<8B', *ids, *encoded)


def bake(path):
    source = path.read_bytes()
    if sha256(source).hexdigest() != DIGEST:
        raise ValueError('This skeleton fits only the pinned Mint Cave Troll GLB')
    length = struct.unpack_from('<I', source, 12)[0]
    doc = json.loads(source[20:20 + length])
    data = source[28 + length:]

    def view(index):
        v = doc['bufferViews'][index]
        start = v['byteOffset']
        return data[start:start + v['byteLength']]

    points = list(struct.iter_unpack('<3f', view(0)))
    faces = list(struct.iter_unpack('<3I', view(3)))
    normals = struct.iter_unpack('<3f', view(1))
    uvs = struct.iter_unpack('<2f', view(2))
    with (OUT / 'Warden.bytes').open('wb') as out:
        out.write(struct.pack('<II', len(points), len(faces) * 3))
        for (x, y, z), (nx, ny, nz), (u, v), skin in zip(points, normals, uvs, weights(points, faces)):
            # Centre feet, face Unity +Z and reflect triangle winding.
            out.write(struct.pack('<8f', .04-x, y+.949, z+.43, -nx, ny, nz, u, 1-v))
            out.write(skin)
        for a, b, c in faces:
            out.write(struct.pack('<3H', a, c, b))
    (OUT / 'WardenHide.jpg').write_bytes(view(doc['images'][0]['bufferView']))


if __name__ == '__main__':
    bake(Path(sys.argv[1]))
