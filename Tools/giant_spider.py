"""Bake Mint's CC0 Giant Spider Monster. Run python3 Tools/giant_spider.py giant-spider-monster.glb
https://mint.gg/free-3d-models/giant-spider-monster
"""
import hashlib
import json
import math
from pathlib import Path
import struct
import sys

DIGEST = 'c9378acc83dae8c2ec58ffeb90900f54d5a13240cdd6f466cd6a97d53144705d'
OUT = Path(__file__).resolve().parents[1] / 'Assets' / 'World' / 'Resources'


def complete_legs(vertices, faces):
    # The source has three pairs. Copy each middle leg, including UV seams,
    # and fan it forward. Bury its cut end inside the thorax.
    copies = {}
    angle = math.radians(24)
    c, s = math.cos(angle), math.sin(angle)
    for i, (x, y, z, nx, ny, nz, u, v) in enumerate(vertices.copy()):
        if abs(x) < .35 or not -.24 < z < .12:
            continue
        sign = 1 if x > 0 else -1
        radius = abs(x) - .35
        inset = max(0, .52 - abs(x)) * .7
        copies[i] = len(vertices)
        vertices.append((sign * (.35 + c*radius - s*z - inset), y, c*z + s*radius + .115,
                         c*nx - sign*s*nz, ny, c*nz + sign*s*nx, u, v))
    faces.extend(tuple(copies[i] for i in tri) for tri in faces.copy() if all(i in copies for i in tri))


def bake(path):
    source = path.read_bytes()
    if hashlib.sha256(source).hexdigest() != DIGEST:
        raise ValueError('Expected the pinned Mint Giant Spider Monster GLB')
    length = struct.unpack_from('<I', source, 12)[0]
    doc = json.loads(source[20:20+length])
    data = source[28+length:]

    def view(index):
        v = doc['bufferViews'][index]
        start = v['byteOffset']
        return data[start:start+v['byteLength']]

    positions = struct.iter_unpack('<3f', view(0))
    normals = struct.iter_unpack('<3f', view(1))
    uvs = struct.iter_unpack('<2f', view(2))
    vertices = [p+n+uv for p, n, uv in zip(positions, normals, uvs)]
    faces = list(struct.iter_unpack('<3I', view(3)))
    complete_legs(vertices, faces)
    floor = min(v[1] for v in vertices)
    with (OUT / 'GiantSpider.bytes').open('wb') as out:
        out.write(struct.pack('<II', len(vertices), len(faces)*3))
        for x, y, z, nx, ny, nz, u, v in vertices:
            out.write(struct.pack('<8f', -x, y-floor, z, -nx, ny, nz, u, 1-v))
        for a, b, c in faces:
            out.write(struct.pack('<3H', a, c, b))
    (OUT / 'SpiderShell.jpg').write_bytes(view(doc['images'][0]['bufferView']))


if __name__ == '__main__':
    bake(Path(sys.argv[1]))
